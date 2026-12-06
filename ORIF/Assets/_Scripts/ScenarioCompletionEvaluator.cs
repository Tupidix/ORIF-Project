using System;

/// <summary>Evaluates completion without scene transitions, sounds, timers or UI.</summary>
public static class ScenarioCompletionEvaluator
{
    public static bool AreAllCutleriesFinalized(Scenario scenario, ScenarioPlacementLocks locks)
    {
        int expected = 0;
        foreach (Menu menu in scenario.menus)
            expected += menu.cutleryToPlace.Count;
        // Finalized includes incorrect items explicitly submitted in an exam.
        return locks.TotalLockedCount == expected;
    }

    public static bool AreMenusCorrect(Scenario scenario, ScenarioPlacementLocks locks, ScenarioActionLog actions)
    {
        // Preserve existing behavior: only exams evaluate correctness here.
        if (scenario.mode != Scenario.Mode.Exam) return true;
        for (int i = 0; i < locks.MenuCount; i++)
        {
            if (!locks.IsMenuCorrect(i, actions.GetLatestActions(i).Count))
                return false;
        }
        return true;
    }

    public static bool AreExtrasCorrect(Scenario scenario, Func<string, bool> isCorrectlyPlaced)
    {
        if (scenario.extras == null) return true;
        foreach (Extra extra in scenario.extras)
            if (!isCorrectlyPlaced(extra.tag)) return false;
        return true;
    }
}
