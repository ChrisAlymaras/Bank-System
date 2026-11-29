using OnlineBankingApplication.Areas.Identity.Data;
using OnlineBankingApplication.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace OnlineBankingApplication.Services
{
    public class TransactionManagementService: ITransactionManagementService
    {
        private readonly AppDbContext _context;
        public TransactionManagementService(AppDbContext context)
        {
            _context = context;
        }
        
        // set internal transactions, from my account to another account I own
        public async Task<IdentityResult> InternalTransferAsync(InternalTransferDTO transferDto, string userId) 
        {
            using var transaction = _context.Database.BeginTransaction(); //

            try
            {
                // for both sender and receiver we have to make sure of the Account ID and User ID
                var senderAccount = await _context.Accounts.FirstOrDefaultAsync(acc => acc.Id.ToString() == transferDto.SenderAccountId && acc.AppUserId == userId);
                var receiverAccount = await _context.Accounts.FirstOrDefaultAsync(acc => acc.Id.ToString() == transferDto.ReceiverAccountId && acc.AppUserId == userId);

                // check if we pulled successfuly from database
                if (senderAccount == null || receiverAccount == null)
                    return IdentityResult.Failed(new IdentityError { Description = "Make sure both accounts exist"});
                
                // check that two account differ
                if (senderAccount == receiverAccount)
                    return IdentityResult.Failed(new IdentityError { Description = "Sender account is same as receiver's. Please fill account numbers carefully" });

                // check for available balance
                if (senderAccount.Balance < transferDto.Amount)
                    return IdentityResult.Failed(new IdentityError { Description = "Not available balance. Fund your account to proceed"});

                // sub and add amount respectively
                senderAccount.Balance -= transferDto.Amount;
                receiverAccount.Balance += transferDto.Amount;

                // save changes to database
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return IdentityResult.Success;
            }
            catch (Exception ex) {
                await transaction.RollbackAsync(); // rollback if something goes wrong
                return IdentityResult.Failed(new IdentityError { Description = "Unknown error occured while transfering" + ex.Message});
            }
        }

        // set external account, from my account to another user's account
        public async Task<IdentityResult> ExternalTransferAsync(ExternalTransferDTO transferDto, string userId)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var senderAccount = await _context.Accounts.FirstOrDefaultAsync(acc => acc.Id.ToString() == transferDto.SenderAccountId && acc.AppUserId == userId);
                var receiverAccount = await _context.Accounts.FirstOrDefaultAsync(acc => acc.AccountNumber == transferDto.ReceiverAccountNumber);

                if (senderAccount == null || receiverAccount == null)
                    return IdentityResult.Failed(new IdentityError {Description= "Not available accounts. Be sure both accounts are registered in database" });
                
                if(senderAccount == receiverAccount)
                    return IdentityResult.Failed(new IdentityError { Description = "Sender's account is the same as receiver's. Please fill account numbers carefully" });
                
                if(senderAccount.Id == receiverAccount.Id) // check if user attempt an internal transfer
                    return IdentityResult.Failed(new IdentityError { Description = "Account number is assigned to you. Attempt an internal transfer from main menu" });

                if (senderAccount.Balance < transferDto.Amount)
                    return IdentityResult.Failed(new IdentityError { Description = "Not available balance. Fund your account to proceed" });


                senderAccount.Balance -= transferDto.Amount;
                receiverAccount.Balance += transferDto.Amount;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return IdentityResult.Success;
            
            }catch(Exception ex)
            {
                await transaction.RollbackAsync();
                return IdentityResult.Failed(new IdentityError { Description= "Unknown error occured while transfering" + ex.Message });
            }
        }
    }
}
