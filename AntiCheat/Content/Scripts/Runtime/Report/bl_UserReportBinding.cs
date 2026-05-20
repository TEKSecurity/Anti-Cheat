using UnityEngine;
using UnityEngine.UI;

namespace MFPS.Addon.AntiCheat
{
    public class bl_UserReportBinding : MonoBehaviour
    {
        public Text userNameText;
        public Text reportsCountText;

        private UserReportModel m_report;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="report"></param>
        public void Setup(UserReportModel report)
        {
            m_report = report;
            userNameText.text = report.user_nick;
            reportsCountText.text = report.reports.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="title"></param>
        /// <param name="value"></param>
        public void SetTitleAndValue(string title, string value)
        {
            userNameText.text = title;
            reportsCountText.text = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public void View()
        {
#if ULSP
            bl_AdminUserReport.Instance.ViewUserReports(m_report);
#endif
        }
    }
}