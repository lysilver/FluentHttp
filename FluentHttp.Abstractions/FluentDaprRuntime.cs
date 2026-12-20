using System;
using System.Collections.Generic;

namespace FluentHttp.Abstractions
{
    public sealed class FluentDaprRuntime
    {
        private static readonly Lazy<FluentDaprRuntime> lazy =
            new(() => new FluentDaprRuntime());

        private static Dictionary<string, Func<Dictionary<string, string>>> keys = new Dictionary<string, Func<Dictionary<string, string>>>();

        private FluentDaprRuntime()
        { }

        public static FluentDaprRuntime Instance
        {
            get
            {
                return lazy.Value;
            }
        }

        public void AddHeader(string key, Func<Dictionary<string, string>> func)
        {
            keys.Add(key, func);
        }

        public Func<Dictionary<string, string>>? GetHeader(string key)
        {
            keys.TryGetValue(key, out Func<Dictionary<string, string>>? header);
            return header;
        }
    }
}