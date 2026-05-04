namespace ConcertWebApp.Models
{
    public class ConcertDto
    {
        public int ID { get; set; }

        public DateTime Date { get; set; }

        public BandDto Headliner { get; set; } = new();

        public List<BandDto> Supports { get; set; } = new();

        public List<SouvenirDto> Souvenirs { get; set; } = new();

        public VenueDto Venue { get; set; } = new();
    }
}
