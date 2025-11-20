using System;

namespace Colab
{
    /// <summary>
    /// Class representing registration data.
    /// </summary>
    [Serializable]
    public class RegisterData
    {
        public string Username;
        public string email;
        public string plainPassword;
        public bool isActive = false;
        public string[] roles = { "ROLE_USER" };
    }
}