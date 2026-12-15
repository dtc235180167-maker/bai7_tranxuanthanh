namespace bai7_tranxuanthanh.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int GenreId { get; set; }
        public Genre? Genre { get; set; }
    }
}