
using System.Net.Http.Json;
using System.Text.Json;
using ConcertWebApp.Models;
using Microsoft.Data.Sqlite;
using Dapper;

namespace ConcertWebApp.Services;

public class ConcertLocalService : IConcertService
{

    private const string ConnectionString = "Data Source=app.db";

    public ConcertLocalService()
    {
        
    }

    private SqliteConnection GetConnection()
    {
        return new SqliteConnection(ConnectionString);
    }

    public async Task<List<ConcertSummaryDto>> GetConcertSummariesAsync(string? band)
    {
        using var connection = GetConnection();

        string sql = @"SELECT Id, Date, B.Name AS HeadlinerName, V.Name AS VenueName, V.City AS CityName " +
                    "FROM Concerts C LEFT JOIN Bands B ON C.HeadlinerID = B.ID LEFT JOIN Venues V ON C.VenueId = V.Id ORDER BY Date DESC;";

        var results = await connection.QueryAsync<ConcertSummaryDto>(sql);

        return results.ToList();
    }

    public async Task<List<ConcertDto>> GetConcertsAsync()
    {
        using var connection = GetConnection();

        string sql = @"SELECT C.Id, Date, TourName, Notes, " +
                    "HeadlinerId, HeadlinerId AS Id, B.Name, " +
                    "VenueId, VenueId AS Id, V.Name, " +
                    "V.City, V.City AS Name " +
                    "FROM Concerts C LEFT JOIN Bands B ON C.HeadlinerID = B.ID LEFT JOIN Venues V ON C.VenueId = V.Id ORDER BY Date DESC;";

        var results = await connection.QueryAsync<ConcertDto, BandDto, VenueDto, CityDto, ConcertDto>(
        sql, (concert, headliner, venue, city) =>
        {
            concert.Headliner = headliner;  
            concert.Venue = venue;
            concert.Venue.City = city;
            return concert;
        },splitOn: "HeadlinerId, VenueId, City" );
            

        return results.ToList();
    }

    public async Task<ConcertDto?> GetConcertDetailsAsync(int id)
    {
        using var connection = GetConnection();

        string sql = @"SELECT C.Id, Date, TourName, Notes, " +
                    "HeadlinerId, HeadlinerId AS Id, B.Name, " +
                    "VenueId, VenueId AS Id, V.Name, " + 
                    "V.City, V.City AS Name " +
                    "FROM Concerts C LEFT JOIN Bands B ON C.HeadlinerID = B.ID LEFT JOIN Venues V ON C.VenueId = V.Id WHERE C.Id = @id;";
        var parameters = new { id };
        var results = await connection.QueryAsync<ConcertDto, BandDto, VenueDto, CityDto, ConcertDto>(
        sql, (concert, headliner, venue, city) =>
        {
            concert.Headliner = headliner;
            concert.Venue = venue;
            concert.Venue.City = city;
            return concert;
        }, parameters, splitOn: "HeadlinerId, VenueId, City");


        return results.FirstOrDefault();
    }

    public async Task<bool> CreateConcert(CreateConcertDto dto)
    {
        using var connection = GetConnection();

        await connection.OpenAsync();

        using var transaction = connection.BeginTransaction();

        try
        {
            string concertSql = @"INSERT INTO Concerts 
                (TourName, HeadlinerId, VenueId, Date, Notes) 
            VALUES 
                (@TourName, @HeadlinerId, @VenueId, @Date, @Notes);";

            var concertParameters = new
            {
                TourName = dto.TourName,
                HeadlinerId = dto.HeadlinerID,
                VenueId = dto.VenueID,
                Date = dto.Date,
                Notes = dto.Notes
            };

            await connection.ExecuteAsync(concertSql, concertParameters, transaction);

            string supportSql = @"INSERT INTO ConcertSupports (BandId) VALUES (@BandId);";

            foreach (var id in dto.SupportIDs)
            {
                await connection.ExecuteAsync(supportSql, new { BandId = id }, transaction);
            }

            transaction.Commit();

            return true;
        }
        catch
        {
            transaction.Rollback();
            return false;
        }
    }

    public async Task<List<BandDto>> GetBands()
    {
        using var connection = GetConnection();

        var results = await connection.QueryAsync<BandDto>(@"
        SELECT Id, Name, CountryOfOrigin FROM Bands
        ORDER BY Name
        ");

        return results.ToList();
    }

    public async Task<List<VenueDto>> GetVenues()
    {
        using var connection = GetConnection();

        var results = await connection.QueryAsync<VenueDto, CityDto, VenueDto>(@"
        SELECT V.Id, Name, City, City AS Name  FROM Venues AS V
        ORDER BY Name
        ", (venue, city) =>
        {
            venue.City = city;
            return venue;
        }, splitOn: "City");

        return results.ToList();
    }
}
