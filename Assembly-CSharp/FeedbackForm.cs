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
		this.feedbackStatus.text = "";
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
		bool flag = false;
		this.isRunning = true;
		this.sendButton.interactable = false;
		this.closeButton.interactable = false;
		if (string.IsNullOrEmpty(this.feedbackText.text))
		{
			this.uploadReturn = SendResult.FIELDS_EMPTY;
			flag = true;
		}
		if (!flag)
		{
			string md = MailUtils.getMD5("user@user.comFeedbackMahSecret");
			string text = "User";
			string text2 = "user@user.com";
			string text3 = "";
			for (int i = 0; i < 6; i++)
			{
				int num = global::UnityEngine.Random.Range(0, 26);
				text3 += ((char)(97 + num)).ToString();
			}
			string text4 = "Feedback";
			string text5 = "";
			if (this.gc.sessionDataBig.usingSteam && this.gc.steamGog.Initialized())
			{
				text5 = this.gc.steamGog.GetPersonaName();
			}
			string text6 = "";
			if (this.gc.playerAgent != null)
			{
				text6 = " - " + this.gc.playerAgent.agentName;
			}
			string text7 = "";
			if (this.gc.sessionDataBig.challenges.Count != 0)
			{
				text7 = " - Mutators: ";
				for (int j = 0; j < this.gc.sessionDataBig.challenges.Count; j++)
				{
					text7 += this.gc.sessionDataBig.challenges[j];
					if (j < this.gc.sessionDataBig.challenges.Count - 1)
					{
						text7 += ", ";
					}
				}
			}
			string text8 = "";
			if (this.gc.loadLevel.customCampaign != null)
			{
				text8 = " - Campaign: " + this.gc.loadLevel.customCampaign.campaignName;
			}
			string text9 = "";
			if (this.gc.loadLevel.chunkPacks.Count != 0)
			{
				text9 = " - Chunk Packs: ";
				for (int k = 0; k < this.gc.loadLevel.chunkPacks.Count; k++)
				{
					text9 += this.gc.loadLevel.chunkPacks[k].chunkPackName;
					if (k < this.gc.loadLevel.chunkPacks.Count - 1)
					{
						text9 += ", ";
					}
				}
			}
			string text10 = "Single Player";
			if (this.gc.multiplayerMode)
			{
				if (this.gc.serverPlayer)
				{
					text10 = "Host";
				}
				else
				{
					text10 = "Client";
				}
			}
			else if (this.gc.coopMode)
			{
				text10 = "Coop";
			}
			else if (this.gc.fourPlayerMode)
			{
				if (this.gc.sessionDataBig.threePlayer)
				{
					text10 = "3 Player";
				}
				else
				{
					text10 = "4 Player";
				}
			}
			string text11 = this.gc.version;
			if (this.gc.usingUWP)
			{
				text11 += "UWP";
			}
			else if (this.gc.usingGDK)
			{
				text11 += "GDK";
			}
			string text12 = string.Concat(new string[]
			{
				"http://mattdabrowski.net/MailScript.php?message=",
				WWW.EscapeURL(string.Concat(new string[]
				{
					this.feedbackName.text,
					"\n",
					this.feedbackEmail.text,
					"\n",
					text5,
					"\n\n",
					text11,
					" - ",
					this.gc.versionDate,
					" - ",
					Application.platform.ToString(),
					"\n\n",
					this.gc.loadLevel.randomSeedLetter,
					" - Level ",
					this.gc.sessionDataBig.curLevelEndless.ToString(),
					text6,
					text7,
					text8,
					text9,
					"\n",
					text10,
					"\n\n",
					this.feedbackText.text
				})),
				"&subject=",
				WWW.EscapeURL(text4),
				"&email=",
				text2,
				"&name=",
				text,
				"&hash=",
				md
			});
			WWW www = new WWW(text12);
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
			www = null;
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
			return;
		case SendResult.FIELDS_EMPTY:
			this.feedbackStatus.text = "Message field must be filled in";
			this.sendButton.interactable = true;
			this.closeButton.interactable = true;
			return;
		case SendResult.SUCCESSFUL:
			this.feedbackStatus.text = "Successfully sent";
			this.closeButton.interactable = true;
			this.feedbackText.text = "";
			return;
		case SendResult.CAPTCHA_NOT_MATCH:
			this.feedbackStatus.text = "Captcha does not match";
			this.sendButton.interactable = true;
			this.closeButton.interactable = true;
			return;
		default:
			this.feedbackStatus.text = "An error has occurred";
			this.sendButton.interactable = true;
			this.closeButton.interactable = true;
			return;
		}
	}
}
