using System;
using System.Collections;
using System.Collections.Generic;
using TwitchChatter;
using UnityEngine;
using UnityEngine.UI;

public class TwitchFunctions : MonoBehaviour
{
	private GameController gc;

	public int[] voteCount;

	public float numOptions;

	public GameObject twitchVote;

	public Text twitchVoteText;

	public Text twitchCountText;

	public Image twitchBackground;

	public int timerCount;

	public List<string> voterList1 = new List<string>();

	public List<string> voterList2 = new List<string>();

	public List<string> voterList3 = new List<string>();

	public List<string> voterList4 = new List<string>();

	public bool justStartedNewVote;

	private bool justShowedWinner;

	private string createdPostMessage;

	private string voteText;

	private bool justPostedMessage;

	private void Start()
	{
		this.gc = GameController.gameController;
		this.twitchVote = GameObject.Find("TwitchVote").gameObject;
		this.twitchCountText = this.twitchVote.transform.Find("TwitchCountText").GetComponent<Text>();
		this.twitchVoteText = this.twitchVote.transform.Find("TwitchVoteText").GetComponent<Text>();
		this.twitchBackground = this.twitchVote.transform.Find("Image").GetComponent<Image>();
		if (TwitchChatClient.singleton != null && (this.gc.twitchMode || this.gc.sessionDataBig.twitchOn) && this.gc.debugMode)
		{
			TwitchChatClient.singleton.AddChatListener(new ChatMessageNotificationDelegate(this.OnChatMessage));
			TwitchChatClient.singleton.userName = "Madguy90";
			TwitchChatClient.singleton.JoinChannel("madguy90");
			TwitchChatClient.singleton.oAuthPassword = string.Empty;
		}
		this.voteCount = new int[20];
		this.numOptions = 0f;
		if ((this.gc.twitchMode || this.gc.sessionDataBig.twitchOn) && !this.gc.debugMode && this.gc.sessionDataBig.twitchName != null && this.gc.sessionDataBig.twitchName != string.Empty && this.gc.sessionDataBig.twitchChannel != null && this.gc.sessionDataBig.twitchChannel != string.Empty && this.gc.sessionDataBig.twitchOAuth != null && this.gc.sessionDataBig.twitchOAuth != string.Empty)
		{
			this.SignIn(this.gc.sessionDataBig.twitchName, this.gc.sessionDataBig.twitchChannel, this.gc.sessionDataBig.twitchOAuth);
		}
		this.twitchVote.SetActive(false);
		this.twitchVoteText.text = this.gc.nameDB.GetName("TwitchVote", "Interface");
	}

	public void SignIn(string myName, string myChannel, string myOAuth)
	{
		if (TwitchChatClient.singleton != null && (this.gc.twitchMode || this.gc.sessionDataBig.twitchOn))
		{
			TwitchChatClient.singleton.AddChatListener(new ChatMessageNotificationDelegate(this.OnChatMessage));
			TwitchChatClient.singleton.userName = myName;
			TwitchChatClient.singleton.oAuthPassword = myOAuth;
			TwitchChatClient.singleton.JoinChannel(myChannel);
		}
	}

	public void NewVote(float myOptions)
	{
		if (!this.justStartedNewVote)
		{
			this.numOptions = myOptions;
			if (this.gc.debugMode)
			{
				this.timerCount = 10;
			}
			else
			{
				this.timerCount = this.gc.sessionDataBig.twitchVoteDuration;
			}
			this.twitchVote.SetActive(true);
			this.twitchBackground.gameObject.SetActive(true);
			base.StartCoroutine(this.ChangeTimer2());
			this.voterList1.Clear();
			this.voterList2.Clear();
			this.voterList3.Clear();
			this.voterList4.Clear();
			this.justStartedNewVote = true;
			base.StartCoroutine(this.JustStartedNewVote());
		}
	}

	private IEnumerator JustStartedNewVote()
	{
		yield return new WaitForSeconds(0.1f);
		this.justStartedNewVote = false;
		yield break;
	}

