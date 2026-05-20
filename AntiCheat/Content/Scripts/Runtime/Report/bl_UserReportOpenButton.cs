using UnityEngine;

namespace MFPS.Addon.AntiCheat
{
    public class bl_UserReportOpenButton : MonoBehaviour
    {
        public void AdminPanelClick()
        {
#if ULSP
            ULogin.bl_AdminWindowManager.Instance.OpenWindow("reports");
#endif

        }
    }
}