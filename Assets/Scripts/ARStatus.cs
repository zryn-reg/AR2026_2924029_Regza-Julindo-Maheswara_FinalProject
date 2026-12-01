using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARStatus : MonoBehaviour
{
    void OnGUI()
    {
        GUI.skin.label.fontSize = 48;
        GUI.Label(new Rect(20, 40, 1000, 200), "AR: " + ARSession.state);
    }
}