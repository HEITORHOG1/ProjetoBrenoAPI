namespace ProjetoBrenoAPI.Models.Auth
{
    public sealed class LoginResponse
    {
        public static readonly LoginResponse Invalid = new LoginResponse(false, string.Empty);

        public bool Succeeded { get; }
        public string Token { get; }

        private LoginResponse(bool succeeded, string token)
        {
            Succeeded = succeeded;
            Token = token;
        }

        public static LoginResponse Success(string token)
        {
            return new LoginResponse(true, token);
        }
    }
}
