using MovieManager.Database;
using MovieManager.Repositories;
using MovieManager.Services;
using MovieManager.Screens;

class Program {
  static void Main() {
    var context = new AppDbContext("movie.db");

    // 🔥 crea la base automáticamente
    context.Database.EnsureCreated();

    var repo = new MovieRepository(context);
    var service = new MovieService(repo);
    var screen = new MainScreen(service);

    screen.Show();
  }
}