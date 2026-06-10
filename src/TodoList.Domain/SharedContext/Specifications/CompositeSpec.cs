using Ardalis.Specification;
using System.Linq.Expressions;

namespace TodoList.Domain.SharedContext.Specifications;

public sealed class CompositeSpec<T> : Specification<T> where T : class
{
    public CompositeSpec(params ISpecification<T>[] specs)
    {
        foreach (var spec in specs)
        {
            foreach (var whereExpr in spec.WhereExpressions)
                Query.Where(whereExpr.Filter);

            foreach (var includeExpr in spec.IncludeExpressions)
            {
                if (includeExpr.Type == IncludeTypeEnum.Include)
                {
                    var body = includeExpr.LambdaExpression.Body;
                    var member = body is UnaryExpression unary
                        ? (unary.Operand as MemberExpression)?.Member.Name
                        : (body as MemberExpression)?.Member.Name;

                    if (member != null)
                        Query.Include(member);
                }
            }
        }
    }
}

public static class SpecificationAndExtensions
{
    public static CompositeSpec<T> And<T>(this ISpecification<T> left, ISpecification<T> right) where T : class
        => new(left, right);
}
