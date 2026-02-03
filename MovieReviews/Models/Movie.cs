namespace MovieReviews.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty; 
        public string Synopsis { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Rating { get; set; } = string.Empty;
        public string CoverImg {  get; set; } = string.Empty;
        public int RuntimeHours { get; set; }
        public int RuntimeMinutes { get; set; }
        public DateTime ReleaseDate { get; set; }   // Fix the Date form display stuff with bootstrap

        public DateTime CreatedDate { get; set; }


    }
}

//GOALS: 1: Make CoverImg not required. 2: Autofill CreatedDate, then hide from form. 3: Get rid of the time part of ReleaseDate, if possible. 4: Link Views. Maybe do this earlier.
// 5: Begin really cleaning up views.
