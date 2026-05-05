using ConcertWebApp.Models;
namespace ConcertWebApp.Services
{
    public interface IConcertService
    {
        Task<List<ConcertSummaryDto>> GetConcertSummariesAsync(string? band);
        Task<List<ConcertDto>> GetConcertsAsync();
        Task<ConcertDto?> GetConcertDetailsAsync(int id);
        Task<bool> CreateConcert(CreateConcertDto concert);
        Task<List<BandDto>> GetBands();
        Task<List<VenueDto>> GetVenues();
    }
}
