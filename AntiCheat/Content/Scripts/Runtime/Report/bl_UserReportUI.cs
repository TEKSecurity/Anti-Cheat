using MFPS.Internal;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MFPS.Addon.AntiCheat
{
    public class bl_UserReportUI : MonoBehaviour
    {
        public UIListHandler listHandler;
        [SerializeField] private GameObject loadingUI = null;

        private List<int> reportedPlayers = new List<int>();

        /// <summary>
        /// 
        /// </summary>
        private void Awake()
        {
            loadingUI.SetActive(false);
            InstanceButtons();
        }

        /// <summary>
        /// 
        /// </summary>
        public void InstanceButtons()
        {
            var options = bl_AntiCheatSettings.Instance.reportOptions;
            for (int i = 0; i < options.Length; i++)
            {
                var btn = listHandler.InstatiateAndGet<Button>();
                var text = btn.GetComponentInChildren<TextMeshProUGUI>();
                if (text != null)
                {
                    text.text = options[i];
                }
                int id = i;
                btn.onClick.AddListener(() => { OnOptionClicked(id); });
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        public void OnOptionClicked(int id)
        {
            var player = bl_ScoreboardPopUpMenuBase.TargetPlayer;
            if (player == null)
            {
                SetActive(false);
                return;
            }

            if (!bl_AntiCheatSettings.Instance.allowMultipleReports)
            {
                if (reportedPlayers.Contains(player.ActorNumber))
                {
                    SetActive(false);
                    return;
                }
            }

            loadingUI.SetActive(true);
            bl_UserReport.Get().ReportSelectedPlayer(id, (Result) =>
            {           
                if (!reportedPlayers.Contains(player.ActorNumber))
                {
                    reportedPlayers.Add(player.ActorNumber);
                }

                loadingUI.SetActive(false);
                SetActive(false);
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="active"></param>
        public void SetActive(bool active)
        {
            gameObject.SetActive(active);
        }
    }
}