using ilyaeykov_kt_41_23.Middlewares;
using Xunit;

namespace ilyaeykov_kt_41_23.Tests.UnitTests;

public class ResponseModelTests
{
    [Fact]
    public void ResponseModel_ДанныеИСообщение_СоздаётУспешныйОтвет()
    {
        // Arrange
        const int data = 42;
        const string message = "Запрос выполнен";

        // Act
        var response = new ResponseModel<int>(data, message);

        // Assert
        Assert.True(response.Succeeded);
        Assert.Equal(message, response.Message);
        Assert.Equal(data, response.Data);
    }

    [Fact]
    public void ResponseModel_СообщениеИДеталиОшибки_СоздаётНеуспешныйОтвет()
    {
        // Arrange
        const string message = "Ошибка запроса";
        const string error = "Причина ошибки";

        // Act
        var response = new ResponseModel<object>
        {
            Message = message,
            Errors = { error }
        };

        // Assert
        Assert.False(response.Succeeded);
        Assert.Equal(message, response.Message);
        Assert.Equal(error, Assert.Single(response.Errors));
    }
}
