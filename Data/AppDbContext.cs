using Microsoft.EntityFrameworkCore;
using RequestsApi.Models;

namespace RequestsApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<RequestItem> Requests => Set<RequestItem>();
}