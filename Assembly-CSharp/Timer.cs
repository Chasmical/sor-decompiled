using System;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
	private GameController gc;

	public Text myText;

	private void Start()
	{
		this.gc = GameController.gameController;
		this.myText = base.GetComponent<Text>();
	}

	public void UpdateTimer()
	{
		if (this.gc.sessionDataBig.timerOn && this.gc.levelType == "Normal" && !this.gc.menuGUI.titleScreen && !this.gc.levelTransitioning && !this.gc.finishedLevel && this.gc.loadCompleteReally)
		{
			float num = this.gc.stats.timeTaken[1] + this.gc.sessionData.endStats[1].timeTaken;
			int num2 = (int)((num - Mathf.Floor(num)) * 100f);
			int num3 = (int)(num % 60f);
			num /= 60f;
			int num4 = (int)(num % 60f);
			num /= 60f;
			int num5 = (int)(num % 24f);
			num /= 24f;
			string text = num5.ToString("00");
			string text2 = num4.ToString("00");
			string text3 = num3.ToString("00");
			string text4 = num2.ToString("00");
			this.myText.text = string.Concat(new string[] { text, ":", text2, ":", text3, ":", text4 });
		}
	}
}
