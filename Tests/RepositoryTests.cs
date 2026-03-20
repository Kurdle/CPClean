using Domain;
using Infrastructure.Data;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Tests;

public class RepositoryTests
{
    [Fact]
    public async Task AddAndGetEntity()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new AppDbContext(options);
        var repo = new EfRepository<Entity>(context);

        var e = new Entity { Name = "test" };
        await repo.AddAsync(e);

        var got = await repo.GetByIdAsync(e.Id);
        Assert.NotNull(got);
        Assert.Equal("test", got!.Name);
    }
}
