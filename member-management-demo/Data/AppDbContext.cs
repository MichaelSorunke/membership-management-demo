using Microsoft.EntityFrameworkCore;
using UnionWareDemo.Models;

namespace UnionWareDemo.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Member> Members => Set<Member>();
}
