using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CSE325_Sevens.Data;

[Table("Wishlist")]
public class Wishlist
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(450)]
    public string UserId { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Priority must be between 1 and 5.")]
    public int Priority { get; set; } = 3;

    [Required(ErrorMessage = "Please enter an item name.")]
    [MaxLength(200, ErrorMessage = "Item name cannot exceed 200 characters.")]
    public string Item { get; set; } = string.Empty;

    [Column("Reserved")]
    public bool IsReserved { get; set; } = false;

    [Required(ErrorMessage = "Please enter a list name.")]
    [MaxLength(100, ErrorMessage = "List name cannot exceed 100 characters.")]
    public string ListName { get; set; } = string.Empty;
}
