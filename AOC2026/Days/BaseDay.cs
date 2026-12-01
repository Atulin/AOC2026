using DayListGenerator;

namespace AOC2026.Days;

[DayBase]
public closed class BaseDay
{
    public abstract ValueTask Run();
    
    internal static async ValueTask<string> GetInput(int day, string name = "input") 
	    => await File.ReadAllTextAsync($"./Inputs/{day}/{name}.txt");
}
