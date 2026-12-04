using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CSE325_Sevens.Data;

// Represents an item on a user's wishlist stored in the database.
[Table("Wishlist")]
public class Wishlist
{
    // Gets or sets the unique primary key identifier for the wishlist entry. 
    [Key]
    public int Id { get; set; }

    // Gets or sets the foreign key identifier of the user who owns this wishlist item.
    [Required]
    [MaxLength(450)]
    public string UserId { get; set; } = string.Empty;

    // Gets or sets the priority level of the item on a scale from 1 to 5 (defaults to 3).
    [Range(1, 5, ErrorMessage = "Priority must be between 1 and 5.")]
    public int Priority { get; set; } = 3;

    // Gets or sets the name or description of the requested wishlist item.
    [Required(ErrorMessage = "Please enter an item name.")]
    [MaxLength(200, ErrorMessage = "Item name cannot exceed 200 characters.")]
    public string Item { get; set; } = string.Empty;

    // Gets or sets a value indicating whether someone has reserved or claimed this item.
    [Column("Reserved")]
    public bool IsReserved { get; set; } = false;

    // Gets or sets the name of the specific wishlist group this item belongs to.
    [Required(ErrorMessage = "Please enter a list name.")]
    [MaxLength(100, ErrorMessage = "List name cannot exceed 100 characters.")]
    public string ListName { get; set; } = string.Empty;
}
