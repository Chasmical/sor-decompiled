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

	public float timeTakenLevelSeconds;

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
			float num4 = num / 60f;
			int num5 = (int)(num4 % 60f);
			float num6 = num4 / 60f;
			int num7 = (int)(num6 % 24f);
			float num8 = num6 / 24f;
			string text = num7.ToString("00");
			string text2 = num5.ToString("00");
			string text3 = num3.ToString("00");
			string text4 = num2.ToString("00");
			float num9 = this.timeTakenLevel;
			int num10 = (int)((num9 - Mathf.Floor(num9)) * 100f);
			int num11 = (int)(num9 % 60f);
			float num12 = num9 / 60f;
			int num13 = (int)(num12 % 60f);
			float num14 = num12 / 60f;
			int num15 = (int)(num14 % 24f);
			float num16 = num14 / 24f;
			string text5 = num15.ToString("00");
			string text6 = num13.ToString("00");
			string text7 = num11.ToString("00");
			string text8 = num10.ToString("00");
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
			text11.text = string.Concat(new string[] { text11.text, "(", text, ":", text2, ":", text3, ":", text4, ")" });
			if (this.gc.mainGUI.openedCharacterSelect)
			{
				this.myText.text = "";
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
						return;
					}
					this.tr.localPosition = Vector3.Lerp(this.tr.localPosition, new Vector3(275f, 266f, this.tr.localPosition.z), 0.2f * Time.deltaTime * 60f * (1f / Time.timeScale));
					return;
				}
				else
				{
					this.tr.localPosition = Vector3.Lerp(this.tr.localPosition, new Vector3(0f, 266f, this.tr.localPosition.z), 0.2f * Time.deltaTime * 60f * (1f / Time.timeScale));
				}
			}
		}
	}
}
