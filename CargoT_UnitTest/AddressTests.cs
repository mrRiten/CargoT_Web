using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CargoT_Web.Domain.Entities;
using CargoT_Web.Infrastructure.Utils;

namespace CargoT_UnitTest
{
    public class AddressTests
    {
        [Fact]
        public void Street_MaxLength500_ShouldFail_WhenTooLong()
        {
            var model = new Address
            {
                Street = new string('S', 501)
            };

            var errors = ValidationHelper.Validate(model);
            Assert.Contains(errors, e => e.MemberNames.Contains("Street"));
        }

        [Fact]
        public void City_MaxLength200_ShouldFail_WhenTooLong()
        {
            var model = new Address
            {
                City = new string('C', 201)
            };

            var errors = ValidationHelper.Validate(model);
            Assert.Contains(errors, e => e.MemberNames.Contains("City"));
        }
    }
}
