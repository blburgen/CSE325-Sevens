using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CSE325_Sevens.Data;

// Represents an item on a user's wishlist stored in the database.
[Table("Wishlist")]
public class Wishlist
{
    // Unique primary key identifier.
    [Key]
    public int Id { get; set; }

    // Identity ID of the wishlist owner.
    [Required]
    [MaxLength(450)]
    public string UserId { get; set; } = string.Empty;

    // Priority level from 1 to 5.
    [Range(1, 5, ErrorMessage = "Priority must be between 1 and 5.")]
    public int Priority { get; set; } = 3;

    // Name or description of the requested item.
    [Required(ErrorMessage = "Please enter an item name.")]
    [MaxLength(200, ErrorMessage = "Item name cannot exceed 200 characters.")]
    public string Item { get; set; } = string.Empty;

    // Indicates whether the item is reserved.
    [Column("Reserved")]
    public bool IsReserved { get; set; } = false;

    // Identity ID of the person who reserved the item.
    // Null means nobody has reserved it.
    [MaxLength(450)]
    public string? ReservedByUserId { get; set; }

    // Name of the wishlist group.
    [Required(ErrorMessage = "Please enter a list name.")]
    [MaxLength(100, ErrorMessage = "List name cannot exceed 100 characters.")]
    public string ListName { get; set; } = string.Empty;
}