	public IEnumerator ChangeTimer2()
	{
		float secondsTime = Time.unscaledTime;
		this.twitchCountText.text = string.Empty + this.timerCount;
		do
		{
			yield return null;
			if (Time.unscaledTime - secondsTime > 1f)
			{
				secondsTime += 1f;
				this.timerCount--;
				this.twitchCountText.text = string.Empty + this.timerCount;
			}
		}
		while (this.timerCount > 0);
		this.twitchCountText.text = string.Empty;
		if (this.gc.mainGUI.openedScrollingMenu)
		{
			this.gc.mainGUI.scrollingMenuScript.CountdownFinished();
		}
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			if (this.gc.playerAgent.mainGUI.openedScrollingMenuPersonal)
			{
				this.gc.playerAgent.mainGUI.scrollingMenuPersonalScript.CountdownFinished();
			}
			if (this.gc.playerAgent2.mainGUI.openedScrollingMenuPersonal)
			{
				this.gc.playerAgent2.mainGUI.scrollingMenuPersonalScript.CountdownFinished();
			}
			if (this.gc.fourPlayerMode)
			{
				if (this.gc.playerAgent3.mainGUI.openedScrollingMenuPersonal)
				{
					this.gc.playerAgent3.mainGUI.scrollingMenuPersonalScript.CountdownFinished();
				}
				if (!this.gc.sessionDataBig.threePlayer && this.gc.playerAgent4.mainGUI.openedScrollingMenuPersonal)
				{
					this.gc.playerAgent4.mainGUI.scrollingMenuPersonalScript.CountdownFinished();
				}
			}
		}
		yield break;
	}

	public void ShowWinner(string winnerName, string winnerType, int winnerPlayerNum)
	{
		if (!this.justShowedWinner)
		{
			this.twitchVoteText.text = this.gc.nameDB.GetName("Winner", "Interface") + "\n<color=yellow>" + this.gc.nameDB.GetName(winnerName, winnerType) + "</color>";
			this.createdPostMessage = string.Concat(new string[]
			{
				"/me *** ",
				this.gc.nameDB.GetName("TwitchWinnerChat", "Interface"),
				":  ",
				this.gc.nameDB.GetName("PlayerMarker" + winnerPlayerNum, "Interface"),
				" - ",
				this.gc.nameDB.GetName(winnerName, winnerType)
			});
			this.justShowedWinner = true;
			base.StartCoroutine(this.JustShowedWinner());
			base.StartCoroutine(this.CreatedPostMessage());
		}
		else
		{
			Text text = this.twitchVoteText;
			text.text = text.text + ", <color=yellow>" + this.gc.nameDB.GetName(winnerName, winnerType) + "</color>";
			string text2 = this.createdPostMessage;
			this.createdPostMessage = string.Concat(new string[]
			{
				text2,
				" | ",
				this.gc.nameDB.GetName("PlayerMarker" + winnerPlayerNum, "Interface"),
				" - ",
				this.gc.nameDB.GetName(winnerName, winnerType)
			});
		}
	}

	private IEnumerator JustShowedWinner()
	{
		yield return new WaitForSeconds(0.1f);
		this.justShowedWinner = false;
		yield break;
	}

	private IEnumerator CreatedPostMessage()
	{
		yield return new WaitForSeconds(0.1f);
		this.createdPostMessage += " ***";
		this.PostMessage(this.createdPostMessage);
		yield break;
	}

	public void CreateVoteText(string myText)
	{
		if (this.gc.twitchMode || this.gc.sessionDataBig.twitchOn)
		{
			TwitchChatClient.singleton.SendMessage(this.gc.sessionDataBig.twitchChannel, myText);
		}
	}

	private IEnumerator WaitToPostVoteText()
	{
		yield return new WaitForSeconds(0.1f);
		Debug.Log("FINAL VOTE TEXT: " + this.voteText);
		this.PostMessage(this.voteText);
		this.voteText = string.Empty;
		yield break;
	}

	private void OnChatMessage(ref TwitchChatMessage msg)
	{
		Debug.Log("Received Vote: " + msg.chatMessagePlainText);
		if (this.timerCount <= 0)
		{
			return;
		}
		if (this.gc.mainGUI.openedScrollingMenu && !this.voterList1.Contains(msg.userName))
		{
			ScrollingMenu scrollingMenuScript = this.gc.mainGUI.scrollingMenuScript;
			bool flag = false;
			if (msg.chatMessagePlainText.Contains("1") && this.numOptions > 0f)
			{
				flag = true;
				this.voteCount[0]++;
				scrollingMenuScript.RefreshButtonText(0, scrollingMenuScript.scrollerController.myScroller.GetCellViewAtDataIndex(0).GetComponent<ButtonHelper>());
			}
			else if (msg.chatMessagePlainText.Contains("2") && this.numOptions > 1f)
			{
				flag = true;
				this.voteCount[1]++;
				scrollingMenuScript.RefreshButtonText(1, scrollingMenuScript.scrollerController.myScroller.GetCellViewAtDataIndex(1).GetComponent<ButtonHelper>());
			}
			else if (msg.chatMessagePlainText.Contains("3") && this.numOptions > 2f)
			{
				flag = true;
				this.voteCount[2]++;
				scrollingMenuScript.RefreshButtonText(2, scrollingMenuScript.scrollerController.myScroller.GetCellViewAtDataIndex(2).GetComponent<ButtonHelper>());
			}
			else if (msg.chatMessagePlainText.Contains("4") && this.numOptions > 3f)
			{
				flag = true;
				this.voteCount[3]++;
				scrollingMenuScript.RefreshButtonText(3, scrollingMenuScript.scrollerController.myScroller.GetCellViewAtDataIndex(3).GetComponent<ButtonHelper>());
			}
			else if (msg.chatMessagePlainText.Contains("5") && this.numOptions > 4f)
			{
				flag = true;
				this.voteCount[4]++;
				scrollingMenuScript.RefreshButtonText(4, scrollingMenuScript.scrollerController.myScroller.GetCellViewAtDataIndex(4).GetComponent<ButtonHelper>());
			}
			if (flag)
			{
				this.voterList1.Add(msg.userName);
			}
			scrollingMenuScript.scrollerController.myScroller.RefreshActiveCellViews();
		}
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			if (this.gc.playerAgent.mainGUI.openedScrollingMenuPersonal && !this.voterList1.Contains(msg.userName))
			{
				ScrollingMenu scrollingMenuPersonalScript = this.gc.playerAgent.mainGUI.scrollingMenuPersonalScript;
				bool flag2 = false;
				if (msg.chatMessagePlainText.Contains("1") && this.numOptions > 0f)
				{
					flag2 = true;
					this.voteCount[0]++;
					scrollingMenuPersonalScript.RefreshButtonText(0, scrollingMenuPersonalScript.scrollerController.myScroller.GetCellViewAtDataIndex(0).GetComponent<ButtonHelper>());
				}
				else if (msg.chatMessagePlainText.Contains("2") && this.numOptions > 1f)
				{
					flag2 = true;
					this.voteCount[1]++;
					scrollingMenuPersonalScript.RefreshButtonText(1, scrollingMenuPersonalScript.scrollerController.myScroller.GetCellViewAtDataIndex(1).GetComponent<ButtonHelper>());
				}
				else if (msg.chatMessagePlainText.Contains("3") && this.numOptions > 2f)
				{
					flag2 = true;
					this.voteCount[2]++;
					scrollingMenuPersonalScript.RefreshButtonText(2, scrollingMenuPersonalScript.scrollerController.myScroller.GetCellViewAtDataIndex(2).GetComponent<ButtonHelper>());
				}
				else if (msg.chatMessagePlainText.Contains("4") && this.numOptions > 3f)
				{
					flag2 = true;
					this.voteCount[3]++;
					scrollingMenuPersonalScript.RefreshButtonText(3, scrollingMenuPersonalScript.scrollerController.myScroller.GetCellViewAtDataIndex(3).GetComponent<ButtonHelper>());
				}
				else if (msg.chatMessagePlainText.Contains("5") && this.numOptions > 4f)
				{
					flag2 = true;
					this.voteCount[4]++;
					scrollingMenuPersonalScript.RefreshButtonText(4, scrollingMenuPersonalScript.scrollerController.myScroller.GetCellViewAtDataIndex(4).GetComponent<ButtonHelper>());
				}
				if (flag2)
				{
					this.voterList1.Add(msg.userName);
				}
				scrollingMenuPersonalScript.scrollerController.myScroller.RefreshActiveCellViews();
			}
			if (this.gc.playerAgent2.mainGUI.openedScrollingMenuPersonal && !this.voterList2.Contains(msg.userName))
			{
				ScrollingMenu scrollingMenuPersonalScript2 = this.gc.playerAgent2.mainGUI.scrollingMenuPersonalScript;
				bool flag3 = false;
				if (msg.chatMessagePlainText.Contains("6") && this.numOptions > 0f)
				{
					flag3 = true;
					this.voteCount[5]++;
					scrollingMenuPersonalScript2.RefreshButtonText(0, scrollingMenuPersonalScript2.scrollerController.myScroller.GetCellViewAtDataIndex(0).GetComponent<ButtonHelper>());
				}
				else if (msg.chatMessagePlainText.Contains("7") && this.numOptions > 1f)
				{
					flag3 = true;
					this.voteCount[6]++;
					scrollingMenuPersonalScript2.RefreshButtonText(1, scrollingMenuPersonalScript2.scrollerController.myScroller.GetCellViewAtDataIndex(1).GetComponent<ButtonHelper>());
				}
				else if (msg.chatMessagePlainText.Contains("8") && this.numOptions > 2f)
				{
					flag3 = true;
					this.voteCount[7]++;
					scrollingMenuPersonalScript2.RefreshButtonText(2, scrollingMenuPersonalScript2.scrollerController.myScroller.GetCellViewAtDataIndex(2).GetComponent<ButtonHelper>());
				}
				else if (msg.chatMessagePlainText.Contains("9") && this.numOptions > 3f)
				{
					flag3 = true;
					this.voteCount[8]++;
					scrollingMenuPersonalScript2.RefreshButtonText(3, scrollingMenuPersonalScript2.scrollerController.myScroller.GetCellViewAtDataIndex(3).GetComponent<ButtonHelper>());
				}
				else if (msg.chatMessagePlainText.Contains("10") && this.numOptions > 4f)
				{
					flag3 = true;
					this.voteCount[9]++;
					scrollingMenuPersonalScript2.RefreshButtonText(4, scrollingMenuPersonalScript2.scrollerController.myScroller.GetCellViewAtDataIndex(4).GetComponent<ButtonHelper>());
				}
				if (flag3)
				{
					this.voterList2.Add(msg.userName);
				}
				scrollingMenuPersonalScript2.scrollerController.myScroller.RefreshActiveCellViews();
			}
			if (this.gc.fourPlayerMode)
			{
				if (this.gc.playerAgent3.mainGUI.openedScrollingMenuPersonal && !this.voterList3.Contains(msg.userName))
				{
					ScrollingMenu scrollingMenuPersonalScript3 = this.gc.playerAgent3.mainGUI.scrollingMenuPersonalScript;
					bool flag4 = false;
					if (msg.chatMessagePlainText.Contains("11") && this.numOptions > 0f)
					{
						flag4 = true;
						this.voteCount[10]++;
						scrollingMenuPersonalScript3.RefreshButtonText(0, scrollingMenuPersonalScript3.scrollerController.myScroller.GetCellViewAtDataIndex(0).GetComponent<ButtonHelper>());
					}
					else if (msg.chatMessagePlainText.Contains("12") && this.numOptions > 1f)
					{
						flag4 = true;
						this.voteCount[11]++;
						scrollingMenuPersonalScript3.RefreshButtonText(1, scrollingMenuPersonalScript3.scrollerController.myScroller.GetCellViewAtDataIndex(1).GetComponent<ButtonHelper>());
					}
					else if (msg.chatMessagePlainText.Contains("13") && this.numOptions > 2f)
					{
						flag4 = true;
						this.voteCount[12]++;
						scrollingMenuPersonalScript3.RefreshButtonText(2, scrollingMenuPersonalScript3.scrollerController.myScroller.GetCellViewAtDataIndex(2).GetComponent<ButtonHelper>());
					}
					else if (msg.chatMessagePlainText.Contains("14") && this.numOptions > 3f)
					{
						flag4 = true;
						this.voteCount[13]++;
						scrollingMenuPersonalScript3.RefreshButtonText(3, scrollingMenuPersonalScript3.scrollerController.myScroller.GetCellViewAtDataIndex(3).GetComponent<ButtonHelper>());
					}
					else if (msg.chatMessagePlainText.Contains("15") && this.numOptions > 4f)
					{
						flag4 = true;
						this.voteCount[14]++;
						scrollingMenuPersonalScript3.RefreshButtonText(4, scrollingMenuPersonalScript3.scrollerController.myScroller.GetCellViewAtDataIndex(4).GetComponent<ButtonHelper>());
					}
					if (flag4)
					{
						this.voterList3.Add(msg.userName);
					}
					scrollingMenuPersonalScript3.scrollerController.myScroller.RefreshActiveCellViews();
				}
				if (!this.gc.sessionDataBig.threePlayer && this.gc.playerAgent4.mainGUI.openedScrollingMenuPersonal && !this.voterList4.Contains(msg.userName))
				{
					ScrollingMenu scrollingMenuPersonalScript4 = this.gc.playerAgent4.mainGUI.scrollingMenuPersonalScript;
					bool flag5 = false;
					if (msg.chatMessagePlainText.Contains("16") && this.numOptions > 0f)
					{
						flag5 = true;
						this.voteCount[15]++;
						scrollingMenuPersonalScript4.RefreshButtonText(0, scrollingMenuPersonalScript4.scrollerController.myScroller.GetCellViewAtDataIndex(0).GetComponent<ButtonHelper>());
					}
					else if (msg.chatMessagePlainText.Contains("17") && this.numOptions > 1f)
					{
						flag5 = true;
						this.voteCount[16]++;
						scrollingMenuPersonalScript4.RefreshButtonText(1, scrollingMenuPersonalScript4.scrollerController.myScroller.GetCellViewAtDataIndex(1).GetComponent<ButtonHelper>());
					}
					else if (msg.chatMessagePlainText.Contains("18") && this.numOptions > 2f)
					{
						flag5 = true;
						this.voteCount[17]++;
						scrollingMenuPersonalScript4.RefreshButtonText(2, scrollingMenuPersonalScript4.scrollerController.myScroller.GetCellViewAtDataIndex(2).GetComponent<ButtonHelper>());
					}
					else if (msg.chatMessagePlainText.Contains("19") && this.numOptions > 3f)
					{
						flag5 = true;
						this.voteCount[18]++;
						scrollingMenuPersonalScript4.RefreshButtonText(3, scrollingMenuPersonalScript4.scrollerController.myScroller.GetCellViewAtDataIndex(3).GetComponent<ButtonHelper>());
					}
					else if (msg.chatMessagePlainText.Contains("20") && this.numOptions > 4f)
					{
						flag5 = true;
						this.voteCount[19]++;
						scrollingMenuPersonalScript4.RefreshButtonText(4, scrollingMenuPersonalScript4.scrollerController.myScroller.GetCellViewAtDataIndex(4).GetComponent<ButtonHelper>());
					}
					if (flag5)
					{
						this.voterList4.Add(msg.userName);
					}
					scrollingMenuPersonalScript4.scrollerController.myScroller.RefreshActiveCellViews();
				}
			}
		}
	}

	public void PostMessage(string myMessage)
	{
		if (!this.justPostedMessage)
		{
			if (this.gc.twitchMode || this.gc.sessionDataBig.twitchOn)
			{
				TwitchChatClient.singleton.SendMessage(this.gc.sessionDataBig.twitchChannel, myMessage);
			}
			this.justPostedMessage = true;
			base.StartCoroutine(this.JustPostedMessage());
		}
	}

	private IEnumerator JustPostedMessage()
	{
		yield return new WaitForSeconds(0.1f);
		this.justPostedMessage = false;
		yield break;
	}

	public int TallyVote(int playerNum)
	{
		int num = -1;
		int num2 = -1;
		int num3 = (playerNum - 1) * 5;
		int num4 = 5 + (playerNum - 1) * 5;
		if ((this.gc.coopMode || this.gc.fourPlayerMode) && this.gc.mainGUI.openedScrollingMenu)
		{
			num3 = 0;
			num4 = 5;
		}
		for (int i = num3; i < num4; i++)
		{
			if (this.voteCount[i] != 0)
			{
				if (this.voteCount[i] > num2)
				{
					num = i;
					num2 = this.voteCount[i];
				}
				else if (this.voteCount[i] == num2 && this.gc.percentChance(50))
				{
					num = i;
				}
			}
		}
		if (num == -1)
		{
			return -1;
		}
		if ((this.gc.coopMode || this.gc.fourPlayerMode) && this.gc.mainGUI.openedScrollingMenu)
		{
			return num;
		}
		return num - (playerNum - 1) * 5;
	}
}
