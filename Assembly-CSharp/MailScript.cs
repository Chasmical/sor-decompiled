using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class MailScript : MonoBehaviour
{
	private InputField nameField;

	private InputField emailField;

	private InputField subjectField;

	private InputField messageField;

	private InputField captchaField;

	private Text captchaText;

	private Text charsLeftText;

	private Text statusText;

	private Button submitButton;

	private string antiSpam;

	private bool sent;

	public AudioClip sentSound;

	public Color errorColor;

	public Color defaultColor;

	private const string allowedChars = "ABCDEFGHJKLMNOPQRSTUVWXYZ0123456789";

	private const string secretKey = "SecretKey";

	private const string mailScriptURL = "https://localhost/MailScript.php";

	private SendResult uploadReturn;

	private bool isRunning;

	private void Awake()
	{
		string text = "Fields/";
		this.nameField = base.transform.FindChild(text + "NameField").GetComponent<InputField>();
		this.emailField = base.transform.FindChild(text + "EmailField").GetComponent<InputField>();
		this.subjectField = base.transform.FindChild(text + "SubjectField").GetComponent<InputField>();
		this.messageField = base.transform.FindChild(text + "MessageField").GetComponent<InputField>();
		this.captchaField = base.transform.FindChild(text + "CaptchaField").GetComponent<InputField>();
		this.captchaText = base.transform.FindChild("CaptchaText").GetComponent<Text>();
		this.charsLeftText = base.transform.FindChild("CharsLeftText").GetComponent<Text>();
		this.statusText = base.transform.FindChild("StatusText").GetComponent<Text>();
		this.submitButton = base.transform.FindChild("SubmitButton").GetComponent<Button>();
		this.antiSpam = this.getCaptcha(5);
		this.captchaText.text = this.antiSpam.ToUpper();
	}

	private string getCaptcha(int passLength)
	{
		string text = string.Empty;
		for (int i = 0; i < passLength; i++)
		{
			int num = global::UnityEngine.Random.Range(1, "ABCDEFGHJKLMNOPQRSTUVWXYZ0123456789".Length);
			text += "ABCDEFGHJKLMNOPQRSTUVWXYZ0123456789"[num];
		}
		return text;
	}

	private void Update()
	{
		this.charsLeftText.text = this.messageField.characterLimit - this.messageField.text.Length + " charecters left";
		this.submitButton.interactable = !this.sent && !this.isRunning;
	}

	public void submit()
	{
		base.StartCoroutine(this.submitForm(this.emailField.text, this.messageField.text, this.subjectField.text, this.nameField.text, this.antiSpam, this.captchaField.text));
	}

	private IEnumerator submitForm(string email, string message, string subject, string name, string captcha, string enteredCaptcha)
	{
		bool error = false;
		this.isRunning = true;
		if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(message) || string.IsNullOrEmpty(captcha))
		{
			this.uploadReturn = SendResult.FIELDS_EMPTY;
			error = true;
		}
		else if (!MailUtils.checkEmailAddress(email))
		{
			this.uploadReturn = SendResult.INVALID_EMAIL;
			error = true;
		}
		else if (!captcha.Equals(enteredCaptcha, StringComparison.InvariantCultureIgnoreCase))
		{
			this.uploadReturn = SendResult.CAPTCHA_NOT_MATCH;
			error = true;
		}
		if (!error)
		{
			string hash = MailUtils.getMD5(email + subject + "SecretKey");
			WWWForm form = new WWWForm();
			form.AddField("email", WWW.EscapeURL(email));
			form.AddField("message", WWW.EscapeURL(message));
			form.AddField("subject", WWW.EscapeURL(subject));
			form.AddField("name", WWW.EscapeURL(name));
			form.AddField("hash", WWW.EscapeURL(hash));
			WWW www = new WWW("https://localhost/MailScript.php", form);
			yield return www;
			if (string.IsNullOrEmpty(www.error))
			{
				this.uploadReturn = SendResult.SUCCESSFUL;
			}
			else
			{
				this.uploadReturn = SendResult.OTHER;
				Debug.LogError(www.error);
			}
		}
		this.updateStatus();
		this.isRunning = false;
		yield break;
	}

	private void updateStatus()
	{
		this.nameField.transform.GetComponent<Image>().color = this.defaultColor;
		this.emailField.transform.GetComponent<Image>().color = this.defaultColor;
		this.subjectField.transform.GetComponent<Image>().color = this.defaultColor;
		this.messageField.transform.GetComponent<Image>().color = this.defaultColor;
		this.captchaField.transform.GetComponent<Image>().color = this.defaultColor;
		switch (this.uploadReturn)
		{
		case SendResult.INVALID_EMAIL:
			this.statusText.text = "Invalid E-Mail";
			this.emailField.transform.GetComponent<Image>().color = this.errorColor;
			break;
		case SendResult.FIELDS_EMPTY:
			this.statusText.text = "All fields must be filled in";
			break;
		case SendResult.SUCCESSFUL:
			this.statusText.text = "Successfully sent";
			this.submitButton.transform.GetComponent<Image>().color = Color.green;
			this.playWoosh();
			this.sent = true;
			break;
		case SendResult.CAPTCHA_NOT_MATCH:
			this.statusText.text = "Captcha does not match";
			this.captchaField.transform.GetComponent<Image>().color = this.errorColor;
			break;
		default:
			this.statusText.text = "An error has occurred";
			break;
		}
	}

	private void playWoosh()
	{
		if (this.sentSound != null)
		{
			base.GetComponent<AudioSource>().PlayOneShot(this.sentSound);
		}
	}
}
