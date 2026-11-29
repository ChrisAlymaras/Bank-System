using Microsoft.AspNetCore.Mvc;
using Moq;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using OnlineBankingApplication.Controllers;
using OnlineBankingApplication.Services;
using OnlineBankingApplication.DTOs;
using OnlineBankingApplication.Areas.Identity.Data;

namespace OnlineBankingApplication.Tests
{
    public class TransactionsTests
    {
        [Fact]
        public async Task ExternalTransfer_Successful()
        {
            // moq and currency transaction services
            var transactionMock = new Mock<ITransactionManagementService>();
            var currencyMock = new Mock<ICurrencyService>();

            // user manager moq as applied in usersController giving only the fake database
            var storeMock = new Mock<IUserStore<ApplicationUser>>();
            var userManagerMock = new Mock<UserManager<ApplicationUser>>(
                storeMock.Object, null, null, null, null, null, null, null, null);

            // set user manager to return an ID 
            userManagerMock.Setup(u => u.GetUserId(It.IsAny<ClaimsPrincipal>())).Returns("fake-user-id");

            // inform transaction service that destination user exists
            var dto = new ExternalTransferDTO { Amount = 100, SenderAccountId = "ACC1" };
            transactionMock.Setup(t => t.ExternalTransferAsync(dto, "fake-user-id"))
                           .ReturnsAsync(IdentityResult.Success);

            // pass controller all services that real controller needs - null represents database
            var controller = new CustomerDashboardController(null,userManagerMock.Object, transactionMock.Object,currencyMock.Object);

            // prevent user from being null inside controller - otherwise test does not pass
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // in real controller we have a tempdata message - give a moq data to prevent test failure
            var tempDataMock = new Mock<Microsoft.AspNetCore.Mvc.ViewFeatures.ITempDataDictionary>();
            controller.TempData = tempDataMock.Object;

            //try make the external transaction
            var result = await controller.ExternalTransfer(dto);

            // if succeeded we must navigate to index
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
        }
    }
}