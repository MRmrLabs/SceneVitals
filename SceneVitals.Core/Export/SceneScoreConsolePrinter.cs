using SceneVitals.Core.Results;
using SceneVitals.Core.Scoring;

namespace SceneVitals.Core.Export;

public static class SceneScoreConsolePrinter
{
    public static void Print(SceneScore score)
    {
        Console.WriteLine("================================");
        Console.WriteLine("      SCENE VITALS REPORT       ");
        Console.WriteLine("================================");

        string status = score.HasCritical ? "FAIL" : score.Score >= 60 ? "PASS" : "WARNING";
        Console.WriteLine($"Score   : {score.Score}/100");
        Console.WriteLine($"Status  : {status}");
        Console.WriteLine();

        if (score.Issues?.Count > 0)
        {
            Console.WriteLine("Issues:");
            foreach (var i in score.Issues.OrderByDescending(i => i.Severity))
                Console.WriteLine($"  [{i.Severity}] [{i.Category}] {i.Message}");
            Console.WriteLine();
        }

        Console.WriteLine("Category Scores:");
        foreach (var c in score.CategoryScores)
            Console.WriteLine($"  - {c.Category,-12}: {c.Score}/100");
        Console.WriteLine();
        Console.WriteLine("================================");
    }
}