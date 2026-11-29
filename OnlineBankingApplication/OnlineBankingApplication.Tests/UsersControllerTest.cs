using OnlineBankingApplication.Areas.Identity.Data;
using OnlineBankingApplication.Controllers;
using OnlineBankingApplication.Services;    
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;

// using mock we will try to make a mock service and user manager to test results
// the real controller we made has these two services so we have to create respective moqs and pass them to testing UsersController

namespace OnlineBankingApplication.Tests
{
    public class UsersControllerTests
    {
        private readonly UsersController _controller;
        private readonly Mock<IUserManagementService> _userServiceMock;
        private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;

        public UsersControllerTests()
        {
            // declare a user management service
            _userServiceMock = new Mock<IUserManagementService>();

            // declare a user manager
            var storeMock = new Mock<IUserStore<ApplicationUser>>();
            _userManagerMock = new Mock<UserManager<ApplicationUser>>(
                storeMock.Object, null, null, null, null, null, null, null, null); // give only UserStore object to fake database and leave all other services empty

            // pass the two moqs
            _controller = new UsersController(_userManagerMock.Object, _userServiceMock.Object);
        }

        [Fact]
        public async Task Index_ReturnAllUsers()
        {
            var fakeUsers = new List<ApplicationUser>
            {
                new ApplicationUser { Id = "1", FirstName = "Alexandros", LastName = "Ergatidis" },
                new ApplicationUser { Id = "2", FirstName = "Kyriaki", LastName = "Argia" }
            };

            _userServiceMock.Setup(s => s.GetAllUsersAsync()).ReturnsAsync(fakeUsers);

            var result = await _controller.Index(null); // null stands for searchedAFM that real controller takes as parameter if we search for specific user

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<List<ApplicationUser>>(viewResult.Model);

            Assert.Equal(2, model.Count);
            Assert.Equal("Alexandros", model[0].FirstName);
            Assert.Equal("Argia", model[1].LastName);
        }

        [Fact]
        public async Task Index_ReturnSearchedAFM()
        {
            var fakeUsers = new List<ApplicationUser>
            {
            new ApplicationUser { Id = "1", FirstName = "Xristos", AFM = "125456325" },
            new ApplicationUser { Id = "2", FirstName = "Giorgos", AFM = "986598658" }
            };

            _userServiceMock.Setup(s => s.GetAllUsersAsync()).ReturnsAsync(fakeUsers);

            var result = await _controller.Index("125456325");

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<List<ApplicationUser>>(viewResult.Model);

            Assert.Single(model);
            Assert.Equal("125456325", model[0].AFM);
        }
    }
}
