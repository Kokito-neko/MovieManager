using Microsoft.EntityFrameworkCore;
using MovieManager.Models;

namespace MovieManager.Database;

public class AppDbContext : DbContext {
  private readonly string _dbPath;

  public AppDbContext(string dbPath) {
    _dbPath = dbPath;
  }

  public DbSet<MovieModel> Movies => Set<MovieModel>();

  protected override void OnConfiguring(DbContextOptionsBuilder options) {
    options.UseSqlite($"Data Source={_dbPath}");
  }
}