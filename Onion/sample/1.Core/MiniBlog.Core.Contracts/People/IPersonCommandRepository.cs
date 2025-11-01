using MiniBlog.Core.Domain.Aggregates.PeopleAggregate.Entities;
using Zamin.Core.Contracts.Data.Commands;

namespace MiniBlog.Core.Contracts.People;

public interface IPersonCommandRepository : ICommandRepository<Person, long>
{
}
