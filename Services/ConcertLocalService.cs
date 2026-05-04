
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
        var json = await File.ReadAllTextAsync("concerts.json");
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
        var json = await File.ReadAllTextAsync("concerts.json");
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
        var json = await File.ReadAllTextAsync("concerts.json");
        var concerts = JsonSerializer.Deserialize<List<ConcertDto>>(json, new JsonSerializerOptions() { PropertyNameCaseInsensitive = true })
                           ?? new List<ConcertDto>();



        return concerts.FirstOrDefault(x => x.ID == id);
    }
}
