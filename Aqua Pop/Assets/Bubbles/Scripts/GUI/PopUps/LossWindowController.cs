using UnityEngine;
using UnityEngine.UI;

namespace Mkey
{
    public class LossWindowController : PopUpsController
    {
        public Text missionDescriptionText;

        #region temp vars
        private BubblesPlayer MPlayer { get { return BubblesPlayer.Instance; } }
        #endregion temp vars

        #region regular
        private void Start()
        {
           
        }
        #endregion regular

        public override void RefreshWindow()
        {
            string description = (MPlayer.LcSet) ? MPlayer.LcSet.levelMission.Description : "";
            missionDescriptionText.text = description;
            missionDescriptionText.enabled = !string.IsNullOrEmpty(description);
            base.RefreshWindow();
        }

        public void Cancel_Click()
        {
            CloseWindow();
            SceneLoader.Instance.LoadScene(0);
        }

        public void Retry_Click()
        {
            CloseWindow();
            SceneLoader.Instance.LoadScene(0);
        }

    }
}