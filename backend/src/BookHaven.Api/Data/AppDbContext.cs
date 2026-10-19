using Microsoft.EntityFrameworkCore;

namespace BookHaven.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
}
