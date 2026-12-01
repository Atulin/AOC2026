using System.Collections.Immutable;
using DayListGenerator;
using Spectre.Console;

namespace AOC2026.Days;

[Day(1)]
public sealed class Day1 : BaseDay
{
    public override async ValueTask Run()
    {
        var data = await GetInput(1);

        var values = data.Split('\n')
	        .Where(s => !string.IsNullOrWhiteSpace(s))
	        .Select(int.Parse)
	        .Aggregate(new Dictionary<int, int>(), (acc, curr) =>
	        {
		        if (!acc.TryAdd(curr, 1))
		        {
			        acc[curr]++;
		        }
		        return acc;
	        })
	        .OrderByDescending(kvp => kvp.Value)
	        .ToDictionary();

        {
	        var tree = new Tree("The most common numbers were:");
	        foreach (var kvp in values.Take(10))
	        {
		        tree.AddNode($"{kvp.Key} ({kvp.Value} occurrences)");
	        }

	        AnsiConsole.Write(tree);

	        AnsiConsole.Write("Thus, ");
	        var mostCommon = values.Keys.Take(3).ToArray();
	        AnsiConsole.MarkupLineInterpolated($"[red]{mostCommon[0]}[/] × [green]{mostCommon[1]}[/] × [blue]{mostCommon[2]}[/] = [bold yellow]{mostCommon[0] * mostCommon[1] * mostCommon[2]}[/]");
        }

        {
	        var valuesFromLowest = values
		        .OrderBy(kvp => kvp.Value)
		        .ToDictionary();
	        
	        var tree = new Tree("The least common numbers were:");
	        foreach (var kvp in valuesFromLowest.Take(10))
	        {
		        tree.AddNode($"{kvp.Key} ({kvp.Value} occurrences)");
	        }

	        AnsiConsole.Write(tree);

	        AnsiConsole.Write("Thus, ");
	        var leastCommon = valuesFromLowest.Keys.Take(3).ToArray();
	        AnsiConsole.MarkupLineInterpolated($"[red]{leastCommon[0]}[/] × [green]{leastCommon[1]}[/] × [blue]{leastCommon[2]}[/] = [bold yellow]{leastCommon[0] * leastCommon[1] * leastCommon[2]}[/]");
        }
    }
}
