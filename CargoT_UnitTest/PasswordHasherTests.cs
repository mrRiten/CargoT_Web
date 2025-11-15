using CargoT_Web.Infrastructure.Utils;

namespace CargoT_UnitTest
{
    public class PasswordHasherTests
    {
        [Fact]
        public void Hash_ShouldReturnHashedPassword()
        {
            var hash = PasswordHasher.Hash("test123");

            Assert.False(string.IsNullOrWhiteSpace(hash));
            Assert.NotEqual("test123", hash);
        }

        [Fact]
        public void Verify_ShouldReturnTrueForCorrectPassword()
        {
            var hash = PasswordHasher.Hash("pass");
            var result = PasswordHasher.Verify("pass", hash);

            Assert.True(result);
        }

        [Fact]
        public void Verify_ShouldReturnFalseForIncorrectPassword()
        {
            var hash = PasswordHasher.Hash("pass");
            var result = PasswordHasher.Verify("wrong", hash);

            Assert.False(result);
        }
    }
}
