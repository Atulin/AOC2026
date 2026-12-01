using AOC2026.Days;
using AutoSeal;
using DayListGenerator;
using Spectre.Console;

[assembly: SealPublicClasses]

var days = DaysList.Constructors.Keys;

var cache = new Dictionary<string, BaseDay>();

while (true)
{
	var day = AnsiConsole.Prompt(new SelectionPrompt<string>()
		.Title("Pick a day to run")
		.AddChoices(days)
		.UseConverter(name => $"Day {DaysList.Numbers[name]}"));

	var obj = cache.TryGetValue(day, out var dayObj) 
		? dayObj 
		: (cache[day] = DaysList.Constructors[day]());
	
	AnsiConsole.MarkupLineInterpolated($"Running exercise https://adventofcode.com/2026/day/{DaysList.Numbers[day]}");

	await obj.Run();
	
	AnsiConsole.Write(new Rule());
}
