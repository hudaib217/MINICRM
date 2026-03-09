using MiniCRM.Models;

namespace MiniCRM.Helpers
{
    public class JwtHelper
    {
        public string GenerateToken(User user)
        {
            return "TEMP_TOKEN_" + user.Email;
        }
    }
}
