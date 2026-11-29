using OnlineBankingApplication.Areas.Identity.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace OnlineBankingApplication.DTOs
{
    public class AccountEditDTO
    {
        public int Id { get; set; }
        public decimal Balance { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string Branch { get; set; } = string.Empty;
        public AccountType Type { get; set; }
    }
}
