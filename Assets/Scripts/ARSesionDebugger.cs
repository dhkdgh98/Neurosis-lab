using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARSessionDebugger : MonoBehaviour
{
    void OnGUI()
    {
        GUI.Label(
            new Rect(10, 10, 600, 60),
            $"ARSession.state = {ARSession.state}"
        );

    }
    void Update()
    {
            Debug.Log($"[AR DEBUG] ARSession.state = {ARSession.state}");
    }
}
