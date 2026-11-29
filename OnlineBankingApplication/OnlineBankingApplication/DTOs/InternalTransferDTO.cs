using System.ComponentModel.DataAnnotations;

namespace OnlineBankingApplication.DTOs
{
    public class InternalTransferDTO
    {
        public string SenderAccountId { get; set; } = string.Empty; // this will be the GUID of sender account
        public string ReceiverAccountId { get; set; } = string.Empty;   // also GUID of receiver account

        [Range(0.01, double.MaxValue, ErrorMessage = "The amount must be greater than 0")]
        public decimal Amount { get; set; }
    }
}
