namespace ConcertWebApp.Models
{
    public class SouvenirDto
    {
        public int Id { get; set; }

        public SouvenirTypeDto? Name { get; set; }

        public decimal? Price { get; set; }
    }

    public class SouvenirTypeDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }
}
