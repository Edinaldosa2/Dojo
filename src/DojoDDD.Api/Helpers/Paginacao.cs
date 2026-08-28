using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace DojoDDD.Api.Helpers
{
    public static class Paginacao
    {
        public const int PageSizePadrao = 20;
        public const int PageSizeMaximo = 100;

        public static int NormalizarPage(int page)
        {
            return page < 1 ? 1 : page;
        }

        public static int NormalizarPageSize(int pageSize)
        {
            if (pageSize < 1)
                return PageSizePadrao;

            return pageSize > PageSizeMaximo ? PageSizeMaximo : pageSize;
        }
    }

    public static class Ordenacao
    {
        public static IEnumerable<T> Aplicar<T>(IEnumerable<T> source, string sort, IReadOnlyDictionary<string, Expression<Func<T, object>>> campos)
        {
            if (source == null)
                return Enumerable.Empty<T>();

            if (string.IsNullOrWhiteSpace(sort) || campos == null || campos.Count == 0)
                return source;

            var desc = sort.TrimStart().StartsWith("-");
            var campo = sort.Trim().TrimStart('-', '+');

            foreach (var par in campos)
            {
                if (string.Equals(par.Key, campo, StringComparison.OrdinalIgnoreCase))
                {
                    var compiled = par.Value.Compile();
                    return desc ? source.OrderByDescending(compiled) : source.OrderBy(compiled);
                }
            }

            return source;
        }
    }
}
