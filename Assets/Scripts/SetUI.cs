using UnityEngine;
using System.Collections.Generic;

public class InitializePlayerPose : MonoBehaviour
{
    public Transform Obj; // The VR camera
    public List<Transform> UIElements; // List of UI canvas/panels to position
    public float DistanceFromCamera = 2f; // How far in front of camera
    public float HeightOffset = 0f; // Height adjustment

    void Start()
    {
        // Give VR one frame to initialize
        Invoke(nameof(RepositionUI), 0.1f);
    }

    void RepositionUI()
    {
        if (UIElements == null || UIElements.Count == 0)
            return;

        Vector3 forward = Obj.forward;
        forward.y = 0;
        forward.Normalize();

        Vector3 targetPos = Obj.position + forward * DistanceFromCamera + Vector3.up * HeightOffset;
        Quaternion targetRot = Quaternion.LookRotation(forward);

        foreach (Transform ui in UIElements)
        {
            if (ui == null) continue;
            ui.position = targetPos;
            ui.rotation = targetRot;
        }
    }
}