using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Dapper;
using Day05.Core;
using Microsoft.Data.Sqlite;

namespace Day05.Infrastructure;

public sealed class WorkshopsQuery(string connectionString) : Workshops
{
    //Écrire une **requête SQL** qui retourne pour chaque atelier les 3 meilleurs elfes classés par `total_score` décroissant avec les informations suivantes :
    // 
    // - `workshop`
    // - `elf_name`
    // - `total_score` = somme de `quantity * quality_score`
    // - `last_production_date` = date la plus récente

    // language=SQLite
    private const string Sql = """
                               select workshop, elf_name, total_score, last_production_date
                               from (select elves.workshop,
                                            elves.name as elf_name,
                                            sum(productions.quantity * productions.quality_score) as total_score,
                                            max(production_dates.produced_at) as last_production_date,
                                            row_number() over (partition by elves.workshop order by sum(productions.quantity * productions.quality_score) desc, elves.name) as workshop_rank
                                     from elves
                                         inner join productions on elves.id = productions.elf_id
                                         inner join production_dates on productions.id = production_dates.production_id
                                     group by elves.id, elves.workshop, elves.name)
                               where workshop_rank <= 3
                               order by workshop, total_score desc, elf_name
                               """;

    public async Task<IReadOnlyList<Workshop>> TopElvesOfEachWorkshop()
    {
        await using var workshops = new SqliteConnection(connectionString);

        var topElves = await workshops.QueryAsync<TopElfRow>(Sql);

        return ToWorkshops(topElves);
    }

    private static IReadOnlyList<Workshop> ToWorkshops(IEnumerable<TopElfRow> topElves)
        => [.. topElves.GroupBy(topElf => topElf.workshop, ToWorkshop)];

    private static Workshop ToWorkshop(string workshop, IEnumerable<TopElfRow> topElvesOfWorkshop)
        => new(
            workshop,
            topElvesOfWorkshop.Select(topElf => new Elf(
                topElf.elf_name,
                topElf.total_score,
                DateOnly.Parse(topElf.last_production_date, CultureInfo.InvariantCulture))));

    [SuppressMessage("ReSharper", "InconsistentNaming", Justification = "Mirrors the query's column names for Dapper")]
    private sealed record TopElfRow(string workshop, string elf_name, long total_score, string last_production_date);
}