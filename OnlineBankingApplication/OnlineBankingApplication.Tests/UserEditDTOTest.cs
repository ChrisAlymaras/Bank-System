using OnlineBankingApplication.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineBankingApplication.Tests
{
    public class UserEditDTOTest
    {
        [Fact]
        public void FirstName_ErraseSpaces_Between()
        {
            // arrange
            var dto = new UserEditDTO();
            string spacedName = "ALE    XANDROS";

            // act
            dto.FirstName = spacedName;

            // assert
            Assert.Equal("ALEXANDROS", dto.FirstName);
        }

        [Fact]
        public void LastName_TrimSpaces_BeforeAndAfter()
        {
            // arrange
            var dto = new UserEditDTO();
            string spacedName = "    ERGATIDIS   ";

            // act
            dto.LastName = spacedName;

            // assert
            Assert.Equal("ERGATIDIS", dto.LastName);
        }
    
    }
}
