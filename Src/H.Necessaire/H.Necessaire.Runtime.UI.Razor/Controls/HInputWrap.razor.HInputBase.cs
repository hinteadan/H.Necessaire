using H.Necessaire.Runtime.UI.Razor.Abstracts;
using Microsoft.AspNetCore.Components;

namespace H.Necessaire.Runtime.UI.Razor.Controls
{
    public interface ImAnHInput
    {
        string Classes { get; set; }
        string Styles { get; set; }
        bool HasValidation { get; }
        OperationResult CurrentValueValidationResult { get; }
        bool IsValueCleared();
        Task HandleClearInputValue();
    }
    public abstract class HInputBase<TValue> : HRazorComponentBase, ImAnHInput
    {
        [Parameter] public TValue Value { get; set; }
        [Parameter] public EventCallback<TValue> OnValueChanged { get; set; }
        [Parameter] public bool IsClearValueOptionEnabled { get; set; } = true;
        [Parameter] public Func<TValue, Task<OperationResult<TValue>>> Validator { get; set; } = null;
        public bool HasValidation => Validator is not null;
        OperationResult<TValue> currentValueValidationResult = null;
        public OperationResult CurrentValueValidationResult => currentValueValidationResult;

        public virtual bool IsValueCleared() => IsValueEmpty(Value);

        public async Task HandleClearInputValue()
        {
            if (IsDisabledOrBusy)
                return;

            if (IsValueEmpty(Value))
                return;

            Value = ClearedValue();

            await ValidateCurrentValueIfNecessary(Value);

            await OnValueChanged.InvokeAsync(Value);
        }

        public async Task TriggerValueValidation() => await ValidateCurrentValueIfNecessary(Value);

        protected virtual async Task HandleInputValueChange(ChangeEventArgs e)
        {
            TValue newValue = GetValueFromObject(e.Value);

            (await ValidateCurrentValueIfNecessary(newValue)).Ref(out var valRes, out var newValidatedValue);

            if ((IsValueEmpty(newValidatedValue) && IsValueEmpty(Value)) || newValidatedValue.Equals(Value))
                return;

            Value = newValidatedValue;

            if ((newValidatedValue is null && newValue is not null) || (newValidatedValue is not null && newValue is null) || (newValidatedValue is not null && newValue is not null && !newValidatedValue.Equals(newValue)))
                StateHasChanged();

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

        protected virtual async Task<OperationResult<TValue>> ValidateCurrentValueIfNecessary(TValue value)
        {
            if (!HasValidation)
            {
                currentValueValidationResult = currentValueValidationResult.MorphIf(x => x?.IsSuccessful != true, _ => OperationResult.Win().WithoutPayload<TValue>());
                return value;
            }

            return 
                (await HSafe.Run(async () => await Validator.Invoke(value)).UnwrapToFirstFailOrLastWin())
                .AndIf(x => !x.IsSuccessful && (x.Payload is null || (x.Payload is string s && s.IsEmpty())), x => x.Payload = value)
                .Ref(out currentValueValidationResult, out var validatedValue);
        }
    }
}
