using ArchiSaves.App.Components.Dialogs;
using Microsoft.AspNetCore.Components;

namespace ArchiSaves.App.Dialogs;

public class DialogService
{
    private readonly List<RenderFragment> dialogs = [];

    public event EventHandler? OnChanged;

    public IEnumerable<RenderFragment> Dialogs => dialogs;

    public DialogService()
    {
    }

    public Task<bool> Confirm(string title, string message) => ShowAsync<ConfirmDialog, bool>(new ()
        {
            { p => p.Title, title },
            { p => p.Message, message }
        });

    public async Task ShowAsync<TClass>(DialogParameters<TClass>? parameters = default) where TClass : BaseDialogVoid
    {
        var tcs = new TaskCompletionSource();

        var contentFragment = new RenderFragment(builder =>
        {
            builder.OpenComponent<TClass>(0);
            builder.AddComponentParameter(1, nameof(BaseDialogVoid.Result), tcs);

            if (parameters != null)
            {
                var parameterSequence = 2;
                foreach (var parameter in parameters)
                {
                    builder.AddComponentParameter(parameterSequence++, parameter.Key, parameter.Value);
                }
            }

            builder.CloseComponent();
        });
        var containerFragment = new RenderFragment(builder =>
        {
            builder.OpenComponent<DialogContainer>(0);
            builder.AddComponentParameter(1, nameof(DialogContainer.ChildContent), contentFragment);
            builder.CloseComponent();
        });

        dialogs.Add(containerFragment);
        OnChanged?.Invoke(this, EventArgs.Empty);

        await tcs.Task;

        dialogs.Remove(containerFragment);
        OnChanged?.Invoke(this, EventArgs.Empty);
    }

    public async Task<TResult> ShowAsync<TClass, TResult>(DialogParameters<TClass>? parameters = default) where TClass : BaseDialog<TResult>
    {
        var tcs = new TaskCompletionSource<TResult>();

        var contentFragment = new RenderFragment(builder =>
        {
            builder.OpenComponent<TClass>(0);
            builder.AddComponentParameter(1, nameof(BaseDialog<>.Result), tcs);

            if (parameters != null)
            {
                var parameterSequence = 2;
                foreach (var parameter in parameters)
                {
                    builder.AddComponentParameter(parameterSequence++, parameter.Key, parameter.Value);
                }
            }

            builder.CloseComponent();
        });
        var containerFragment = new RenderFragment(builder =>
        {
            builder.OpenComponent<DialogContainer>(0);
            builder.AddComponentParameter(1, nameof(DialogContainer.ChildContent), contentFragment);
            builder.CloseComponent();
        });

        dialogs.Add(containerFragment);
        OnChanged?.Invoke(this, EventArgs.Empty);

        var result = await tcs.Task;

        dialogs.Remove(containerFragment);
        OnChanged?.Invoke(this, EventArgs.Empty);

        return result;
    }
}
