using System.Collections.Generic;
using UnityEngine;

/// <summary>Creates report views and supplies them with the current session's results.</summary>
public sealed class ScenarioReportController
{
    private readonly GameObject _recapPrefab;
    private readonly GameObject _finalPrefab;
    private readonly ScenarioActionLog _actions;
    private readonly List<GameObject> _menuReports = new List<GameObject>();
    public IReadOnlyList<GameObject> MenuReports => _menuReports.AsReadOnly();

    public ScenarioReportController(GameObject recapPrefab, GameObject finalPrefab, ScenarioActionLog actions)
    {
        _recapPrefab = recapPrefab;
        _finalPrefab = finalPrefab;
        _actions = actions;
    }

    public void CreateMenuReport(Scenario scenario, string menuName, Transform table, int index)
    {
        GameObject report = Object.Instantiate(_recapPrefab, table);
        bool oppositeSide = index % 2 != 0;
        Vector3 offset = new Vector3(0.52f, 0, 0.45f) * (oppositeSide ? -1 : 1);
        report.transform.position = new Vector3(table.position.x + offset.x, 0.9125f, table.position.z + offset.z);
        report.transform.rotation = Quaternion.Euler(0, oppositeSide ? -180 : 0, 0);
        report.GetComponent<MissionRecap>().generateReport(scenario, menuName);
        _menuReports.Add(report);
        UpdateMenuReport(scenario, index);
    }

    public void UpdateMenuReport(Scenario scenario, int menuIndex)
    {
        GameObject report = _menuReports[menuIndex];
        report.GetComponent<MissionRecap>().UpdateReport(scenario, scenario.menus[menuIndex].name,
            _actions.GetLatestActions(menuIndex), report.GetComponent<RectTransform>(), menuIndex);
    }

    // Environment cleanup destroys the views before their references are cleared.
    public void ClearMenuReferences() => _menuReports.Clear();

    public void CreateFinalReport(Scenario scenario, CountdownTimer timer)
    {
        if (!ScenarioReportRules.UsesDetailedReport(scenario)) return;
        GameObject report = Object.Instantiate(_finalPrefab);
        float elapsed = ScenarioReportRules.CountdownUsed(scenario.allowedTime, timer.RemainingSeconds);
        report.GetComponent<EndGameReport>().GenerateEndGameReport(scenario, elapsed,
            timer.ElapsedTime, _actions.Records, report);
    }
}
