using System;
using System.Collections.Generic;
using System.Linq;

namespace DojoDDD.Api.Helpers
{
    public class PagedResult<T>
    {
        public IReadOnlyList<T> Items { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }

        public static PagedResult<T> Create(IEnumerable<T> source, int page, int pageSize)
        {
            var lista = source == null ? new List<T>() : source.ToList();
            page = Paginacao.NormalizarPage(page);
            pageSize = Paginacao.NormalizarPageSize(pageSize);

            var total = lista.Count;
            var totalPages = total == 0 ? 0 : (int)Math.Ceiling(total / (double)pageSize);
            var items = lista
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResult<T>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = total,
                TotalPages = totalPages
            };
        }
    }
}
