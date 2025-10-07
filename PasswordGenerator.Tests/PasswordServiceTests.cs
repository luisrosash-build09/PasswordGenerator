using Xunit;

public class PasswordServiceTests
{
    [Fact]
    public void TestPasswordGeneration()
    {
        // Arrange
        var passwordService = new PasswordService();
        
        // Act
        var password = passwordService.GeneratePassword();
        
        // Assert
        Assert.NotNull(password);
        Assert.True(password.Length >= 8);
    }

    [Theory]
    [InlineData(8)]
    [InlineData(12)]
    [InlineData(16)]
    public void TestPasswordLength(int length)
    {
        // Arrange
        var passwordService = new PasswordService();
        
        // Act
        var password = passwordService.GeneratePassword(length);
        
        // Assert
        Assert.NotNull(password);
        Assert.Equal(length, password.Length);
    }
}