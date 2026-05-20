using MFPS.Internal;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
#if ULSP
using MFPS.ULogin;
#endif

namespace MFPS.Addon.AntiCheat
{
#if ULSP
    public class bl_AdminUserReportsMeta : bl_LoginProBase
#else
    public class bl_AdminUserReportsMeta : MonoBehaviour
#endif
    {
        public class CauseData
        {
            public string Name;
            public int Count;
            public bl_UserReportBinding Binding;
        }

        public UIListHandler listHandler;
        public Text userNameText;

        private UserData user;
        private Dictionary<int, CauseData> causes;
        private UserReportModel currentUserReport;
        private bool bussy = false;

        /// <summary>
        /// 
        /// </summary>
        public void PrepareCauses()
        {
            if (causes != null)
            {
                foreach (var item in causes)
                {
                    item.Value.Count = 0;
                    item.Value.Binding.SetTitleAndValue(item.Value.Name, "0");
                }
                return;
            }

            causes = new Dictionary<int, CauseData>();

            var options = bl_AntiCheatSettings.Instance.reportOptions;
            for (int i = 0; i < options.Length; i++)
            {
                var ui = listHandler.InstatiateAndGet<bl_UserReportBinding>();
                ui.SetTitleAndValue(options[i], "0");
                causes.Add(i, new CauseData()
                {
                    Name = options[i],
                    Count = 0,
                    Binding = ui
                });
            }
        }

#if ULSP
        /// <summary>
        /// 
        /// </summary>
        public void ViewAccount()
        {
            if (bussy) return;

            var wf = CreateForm(false, false);
            wf.AddField("type", 6);
            wf.AddField("submitter_id", currentUserReport.user_id);
            wf.AddField("hash", bl_DataBaseUtils.CreateSecretHash(""));

            bl_AdminWindowManager.SetLoading(true);
            bussy = true;

            WebRequest.POST($"{ULoginSettings.PhpHostPath}bl_UserReport.php", wf, (result) =>
            {
                bussy = false;
                if (result.isError)
                {
                    result.PrintError();
                    bl_AdminWindowManager.SetLoading(false);
                    return;
                }

                if (result.HTTPCode == 200)
                {
                    result.Print();
                    user = result.FromJson<UserData>(ULoginResult.JsonConversion.RemoveArray);
                    if(user != null)
                    {
                        var loginUser = new LoginUserInfo();
                        loginUser.ID = user.id;
                        loginUser.LoginName = user.name;
                        loginUser.NickName = user.nick;
                        loginUser.IP = user.ip;
                        loginUser.Kills = user.kills;
                        loginUser.Deaths = user.deaths;
                        loginUser.Score = user.score;
                        loginUser.Role = user.status;
                        loginUser.SetUserDate(user.user_date);
                        loginUser.Coins = LoginUserInfo.ParseCoins(user.coins);

                        bl_AdminUserReport.Instance.KeepWindowOpen = true;
                        bl_AdminWindowManager.Instance.OpenWindow("users");
                        bl_AdminUserPanel.Instance.ShowUserInfo(loginUser);

                    }
                    else
                    {
                        result.Print(true);
                    }
                }
                else if(result.HTTPCode == 204)
                {
                    bl_AdminWindowManager.Log($"Couldn't find user {currentUserReport.user_id} in database!");
                }
                else
                {
                    result.Print(true);
                }

                bl_AdminWindowManager.SetLoading(false);
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="report"></param>
        public void ViewReport(UserReportMetaList reports, UserReportModel userReport)
        {
            currentUserReport = userReport;
            PrepareCauses();
            userNameText.text = $"{userReport.user_nick} REPORTS";

            for (int i = 0; i < reports.reports.Count; i++)
            {
                var report = reports.reports[i];
                if (!causes.ContainsKey(report.report_type))
                {
                    Debug.LogWarning($"The report option {report.report_type} is not available anymore.");
                    continue;
                }

                var ca = causes[report.report_type];
                ca.Count++;
                ca.Binding.SetTitleAndValue(ca.Name, ca.Count.ToString());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public void IntentBan()
        {
            bl_AdminWindowManager.ShowConfirmationInputWindow("BAN REASON", (input) =>
            {
                BanUser(input);
            });
        }

        /// <summary>
        /// 
        /// </summary>
        public void BanUser(string reason)
        {
            bl_AdminWindowManager.SetLoading(true);
            bl_AdminWindowManager.ShowConfirmationWindow($"Ban {currentUserReport.user_nick}?", () =>
            {
                WWWForm wf = CreateForm(false, true);
                wf.AddSecureField("name", currentUserReport.user_nick);
                wf.AddSecureField("userId", currentUserReport.user_id);
                wf.AddSecureField("data", reason);
                wf.AddSecureField("ip", "");
                var author = (!bl_DataBase.IsUserLogged || string.IsNullOrEmpty((string)bl_DataBase.Instance.LocalUser.NickName))
                ? "Admin" : (string)bl_DataBase.Instance.LocalUser.NickName;
                wf.AddSecureField("author", author);
                wf.AddSecureField("type", DBCommands.ADMIN_BAN);
                wf.AddSecureField("hash", bl_DataBaseUtils.CreateSecretHash(currentUserReport.user_nick));
                wf.AddSecureField("deviceId", "");

                var url = GetURL(bl_LoginProDataBase.URLType.Admin);
                WebRequest.POST(url, wf, (result) =>
                {
                    if (result.isError)
                    {
                        result.PrintError();
                        bl_AdminWindowManager.SetLoading(false);
                        return;
                    }

                    if (result.resultState == ULoginResult.Status.Success)
                    {
                        bl_AdminWindowManager.Log("Player banned");
                        RemoveReportsFor(currentUserReport.user_id);
                    }
                    else
                    {
                        bl_AdminWindowManager.SetLoading(false);
                        result.Print(true);
                    }
                });
            });
        }

        /// <summary>
        /// 
        /// </summary>
        public void IntentCleanReports()
        {
            bl_AdminWindowManager.ShowConfirmationWindow("Clean player reports?", () =>
            {
                RemoveReportsFor(currentUserReport.user_id);
            });
        }

        /// <summary>
        /// 
        /// </summary>
        public void RemoveReportsFor(int userID)
        {
            var wf = CreateForm(false, false);
            wf.AddField("type", 5);
            wf.AddField("reported_id", userID);
            wf.AddField("hash", bl_DataBaseUtils.CreateSecretHash(""));

            bl_AdminWindowManager.SetLoading(true);
            WebRequest.POST($"{ULoginSettings.PhpHostPath}bl_UserReport.php", wf, (result) =>
            {
                if (result.isError)
                {
                    result.PrintError();
                    bl_AdminWindowManager.SetLoading(false);
                    return;
                }

                if (result.HTTPCode == 200)
                {
                    Debug.Log("User reports deleted");
                    bl_AdminUserReport.Instance.SetActiveWindow(0);
                    bl_AdminUserReport.Instance.FetchData();
                }
                else
                {
                    result.Print(true);
                }

                bl_AdminWindowManager.SetLoading(false);
            });
        }
#endif
    }
}