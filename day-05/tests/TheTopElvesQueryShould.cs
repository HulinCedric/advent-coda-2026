using Dapper;
using Microsoft.Data.Sqlite;

namespace Day05.Tests;

public class TheTopElvesQueryShould
{
    // language=sql
    private const string TopElvesQuery = """
                                         select * 
                                         from main.elves
                                         """;

    [Fact]
    public async Task Return_The_3_Best_Elves_Of_Each_Workshop()
    {
        await using var workshops = new SqliteConnection("Data Source=workshops.db;Mode=ReadOnly");

        var topElves = await workshops.QueryAsync(TopElvesQuery);

        await Verify(topElves).DontSortDictionaries();
    }
}