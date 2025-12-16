using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AuthApp.Core.Exstensions
{
    public static class PaginationExtensions
    {
        public static TModel ToPagedResult<T, TModel>(
            this IEnumerable<T> source,
            Func<IEnumerable<T>, TModel> modelBuilder,
            int pageNumber,
            int pageSize,
            out int totalCount)
        {
            totalCount = source.Count();

            var pagedItems = source
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);

            return modelBuilder(pagedItems);
        }

        public static async Task<TModel> ToPagedResultAsync<TSource, TModel>(
            this IQueryable<TSource> query,
            Func<List<TSource>, int, TModel> modelBuilder,
            int pageNumber,
            int pageSize)
        {
            var totalRecords = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return modelBuilder(items, totalRecords);
        }
    }
}
