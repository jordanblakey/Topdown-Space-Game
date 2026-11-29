using UnityEngine;

public class FrameRateManager : MonoBehaviour
{
    [SerializeField] private int targetFps = 60;

    void Awake()
    {
#if UNITY_EDITOR
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = targetFps;
#endif
    }
}