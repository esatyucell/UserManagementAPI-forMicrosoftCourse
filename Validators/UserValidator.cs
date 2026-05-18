using UserManagementAPI.Models;

namespace UserManagementAPI.Validators
{
    public static class UserValidator
    {
        public static (bool IsValid, string ErrorMessage) Validate(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Name))
            {
                return (false, "Kullanıcı adı boş olamaz.");
            }

            if (string.IsNullOrWhiteSpace(user.Email) || !user.Email.Contains("@"))
            {
                return (false, "Geçerli bir e-posta adresi girilmelidir.");
            }

            if (user.Role != "Admin" && user.Role != "User")
            {
                return (false, "Rol yalnızca 'Admin' veya 'User' olabilir.");
            }

            return (true, string.Empty);
        }
    }
}