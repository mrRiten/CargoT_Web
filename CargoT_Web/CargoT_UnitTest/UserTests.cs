using CargoT_Web.Domain.Entities;
using CargoT_Web.Infrastructure.Utils;

namespace CargoT_UnitTest
{
    public class UserTests
    {
        [Fact]
        public void Email_Required_ShouldFail_WhenNull()
        {
            var model = new User
            {
                Email = null,
                PasswordHash = "hash"
            };

            var errors = ValidationHelper.Validate(model);
            Assert.Contains(errors, e => e.MemberNames.Contains("Email"));
        }

        [Fact]
        public void PasswordHash_Required_ShouldFail_WhenNull()
        {
            var model = new User
            {
                Email = "a@a.com",
                PasswordHash = null
            };

            var errors = ValidationHelper.Validate(model);
            Assert.Contains(errors, e => e.MemberNames.Contains("PasswordHash"));
        }

        [Fact]
        public void Phone_MaxLength50_ShouldFail_WhenTooLong()
        {
            var model = new User
            {
                Email = "a@a.com",
                PasswordHash = "hash",
                Phone = new string('1', 51)
            };

            var errors = ValidationHelper.Validate(model);
            Assert.Contains(errors, e => e.MemberNames.Contains("Phone"));
        }
    }
}
