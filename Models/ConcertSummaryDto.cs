namespace ConcertWebApp.Models
{
    public class ConcertSummaryDto
    {
        public int Id { get; set; }

        public DateTime Date { get; set; }

        public string HeadlinerName { get; set; } = string.Empty;
        public string VenueName { get; set; } = string.Empty;

        public string CityName { get; set; } = string.Empty;
    }
}
