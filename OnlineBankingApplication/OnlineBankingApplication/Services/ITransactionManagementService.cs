using OnlineBankingApplication.DTOs;
using Microsoft.AspNetCore.Identity;

namespace OnlineBankingApplication.Services
{
    public interface ITransactionManagementService
    {
        Task<IdentityResult> InternalTransferAsync(InternalTransferDTO transferDto, string iserId);
        Task<IdentityResult> ExternalTransferAsync(ExternalTransferDTO transferDto, string userId);
    }
}
