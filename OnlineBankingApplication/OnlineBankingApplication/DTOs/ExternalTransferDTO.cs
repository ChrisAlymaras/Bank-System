namespace OnlineBankingApplication.DTOs
{
    public class ExternalTransferDTO
    {
        public string SenderAccountId { get; set; } = string.Empty;
        public string ReceiverAccountNumber { get; set; } = string.Empty; // this is account number of destination user
        public decimal Amount { get; set; }
    }
}
