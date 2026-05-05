namespace ConcertWebApp.Models
{
    public class ConcertDto
    {
        public int ID { get; set; }

        public DateTime Date { get; set; }
        public string? TourName { get; set; }

        public BandDto Headliner { get; set; } = new();

        public List<BandDto> Supports { get; set; } = new();

        public List<SouvenirDto> Souvenirs { get; set; } = new();

        public VenueDto Venue { get; set; } = new();
        public string? Notes { get; set; }
    }

    public class CreateConcertDto
    {
        public int ID { get; set; }

        public DateTime Date { get; set; }
        public string? TourName { get; set; }

        public int HeadlinerID { get; set; } = new();

        public List<int> SupportIDs { get; set; } = new();

        public List<int> SouvenirIDs { get; set; } = new();

        public int VenueID { get; set; } = new();
        public string? Notes { get; set; }
    }
}
