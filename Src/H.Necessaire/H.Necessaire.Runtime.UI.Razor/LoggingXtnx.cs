namespace H.Necessaire.Runtime.UI.Razor
{
    public static class LoggingXtnx
    {
        public static async Task<TOperationResult> DoNotLogIfNoise<TOperationResult>(this Task<TOperationResult> operationResult) where TOperationResult : OperationResult
            => (await operationResult).DoNotLogIfNoise();
        public static TOperationResult DoNotLogIfNoise<TOperationResult>(this TOperationResult operationResult) where TOperationResult : OperationResult
        {
            if (operationResult is null)
                return operationResult;

            if (operationResult.ReasonOrCommentsContainAny("JSDisconnectedException"))
                operationResult.DoNotLog();

            return operationResult;
        }

        static bool ReasonOrCommentsContainAny(this OperationResult operationResult, params string[] keywords)
        {
            if (operationResult is null)
                return false;

            string[] allReasons = operationResult.FlattenReasons()?.Distinct().ToNonEmptyArray();
            if (allReasons.IsEmpty())
                return false;

            keywords = keywords?.Distinct().ToNonEmptyArray();
            if (keywords.IsEmpty())
                return false;

            foreach (var keyword in keywords)
            {
                if (allReasons.Any(reason => reason.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
                    return true;
            }

            return false;
        }
    }
}
