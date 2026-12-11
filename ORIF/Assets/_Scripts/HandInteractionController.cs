using UnityEngine;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Hands;

/// <summary>Coordinates configured hand interactors and visuals without replacing XR tracking.</summary>
public sealed class HandInteractionController
{
    private readonly GameObject[] _leftInteractors;
    private readonly GameObject[] _rightInteractors;
    private readonly GameObject _leftHandVisual;
    private readonly Transform _trackingSpace;
    private readonly List<XRHandSubsystem> _handSubsystems = new List<XRHandSubsystem>();
    private XRHandSubsystem _handSubsystem;

    public HandInteractionController(GameObject[] leftInteractors, GameObject[] rightInteractors,
        GameObject leftHandVisual)
    {
        _leftInteractors = leftInteractors;
        _rightInteractors = rightInteractors;
        _leftHandVisual = leftHandVisual;
        XROrigin origin = LeftDirectTransform.GetComponentInParent<XROrigin>();
        if (origin != null && origin.CameraFloorOffsetObject != null)
            _trackingSpace = origin.CameraFloorOffsetObject.transform;
    }

    // The existing Inspector configuration places the direct interactor last.
    public Transform LeftDirectTransform => _leftInteractors[_leftInteractors.Length - 1].transform;

    public void SetLeftInteractors(bool active, bool keepDirectEnabled = false)
        => SetInteractors(_leftInteractors, active, keepDirectEnabled);

    public void SetRightInteractors(bool active, bool keepDirectEnabled = false)
        => SetInteractors(_rightInteractors, active, keepDirectEnabled);

    public void EnableLeftDirectInteractor()
        => _leftInteractors[_leftInteractors.Length - 1].SetActive(true);

    public void SetLeftHandVisible(bool visible) => _leftHandVisual.SetActive(visible);

    public bool TryGetLeftPalmPose(out Pose worldPose)
    {
        worldPose = default;
        RefreshHandSubsystem();
        if (_handSubsystem == null || !_handSubsystem.leftHand.isTracked || _trackingSpace == null)
            return false;

        // Follow the palm center directly, independently of disabled interactor transforms.
        if (!_handSubsystem.leftHand.GetJoint(XRHandJointID.Palm).TryGetPose(out Pose pose))
            return false;
        worldPose = new Pose(_trackingSpace.TransformPoint(pose.position),
            _trackingSpace.rotation * pose.rotation);
        return true;
    }

    public bool TryGetPinchPosition(Transform interactor, out Vector3 worldPosition)
    {
        worldPosition = default;
        RefreshHandSubsystem();
        if (_handSubsystem == null || _trackingSpace == null || interactor == null) return false;
        bool left = BelongsTo(interactor, _leftInteractors);
        if (!left && !BelongsTo(interactor, _rightInteractors)) return false;
        XRHand hand = left ? _handSubsystem.leftHand : _handSubsystem.rightHand;
        if (!hand.isTracked ||
            !hand.GetJoint(XRHandJointID.ThumbTip).TryGetPose(out Pose thumb) ||
            !hand.GetJoint(XRHandJointID.IndexTip).TryGetPose(out Pose index)) return false;
        worldPosition = _trackingSpace.TransformPoint((thumb.position + index.position) * 0.5f);
        return true;
    }

    private static bool BelongsTo(Transform interactor, GameObject[] configured)
    {
        foreach (GameObject candidate in configured)
            if (candidate != null && (interactor == candidate.transform || interactor.IsChildOf(candidate.transform)))
                return true;
        return false;
    }

    private void RefreshHandSubsystem()
    {
        if (_handSubsystem == null || !_handSubsystem.running)
        {
            _handSubsystem = null;
            SubsystemManager.GetSubsystems(_handSubsystems);
            foreach (XRHandSubsystem subsystem in _handSubsystems)
            {
                if (!subsystem.running) continue;
                _handSubsystem = subsystem;
                break;
            }
        }
    }

    private static void SetInteractors(GameObject[] interactors, bool active, bool keepDirectEnabled)
    {
        Helper.ToggleArrayOfGameObjects(interactors, active);
        if (keepDirectEnabled)
            interactors[interactors.Length - 1].SetActive(true);
    }
}
