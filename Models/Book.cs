using System.ComponentModel.DataAnnotations;
namespace StudentBookCorner.Models;

public class Book
{
    public int Id { get; set; }
    [Required, StringLength(100)]
    public string Title { get; set; } = "";
    [Required, StringLength(100)]
    public string Author { get; set; } = "";
    [Required, StringLength(60)]
    public string Subject { get; set; } = "";
    [Range(0, 1000)]
    public decimal Price { get; set; }
    public int OwnerId { get; set; }
}
