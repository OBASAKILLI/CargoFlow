using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargoFlow.Models;

public class Review
{
    [Key]
    public int Id { get; set; }
    
    public int BookingId { get; set; }
    [ForeignKey("BookingId")]
    public virtual Booking? Booking { get; set; }
    
    public string ReviewerId { get; set; } = string.Empty;
    [ForeignKey("ReviewerId")]
    public virtual ApplicationUser? Reviewer { get; set; }
    
    public string ReviewedUserId { get; set; } = string.Empty;
    [ForeignKey("ReviewedUserId")]
    public virtual ApplicationUser? ReviewedUser { get; set; }
    
    [Range(1, 5)]
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
