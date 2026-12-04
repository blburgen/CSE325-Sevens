using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CSE325_Sevens.Data;

// Represents a user's saved likes, preferences, or notes stored in the database.
[Table("UserLikes")]
public class UserLike
{
    // Gets or sets the unique primary key identifier for the user like entry.
    [Key]
    public int Id { get; set; }

    // Gets or sets the foreign key identifier of the user who owns this entry.
    [Required]
    [MaxLength(450)]
    public string UserId { get; set; } = string.Empty;

    // Gets or sets the optional text content describing the user's likes or preferences.
    public string? TextBoxContent { get; set; }
}
