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

    // language=SQLite
    private const string TopElvesQuery = """
                                         select workshop, elf_name, total_score, last_production_date
                                         from (select elves.workshop,
                                                      elves.name as elf_name,
                                                      sum(productions.quantity * productions.quality_score) as total_score,
                                                      max(production_dates.produced_at) as last_production_date,
                                                      rank() over (partition by elves.workshop order by sum(productions.quantity * productions.quality_score) desc) as workshop_rank
                                               from elves
                                                   inner join productions on elves.id = productions.elf_id
                                                   inner join production_dates on productions.id = production_dates.production_id
                                               group by elves.workshop, elves.name)
                                         where workshop_rank <= 3
                                         order by workshop, total_score desc
                                         """;

    [Fact]
    public async Task Return_The_3_Best_Elves_Of_Each_Workshop()
    {
        await using var workshops = new SqliteConnection("Data Source=workshops.db;Mode=ReadOnly");

        DefaultTypeMap.MatchNamesWithUnderscores = true;
        var topElves = await workshops.QueryAsync<TopElfRow>(TopElvesQuery);

        var topElvesByWorkshop = ToWorkshops(topElves);

        await Verify(topElvesByWorkshop);
    }

    private static IEnumerable<Workshop> ToWorkshops(IEnumerable<TopElfRow> topElves) =>
        topElves.GroupBy(topElf => topElf.Workshop, ToWorkshop);

    private static Workshop ToWorkshop(string workshop, IEnumerable<TopElfRow> topElvesOfWorkshop) =>
        new(workshop, topElvesOfWorkshop.Select(topElf => new Elf(topElf.ElfName, topElf.TotalScore, topElf.LastProductionDate)));
}

public sealed record TopElfRow(string Workshop, string ElfName, long TotalScore, string LastProductionDate);

public sealed record Workshop(string Name, IEnumerable<Elf> TopElves);

public sealed record Elf(string Name, long TotalScore, string LastProductionDate);