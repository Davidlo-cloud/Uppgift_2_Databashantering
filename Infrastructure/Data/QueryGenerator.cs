using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public static class QueryGenerator<T> where T : BaseEntity
{
    public static IQueryable<T> CreateQuery(IQueryable<T> query, ISpecification<T> specification)
    {
        if (specification.Predicate is not null)
        {
            query = query.Where(specification.Predicate); 
        }

        if (specification.OrderByAscending is not null)
        {
            query = query.OrderBy(specification.OrderByAscending); 
        }

        if (specification.OrderByDescending is not null)
        {
            query = query.OrderByDescending(specification.OrderByDescending);
        }

        query = specification.Includes.Aggregate(query, (current, include) => current.Include(include));
        query = specification.ThenIncludes.Aggregate(query, (current, include) => current.Include(include));

        return query;
    }
}
