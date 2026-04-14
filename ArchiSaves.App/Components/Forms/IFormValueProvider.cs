using System;
using System.Collections.Generic;
using System.Text;

namespace ArchiSaves.App.Components.Forms;

public interface IFormValueProvider<out T>
{
    T? GetValue();
}
