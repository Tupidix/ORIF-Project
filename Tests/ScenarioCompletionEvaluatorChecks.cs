using System;
using System.Collections.Generic;

// Standalone checks against Assembly-CSharp; kept outside Assets to avoid shipping the runner.
public static class ScenarioCompletionEvaluatorChecks
{
    private static int _checks;
    private static void Check(bool condition, string name)
    {
        if (!condition) throw new Exception(name);
        _checks++;
    }

    public static void Main()
    {
        var scenario = new Scenario
        {
            mode = Scenario.Mode.Exam,
            menus = new[]
            {
                new Menu { cutleryToPlace = new Dictionary<string, Cutlery> { { "Plate", new Cutlery() } } },
                new Menu { cutleryToPlace = new Dictionary<string, Cutlery> { { "Fork", new Cutlery() } } }
            }
        };
        var locks = new ScenarioPlacementLocks();
        var actions = new ScenarioActionLog();
        locks.AddMenu(); locks.AddMenu(); actions.AddMenu(); actions.AddMenu();
        actions.RecordPlacement(0, false, false, false, "Plate", default, default, 0);
        actions.RecordPlacement(1, false, false, false, "Fork", default, default, 0);
        Check(!ScenarioCompletionEvaluator.AreAllCutleriesFinalized(scenario, locks), "Unfinished scenario");
        locks.LockCorrect(0, "Plate");
        Check(!ScenarioCompletionEvaluator.AreAllCutleriesFinalized(scenario, locks), "Only first place finalized");
        locks.FinalizeMissing(1, new[] { "Fork" });
        Check(ScenarioCompletionEvaluator.AreAllCutleriesFinalized(scenario, locks), "Manual exam submission counts as finalized");
        Check(!ScenarioCompletionEvaluator.AreMenusCorrect(scenario, locks, actions), "Finalized is not necessarily correct");
        foreach (Scenario.Mode mode in new[] { Scenario.Mode.Learning, Scenario.Mode.Training })
        {
            scenario.mode = mode;
            Check(ScenarioCompletionEvaluator.AreMenusCorrect(scenario, locks, actions), "Preserve non-exam success rule");
        }
        scenario.mode = Scenario.Mode.Exam;
        locks.Reset(); locks.AddMenu(); locks.AddMenu();
        locks.LockCorrect(0, "Plate"); locks.LockCorrect(1, "Fork");
        Check(ScenarioCompletionEvaluator.AreMenusCorrect(scenario, locks, actions), "All exam locks correct");
        actions.RecordPlacement(0, true, true, true, "Plate", default, default, 0);
        Check(ScenarioCompletionEvaluator.AreMenusCorrect(scenario, locks, actions), "Repeated attempts do not inflate tag count");
        actions.RecordUnexpectedItem(0, "Intruder", default, default);
        Check(!ScenarioCompletionEvaluator.AreMenusCorrect(scenario, locks, actions), "Intruder action count mismatch");
        locks.Reset();
        Check(!ScenarioCompletionEvaluator.AreAllCutleriesFinalized(scenario, locks), "Reset clears completion");
        Check(ScenarioCompletionEvaluator.AreExtrasCorrect(scenario, tag => false), "No extras required");
        scenario.extras = new[] { new Extra { tag = "Bread" }, new Extra { tag = "WaterJug" } };
        Check(ScenarioCompletionEvaluator.AreExtrasCorrect(scenario, tag => true), "Extras correct");
        Check(!ScenarioCompletionEvaluator.AreExtrasCorrect(scenario, tag => tag == "Bread"), "Missing or misplaced extra");
        Console.WriteLine(_checks + " scenario completion checks passed.");
    }
}
