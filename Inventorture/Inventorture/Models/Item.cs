using System.ComponentModel.DataAnnotations;

namespace Inventorture.Models;

public class Item
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Position { get; set; } = string.Empty;

    [Range(0, 1_000_000)]
    public int Quantity { get; set; } = 1;
}