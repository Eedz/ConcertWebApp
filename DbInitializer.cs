using Microsoft.Data.Sqlite;
using Dapper;

namespace ConcertWebApp.Data
{
    public static class DbInitializer
    {
        private const string ConnectionString = "Data Source=app.db";

        public static void Initialize()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            connection.Execute(@"
                CREATE TABLE IF NOT EXISTS Bands (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    CountryOfOrigin TEXT
                );

                CREATE TABLE IF NOT EXISTS Venues (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    City TEXT
                );

                CREATE TABLE IF NOT EXISTS Concerts (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    HeadlinerId INTEGER NOT NULL,
                    VenueId INTEGER NOT NULL,
                    Date TEXT NOT NULL,
                    TourName TEXT,
                    Notes TEXT
                );

                CREATE TABLE IF NOT EXISTS ConcertSupports (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ConcertId INTEGER,
                    BandId INTEGER,
                    PRIMARY KEY (ConcertId, BandId)
                );
            ");

            SeedData(connection);
        }

        private static void SeedData(SqliteConnection connection)
        {
            // Only seed if empty
            var bandCount = connection.ExecuteScalar<int>("SELECT COUNT(*) FROM Bands");

            if (bandCount == 0)
            {
                connection.Execute(@"
            INSERT INTO Bands (Name) VALUES
            ('Meshuggah'),
            ('Tool'),
            ('Opeth'),
            ('The Strokes'),
            ('Foo Fighters');
        ");
            }

            var venueCount = connection.ExecuteScalar<int>("SELECT COUNT(*) FROM Venues");

            if (venueCount == 0)
            {
                connection.Execute(@"
            INSERT INTO Venues (Name, City) VALUES
            ('Madison Square Garden', 'New York'),
            ('Wembley Stadium', 'London'),
            ('Scotiabank Arena', 'Toronto'),
            ('Red Rocks Amphitheatre', 'Denver');
        ");
            }
        }
    }
}