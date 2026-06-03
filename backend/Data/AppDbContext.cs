using Microsoft.EntityFrameworkCore;

namespace Epoch.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
}
