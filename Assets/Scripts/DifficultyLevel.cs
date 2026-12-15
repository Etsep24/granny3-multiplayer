using UnityEngine;
#if UNITY_EDITOR
using UnityEngine.SceneManagement;
#endif

public static class DifficultyLevel
{
    public const int Easy = 0;
    public const int Normal = 1;
    public const int Hard = 2;
    public const int Extreme = 3;
    public const int Impossible = 4;

    private static int? _sessionOverride;

    public static int Current => _sessionOverride ?? Mathf.Clamp(PlayerPrefs.GetInt(GameSettingsKeys.Difficulty, Normal), Easy, Impossible);

    public static int Rules => Current;

    public static bool IsSlientlo => false;

    public static float SpeedScale => 1f;

    public static float WalkSpeedScale => 1f;

    public static float DoorSpeedScale => 1f;

    public static float SlientloShootScale => 1f;

    public static void MarkStartedFromMenu()
    {
        _sessionOverride = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSessionState()
    {
        _sessionOverride = null;
    }

#if UNITY_EDITOR
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplyEditorDirectPlayDefault()
    {
        if (SceneManager.GetActiveScene().name == "Scene")
            _sessionOverride = Normal;
    }
#endif
}
