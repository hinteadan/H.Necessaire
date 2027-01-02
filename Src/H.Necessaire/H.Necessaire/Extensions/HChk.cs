using System.Net.Mail;

namespace H.Necessaire
{
    public static class HChk
    {
        public static OperationResult<string> ChkNotEmpty(this string value, string failMessage = null, bool isWhitespaceConsideredEmpty = true)
            => value.Chk(x => x.IsNotEmpty(isWhitespaceConsideredEmpty), failMessage.IfEmpty("Value is empty")).WithPayload(value);

        public static OperationResult<string> ChkEmailAddressFormat(this string value, string failMessage = null, bool isEmptyAddressValid = false, bool isWhitespaceConsideredEmpty = true)
            => value.Chk(
                x => isEmptyAddressValid && x.IsEmpty(isWhitespaceConsideredEmpty) ? true 
                    : x.IsNotEmpty(isWhitespaceConsideredEmpty) 
                    && HSafe.Run(() => new MailAddress(value)).RefPayload(out var parsed)
                    && (parsed?.Address).Is(value)
                , failMessage.IfEmpty("Email address is invalid")
            )
            .WithPayload(value);
    }
}
