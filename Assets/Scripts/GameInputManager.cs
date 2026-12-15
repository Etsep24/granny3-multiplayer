using UnityEngine;

public class GameInputManager : MonoBehaviour
{
    public bool TouchedScreen;
    public static GameInputManager Instance;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    private void Update()
    {
        if (Input.touchCount > 0)
            TouchedScreen = true;
        else if (Input.anyKeyDown)
            TouchedScreen = false;
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }
}
