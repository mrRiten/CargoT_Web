using CargoT_Web.Domain.Entities;
using CargoT_Web.Infrastructure.Utils;

namespace CargoT_UnitTest
{
    public class UserLevelTests
    {
        [Fact]
        public void Name_Required_ShouldFail_WhenNull()
        {
            var entity = new UserLevel
            {
                Name = null,
                DiscountPercent = 5,
                RequiredOrdersCount = 10
            };

            var errors = ValidationHelper.Validate(entity);
            Assert.Contains(errors, e => e.MemberNames.Contains("Name"));
        }

        [Fact]
        public void Name_MaxLength100_ShouldFail_WhenTooLong()
        {
            var entity = new UserLevel
            {
                Name = new string('A', 101),
                DiscountPercent = 5,
                RequiredOrdersCount = 10
            };

            var errors = ValidationHelper.Validate(entity);
            Assert.Contains(errors, e => e.MemberNames.Contains("Name"));
        }
    }
}
