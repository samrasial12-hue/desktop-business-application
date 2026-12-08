namespace AgriculturalManagementSystem.Users
{
    public class LoginService
    {
        public bool AdminLogin(string password)
        {
            return password == "admin123";
        }
        public bool FarmerLogin()
        {
            return true;
        }
    }
}
