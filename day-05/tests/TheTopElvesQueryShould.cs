using Dapper;
using Microsoft.Data.Sqlite;

namespace Day05.Tests;

public class TheTopElvesQueryShould
{
    //Écrire une **requête SQL** qui retourne pour chaque atelier les 3 meilleurs elfes classés par `total_score` décroissant avec les informations suivantes :
    // 
    // - `workshop`
    // - `elf_name`
    // - `total_score` = somme de `quantity * quality_score`
    // - `last_production_date` = date la plus récente

    // language=sql
    private const string TopElvesQuery = """
                                         select elves.workshop,
                                                elves.name as elf_name,
                                                sum(productions.quantity * productions.quality_score) as total_score,
                                                max(production_dates.produced_at) as last_production_date
                                         from main.elves
                                             inner join main.productions on elves.id = productions.elf_id
                                             inner join main.production_dates on productions.id = production_dates.production_id
                                         group by elves.workshop, elves.name
                                         """;

    [Fact]
    public async Task Return_The_3_Best_Elves_Of_Each_Workshop()
    {
        await using var workshops = new SqliteConnection("Data Source=workshops.db;Mode=ReadOnly");

        var topElves = await workshops.QueryAsync(TopElvesQuery);

        await Verify(topElves).DontSortDictionaries();
    }
}