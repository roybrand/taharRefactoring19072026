using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace PdfRequirementAssignment.Infrastructure
{
    public static class EfUpdateExtensions
    {
        public static SetPropertyCalls<TEntity> SetPropertyDynamic<TEntity>(
            this SetPropertyCalls<TEntity> setters,
            string propertyName,
            object value) where TEntity : class
        {
            var parameter = Expression.Parameter(typeof(TEntity), "x");
            var property = Expression.Property(parameter, propertyName);
            var lambda = Expression.Lambda(property, parameter);

            var constant = Expression.Constant(value);
            var method = typeof(SetPropertyCalls<TEntity>)
                .GetMethods()
                .First(m => m.Name == "SetProperty"
                            && m.GetParameters().Length == 2
                            && m.GetGenericArguments().Length == 1);

            var generic = method.MakeGenericMethod(property.Type);
            return (SetPropertyCalls<TEntity>)generic.Invoke(null, new object[] { setters, lambda, constant });
        }
    }
}
