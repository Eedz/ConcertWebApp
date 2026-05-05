
using System.Net.Http.Json;
using System.Text.Json;
using ConcertWebApp.Models;

namespace ConcertWebApp.Services;

public class ConcertLocalService : IConcertService
{
    

    public ConcertLocalService()
    {
        
    }

    public async Task<List<ConcertSummaryDto>> GetConcertSummariesAsync(string? band)
    {
        var json = await File.ReadAllTextAsync("Data/concerts.json");
        var concerts = JsonSerializer.Deserialize<List<ConcertSummaryDto>>(json, new JsonSerializerOptions() { PropertyNameCaseInsensitive = true })
                           ?? new List<ConcertSummaryDto>();

        if (string.IsNullOrWhiteSpace(band))
            return concerts;

        return concerts
            .Where(c =>
                c.HeadlinerName.Contains(band, StringComparison.OrdinalIgnoreCase))
                //|| c.SupportingActs.Any(a =>
                //    a.Contains(band, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }

    public async Task<List<ConcertDto>> GetConcertsAsync()
    {
        var json = await File.ReadAllTextAsync("Data/concerts.json");
        var concerts = JsonSerializer.Deserialize<List<ConcertDto>>(json, new JsonSerializerOptions() { PropertyNameCaseInsensitive = true})
                           ?? new List<ConcertDto>();

        if (concerts == null)
            return new List<ConcertDto>();
        else
        {
            var sorted = concerts.OrderByDescending(x => x.Date).ToList();
            return sorted;
        }
    }

    public async Task<ConcertDto?> GetConcertDetailsAsync(int id)
    {
        var json = await File.ReadAllTextAsync("Data/concerts.json");
        var concerts = JsonSerializer.Deserialize<List<ConcertDto>>(json, new JsonSerializerOptions() { PropertyNameCaseInsensitive = true })
                           ?? new List<ConcertDto>();



        return concerts.FirstOrDefault(x => x.ID == id);
    }

    public async Task<bool> CreateConcert(CreateConcertDto dto)
    {
        var json = await File.ReadAllTextAsync("Data/concerts.json");
        var concerts = JsonSerializer.Deserialize<List<ConcertDto>>(json, new JsonSerializerOptions() { PropertyNameCaseInsensitive = true })
                           ?? new List<ConcertDto>();
        // Assign a new ID (simple increment based on existing max ID)
        dto.ID = concerts.Any() ? concerts.Max(c => c.ID) + 1 : 1;
        var entity = new ConcertDto
        {
            ID = dto.ID,
            Date = dto.Date,
            TourName = dto.TourName,
            Headliner = new BandDto { Id = dto.HeadlinerID }, // In a real app, you'd look up the full band details
            Supports = dto.SupportIDs.Select(id => new BandDto { Id = id }).ToList(),
            Souvenirs = dto.SouvenirIDs.Select(id => new SouvenirDto { Id = id }).ToList(),
            Venue = new VenueDto { Id = dto.VenueID }, // Similarly, you'd look up the venue details
            Notes = dto.Notes
        };
        concerts.Add(entity);
        var updatedJson = JsonSerializer.Serialize(concerts, new JsonSerializerOptions() { WriteIndented = true });
        await File.WriteAllTextAsync("Data/concerts.json", updatedJson);
        return true;
    }

    public async Task<List<BandDto>> GetBands()
    {
        var json = await File.ReadAllTextAsync("Data/bands.json");
        var bands = JsonSerializer.Deserialize<List<BandDto>>(json, new JsonSerializerOptions() { PropertyNameCaseInsensitive = true })
                           ?? new List<BandDto>();
        return bands;
    }

    public async Task<List<VenueDto>> GetVenues()
    {
        var json = await File.ReadAllTextAsync("Data/venues.json");
        var venues = JsonSerializer.Deserialize<List<VenueDto>>(json, new JsonSerializerOptions() { PropertyNameCaseInsensitive = true })
                           ?? new List<VenueDto>();
        return venues;
    }
}
