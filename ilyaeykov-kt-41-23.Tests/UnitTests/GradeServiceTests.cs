using ilyaeykov_kt_41_23.Database;
using ilyaeykov_kt_41_23.Interfaces;
using ilyaeykov_kt_41_23.Requests;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ilyaeykov_kt_41_23.Tests.UnitTests;

public class GradeServiceTests
{
    [Fact]
    public async Task AddGradeAsync_ОценкаВышеПяти_ОтклоняетЗапросДоОбращенияКБазе()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<StudentDbContext>().Options;
        await using var context = new StudentDbContext(options);
        var service = new GradeService(context);
        var request = new GradeWriteRequest
        {
            StudentId = 1,
            DisciplineId = 1,
            Value = 6,
            Year = 2026
        };

        // Act
        var result = await service.AddGradeAsync(request, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(GradeWriteResult.InvalidInput, result.Result);
        Assert.Equal(0, result.GradeId);
    }
}
