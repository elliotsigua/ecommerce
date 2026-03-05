using AutoMapper;
using AutoMapper.QueryableExtensions;
using ECommerce.Model.Pagination;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Reflection;

namespace ECommerce.Core.Extensions;

public static class QueryableExtensions
{
    public static IQueryable<T> WhereIf<T>(
        this IQueryable<T> query,
        bool condition,
        Expression<Func<T, bool>> predicate)
    {
        if (query == null)
            throw new ArgumentNullException(nameof(query));

        if (predicate == null)
            throw new ArgumentNullException(nameof(predicate));

        return condition ? query.Where(predicate) : query;
    }

    public static async Task<PagedResult<TDestination>> ToPagedResultAsync<TSource, TDestination>(
        this IQueryable<TSource> query,
        PaginationParams pagination,
        IMapper mapper)
    {
        // Apply multi-column sorting
        query = ApplySorting(query, pagination.Sorts!);

        var totalCount = query.Count();

        var items = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ProjectTo<TDestination>(mapper.ConfigurationProvider)
            .ToListAsync();

        return new PagedResult<TDestination>
        {
            Items = items,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize,
            TotalCount = totalCount
        };
    }

    private static IQueryable<T> ApplySorting<T>(
        IQueryable<T> query,
        List<SortParams> sorts)
    {
        if (sorts == null || !sorts.Any()) return query;

        var entityType = typeof(T);
        var parameter = Expression.Parameter(entityType, "x");

        bool first = true;
        foreach (var sort in sorts)
        {
            var property = entityType.GetProperty(
                sort.ColumnName!,
                BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
            if (property == null) continue;

            var propertyAccess = Expression.MakeMemberAccess(parameter, property);
            var lambda = Expression.Lambda(propertyAccess, parameter);

            string methodName;
            if (first)
            {
                methodName = sort.Order == SortOrder.Descending ? "OrderByDescending" : "OrderBy";
                first = false;
            }
            else
            {
                methodName = sort.Order == SortOrder.Descending ? "ThenByDescending" : "ThenBy";
            }

            var resultExp = Expression.Call(
                typeof(Queryable),
                methodName,
                new Type[] { entityType, property.PropertyType },
                query.Expression,
                Expression.Quote(lambda));

            query = query.Provider.CreateQuery<T>(resultExp);
        }

        return query;
    }
}
