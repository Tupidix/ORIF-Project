using System.Collections.Generic;

/// <summary>Report decisions and values, independent of Unity UI and scene objects.</summary>
public static class ScenarioReportRules
{
    public static bool UsesDetailedReport(Scenario scenario) => ScenarioTimingPolicy.UsesCountdown(scenario);

    public static bool ShowsCompletionTip(Scenario scenario) => scenario.mode == Scenario.Mode.Learning ||
        (scenario.mode == Scenario.Mode.Training && scenario.level == Scenario.Level.Begginner);

    public static float CountdownUsed(float allowedMinutes, float remainingSeconds)
        => remainingSeconds <= 0 ? allowedMinutes * 60f : allowedMinutes * 60f - remainingSeconds;

    public static string EvaluateAction(ScenarioAction action, IEnumerable<ScenarioAction> actions, Menu menu)
    {
        if (!menu.cutleryToPlace.ContainsKey(action.tag)) return "Intrus";
        int attempts = -1; // Exclude the initial all-incorrect entry, as in the original report.
        foreach (ScenarioAction recorded in actions)
            if (recorded.tag == action.tag) attempts++;
        if (attempts == 0 || !action.isOrderCorrect || !action.isRotationCorrect || !action.isPositionCorrect)
            return "Incorrect";
        return attempts.ToString();
    }
}
