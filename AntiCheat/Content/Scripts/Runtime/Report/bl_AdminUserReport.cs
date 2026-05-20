using UnityEngine;
using MFPS.Internal;
#if ULSP
using MFPS.ULogin;
#endif

namespace MFPS.Addon.AntiCheat
{
#if ULSP
    public class bl_AdminUserReport : bl_LoginProBase
#else
    public class bl_AdminUserReport : MonoBehaviour
#endif
    {
        public UIListHandler listHandler;
        public bl_AdminUserReportsMeta reportMetaWindow;
        public GameObject[] windows;

        public bool KeepWindowOpen
        {
            get;
            set;
        } = false;

#if ULSP
        private UserReportsList reportList;
        private UserReportMetaList reportMetaList;
        private bool dataFetched = false;

        /// <summary>
        /// 
        /// </summary>
        private void OnEnable()
        {
            if (!KeepWindowOpen) SetActiveWindow(0);
            else KeepWindowOpen = false;

            if (!dataFetched) FetchData();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        public void SetActiveWindow(int index)
        {
            foreach (var item in windows)
            {
                item.SetActive(false);
            }
            windows[index].SetActive(true);
        }

        /// <summary>
        /// 
        /// </summary>
        public void FetchData(int page = 0)
        {
            var wf = CreateForm(true, false);
            wf.AddField("type", 3);
            wf.AddField("submitter_id", bl_AntiCheatSettings.Instance.adminResultsPerPage);
            wf.AddField("report_type", page);
            wf.AddField("hash", bl_DataBaseUtils.CreateSecretHash(""));

            bl_AdminWindowManager.SetLoading(true);

            WebRequest.POST($"{ULoginSettings.PhpHostPath}bl_UserReport.php", wf, (result) =>
            {
                bl_AdminWindowManager.SetLoading(false);
                if (result.isError)
                {
                    result.PrintError();
                    return;
                }

                if(result.HTTPCode == 200)
                {
                    if (string.IsNullOrEmpty(result.RawText))
                    {
                        // No reports
                        listHandler.Prefab.SetActive(false);
                        return;
                    }

                    reportList = result.FromJson<UserReportsList>(ULoginResult.JsonConversion.AddRoot, "reports");
                    if(reportList != null)
                    {
                        InstanceReports();
                        dataFetched = true;
                    }
                    else
                    {
                        Debug.LogWarning($"Unexpected response: {result.RawText}");
                    }
                }
                else if(result.HTTPCode == 204)
                {
                    // No reports
                    bl_AdminWindowManager.Log("No users reported.");
                    listHandler.Clear();
                    listHandler.Prefab.SetActive(false);
                }
                else
                {
                    Debug.LogWarning(result.RawText);
                    result.Print(true);
                }
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userID"></param>
        public void ViewUserReports(UserReportModel report)
        {
            var wf = CreateForm(false, false);
            wf.AddField("type", 4);
            wf.AddField("reported_id", report.user_id);
            wf.AddField("hash", bl_DataBaseUtils.CreateSecretHash(""));

            bl_AdminWindowManager.SetLoading(true);

            WebRequest.POST($"{ULoginSettings.PhpHostPath}bl_UserReport.php", wf, (result) =>
            {
                bl_AdminWindowManager.SetLoading(false);
                if (result.isError)
                {
                    result.PrintError();
                    return;
                }

                if (result.HTTPCode == 200)
                {
                    reportMetaList = result.FromJson<UserReportMetaList>(ULoginResult.JsonConversion.AddRoot, "reports");
                    if (reportMetaList != null)
                    {
                        reportMetaWindow.ViewReport(reportMetaList, report);
                        SetActiveWindow(1);
                    }
                    else
                    {
                        Debug.LogWarning($"Unexpected response: {result.RawText}");
                    }
                }
                else if (result.HTTPCode == 204)
                {
                    // No reports
                    Debug.LogWarning(result.RawText);
                }
                else
                {
                    Debug.LogWarning(result.RawText);
                    result.Print(true);
                }
            });
        }


        /// <summary>
        /// 
        /// </summary>
        public void InstanceReports()
        {
            if (reportList == null) return;

            listHandler.Clear();

            for (int i = 0; i < reportList.reports.Count; i++)
            {
                var ui = listHandler.InstatiateAndGet<bl_UserReportBinding>();
                ui.Setup(reportList.reports[i]);
            }
        }
#endif

        private static bl_AdminUserReport _instance;
        public static bl_AdminUserReport Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<bl_AdminUserReport>();
                }
                return _instance;
            }
        }
    }
}