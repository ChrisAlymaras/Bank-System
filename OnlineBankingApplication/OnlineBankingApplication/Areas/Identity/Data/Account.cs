using System.ComponentModel.DataAnnotations;

namespace OnlineBankingApplication.Areas.Identity.Data
{
    public class Account
    {
        [Key]
        public int Id { get; set; }
        public decimal Balance { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string Branch { get; set; } = string.Empty;
        public AccountType Type{ get; set; } 

        public string AppUserId { get; set; } = string.Empty; // added AppUserId foreign key to match users exactly with their accounts

        public virtual ApplicationUser? AppUser { get; set; }
    }



}
