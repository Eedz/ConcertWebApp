namespace ConcertWebApp.Models
{
    public class VenueDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public CityDto City { get; set; } = new();
    }
}
