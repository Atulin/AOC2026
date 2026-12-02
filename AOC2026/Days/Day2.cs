using DayListGenerator;
using Spectre.Console;

namespace AOC2026.Days;

[Day(2)]
public class Day2 : BaseDay
{
	private static readonly Dictionary<char, int> Lookup = new()
	{
		['r'] = 0,
		['o'] = 1,
		['y'] = 2,
		['g'] = 3,
		['b'] = 4,
		['v'] = 5,
	};
	private static readonly Dictionary<int, char> ReverseLookup = Lookup.ToDictionary(x => x.Value, x => x.Key);
	
	public override async ValueTask Run()
	{
		var data = await GetInput(2);

		var tree = new Tree("The Journey");
		var distance = GetPath(data, tree);

		AnsiConsole.Write(tree);
		AnsiConsole.MarkupLineInterpolated($"Total distance: [bold]{distance}[/]");

		var groups = data
			.Where(ch => Lookup.ContainsKey(ch))
			.GroupBy(ch => ch)
			.OrderByDescending(g => (Lookup[g.Key] % 6 -1 + 6) % 6 + 1)
			.SelectMany(g => g);
		
		// Part 2
		
		var rearranged = new string(groups.ToArray());
		
		AnsiConsole.MarkupLineInterpolated($"Rearranged: [bold]{rearranged}[/]");
		
		var rearrangedTree = new Tree("The Rearranged Journey");
		var rearrangedDistance = GetPath(rearranged, rearrangedTree);

		AnsiConsole.Write(rearrangedTree);
		AnsiConsole.MarkupLineInterpolated($"Rearranged distance: [bold]{rearrangedDistance}[/]");
	}
	
	private static int GetPath(string data, Tree tree)
	{
		var current = 0;
		foreach (var ch in data)
		{
			if (!Lookup.TryGetValue(ch, out int next))
			{
				continue;
			}

			var move = (next - current % 6 - 1 + 6) % 6 + 1;

			current += move;
			
			tree.AddNode($"Moved from [bold]{ReverseLookup[(current - move) % 6]}[/] to [bold]{ch}[/] by [green]{move}[/] to [blue]{current}[/]");
		}
		return current;
	}
}
