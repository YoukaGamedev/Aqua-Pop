using System.Collections;
using UnityEngine;
using UnityEngine.UI;
/*
  	19.02.2024 - 2.0
	31.08.2020 - 1.0
 */

namespace Mkey
{
	public class FPS : MonoBehaviour
	{
		[SerializeField]
		private Text fpsText;

		[SerializeField]
		private Text fpsMinMaxText;

		[SerializeField]
		private float resetTime = 5f;

		[SerializeField]
		private float delayMeasure = 5f;

		private float deltaTime;
		private float fpsMin = int.MaxValue;
		private float fpsMax = int.MinValue;
		private float resetTimer = 0;
		private bool startMeasure = false;

		#region regular

		IEnumerator Start()
		{
			if (delayMeasure > 0)
			{
				yield return new WaitForSecondsRealtime(delayMeasure);
			}
			startMeasure = true;
		}

		void Update()
		{
			if (!startMeasure) return;
			deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
			SetFPS();

			resetTimer += Time.deltaTime;
			if(resetTimer > resetTime)
            {
				ResetTimer();
			}

		}
        #endregion regular

        private void SetFPS()
		{
			if (!fpsText) return;
			float msec = deltaTime * 1000.0f;
			float fps = 1.0f / deltaTime;
			fpsText.text = string.Format("FPS: {0:00.} ({1:00.0} ms)", fps, msec);

			if (fpsMinMaxText)
            {
				if (fps < fpsMin) fpsMin = fps;
				if (fps > fpsMax) fpsMax = fps;
				fpsMinMaxText.text = string.Format("FPS min: {0:0.}; max: {1:0.}", fpsMin , fpsMax);
			}
		}

		public void ResetTimer()
        {
			resetTimer = 0;
			fpsMin = float.MaxValue;
			fpsMax = float.MinValue;
		}
	}
}