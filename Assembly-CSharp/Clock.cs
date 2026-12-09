using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Clock : MonoBehaviour
{
	private GameController gc;

	public Text clockText;

	public float timeLeft;

	public string prevMinutes;

	public string prevSeconds;

	public bool flashing;

	public bool reachedZero;

	public bool countingDown;

	public CanvasGroup canvasGroup;

	public Agent serverAgent;

	private Transform tr;

	public bool startFindServerAgent;

	public bool clockFlashing;

	private void Start()
	{
		this.gc = GameController.gameController;
		this.clockText = base.transform.GetChild(0).GetComponent<Text>();
		this.canvasGroup = base.GetComponent<CanvasGroup>();
		this.tr = base.transform;
	}

	private IEnumerator FindServerAgent()
	{
		this.startFindServerAgent = true;
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		do
		{
			if (!this.gc.serverPlayer)
			{
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (this.gc.playerAgentList[i].playerColor == 1)
					{
						this.serverAgent = this.gc.playerAgentList[i];
						break;
					}
				}
			}
			yield return null;
		}
		while (this.serverAgent == null);
		this.startFindServerAgent = false;
		yield break;
	}

	public void StartClock()
	{
		if (this.gc.levelEditing)
		{
			base.gameObject.SetActive(false);
		}
		if (this.serverAgent == null && !this.gc.serverPlayer)
		{
			base.StartCoroutine(this.FindServerAgent());
		}
		if (this.gc.levelFeeling == "HarmAtIntervals")
		{
			this.timeLeft = 20.999f;
			this.countingDown = false;
			this.clockText.text = string.Empty;
		}
		else if (this.gc.levelFeeling == "FindBombs")
		{
			this.timeLeft = 179.999f;
			this.countingDown = false;
			this.clockText.text = string.Empty;
		}
		else if (this.gc.challenges.Contains("TimeLimit") && this.gc.levelType == "Normal")
		{
			int num = 0;
			for (int i = 0; i < this.gc.quests.unchangingQuestList.Count; i++)
			{
				if (!this.gc.quests.unchangingQuestList[i].hasQuestGiver)
				{
					num++;
				}
			}
			this.timeLeft = (float)(135 + num * 45);
			this.countingDown = true;
		}
		else if (this.gc.challenges.Contains("TimeLimit2") && this.gc.levelType == "Normal")
		{
			int num2 = 0;
			for (int j = 0; j < this.gc.quests.unchangingQuestList.Count; j++)
			{
				if (!this.gc.quests.unchangingQuestList[j].hasQuestGiver)
				{
					num2++;
				}
			}
			this.timeLeft = (float)(45 + num2 * 45);
			this.countingDown = true;
		}
		else if (this.gc.challenges.Contains("TimeLimitQuestsGiveMoreTime") && this.gc.levelType == "Normal")
		{
			this.timeLeft = 90f;
			this.countingDown = true;
		}
		else
		{
			base.gameObject.SetActive(false);
		}
	}

	public void StopClock()
	{
		this.gc.playerAgent.objectMult.StopClock();
		this.countingDown = false;
		base.gameObject.SetActive(false);
	}

	public IEnumerator clockFlash()
	{
		this.clockFlashing = true;
		this.clockText.color = Color.white;
		int prevSecondsInt = int.Parse(this.prevSeconds);
		if (this.gc.levelFeeling == "HarmAtIntervals" && prevSecondsInt < 5 && prevSecondsInt > 1)
		{
			this.gc.audioHandler.Play(this.gc.playerAgent, "Countdown");
		}
		else if (this.gc.levelFeeling == "FindBombs" && prevSecondsInt == 2)
		{
			this.gc.audioHandler.Play(this.gc.playerAgent, "CountdownEnd");
		}
		else if (this.gc.levelFeeling == "FindBombs" && prevSecondsInt < 22 && prevSecondsInt > 1)
		{
			this.gc.audioHandler.Play(this.gc.playerAgent, "Countdown");
		}
		else if ((this.gc.levelFeeling == "FindBombs" || this.gc.challenges.Contains("TimeLimit") || this.gc.challenges.Contains("TimeLimit2") || this.gc.challenges.Contains("TimeLimitQuestsGiveMoreTime")) && prevSecondsInt == 1)
		{
			this.gc.audioHandler.Play(this.gc.playerAgent, "CountdownEnd");
		}
		else if (this.gc.challenges.Contains("TimeLimit") && this.gc.levelType == "Normal" && prevSecondsInt < 22 && prevSecondsInt > 1)
		{
			this.gc.audioHandler.Play(this.gc.playerAgent, "Countdown");
		}
		else if (this.gc.challenges.Contains("TimeLimit2") && this.gc.levelType == "Normal" && prevSecondsInt < 22 && prevSecondsInt > 1)
		{
			this.gc.audioHandler.Play(this.gc.playerAgent, "Countdown");
		}
		else if (this.gc.challenges.Contains("TimeLimitQuestsGiveMoreTime") && this.gc.levelType == "Normal" && prevSecondsInt < 22 && prevSecondsInt > 1)
		{
			this.gc.audioHandler.Play(this.gc.playerAgent, "Countdown");
		}
		if (this.gc.levelFeeling == "FindBombs" && prevSecondsInt == 2)
		{
			this.gc.audioHandler.Play(this.gc.playerAgent, "ExplodeGiant");
		}
		yield return null;
		yield return null;
		if (int.Parse(this.prevSeconds) < 32)
		{
			this.clockText.color = Color.red;
		}
		this.clockFlashing = false;
		yield break;
	}

	public void AddMoreTime(int numSeconds, bool showStatusText, Agent myAgent)
	{
		if (this.timeLeft > 0f)
		{
			this.timeLeft += (float)numSeconds;
			this.clockFlashing = false;
			this.clockText.color = Color.white;
			this.ChangeClockTime();
			if (showStatusText)
			{
				base.StartCoroutine(this.AddMoreTimeStatusText(numSeconds));
			}
		}
	}

	private IEnumerator AddMoreTimeStatusText(int numSeconds)
	{
		yield return new WaitForSeconds(0.3f);
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			this.gc.spawnerMain.SpawnStatusText(this.gc.playerAgentList[i], "SkillPointsUp", numSeconds.ToString(), "AddMoreTime", string.Empty);
		}
		yield break;
	}

	public void ChangeClockTime()
	{
		string text = Mathf.Floor(this.timeLeft / 60f).ToString("0");
		string text2 = Mathf.Floor(this.timeLeft % 60f).ToString("00");
		if (this.prevMinutes == "0" && int.Parse(this.prevSeconds) < 32 && this.prevSeconds != text2)
		{
			base.StartCoroutine(this.clockFlash());
		}
		else if (int.Parse(text2) >= 31 || int.Parse(text) > 0)
		{
			this.clockText.color = Color.white;
		}
		if (int.Parse(text2) <= 30 && int.Parse(text) <= 0)
		{
			this.clockText.rectTransform.localScale = new Vector3(0.75f, 0.75f, 1f);
		}
		else
		{
			this.clockText.rectTransform.localScale = new Vector3(0.5f, 0.5f, 1f);
		}
		this.prevMinutes = text;
		this.prevSeconds = text2;
		if (this.clockText.text != string.Empty)
		{
			this.clockText.text = text + ":" + text2;
		}
		else
		{
			this.clockText.text = text + ":" + Mathf.Floor(this.timeLeft % 60f);
			if (!this.clockFlashing)
			{
				base.StartCoroutine(this.clockFlash());
			}
		}
	}

	private void Update()
	{
		if (this.countingDown)
		{
			if (!this.gc.serverPlayer)
			{
				if (!(this.serverAgent != null))
				{
					this.clockText.text = string.Empty;
					return;
				}
				this.timeLeft = (float)this.serverAgent.oma.clockTime;
			}
			string text = Mathf.Floor(this.timeLeft / 60f).ToString("0");
			string text2 = Mathf.Floor(this.timeLeft % 60f).ToString("00");
			this.ChangeClockTime();
			if (this.gc.serverPlayer)
			{
				this.gc.playerAgent.oma.clockTime = (int)this.timeLeft;
			}
			bool flag = true;
			if (this.gc.levelFeeling != "FindBombs" && this.gc.levelFeeling != "HarmAtIntervals" && this.gc.serverPlayer)
			{
				int num = 0;
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (this.gc.playerAgentList[i].stopTime)
					{
						num++;
					}
				}
				if (num == this.gc.playerAgentList.Count)
				{
					flag = false;
				}
			}
			if (flag && !this.reachedZero && this.gc.serverPlayer)
			{
				this.timeLeft -= Time.deltaTime;
			}
			if (text == "0" && text2 == "00" && !this.reachedZero && this.gc.serverPlayer)
			{
				if (this.gc.levelFeeling == "HarmAtIntervals")
				{
					this.gc.levelFeelingsScript.HarmAtInterval();
					this.timeLeft = 20.999f;
					this.clockText.text = text + ":" + 20;
					this.gc.playerAgent.oma.clockTime = (int)this.timeLeft;
				}
				else if (this.gc.levelFeeling == "FindBombs")
				{
					this.timeLeft = 0f;
					this.reachedZero = true;
					this.gc.levelFeelingsScript.FindBombsExplode();
				}
				else if (this.gc.challenges.Contains("TimeLimit") || this.gc.challenges.Contains("TimeLimit2") || this.gc.challenges.Contains("TimeLimitQuestsGiveMoreTime"))
				{
					this.timeLeft = 0f;
					this.reachedZero = true;
					if (!this.gc.timer.reachedTimeLimit)
					{
						this.gc.playerAgent.Suicide();
						this.gc.playerAgent.deathMethod = "OutOfTime";
						this.gc.playerAgent.deathKiller = "Self";
						if (this.gc.coopMode || this.gc.fourPlayerMode)
						{
							for (int j = 0; j < this.gc.playerAgentList.Count; j++)
							{
								this.gc.playerAgentList[j].deathMethod = "OutOfTime";
								this.gc.playerAgentList[j].deathKiller = "Self";
							}
						}
					}
				}
			}
			float num2 = 0f;
			if ((this.gc.challenges.Contains("SpeedRun") || this.gc.challenges.Contains("SpeedRun2") || this.gc.sessionDataBig.timerOn) && !this.gc.playerControl.SomeoneOpenedQuestSheet())
			{
				num2 = -40f;
			}
			if (Time.timeScale > 0f)
			{
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					if (this.gc.mainGUI.openedMinimap && (!this.gc.fourPlayerMode || !this.gc.splitScreen) && !this.gc.sessionDataBig.threePlayer)
					{
						if (this.gc.splitScreen)
						{
							if (num2 != 0f)
							{
								num2 -= 20f;
							}
							this.tr.localPosition = Vector3.Lerp(this.tr.localPosition, new Vector3(0f, 220f + num2, this.tr.localPosition.z), 0.2f * Time.deltaTime * 60f * (1f / Time.timeScale));
						}
						else
						{
							this.tr.localPosition = Vector3.Lerp(this.tr.localPosition, new Vector3(228f, 464f + num2, this.tr.localPosition.z), 0.2f * Time.deltaTime * 60f * (1f / Time.timeScale));
						}
					}
					else
					{
						this.tr.localPosition = Vector3.Lerp(this.tr.localPosition, new Vector3(0f, 464f + num2, this.tr.localPosition.z), 0.2f * Time.deltaTime * 60f * (1f / Time.timeScale));
					}
				}
				else
				{
					this.tr.localPosition = new Vector3(0f, 464f + num2, this.tr.localPosition.z);
				}
			}
		}
	}
}
