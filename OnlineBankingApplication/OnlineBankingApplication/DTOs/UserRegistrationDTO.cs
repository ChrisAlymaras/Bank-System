using System.Text.RegularExpressions;

namespace OnlineBankingApplication.DTOs
{
    public class UserRegistrationDTO
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        private string _firstName = string.Empty;
        public string FirstName
        {
            get => _firstName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _firstName = value;
                }
                else
                {
                    _firstName = Regex.Replace(value.Trim(), @"\s+", "");
                }
            }
        }
        private string _lastName = string.Empty;
        public string LastName
        {
            get => _lastName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _lastName = value;
                }
                else
                {
                    _lastName = Regex.Replace(value.Trim(), @"\s+", "");
                }
            }
        }
        public string AFM { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string SelectedRole { get; set; } = string.Empty;
    }
}
