using System;
using System.Linq;
using System.Threading.Tasks;

namespace H.Necessaire.Runtime.Validation.Engines.Abstract
{
    public abstract class ValidationEngineBase<TEntity> : ImAValidationEngine<TEntity>
    {
        #region Construct
        protected const string defaultGlobalReasonForMultipleFailedOperations = "There are multiple failure reasons; see comments for details.";
        protected virtual Func<TEntity, Task<OperationResult>>[] CustomRules { get; }

        protected ValidationEngineBase() { }
        protected ValidationEngineBase(params Func<TEntity, Task<OperationResult>>[] customRules) : this()
        {
            CustomRules = customRules;
        }
        #endregion

        public virtual async Task<OperationResult<TEntity>> ValidateEntity(TEntity entity, string globalReasonIfNecesarry = null)
        {
            if (entity == null)
                return OperationResult.Fail($"{typeof(TEntity).Name} cannot be null").Display($"{typeof(TEntity).Name} is not specified at all").WithPayload(entity);

            OperationResult result = OperationResult.Win();

            if (!CustomRules.IsEmpty())
            {
                result
                    = (await Task.WhenAll(
                        CustomRules.Select(
                            rule => InvokeCustomRule(rule, entity)
                        )
                        .ToArray()
                    ))
                    .Merge(globalReasonIfNecesarry.IfEmpty(defaultGlobalReasonForMultipleFailedOperations));
            }

            return result.WithPayload(entity);
        }

        protected Task<OperationResult> ValidateNotNullOrEmpty(string name, object value)
        {
            if (value == null)
                return OperationResult.Fail($"{name} cannot be empty").AsTask();

            if (value is string && string.IsNullOrWhiteSpace(value as string))
                return OperationResult.Fail($"{name} cannot be empty").AsTask();

            return OperationResult.Win().AsTask();
        }

        protected Task<OperationResult> ValidateEmailAddressFormat(string name, string value)
            => value.ChkEmailAddressFormat($"{name} email address is invalid").AsTask<OperationResult>();

        private static async Task<OperationResult> InvokeCustomRule(Func<TEntity, Task<OperationResult>> rule, TEntity entity)
        {
            if (rule == null)
                return OperationResult.Win();

            OperationResult result = OperationResult.Win();

            await
                new Func<Task>(async () =>
                {
                    result = await rule.Invoke(entity);
                })
                .TryOrFailWithGrace(
                    numberOfTimes: 1,
                    onFail: ex => result = OperationResult.Fail(ex)
                );

            return result;
        }
    }
}
