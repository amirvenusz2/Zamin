using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zamin.Core.Domain.Entities;

namespace MiniBlog.Core.Domain.Aggregates.AppSettingAggregate.Entities
{
    // Domain/Entities/AppSetting.cs
    public class AppSetting : AggregateRoot
    {
        public string Key { get; private set; }
        public string Value { get; private set; }

        private AppSetting() { }

        public AppSetting(string key, string value)
        {
            Key = key;
            Value = value;
        }

        public static AppSetting Create(string key, string value)
            => new(key, value);

        public void UpdateValue(string newValue)
        {
            Value = newValue;
        }
    }

}
