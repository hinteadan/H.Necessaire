namespace H.Necessaire
{
    public static class HChk
    {
        public static OperationResult<string> ChkNotEmpty(this string value, string failMessage = null, bool isWhitespaceConsideredEmpty = true)
            => value.Chk(x => x.IsNotEmpty(isWhitespaceConsideredEmpty), failMessage.IfEmpty("Value is empty")).WithPayload(value);
    }
}
