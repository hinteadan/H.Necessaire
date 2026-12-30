using H.Necessaire.Runtime.UI.Razor.Abstracts;
using Microsoft.AspNetCore.Components;

namespace H.Necessaire.Runtime.UI.Razor.Controls
{
    public interface ImAnHInput
    {
        string Classes { get; set; }
        string Styles { get; set; }
        bool IsValueCleared();
        Task HandleClearInputValue();
    }
    public abstract class HInputBase<TValue> : HRazorComponentBase, ImAnHInput
    {
        [Parameter] public TValue Value { get; set; }
        [Parameter] public EventCallback<TValue> OnValueChanged { get; set; }
        [Parameter] public bool IsClearValueOptionEnabled { get; set; } = true;
        public virtual bool IsValueCleared() => IsValueEmpty(Value);

        protected virtual async Task HandleInputValueChange(ChangeEventArgs e)
        {
            TValue newValue = GetValueFromObject(e.Value);

            if ((IsValueEmpty(newValue) && IsValueEmpty(Value)) || newValue.Equals(Value))
                return;

            Value = newValue;

            await OnValueChanged.InvokeAsync(Value);
        }

        public async Task HandleClearInputValue()
        {
            if (IsValueEmpty(Value))
                return;

            Value = ClearedValue();

            await OnValueChanged.InvokeAsync(Value);
        }

        protected virtual TValue GetValueFromObject(object objectValue) => (TValue)objectValue;

        protected virtual bool IsValueEmpty(TValue value)
        {
            if (value is null)
                return true;

            if (value is string valueAsString)
                return valueAsString.IsEmpty();

            return false;
        }

        protected virtual TValue ClearedValue() => default(TValue);
    }
}
