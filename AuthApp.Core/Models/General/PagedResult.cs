using System.Collections.Generic;

namespace AuthApp.Core.Models.General
{
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
    }
}