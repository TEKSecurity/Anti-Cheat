using UnityEngine;
using MFPS.Addon.AntiCheat;
using System;

public class bl_UserReport : MonoBehaviour
{
    [SerializeField] private bl_UserReportUI reportUI = null;

#if ULSP
    private bl_ULoginWebRequest _webRequest;
    public bl_ULoginWebRequest WebRequest { get { if (_webRequest == null) { _webRequest = new bl_ULoginWebRequest(this); } return _webRequest; } }
#endif

    public int OptionID
    {
        get;
        set;
    }

    private static bl_UserReport m_Instance = null;

    /// <summary>
    /// 
    /// </summary>
    private void OnEnable()
    {
        bl_ScoreboardPopUpMenuBase.onScoreboardMenuAction += OnPopUpOption;
    }

    /// <summary>
    /// 
    /// </summary>
    private void OnDisable()
    {
        bl_ScoreboardPopUpMenuBase.onScoreboardMenuAction -= OnPopUpOption;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="optionID"></param>
    void OnPopUpOption(int optionID)
    {
        if (optionID != OptionID) return;

        reportUI.SetActive(true);
    }

    /// <summary>
    /// 
    /// </summary>
    public void ReportSelectedPlayer(int optionID, Action<int> callback = null)
    {
        var player = bl_ScoreboardPopUpMenuBase.TargetPlayer;
        if(player == null)
        {
            Debug.LogWarning("There's no selected player to report.");
            callback?.Invoke(400);
            return;
        }

        ReportPlayer(player.NickName, optionID, callback);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="playerNick"></param>
    /// <param name="reportOption"></param>
    public void ReportPlayer(string playerNick, int reportOption, Action<int> callback = null)
    {
        SubmitReport(this, -1, playerNick, reportOption, callback);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="playerNick"></param>
    /// <param name="reportOption"></param>
    public static void SubmitReport(Component reference, int playerID, string playerNick, int reportOption, Action<int> callback = null)
    {
#if ULSP
        // only logged users can submit reports
        if (!bl_DataBase.IsUserLogged)
        {
            Debug.LogWarning("Only logged players can submit reports.");
            callback?.Invoke(400);
            return;
        }

        var wf = bl_DataBaseUtils.CreateWWWForm(false, false);
        wf.AddField("type", playerID >= 0 ? 1 : 2);
        wf.AddField("reported_id", playerID);
        wf.AddField("reported_nick", playerNick);
        wf.AddField("submitter_id", bl_DataBase.LocalUserInstance.ID);
        wf.AddField("report_type", reportOption);
        wf.AddField("hash", bl_DataBase.Instance.GetUserToken());

        var url = $"{bl_LoginProDataBase.Instance.PhpHostPath}bl_UserReport.php";
        Get().WebRequest.POST(url, wf, (result) =>
        {
            if (result.isError)
            {
                result.PrintError();
            }
            else
            {
                if (result.HTTPCode == 202)
                {
                    Debug.Log("Report submitted!");
                }
                else if (result.HTTPCode == 206)
                {
                    Debug.LogWarning("The Reported player doesn't have an account, playing as guest maybe?");
                }
                else
                {
                    Debug.LogWarning($"({result.HTTPCode}) {result.RawText}");
                    result.Print(true);
                }
            }
            callback?.Invoke(result.HTTPCode);
        });
#endif
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public static bl_UserReport Get()
    {
        if(m_Instance == null)
        {
            var go = Instantiate(bl_AntiCheatSettings.Instance.reportUI);
            m_Instance = go.GetComponent<bl_UserReport>();
        }
        return m_Instance;
    }
}