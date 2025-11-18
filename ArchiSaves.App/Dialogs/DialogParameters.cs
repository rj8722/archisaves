using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ArchiSaves.App.Dialogs;

public class DialogParameters<TClass> : IEnumerable<KeyValuePair<string, object?>>
{
    private readonly Dictionary<string, object?> parameters = [];

    public void Add(string name, object? value)
    {
        parameters[name] = value;
    }

    public void Add<TParam>(Expression<Func<TClass, TParam>> propertyExpression, TParam value)
    {
        ArgumentNullException.ThrowIfNull(propertyExpression);

        if (propertyExpression.Body is MemberExpression memberExpression)
        {
            Add(memberExpression.Member.Name, value);
        }
    }

    public IEnumerator<KeyValuePair<string, object?>> GetEnumerator() => parameters.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
