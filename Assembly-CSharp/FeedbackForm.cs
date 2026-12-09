using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FeedbackForm : MonoBehaviour
{
	private GameController gc;

	public GameObject mainMenu;

	private InputField feedbackName;

	private InputField feedbackEmail;

	public InputField feedbackText;

	public Button sendButton;

	public Button closeButton;

	private Text feedbackStatus;

	private bool sent;

	private const string allowedChars = "ABCDEFGHJKLMNOPQRSTUVWXYZ0123456789";

	private const string secretKey = "MahSecret";

	private const string mailScriptURL = "http://mattdabrowski.net/MailScript.php";

	private SendResult uploadReturn;

	public bool isRunning;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	private void Start()
	{
	}

	public void JustOpened()
	{
		this.feedbackStatus = base.transform.Find("FeedbackStatus").GetComponent<Text>();
		this.feedbackName = base.transform.Find("FeedbackName").GetComponent<InputField>();
		this.feedbackEmail = base.transform.Find("FeedbackEmail").GetComponent<InputField>();
		this.feedbackText = base.transform.Find("Scroll View").transform.Find("Viewport").transform.Find("FeedbackInput").GetComponent<InputField>();
		this.sendButton = base.transform.Find("FeedbackSendButton").GetComponent<Button>();
		this.closeButton = base.transform.Find("FeedbackCloseButton").GetComponent<Button>();
		this.sendButton.interactable = true;
		this.feedbackStatus.text = string.Empty;
		this.feedbackText.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
		this.feedbackText.GetComponent<RectTransform>().sizeDelta = new Vector2(598f, 367.25f);
		this.feedbackText.transform.Find("Placeholder").gameObject.SetActive(false);
		this.feedbackText.transform.Find("Text").GetComponent<Text>().fontSize = 28;
		this.feedbackText.transform.Find("Text").GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -10f);
	}

	public void SubmitFeedback()
	{
		base.StartCoroutine(this.submitForm());
	}

	private IEnumerator submitForm()
	{
		bool error = false;
		this.isRunning = true;
		this.sendButton.interactable = false;
		this.closeButton.interactable = false;
		if (string.IsNullOrEmpty(this.feedbackText.text))
		{
			this.uploadReturn = SendResult.FIELDS_EMPTY;
			error = true;
		}
		if (!error)
		{
			string hash = MailUtils.getMD5("user@user.comFeedbackMahSecret");
			string myName = "User";
			string myEmail = "user@user.com";
			string randLetters = string.Empty;
			for (int i = 0; i < 6; i++)
			{
				int num = global::UnityEngine.Random.Range(0, 26);
				char c = (char)(97 + num);
				randLetters += c;
			}
			string subj = "Feedback";
			string steamName = string.Empty;
			if (this.gc.sessionDataBig.usingSteam && this.gc.steamGog.Initialized())
			{
				steamName = this.gc.steamGog.GetPersonaName();
			}
			string playerName = string.Empty;
			if (this.gc.playerAgent != null)
			{
				playerName = " - " + this.gc.playerAgent.agentName;
			}
			string mutatorsLog = string.Empty;
			if (this.gc.sessionDataBig.challenges.Count != 0)
			{
				mutatorsLog = " - Mutators: ";
				for (int j = 0; j < this.gc.sessionDataBig.challenges.Count; j++)
				{
					mutatorsLog += this.gc.sessionDataBig.challenges[j];
					if (j < this.gc.sessionDataBig.challenges.Count - 1)
					{
						mutatorsLog += ", ";
					}
				}
			}
			string campaign = string.Empty;
			if (this.gc.loadLevel.customCampaign != null)
			{
				campaign = " - Campaign: " + this.gc.loadLevel.customCampaign.campaignName;
			}
			string chunkPacksLog = string.Empty;
			if (this.gc.loadLevel.chunkPacks.Count != 0)
			{
				chunkPacksLog = " - Chunk Packs: ";
				for (int k = 0; k < this.gc.loadLevel.chunkPacks.Count; k++)
				{
					chunkPacksLog += this.gc.loadLevel.chunkPacks[k].chunkPackName;
					if (k < this.gc.loadLevel.chunkPacks.Count - 1)
					{
						chunkPacksLog += ", ";
					}
				}
			}
			string isMultiplayer = "Single Player";
			if (this.gc.multiplayerMode)
			{
				if (this.gc.serverPlayer)
				{
					isMultiplayer = "Host";
				}
				else
				{
					isMultiplayer = "Client";
				}
			}
			else if (this.gc.coopMode)
			{
				isMultiplayer = "Coop";
			}
			else if (this.gc.fourPlayerMode)
			{
				if (this.gc.sessionDataBig.threePlayer)
				{
					isMultiplayer = "3 Player";
				}
				else
				{
					isMultiplayer = "4 Player";
				}
			}
			string myVersion = this.gc.version;
			if (this.gc.usingUWP)
			{
				myVersion += "UWP";
			}
			string url = string.Concat(new string[]
			{
				"http://mattdabrowski.net/MailScript.php?message=",
				WWW.EscapeURL(string.Concat(new object[]
				{
					this.feedbackName.text,
					"\n",
					this.feedbackEmail.text,
					"\n",
					steamName,
					"\n\n",
					myVersion,
					" - ",
					this.gc.versionDate,
					" - ",
					Application.platform,
					"\n\n",
					this.gc.loadLevel.randomSeedLetter,
					" - Level ",
					this.gc.sessionDataBig.curLevelEndless,
					playerName,
					mutatorsLog,
					campaign,
					chunkPacksLog,
					"\n",
					isMultiplayer,
					"\n\n",
					this.feedbackText.text
				})),
				"&subject=",
				WWW.EscapeURL(subj),
				"&email=",
				myEmail,
				"&name=",
				myName,
				"&hash=",
				hash
			});
			WWW www = new WWW(url);
			yield return www;
			if (!string.IsNullOrEmpty(www.error))
			{
				Debug.Log(www.error);
				this.uploadReturn = SendResult.OTHER;
			}
			else
			{
				this.uploadReturn = SendResult.SUCCESSFUL;
			}
		}
		this.updateStatus();
		this.isRunning = false;
		yield break;
	}

	public void TextChangedName()
	{
		if (this.gc.linuxVersion)
		{
			this.feedbackName.text = this.gc.linuxFixString(this.feedbackName.text);
		}
	}

	public void TextChangedEmail()
	{
		if (this.gc.linuxVersion)
		{
			this.feedbackEmail.text = this.gc.linuxFixString(this.feedbackEmail.text);
		}
	}

	public void TextChangedBody()
	{
		if (this.gc.linuxVersion)
		{
			this.feedbackText.text = this.gc.linuxFixString(this.feedbackText.text);
		}
	}

	private void updateStatus()
	{
		switch (this.uploadReturn)
		{
		case SendResult.INVALID_EMAIL:
			this.feedbackStatus.text = "Invalid E-Mail";
			this.sendButton.interactable = true;
			this.closeButton.interactable = true;
			break;
		case SendResult.FIELDS_EMPTY:
			this.feedbackStatus.text = "Message field must be filled in";
			this.sendButton.interactable = true;
			this.closeButton.interactable = true;
			break;
		case SendResult.SUCCESSFUL:
			this.feedbackStatus.text = "Successfully sent";
			this.closeButton.interactable = true;
			this.feedbackText.text = string.Empty;
			break;
		case SendResult.CAPTCHA_NOT_MATCH:
			this.feedbackStatus.text = "Captcha does not match";
			this.sendButton.interactable = true;
			this.closeButton.interactable = true;
			break;
		default:
			this.feedbackStatus.text = "An error has occurred";
			this.sendButton.interactable = true;
			this.closeButton.interactable = true;
			break;
		}
	}
}
