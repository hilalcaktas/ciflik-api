using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Business.Helpers;

public static class AnimalConfig
{
    public record AnimalTemplate(
        decimal Price,
        int LifespanMinutes,
        int ProductionIntervalMinutes,
        ProductType ProductType,
        decimal ProductPrice
    );

    private static readonly Dictionary<AnimalType, AnimalTemplate> Templates = new()
    {
        { AnimalType.Cow,     new(500m, 525600, 10, ProductType.Milk, 50m) },
        { AnimalType.Chicken, new(100m, 525600,  5, ProductType.Egg,  10m) },
        { AnimalType.Sheep,   new(300m, 525600,  8, ProductType.Wool, 30m) },
    };

    public static AnimalTemplate? Get(AnimalType type) =>
        Templates.TryGetValue(type, out var t) ? t : null;

    public static string ValidTypes =>
        string.Join(", ", Enum.GetNames<AnimalType>());
}

public static class QueryableExtensions
{
    public static IQueryable<T> WhereIf<T>(
        this IQueryable<T> query,
        bool condition,
        Expression<Func<T, bool>> predicate)
    {
        return condition ? query.Where(predicate) : query;
    }
}
