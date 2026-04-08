using MovieManager.Database;
using MovieManager.Models;

namespace MovieManager.Repositories;

public class MovieRepository {
  private readonly AppDbContext _context;

  public MovieRepository(AppDbContext context) {
    _context = context;
  }

  public int Insert(MovieModel movie) {
    _context.Movies.Add(movie);
    return _context.SaveChanges();
  }

  public List<MovieModel> GetAll() {
    return _context.Movies.ToList();
  }

  public List<MovieModel> GetByStatus(string status) {
    return _context.Movies.Where(m => m.Status == status).ToList();
  }

  public List<MovieModel> GetByGenre(string genre) {
    return _context.Movies.Where(m => m.Genre == genre).ToList();
  }

  public double GetAverageRating() {
    if (!_context.Movies.Any()) return 0;
    return _context.Movies.Average(m => m.Rating);
  }
}