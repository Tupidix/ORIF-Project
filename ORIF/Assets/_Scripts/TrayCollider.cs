using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

/// <summary>Tray inventory: released items occupy fixed slots and are hidden with the tray.</summary>
public class TrayCollider : MonoBehaviour
{
    [SerializeField] private List<Transform> slots;
    private readonly Dictionary<GameObject, int> _items = new Dictionary<GameObject, int>();
    private readonly HashSet<int> _occupied = new HashSet<int>();
    private readonly List<GameObject> _snapshot = new List<GameObject>();
    private const float DepositDistance = 0.3f;

    private static readonly HashSet<string> ExcludedTags = new HashSet<string>
    {
        "JobSheet", "MissionRecap", "Untagged", "Locked", "Bread", "WaterJug", "FlowerVase"
    };

    public bool Contains(GameObject obj) => obj != null && _items.ContainsKey(obj);

    public bool TryStore(XRGrabInteractable grab)
    {
        if (!isActiveAndEnabled || grab == null || !grab.enabled || grab.isSelected ||
            ExcludedTags.Contains(grab.gameObject.tag) || grab.GetComponent<Rigidbody>() == null)
            return false;
        if (Contains(grab.gameObject)) return true;
        float distance = Vector3.Distance(grab.transform.position, transform.position);
        foreach (Collider collider in grab.GetComponentsInChildren<Collider>())
        {
            if (collider.enabled && !collider.isTrigger)
                distance = Mathf.Min(distance, Vector3.Distance(collider.ClosestPoint(transform.position), transform.position));
        }
        if (distance > DepositDistance) return false;
        int slot = FindFreeSlot();
        if (slot < 0) return false;
        _items.Add(grab.gameObject, slot);
        _occupied.Add(slot);
        Snap(grab.gameObject, slot);
        return true;
    }

    private int FindFreeSlot()
    {
        if (slots == null) return -1;
        for (int i = slots.Count - 1; i >= 0; i--)
            if (slots[i] != null && !_occupied.Contains(i)) return i;
        return -1;
    }

    private void Snap(GameObject obj, int index)
    {
        Transform slot = slots[index];
        Quaternion rotation = slot.rotation;
        if (obj.CompareTag("GlassWater") || obj.CompareTag("GlassWine"))
            rotation *= Quaternion.Euler(180, 0, 0);
        Rigidbody body = obj.GetComponent<Rigidbody>();
        if (body != null)
        {
            body.velocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.position = slot.position;
            body.rotation = rotation;
        }
        obj.transform.SetPositionAndRotation(slot.position, rotation);
    }

    private void Snapshot()
    {
        _snapshot.Clear();
        _snapshot.AddRange(_items.Keys);
    }

    public void MoveCarriedObjectsWithTray()
    {
        Snapshot();
        foreach (GameObject obj in _snapshot)
        {
            if (obj == null)
            {
                ReleaseObject(obj);
                continue;
            }
            var grab = obj.GetComponent<XRGrabInteractable>();
            if (grab != null && grab.isSelected)
            {
                ReleaseObject(obj);
                continue;
            }
            Snap(obj, _items[obj]);
        }
    }

    private void FixedUpdate() => MoveCarriedObjectsWithTray();

    private void OnEnable()
    {
        // Position before activation: no frame of physics at the previous hand position.
        MoveCarriedObjectsWithTray();
        foreach (GameObject obj in _items.Keys)
            if (obj != null) obj.SetActive(true);
    }

    private void OnDisable()
    {
        Snapshot();
        foreach (GameObject obj in _snapshot)
        {
            if (obj == null) continue;
            var grab = obj.GetComponent<XRGrabInteractable>();
            if (grab != null && grab.isSelected)
                ReleaseObject(obj);
            else
                obj.SetActive(false);
        }
    }

    public void ReleaseObject(GameObject obj)
    {
        if (ReferenceEquals(obj, null) || !_items.TryGetValue(obj, out int slot)) return;
        _items.Remove(obj);
        _occupied.Remove(slot);
        if (obj != null && !obj.activeSelf) obj.SetActive(true);
    }

    public void ClearAllReferences()
    {
        Snapshot();
        foreach (GameObject obj in _snapshot)
        {
            ReleaseObject(obj);
            if (obj == null) continue;
            var recovery = obj.GetComponent<FallenItemRecovery>();
            if (recovery != null) recovery.ReturnToTrolly(false);
        }
        _items.Clear();
        _occupied.Clear();
    }
}
