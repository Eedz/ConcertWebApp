namespace ConcertWebApp.Models
{
    public class BandDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public List<string> Members { get; set; } = new();

        public string? CountryOfOrigin { get; set; } = string.Empty;
    }
}
