using UnityEngine;
using UnityEngine.UI;

namespace Mkey
{
	public class ModeButton : MonoBehaviour
	{
        [SerializeField]
        private Button modeButton;
        [SerializeField]
        private Text modeText;

        #region temp vars
        private BubblesPlayer MPlayer { get { return BubblesPlayer.Instance; } }
        private GameConstructSet GCSet { get { return MPlayer.gcSet; } }
        #endregion temp vars


        #region regular

        private void Start()
		{
#if UNITY_EDITOR
            if (modeButton)
            {
                modeButton.gameObject.SetActive(true);
                if(modeText)  modeText.text = (GameBoard.GMode == GameMode.Edit) ? "To Play mode" : "To Edit mode";
                modeButton.onClick.AddListener(() =>
                {
                    if (GameBoard.GMode == GameMode.Edit)
                    {
                        GameBoard.GMode = GameMode.Play;
                        if (modeText) modeText.text = "To Play mode";
                    }
                    else
                    {
                        SimpleTween.ForceCancelAll();
                        GameBoard.GMode = GameMode.Edit;
                        if (modeText) modeText.text = "To Edit mode";
                    }
                    SceneLoader.Instance.ReLoadCurrentScene(false);
                });
            }
#else
           if (modeButton) modeButton.gameObject.SetActive(false); 
#endif
        }
        public void NextLevel()
        {
            if (!GCSet) return;
            int levelCount = GCSet.LevelCount;
            if (BubblesPlayer.CurrentLevel < levelCount - 1)
            {
                BubblesPlayer.CurrentLevel++;
                SceneLoader.Instance.ReLoadCurrentScene(false);
            }
        }

        public void PrevLevel()
        {
            if (!GCSet) return;
            if (BubblesPlayer.CurrentLevel > 0)
            {
                BubblesPlayer.CurrentLevel--;
                SceneLoader.Instance.ReLoadCurrentScene(false);
            }
        }

		#endregion regular
	}
}
