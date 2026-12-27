using System;
using System.Linq.Expressions;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// Contains extension methods for <see cref="Expression{TDelegate}"/>.
    /// </summary>
    public static class ExpressionExtensions
    {
        #region Methods
        /// <summary>
        /// Returns the name of the field or property that <paramref name="_Member"/> selects, such as <c>"Health"</c> for <c>_x => _x.Health</c>. <br/>
        /// <i>Conversions are unwrapped, so <c>_x => (object)_x.Health</c> works too.</i> <br/>
        /// <i>Each call site builds an expression tree; for frequent calls, pass <c>nameof</c> to the string overloads instead.</i>
        /// </summary>
        /// <param name="_Member">Selects a field or property.</param>
        /// <typeparam name="T">The <see cref="Type"/> that holds the member.</typeparam>
        /// <typeparam name="V">The <see cref="Type"/> the expression returns.</typeparam>
        /// <returns>The name of the member.</returns>
        /// <exception cref="ArgumentException">When <paramref name="_Member"/> doesn't select a field or property.</exception>
        public static string GetMemberName<T,V>(this Expression<Func<T,V>> _Member)
        {
            return _Member.Body.GetMemberName() ?? throw new ArgumentException($"The expression [{_Member.ToString().Bold()}] doesn't select a field or property.", nameof(_Member));
        }

        /// <summary>
        /// Returns the name of the member that <paramref name="_Body"/> accesses, after unwrapping conversions.
        /// </summary>
        /// <param name="_Body">The body of a lambda expression.</param>
        /// <returns>The name of the member, or <c>null</c> when <paramref name="_Body"/> isn't a member access.</returns>
        internal static string GetMemberName(this Expression _Body)
        {
            while (_Body is UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } _unary)
            {
                _Body = _unary.Operand;
            }

            return (_Body as MemberExpression)?.Member.Name;
        }
        #endregion
    }
}
