using MFPS.Addon.AntiCheat;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "AntiCheatSettings", menuName = "MFPS/Addons/AntiCheat/Settings")]
public class bl_AntiCheatSettings : ScriptableObject
{
    [Header("Anti-Cheat")]
    [LovattoToogle] public bool autoBanCheaters = true;
    [LovattoToogle] public bool detectWallHack = true;
    [LovattoToogle] public bool detectCodeInjection = true;
    public string autoBanAuthorName = "Anti Cheat";
    [TextArea(2, 5)] public string banReasonMessage = "You have been banned for using {0}";
    public string OnBanLoadScene = "Login";

    [Header("Reports")]
    [LovattoToogle] public bool allowUsersReports = true;
    [LovattoToogle, Tooltip("Allow multiple reports from the same player in the same match?")]
    public bool allowMultipleReports = false;
    public string[] reportOptions;
    public int adminResultsPerPage = 25;
    public GameObject reportUI = null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void InitAntiCheat()
    {
#if ACTK_IS_HERE
        if (FindObjectOfType<bl_AntiCheatWatcher>() == null)
        {
            var go = new GameObject("Anti-Cheat Watcher");
            go.AddComponent<bl_AntiCheatWatcher>();
        }
#endif
        SceneManager.activeSceneChanged -= OnSceneChanged;
        SceneManager.activeSceneChanged += OnSceneChanged;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="from"></param>
    /// <param name="to"></param>
    public static void OnSceneChanged(Scene from, Scene to)
    {
        if (Instance.allowUsersReports)
        {
            var gameUI = bl_UIReferences.Instance;
            if (gameUI != null)
            {
                var popUp = gameUI.GetComponentInChildren<bl_ScoreboardPopUpMenuBase>(true);
                if (popUp != null)
                {
                    int buttonID = popUp.AddButton("REPORT", new bl_ScoreboardPopUpMenuBase.MenuFilter());
                    bl_UserReport.Get().OptionID = buttonID;
                }
            }
        }
    }

    private static bl_AntiCheatSettings m_Data;
    public static bl_AntiCheatSettings Instance
    {
        get
        {
            if (m_Data == null)
            {
                m_Data = Resources.Load("AntiCheatSettings", typeof(bl_AntiCheatSettings)) as bl_AntiCheatSettings;
            }
            return m_Data;
        }
    }
}