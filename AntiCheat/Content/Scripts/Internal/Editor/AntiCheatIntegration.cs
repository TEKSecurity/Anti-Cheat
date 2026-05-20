using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using MFPSEditor;
using MFPSEditor.Addons;
using UnityEngine.Networking;
using MFPS.Addon.AntiCheat;
using System.Linq;
using UnityEngine.UI;

public class AntiCheatIntegration : AddonIntegrationWizard
{
    private const string ADDON_NAME = "Anti-Cheat And Reporting";
    private const string ADDON_KEY = "ACTK_IS_HERE";

    public int netResponseID = 0;
    public bool netAvailable = true;

    /// <summary>
    /// 
    /// </summary>
    public override void OnEnable()
    {
        base.OnEnable();
        addonName = ADDON_NAME;
        addonKey = ADDON_KEY;
        allSteps = 3;

        if (!MFPSAddonsData.Instance.Addons.Exists(x => x.KeyName == addonKey))
        {
            var aInfo = new MFPSAddonsInfo();
            aInfo.NiceName = ADDON_NAME;
            aInfo.KeyName = addonKey;
            aInfo.FolderName = "AntiCheat";
            aInfo.MinVersion = "1.9.2";
            MFPSAddonsData.Instance.Addons.Add(aInfo);
            EditorUtility.SetDirty(MFPSAddonsData.Instance);
        }

        MFPSAddonsInfo addonInfo = MFPSAddonsData.Instance.Addons.Find(x => x.KeyName == addonKey);
        Dictionary<string, string> info = new Dictionary<string, string>();
        if (addonInfo != null) { info = addonInfo.GetInfoInDictionary(); }
        Initializate(info);

    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="stepID"></param>
    public override void DrawWindow(int stepID)
    {
        if (stepID == 1)
        {
            DrawText("<b>Enable Anti-Cheat</b>\n \n<color=#BCBCBCFF><size=11>First, you have to enable the Anti-Cheat code integration, for it simply click in the button below and then continue with the next step.</size></color>");
            GUILayout.Space(10);

#if ACTK_IS_HERE
            DrawText("<i><color=#2BCC3AFF>Anti-Cheat is already enabled!\nContinue with the next step.</color></i>");
            GUILayout.Space(10);
            using (new TutorialWizard.CenteredScope())
            {
                if (DrawButton("Next"))
                {
                    NextStep();
                }
            }
#else
            using (new TutorialWizard.CenteredScope())
            {
                if (DrawButton("Enable Anti-Cheat"))
                {
                    MFPSEditor.EditorUtils.SetEnabled("ACTK_IS_HERE", true);
                }
            }
#endif

        }
        else if (stepID == 2)
        {

            DrawText("Now you have to set up a few new tables in your database and upload a few new PHP scripts in the <b>same directory where you uploaded all the ULogin Pro PHP scripts</b>, this, of course, take for granted that you already have setup ULogin Pro and that you are already familiarized how to upload your PHP files if you haven't yet set up ULogin Pro then go to the ULogin Documentation and back here after you finish it.\n \nIf you are ready then upload the <b>bl_UserReport.php</b> and <b>report_tables.sql</b> scripts located in the folder: <i>Assets ➔ Addons ➔ AntiCheat ➔ Content ➔ Scripts ➔ Server➔*</i>, upload them in the same directory where you uploaded all the other PHP scripts of ULogin Pro in your server.\n \nOnce they are uploaded, click on the button below to automatically set up both tables:");
            GUILayout.Space(20);

#if ULSP
            GUI.enabled = netAvailable && netResponseID != 1;
            if (DrawButton("Setup Server"))
            {
                EditorCoroutines.StartBackgroundTask(DoNetRequest());
                IEnumerator DoNetRequest()
                {
                    netAvailable = false;
                    var wf = new WWWForm();
                    wf.AddField("type", 7);
                    wf.AddField("dbname", "report_tables.sql");

                    using (var w = UnityWebRequest.Post(bl_LoginProDataBase.Instance.GetUrl(bl_LoginProDataBase.URLType.Creator), wf))
                    {

                        w.SendWebRequest();
                        while (!w.isDone) yield return null;

                        netAvailable = true;
                        if (!bl_UtilityHelper.IsNetworkError(w))
                        {
                            if (w.responseCode == 202)
                            {
                                Debug.Log($"tables created!");
                                netResponseID = 1;
                            }
                            else if (w.responseCode == 204)
                            {
                                Debug.LogWarning($"You haven't uploaded the server scripts or you uploaded in the wrong directory, you have to upload then in: {bl_LoginProDataBase.Instance.PhpHostPath}");
                                netResponseID = 2;
                            }
                            else
                            {
                                Debug.LogWarning($"Unexpected response: {w.downloadHandler.text}");
                                netResponseID = 2;
                            }
                        }
                        else
                        {
                            Debug.LogError(w.error);
                            netResponseID = 3;
                        }
                        Repaint();
                    }
                }
            }
            GUI.enabled = true;
#else
            DrawText("ULogin Pro is not enabled.");
#endif
            GUILayout.Space(20);

            if (netResponseID == 1)
            {
                DrawText("Done here, click in the button below to go to the next step.");
                if (DrawButton("Next"))
                {
                    NextStep();
                }
            }
            else if (netResponseID == 2 || netResponseID == 3)
            {
                DrawText("<color=#EEAB33FF><i>Something went wrong, check the console for information about the request.</i></color>");
            }
        }
        else if (stepID == 3)
        {
            DrawText("<size=11><color=#C3C3C3FF>Finally, you have to run the auto-integration in the ULogin Pro <b>AdminPanel</b> scene, for it open the <b>AdminPanel</b> and click in the <b>Integrate</b> button below</color></size>");

            GUILayout.Space(20);

            EditorGUILayout.BeginHorizontal("box");
            EditorGUILayout.BeginVertical();
            {
                DrawText("<b><size=14>AdminPanel Integration</size></b>.");
                GUILayout.Space(10);
                DrawText("<color=#939393FF><size=10><i>Open the <b>AdminPanel</b> scene and then click on the <b>Integrate</b> button.</i></size></color>");
            }
            EditorGUILayout.EndVertical();

            EditorGUILayout.BeginVertical();
            {
                GUILayout.Space(10);
                if (DrawButton("Open AdminPanel"))
                {
                    OpenScene("Assets/Addons/ULoginSystemPro/Content/Scenes/AdminPanel.unity");
                }
#if ULSP
                GUI.enabled = MFPS.ULogin.bl_AdminWindowManager.Instance != null;
                if (DrawButton("Integrate"))
                {
                    IntegrateInAdminPanel();
                }
                GUI.enabled = true;

#else
                DrawText("<i>ULogin Pro is not present or is not enabled yet.</i>");
#endif
            }
            EditorGUILayout.EndVertical();
            EditorGUILayout.EndHorizontal();
            GUILayout.FlexibleSpace();
            DrawText("<color=#939393FF><size=9><i>If you see a <b>green log in the console</b> means that the integration succeed.\nOnce you run the integration you are all set!</i></size></color>");
        }
    }

    /// <summary>
    /// 
    /// </summary>
    private void IntegrateInAdminPanel()
    {
#if ULSP

        var adminManager = MFPS.ULogin.bl_AdminWindowManager.Instance;
        if (adminManager == null)
        {
            Debug.LogWarning($"The AdminPanel scene is not open yet, you have to open it to run the auto integration.");
            return;
        }

        int count = 0;

        if (adminManager.transform.GetComponentInChildren<bl_AdminUserReport>(true) == null)
        {
            var prefab = "Assets/Addons/AntiCheat/Content/Prefabs/UI/Reports (AdminPanel).prefab";
            var instance = InstancePrefab(prefab);
            instance.transform.SetParent(adminManager.transform, false);
            count++;
        }
        else count++;

        if (adminManager.transform.root.GetComponentInChildren<bl_UserReportOpenButton>(true) == null)
        {
            Transform parent = adminManager.windows.FirstOrDefault(x => x.OpenButton != null).OpenButton.transform.parent;

            var prefab = "Assets/Addons/AntiCheat/Content/Prefabs/UI/REPORTS (AP Button).prefab";
            var instance = InstancePrefab(prefab);
            instance.transform.SetParent(parent, false);
            instance.transform.SetSiblingIndex(instance.transform.parent.childCount - 2);
            count++;
        }
        else count++;

        int index = adminManager.windows.FindIndex(x => x.Name == "reports");
        if (index == -1)
        {
            var window = new MFPS.ULogin.bl_AdminWindowManager.MenuWindow();
            window.Name = "reports";
            window.Active = true;

            adminManager.windows.Add(window);
            index = adminManager.windows.Count - 1;
        }

        adminManager.windows[index].OpenButton = adminManager.transform.root.GetComponentInChildren<bl_UserReportOpenButton>(true).GetComponent<Button>();
        adminManager.windows[index].Window = adminManager.transform.GetComponentInChildren<bl_AdminUserReport>(true).gameObject;

        EditorUtility.SetDirty(adminManager);

        if (count >= 2)
        {
            ShowSuccessIntegrationLog(adminManager.windows[index].Window);
            Finish();
        }
        MarkSceneDirty();
#else
        Debug.LogWarning("ULogin Pro is not present or is not enabled yet.");
#endif
    }

    [MenuItem("MFPS/Addons/AntiCheat/Integrate")]
    private static void Integrate()
    {
        GetWindow<AntiCheatIntegration>();
    }
}