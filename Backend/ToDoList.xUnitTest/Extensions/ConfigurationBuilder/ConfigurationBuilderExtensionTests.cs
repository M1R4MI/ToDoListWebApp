using Microsoft.Extensions.Configuration;
using ToDoList.WebApi.Extensions;
using Xunit;

namespace ToDoList.xUnitTest.Extensions.ConfigurationBuilder
{
    public class ConfigurationBuilderExtensionTests
    {
        
        [Fact]
        public void GetRequiredConnectionString_WhenConnectionStringIsMissing_ShouldThrowInvalidOperationException()
        {
            const string _invalidConnectionString = "The connection string 'ConnectionStrings:DefaultConnection' is missing. " +
                "Set 'TODOLIST_ConnectionStrings_DefaultConnection' in the environment or .env file.";
            IConfiguration configuration = new ConfigurationManager();

            var exception = Assert.Throws<InvalidOperationException>(() => configuration.GetRequiredConnectionString());

            Assert.Equal(_invalidConnectionString, exception.Message);
        }

        [Fact]
        public void GetRequiredConnectionString_WhenConnectionStringExists_ShouldReturnConnectionString()
        {
            const string expectedConnectionString = "Server=localhost;Database=ToDoListDb;TrustServerCertificate=True";
            
            var configuration = new ConfigurationManager();
            configuration["ConnectionStrings:DefaultConnection"] = expectedConnectionString;

            var actualConnectionString = configuration.GetRequiredConnectionString();

            Assert.Equal(expectedConnectionString, actualConnectionString);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void GetRequiredConnectionString_WhenConnectionStringIsEmptyOrWhiteSpace_ShouldThrowInvalidOperationException(
            string invalidString)
        {
            const string defaultConfigurationKey = "ConnectionStrings:DefaultConnection";
            var configuration = new ConfigurationManager();
            configuration["ConnectionStrings:DefaultConnection"] = invalidString;

            var exception = Assert.Throws<InvalidOperationException>(
                () => configuration.GetRequiredConnectionString());

            Assert.Contains(defaultConfigurationKey, exception.Message);
        }
    }
}