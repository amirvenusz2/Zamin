using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MiniBlog.Core.Contracts.People;
using MiniBlog.Core.Contracts.Posts.Commands;
using MiniBlog.Core.Contracts.Posts.Queries;
using MiniBlog.Core.Domain.Common.Enums;
using MiniBlog.Core.Domain.Common.Helper;
using MiniBlog.Core.RequestResponse.Posts.Queries.GetById;
using MongoDB.Bson;
using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.Contracts.Data.Commands;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;

namespace MiniBlog.Core.ApplicationService.Posts.Queries;

public class GetPostByIdQueryHandler : QueryHandler<GetPostByIdQuery, PostQr?>
{

    private readonly IPostCommandRepository _postCommandRepository;
    private readonly IPostQueryRepository _postQueryRepository;
    private readonly IUnitOfWork unitOfWork;
    private readonly IPersonCommandRepository personCommandRepository;
    private readonly BalanceEncryptor _encryptor;
    public GetPostByIdQueryHandler(ZaminServices zaminServices,
                                   IPostCommandRepository postCommandRepository,
                                   IPostQueryRepository postQueryRepository,
                                   IUnitOfWork _unitOfWork,
                                   IPersonCommandRepository personCommandRepository, IConfiguration configuration) : base(zaminServices)
    {
        _postCommandRepository = postCommandRepository;
        _postQueryRepository = postQueryRepository;
        unitOfWork = _unitOfWork;
        this.personCommandRepository = personCommandRepository;
        _encryptor = new BalanceEncryptor(configuration);
    }

    public override async Task<QueryResult<PostQr?>> Handle(GetPostByIdQuery query)
    {
        var post = await _postQueryRepository.ExecuteAsync(query);
        var result = Result(post);
        // عملیات آمار بازدید در پس‌زمینه
       
        _ = Task.Run(async () =>
        {
            try
            {
                var postEntity = _postCommandRepository.Get(query.PostId);
                if (postEntity is null) return;

                // جلوگیری از ثبت ویو تکراری
                if (postEntity.Views.Any(v => v.UserId == query.UserId))
                    return;

                postEntity.AddView(query.UserId);
                postEntity.IncrementViewCount();

                // بررسی اسپانسر فعال
                var sponsor = postEntity.SponsorRequestuser.FirstOrDefault(s => s.Status == SponsorRequestStatus.Approved);
                if (sponsor is null || postEntity.Rule is null)
                {
                    await unitOfWork.CommitAsync();
                    return;
                }

                // محاسبه سهم‌ها
                decimal total = sponsor.OfferedAmount; // برای هر ویو
                decimal viewerShare = (total * postEntity.Rule.ViewerSharePercent) / 100m;
                decimal ownerShare = (total * postEntity.Rule.OwnerSharePercent) / 100m;

                // بارگذاری کاربران
                var postOwner = await personCommandRepository.GetAsync(postEntity.UserId);
                var viewer = await personCommandRepository.GetAsync(query.UserId);

             

                // ✅ رعایت هم‌زمانی با RowVersion و Retry
                const int maxRetry = 3;
                int attempt = 0;
                bool success = false;

                while (!success && attempt < maxRetry)
                {
                    attempt++;
                    try
                    {
                        // افزایش موجودی‌ها با رمزنگاری
                        var ownerShareOldBalance = _encryptor.Decrypt(postOwner.Balance);
                        decimal ownerShareNewBalance = ownerShareOldBalance + ownerShare;
                        postOwner.UpdateBalance(_encryptor.Encrypt(ownerShareNewBalance));

                        var viewerShareOldBalance = _encryptor.Decrypt(viewer.Balance);
                        decimal viewerShareNewBalance = viewerShareOldBalance + viewerShare;
                        viewer.UpdateBalance(_encryptor.Encrypt(viewerShareNewBalance));

                      

                        await unitOfWork.CommitAsync(); // اینجا RowVersion بررسی می‌شود
                        success = true;
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (attempt >= maxRetry)
                        {
                            // ثبت خطا بعد از چند بار تلاش ناموفق
                            // _logger.LogWarning($"Concurrency conflict on updating balances for Post {postEntity.Id}");
                            break;
                        }

                        // بارگذاری مجدد نسخه تازه برای تلاش بعدی
                        postOwner = await personCommandRepository.GetAsync(postEntity.UserId);
                        viewer = await personCommandRepository.GetAsync(query.UserId);
                    }
                }
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, $"Error processing view and sponsor share for Post {query.PostId}");
            }
        });

        return result;
    }
}
