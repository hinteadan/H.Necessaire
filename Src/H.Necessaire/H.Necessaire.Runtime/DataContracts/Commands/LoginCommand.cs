namespace H.Necessaire.Runtime
{
    public class LoginCommand
    {
        public string Username { get; set; }
        public string Password { get; set; }

        public static implicit operator LoginCommand((string username, string password) parts)
            => new LoginCommand { Username = parts.username, Password = parts.password };
    }
}
