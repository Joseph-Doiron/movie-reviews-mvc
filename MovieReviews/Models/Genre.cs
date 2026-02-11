using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MovieReviews.Models
{
    public class Genre
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        [ValidateNever]
        public List<Movie> Movies { get; set; } = new List<Movie>();
    }
}
