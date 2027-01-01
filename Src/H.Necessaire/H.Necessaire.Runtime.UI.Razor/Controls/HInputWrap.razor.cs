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
        bool HasValidation => WrappedInput.HasValidation;
        public OperationResult CurrentValueValidationResult => WrappedInput.CurrentValueValidationResult;

        string GetValidationIndicatorClass()
        {
            if (CurrentValueValidationResult is null) return null;

            if (CurrentValueValidationResult.IsSuccessful && !CurrentValueValidationResult.HasWarnings()) return "win";
            if (CurrentValueValidationResult.IsSuccessful && CurrentValueValidationResult.HasWarnings()) return "warn";
            if (!CurrentValueValidationResult.IsSuccessful) return "fail";

            return null;
        }
    }
}
