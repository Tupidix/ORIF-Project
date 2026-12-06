using System;
using System.Collections.Generic;

public static class ScenarioReportRulesChecks
{
    private static int _count;
    private static void Check(bool condition, string name)
    {
        if (!condition) throw new Exception(name);
        _count++;
    }

    public static void Main()
    {
        foreach (Scenario.Mode mode in Enum.GetValues(typeof(Scenario.Mode)))
        foreach (Scenario.Level level in Enum.GetValues(typeof(Scenario.Level)))
        {
            var scenario = new Scenario { mode = mode, level = level };
            Check(ScenarioReportRules.UsesDetailedReport(scenario) ==
                (mode == Scenario.Mode.Exam || mode == Scenario.Mode.Training && level == Scenario.Level.Expert), "Detailed report mode");
            Check(ScenarioReportRules.ShowsCompletionTip(scenario) ==
                (mode == Scenario.Mode.Learning || mode == Scenario.Mode.Training && level == Scenario.Level.Begginner), "Completion tip mode");
        }
        Check(ScenarioReportRules.CountdownUsed(2, 120) == 0, "Unused countdown");
        Check(ScenarioReportRules.CountdownUsed(2, 35) == 85, "Partial countdown");
        Check(ScenarioReportRules.CountdownUsed(2, 0) == 120, "Expired countdown");
        Check(ScenarioReportRules.CountdownUsed(2, -1) == 120, "No negative overtime in countdown");
        var menu = new Menu { cutleryToPlace = new Dictionary<string, Cutlery> { { "Plate", new Cutlery() } } };
        var initial = new ScenarioAction(false, false, false, "Plate", default, default, 0);
        var correct = new ScenarioAction(true, true, true, "Plate", default, default, 0);
        var incorrect = new ScenarioAction(true, false, true, "Plate", default, default, 0);
        var intruder = new ScenarioAction(true, true, true, "Fork", default, default, 0);
        var actions = new List<ScenarioAction> { initial };
        Check(ScenarioReportRules.EvaluateAction(initial, actions, menu) == "Incorrect", "Unattempted item");
        actions.Add(correct);
        Check(ScenarioReportRules.EvaluateAction(correct, actions, menu) == "1", "Exclude initial entry");
        actions.Add(incorrect);
        Check(ScenarioReportRules.EvaluateAction(incorrect, actions, menu) == "Incorrect", "Incorrect last attempt");
        actions.Add(correct);
        Check(ScenarioReportRules.EvaluateAction(correct, actions, menu) == "3", "Preserve attempt history");
        Check(ScenarioReportRules.EvaluateAction(intruder, actions, menu) == "Intrus", "Unexpected item");
        Console.WriteLine(_count + " report rule checks passed.");
    }
}
