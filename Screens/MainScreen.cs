using MovieManager.Models;
using MovieManager.Services;
using Spectre.Console;

namespace MovieManager.Screens;

public class MainScreen {
  private readonly MovieService _service;

  public MainScreen(MovieService service) {
    _service = service;
  }

  public void Show() {
    while (true) {
      Console.Clear();
      Console.WriteLine("🎬 SISTEMA DE PELÍCULAS");
      Console.WriteLine("1. Agregar");
      Console.WriteLine("2. Ver todas");
      Console.WriteLine("3. Filtrar por estado");
      Console.WriteLine("4. Filtrar por género");
      Console.WriteLine("5. Promedio");
      Console.WriteLine("0. Salir");

      var option = Console.ReadLine();

      switch (option) {
        case "1": AddMovie(); break;
        case "2": ShowAll(); break;
        case "3": FilterStatus(); break;
        case "4": FilterGenre(); break;
        case "5": ShowAverage(); break;
        case "0": return;
      }
    }
  }

  void AddMovie() {
    Console.Write("Título: ");
    var title = Console.ReadLine();

    Console.Write("Género: ");
    var genre = Console.ReadLine();

    Console.Write("Año: ");
    var year = Console.ReadLine();

    Console.Write("Estado: ");
    var status = Console.ReadLine();

    Console.Write("Rating (1-5): ");
    var rating = int.Parse(Console.ReadLine()!);

    Console.Write("Comentario: ");
    var comment = Console.ReadLine();

    var movie = new MovieModel {
      Title = title!,
      Genre = genre!,
      Year = year!,
      Status = status!,
      Rating = rating,
      Comment = comment!
    };

    _service.Add(movie);

    Console.WriteLine("✅ Guardado!");
    Console.ReadKey();
  }

  // 🔥 AQUÍ ESTÁ EL CAMBIO (CUADRO BONITO)
  void ShowAll() {
    var movies = _service.GetAll();

    var table = new Table();
    table.Border(TableBorder.Rounded);

    table.AddColumn("[yellow]Id[/]");
    table.AddColumn("[yellow]Título[/]");
    table.AddColumn("[yellow]Género[/]");
    table.AddColumn("[yellow]Estado[/]");
    table.AddColumn("[yellow]⭐ Rating[/]");

    foreach (var m in movies) {
      table.AddRow(
        m.Id.ToString(),
        m.Title!,
        m.Genre!,
        m.Status!,
        m.Rating.ToString()
      );
    }

    AnsiConsole.Clear();
    AnsiConsole.Write(table);

    Console.ReadKey();
  }

  void FilterStatus() {
    Console.Write("Estado: ");
    var status = Console.ReadLine();
    var movies = _service.GetByStatus(status!);

    foreach (var m in movies)
      Console.WriteLine(m.Title);

    Console.ReadKey();
  }

  void FilterGenre() {
    Console.Write("Género: ");
    var genre = Console.ReadLine();
    var movies = _service.GetByGenre(genre!);

    foreach (var m in movies)
      Console.WriteLine(m.Title);

    Console.ReadKey();
  }

  void ShowAverage() {
    var avg = _service.GetAverageRating();
    Console.WriteLine($"⭐ Promedio: {avg}");
    Console.ReadKey();
  }
}