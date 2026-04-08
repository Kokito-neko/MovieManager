namespace MovieManager.Models;

public class MovieModel {
  public int Id { get; set; }
  public string? Title { get; set; }
  public string? Genre { get; set; }
  public string? Year { get; set; }

 
  public string? Status { get; set; } 
  public int Rating { get; set; }     
  public string? Comment { get; set; }
}