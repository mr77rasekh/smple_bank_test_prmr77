using Microsoft.EntityFrameworkCore;
using SimpleBank.Infrastructure.Persistence;

namespace SimpleBank.Tests;

public static class TestFixture
{
    public static AppDbContext CreateInMemoryDb(string name = "Test")
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(name)
            .Options;
        return new AppDbContext(options);
    }
}
