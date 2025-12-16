namespace AuthApp.Core.Consts
{
    public class AuthOptions
    {
        public const string CookieKey = ".AspNetCore.AuthApp.Id";
        public const string DemoModeEnabled = "AuthAppAPI.DemoModeEnabled";
        public const string Issuer = "AuthAppAPI";
        public const int Lifetime = 60 * 24 * 1;//one day in minutes //60 * 24 * 360; // one year in minutes
        public const string SecurityKey = "a12b1917-b3d9-46be-a853-a65c3bb963c6";
        public const string CORSPolicy = "AuthAppCors";
        public const string AuthPolicy = "AuthAppUserPolicy";
        public const string HashKey = "SSOENCRYPTPASSWORD9B522E695D4F2"; //32
        public const string Environment = "Environment";
        public const string Priority = "Priority";
    }
}
