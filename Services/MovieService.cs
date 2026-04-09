using MovieManager.Models;
using MovieManager.Repositories;

namespace MovieManager.Services;

public class MovieService {
  private readonly MovieRepository _repo;

  public MovieService(MovieRepository repo) {
    _repo = repo;
  }

  public int Add(MovieModel movie) => _repo.Insert(movie);
  public List<MovieModel> GetAll() => _repo.GetAll();
  public List<MovieModel> GetByStatus(string status) => _repo.GetByStatus(status);
  public List<MovieModel> GetByGenre(string genre) => _repo.GetByGenre(genre);
  public double GetAverageRating() => _repo.GetAverageRating();
  public int Update(MovieModel movie) => _repo.Update(movie);
  public int Delete(int id) => _repo.Delete(id);
}