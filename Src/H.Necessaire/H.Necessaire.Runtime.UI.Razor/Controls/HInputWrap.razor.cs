using H.Necessaire.Runtime.UI.Razor.Abstracts;
using Microsoft.AspNetCore.Components;

namespace H.Necessaire.Runtime.UI.Razor.Controls
{
    public partial class HInputWrap : HRazorComponentBase
    {
        [Parameter] public ImAnHInput WrappedInput { get; init; }

        [Parameter] public RenderFragment ChildContent { get; set; }
        [Parameter] public bool IsClearValueOptionEnabled { get; set; } = true;

        bool IsValueCleared() => WrappedInput.IsValueCleared();
        Task HandleClearInputValue() => WrappedInput.HandleClearInputValue();
    }
}
