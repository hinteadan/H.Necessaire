using System.Threading.Tasks;

namespace H.Necessaire.Runtime.UI.POCO
{
    public class HUILoginFormState
    {
        public string Username { get; set; }
        public string Password { get; set; }

        public Task<OperationResult> Validate()
        {
            return
                new OperationResult[] {
                    Username.ChkNotEmpty("Username is empty, must be specified"),
                    Password.ChkNotEmpty("Password is empty, must be specified"),
                }
                .Merge("Some fields are invalid, details below")
                .AsTask()
                ;

        }
    }
}
