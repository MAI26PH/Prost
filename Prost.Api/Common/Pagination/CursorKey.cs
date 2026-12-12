using Prost.Api.Domain.Primitives;

namespace Prost.Api.Common.Pagination;

internal readonly record struct CursorKey<TValue, TEntity>(TValue Value, Id<TEntity> Id)
    where TValue : notnull
    where TEntity : IEntity<TEntity>;
