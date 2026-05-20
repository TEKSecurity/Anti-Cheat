using UnityEngine;
#if ULSP
using MFPS.ULogin;
#endif
#if ACTK_IS_HERE
using CodeStage.AntiCheat.Detectors;
#endif

namespace MFPS.Addon.AntiCheat
{
    public class bl_AntiCheatWatcher : MonoBehaviour
    {
#if ACTK_IS_HERE

#if ULSP
        private bl_ULoginWebRequest _webRequest;
        public bl_ULoginWebRequest WebRequest { get { if (_webRequest == null) { _webRequest = new bl_ULoginWebRequest(this); } return _webRequest; } }
#endif

        /// <summary>
        /// 
        /// </summary>
        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// 
        /// </summary>
        private void OnEnable()
        {
            ObscuredCheatingDetector.StartDetection(OnObscureDetected);
            if (bl_AntiCheatSettings.Instance.detectCodeInjection)
            {
#if !UNITY_EDITOR
                InjectionDetector.StartDetection(OnInjectionDetected);
#endif
            }
            SpeedHackDetector.StartDetection(OnSpeedHackDetected);
            if (bl_AntiCheatSettings.Instance.detectWallHack)
            {
                WallHackDetector.StartDetection(OnWallHackDetected, new Vector3(0, 500, 0));
                var whInstance = FindObjectOfType<WallHackDetector>();
                if (whInstance != null)
                {
                    whInstance.CheckRigidbody = false;
                    whInstance.CheckController = true;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void OnDisable()
        {
            ObscuredCheatingDetector.StopDetection();
            ObscuredCheatingDetector.Dispose();
            SpeedHackDetector.StopDetection();
            SpeedHackDetector.Dispose();

            if (bl_AntiCheatSettings.Instance.detectCodeInjection)
            {
                InjectionDetector.StopDetection();
                InjectionDetector.Dispose();
            }
            if (bl_AntiCheatSettings.Instance.detectWallHack)
            {
                WallHackDetector.StopDetection();
                WallHackDetector.Dispose();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        internal void OnCheating(string cheatMethod)
        {
#if ULSP
            LoginUserInfo CurrentUser = null;
            if (bl_DataBase.IsUserLogged)
            {
                CurrentUser = bl_DataBase.LocalUserInstance;
            }
            else
            {
                if(bl_DataBase.Instance != null && bl_DataBase.Instance.isGuest)
                {
                    CurrentUser = new LoginUserInfo()
                    {
                        LoginName = "Guest Account",
                        NickName = "Guest Account",
                        IP = bl_DataBase.Instance.SessionIP,
                        ID = -1,
                    };
                }
            }

            if(CurrentUser == null)
            {
                Debug.LogWarning("Can't ban players when the player has not opened the Login scene.");
                return;
            }

            string banReason = string.Format(bl_AntiCheatSettings.Instance.banReasonMessage, cheatMethod);

            var wf = bl_DataBaseUtils.CreateWWWForm(false, true);
            wf.AddSecureField("name", CurrentUser.LoginName);
            wf.AddSecureField("userId", CurrentUser.ID);
            wf.AddSecureField("data", banReason);
            wf.AddSecureField("ip", CurrentUser.IP);
            wf.AddSecureField("author", bl_AntiCheatSettings.Instance.autoBanAuthorName);
            wf.AddSecureField("type", DBCommands.ADMIN_BAN);
            wf.AddSecureField("hash", bl_DataBaseUtils.CreateSecretHash(CurrentUser.LoginName));
            wf.AddSecureField("deviceId", bl_LoginProDataBase.UseDeviceId() ? bl_DataBaseUtils.DeviceIdentifier : "");

            var url = bl_LoginProDataBase.Instance.GetUrl(bl_LoginProDataBase.URLType.Admin);
            WebRequest.POST(url, wf, (result) =>
            {
                if (result.isError)
                {
                    result.PrintError();
                }
                else
                {
                    if (result.resultState == ULoginResult.Status.Success)
                    {
                        CurrentUser.Role = ULoginAccountRole.GetRoleRef("banned");
                    }
                    else
                    {
                        result.Print(true);
                    }
                }

                bl_UtilityHelper.LoadLevel(bl_AntiCheatSettings.Instance.OnBanLoadScene);
            });

#else
            // when not using ULogin simply close the game.
            Application.Quit();
#endif
        }

        /// <summary>
        /// 
        /// </summary>
        private void OnWallHackDetected()
        {
            OnCheating("Walk Hack");
        }

        /// <summary>
        /// 
        /// </summary>
        void OnObscureDetected()
        {
            OnCheating("Hacking");
        }

        /// <summary>
        /// 
        /// </summary>
        void OnInjectionDetected(string reason)
        {
            OnCheating(reason);
        }

        /// <summary>
        /// 
        /// </summary>
        void OnSpeedHackDetected()
        {
            OnCheating("Speed Hack");
        }
#endif
            }
}