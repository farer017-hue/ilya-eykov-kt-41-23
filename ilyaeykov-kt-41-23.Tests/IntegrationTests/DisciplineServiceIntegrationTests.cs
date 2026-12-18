using ilyaeykov_kt_41_23.Filters.DisciplineFilters;
using ilyaeykov_kt_41_23.Database;
using ilyaeykov_kt_41_23.Interfaces;
using ilyaeykov_kt_41_23.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ilyaeykov_kt_41_23.Tests.IntegrationTests;

public class DisciplineServiceIntegrationTests
{
    [Fact]
    public async Task GetDisciplinesAsync_ФильтрТехническихБезГуманитарных_ВозвращаетПодходящиеДисциплины()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var options = new DbContextOptionsBuilder<StudentDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;
        await using var context = new StudentDbContext(options);
        context.Disciplines.AddRange(
            new Discipline { DisciplineId = 1, DisciplineName = "Базы данных", IsTechnical = true },
            new Discipline { DisciplineId = 2, DisciplineName = "История", IsHumanitarian = true },
            new Discipline { DisciplineId = 3, DisciplineName = "Цифровая гуманитаристика", IsHumanitarian = true, IsTechnical = true },
            new Discipline { DisciplineId = 4, DisciplineName = "Вводный курс" });
        await context.SaveChangesAsync(cancellationToken);
        var service = new DisciplineService(context);
        var filter = new DisciplineFilter { IsHumanitarian = false, IsTechnical = true };

        // Act
        var disciplines = await service.GetDisciplinesAsync(filter, cancellationToken);

        // Assert
        var discipline = Assert.Single(disciplines);
        Assert.Equal(1, discipline.DisciplineId);
        Assert.False(discipline.IsHumanitarian);
        Assert.True(discipline.IsTechnical);
    }
}
