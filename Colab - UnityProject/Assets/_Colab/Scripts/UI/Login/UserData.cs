using System;

namespace Colab
{
    /// <summary>
    /// Class representing registration data.
    /// </summary>
    [Serializable]
    public class UserData
    {
        public string id;
        public string Username;
        public string email;
        public string[] roles = { "ROLE_USER" };
        public string isActive = "true";
        public string plainPassword;
        public string userSettings = "";
    }
}