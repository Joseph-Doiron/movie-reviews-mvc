using System.ComponentModel.DataAnnotations;

namespace MovieReviews.Models
{
    public class UserProfile
    {
        [Key]
        public string Id { get; set; } = string.Empty;

        [Display(Name = "Display Name")]
        public string Name { get; set; } = string.Empty;
    }
}
