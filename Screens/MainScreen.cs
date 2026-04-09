using MovieManager.Models;
using MovieManager.Services;
using Spectre.Console;

namespace MovieManager.Screens;

public class MainScreen {
  private readonly MovieService _service;

  bool showTable = false;

  public MainScreen(MovieService service) {
    _service = service;
  }

  public void Show() {
    while (true) {

      DrawScreen(showTable);

      Console.Write("\nSeleccione: ");
      var option = Console.ReadLine();

      switch (option) {
        case "1": AddMovie(); break;
        case "2": showTable = true; break; // 🔥 SOLO aquí aparece la tabla
        case "3": FilterStatus(); break;
        case "4": FilterGenre(); break;
        case "5": ShowAverage(); break;
        case "6": UpdateMovie(); break;
        case "7": DeleteMovie(); break;
        case "0": return;
      }
    }
  }

  // 🔥 MENÚ + TABLA CONTROLADA
  void DrawScreen(bool showTable) {
    AnsiConsole.Clear();

    AnsiConsole.MarkupLine("[yellow]🎬 SISTEMA DE PELÍCULAS[/]");
    AnsiConsole.MarkupLine("1. Agregar");
    AnsiConsole.MarkupLine("2. Ver todas");
    AnsiConsole.MarkupLine("3. Estado");
    AnsiConsole.MarkupLine("4. Género");
    AnsiConsole.MarkupLine("5. Promedio");
    AnsiConsole.MarkupLine("6. Actualizar");
    AnsiConsole.MarkupLine("7. Eliminar");
    AnsiConsole.MarkupLine("0. Salir");

    AnsiConsole.WriteLine("");

    // 🔥 SOLO muestra tabla si el usuario presiona 2
    if (showTable) {

      var movies = _service.GetAll();

      var table = new Table();
      table.Border(TableBorder.Rounded);

      table.AddColumn("Id");
      table.AddColumn("Título");
      table.AddColumn("Género");
      table.AddColumn("Año");
      table.AddColumn("Estado");
      table.AddColumn("⭐");
      table.AddColumn("Comentario");

      foreach (var m in movies) {
        table.AddRow(
          m.Id.ToString(),
          m.Title!,
          m.Genre!,
          m.Year!,
          m.Status!,
          m.Rating.ToString(),
          m.Comment!
        );
      }

      AnsiConsole.Write(table);
    }
  }

  // ➕ AGREGAR
  void AddMovie() {
    Console.Write("\nTítulo: ");
    var title = Console.ReadLine();

    var exists = _service.GetAll()
      .Any(m => m.Title!.ToLower() == title!.ToLower());

    if (exists) {
      Console.WriteLine("❌ Esa película ya existe");
      Console.ReadKey();
      return;
    }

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

  // 🔍 FILTRAR ESTADO
  void FilterStatus() {
    Console.Write("\nEstado: ");
    var status = Console.ReadLine();

    var movies = _service.GetByStatus(status!);
    ShowFiltered(movies);
  }

  // 🔍 FILTRAR GÉNERO
  void FilterGenre() {
    Console.Write("\nGénero: ");
    var genre = Console.ReadLine();

    var movies = _service.GetByGenre(genre!);
    ShowFiltered(movies);
  }

  // 📋 TABLA FILTRADA
  void ShowFiltered(List<MovieModel> movies) {
    AnsiConsole.Clear();

    var table = new Table();
    table.Border(TableBorder.Rounded);

    table.AddColumn("Id");
    table.AddColumn("Título");
    table.AddColumn("Género");
    table.AddColumn("Año");
    table.AddColumn("Estado");
    table.AddColumn("⭐");
    table.AddColumn("Comentario");

    foreach (var m in movies) {
      table.AddRow(
        m.Id.ToString(),
        m.Title!,
        m.Genre!,
        m.Year!,
        m.Status!,
        m.Rating.ToString(),
        m.Comment!
      );
    }

    AnsiConsole.Write(table);

    Console.WriteLine("\nPresiona una tecla para volver...");
    Console.ReadKey();
  }

  // ⭐ PROMEDIO
  void ShowAverage() {
    var avg = _service.GetAverageRating();

    var panel = new Panel($"⭐ Promedio: {avg:F2}")
      .Border(BoxBorder.Double)
      .Header("Estadísticas");

    AnsiConsole.Clear();
    AnsiConsole.Write(panel);

    Console.ReadKey();
  }

  // ✏️ ACTUALIZAR
  void UpdateMovie() {
    Console.Write("\nID de la película: ");

    if (!int.TryParse(Console.ReadLine(), out int id)) {
      Console.WriteLine("❌ ID inválido");
      Console.ReadKey();
      return;
    }

    Console.Write("Nuevo título: ");
    var title = Console.ReadLine();

    Console.Write("Nuevo género: ");
    var genre = Console.ReadLine();

    Console.Write("Nuevo año: ");
    var year = Console.ReadLine();

    Console.Write("Nuevo estado: ");
    var status = Console.ReadLine();

    Console.Write("Nuevo rating: ");
    var rating = int.Parse(Console.ReadLine()!);

    Console.Write("Nuevo comentario: ");
    var comment = Console.ReadLine();

    var movie = new MovieModel {
      Id = id,
      Title = title!,
      Genre = genre!,
      Year = year!,
      Status = status!,
      Rating = rating,
      Comment = comment!
    };

    var result = _service.Update(movie);

    if (result == 0)
      Console.WriteLine("❌ No se encontró la película");
    else
      Console.WriteLine("✏️ Actualizado correctamente");

    Console.ReadKey();
  }

  // 🗑️ ELIMINAR
  void DeleteMovie() {
    Console.Write("\nID de la película: ");

    if (!int.TryParse(Console.ReadLine(), out int id)) {
      Console.WriteLine("❌ ID inválido");
      Console.ReadKey();
      return;
    }

    var result = _service.Delete(id);

    if (result == 0)
      Console.WriteLine("No se encontró la película");
    else
      Console.WriteLine("Eliminado correctamente");

    Console.ReadKey();
  }
}