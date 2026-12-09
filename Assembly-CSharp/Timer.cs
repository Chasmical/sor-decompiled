using System;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
	private GameController gc;

	public Transform tr;

	public Text myText;

	public bool myTimerOn;

	public bool speedRunDeath;

	public float timeTakenLevel;

	public bool reachedTimeLimit;

	private void Start()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.myText = base.GetComponent<Text>();
	}

	public void UpdateTimer()
	{
		if ((this.gc.sessionDataBig.timerOn || this.myTimerOn) && this.gc.levelType == "Normal" && !this.gc.menuGUI.titleScreen && !this.gc.levelTransitioning && !this.gc.finishedLevel && this.gc.loadCompleteReally && !this.gc.loadLevel.restartingGame && !this.gc.loadLevel.switchingLevel && !this.gc.levelEditing)
		{
			float num = this.gc.stats.timeTakenTotal + this.gc.sessionData.timeTakenTotal;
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
			float num6 = this.timeTakenLevel;
			int num7 = (int)((num6 - Mathf.Floor(num6)) * 100f);
			int num8 = (int)(num6 % 60f);
			num6 /= 60f;
			int num9 = (int)(num6 % 60f);
			num6 /= 60f;
			int num10 = (int)(num6 % 24f);
			num6 /= 24f;
			string text5 = num10.ToString("00");
			string text6 = num9.ToString("00");
			string text7 = num8.ToString("00");
			string text8 = num7.ToString("00");
			this.myText.text = string.Concat(new string[] { text5, ":", text6, ":", text7, ":", text8 });
			if (this.gc.playerControl.SomeoneOpenedQuestSheet())
			{
				Text text9 = this.myText;
				text9.text += " | ";
			}
			else
			{
				Text text10 = this.myText;
				text10.text += "\n";
			}
			Text text11 = this.myText;
			string text12 = text11.text;
			text11.text = string.Concat(new string[] { text12, "(", text, ":", text2, ":", text3, ":", text4, ")" });
			if (this.gc.mainGUI.openedCharacterSelect)
			{
				this.myText.text = string.Empty;
			}
			if (this.speedRunDeath && text6 == "04" && text7 == "00" && !this.reachedTimeLimit && this.gc.serverPlayer)
			{
				this.reachedTimeLimit = true;
				if (!this.gc.clock.reachedZero)
				{
					this.gc.playerAgent.Suicide();
					this.gc.playerAgent.deathMethod = "OutOfTime";
					this.gc.playerAgent.deathKiller = "Self";
					if (this.gc.coopMode || this.gc.fourPlayerMode)
					{
						for (int i = 0; i < this.gc.playerAgentList.Count; i++)
						{
							this.gc.playerAgentList[i].deathMethod = "OutOfTime";
							this.gc.playerAgentList[i].deathKiller = "Self";
						}
					}
				}
			}
			if ((this.gc.coopMode || this.gc.fourPlayerMode) && Time.timeScale > 0f)
			{
				if (this.gc.mainGUI.openedMinimap && (!this.gc.fourPlayerMode || !this.gc.splitScreen) && !this.gc.sessionDataBig.threePlayer)
				{
					if (this.gc.splitScreen)
					{
						this.tr.localPosition = Vector3.Lerp(this.tr.localPosition, new Vector3(0f, 0f, this.tr.localPosition.z), 0.2f * Time.deltaTime * 60f * (1f / Time.timeScale));
					}
					else
					{
						this.tr.localPosition = Vector3.Lerp(this.tr.localPosition, new Vector3(275f, 266f, this.tr.localPosition.z), 0.2f * Time.deltaTime * 60f * (1f / Time.timeScale));
					}
				}
				else
				{
					this.tr.localPosition = Vector3.Lerp(this.tr.localPosition, new Vector3(0f, 266f, this.tr.localPosition.z), 0.2f * Time.deltaTime * 60f * (1f / Time.timeScale));
				}
			}
		}
	}
}
