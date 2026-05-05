
using System.Net.Http.Json;
using ConcertWebApp.Models;

namespace ConcertWebApp.Services;

public class ConcertApiService : IConcertService
{
    private readonly HttpClient _httpClient;

    public ConcertApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ConcertSummaryDto>> GetConcertSummariesAsync(string? band)
    {
        var concerts = await _httpClient.GetFromJsonAsync<List<ConcertSummaryDto>>("api/concerts");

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
        var concerts = await _httpClient.GetFromJsonAsync<List<ConcertDto>>("api/concerts");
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
        return await _httpClient
            .GetFromJsonAsync<ConcertDto>($"api/concerts/{id}");
    }

    public async Task<bool> CreateConcert(CreateConcertDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("api/concerts", dto);
        return response.IsSuccessStatusCode;
    }

    public async Task<List<BandDto>> GetBands()
    {
        throw new NotImplementedException();
    }

    public async Task<List<VenueDto>> GetVenues()
    {
        throw new NotImplementedException();
    }
}
