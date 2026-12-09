using System;
using System.Collections;
using System.Xml;
using UnityEngine;
using UnityEngine.UI;

public class MailingList : MonoBehaviour
{
	public string apiKey;

	public string listId;

	public string dataCenter;

	public string groupingsName;

	public string groupValue;

	public string loadLevelOnSuccess = string.Empty;

	private Text infoText;

	public InputField emailText;

	private GameObject form;

	public bool isDrawn;

	public bool isShowingAlert;

	private void Awake()
	{
	}

	private bool Validate()
	{
		bool flag = false;
		if (this.emailText.text.IndexOf("@") > 0)
		{
			flag = true;
		}
		return flag;
	}

	private IEnumerator Alert(string message, MailingList.Callback cb)
	{
		GameObject.Find("InfoTextText").GetComponent<Text>().text = message;
		yield return new WaitForSeconds(3f);
		this.isShowingAlert = false;
		this.isDrawn = true;
		this.form.SetActive(true);
		if (cb != null)
		{
			cb();
		}
		yield break;
	}

	public void SignUp()
	{
		if (this.Validate())
		{
			base.StartCoroutine(this.Alert("Sit Tight", null));
			MailChimpCore mc = MailChimpCore.Instance();
			mc.apiKey = this.apiKey;
			mc.listId = this.listId;
			mc.dataCenter = this.dataCenter;
			mc.groupValue = this.groupValue;
			mc.groupingsName = this.groupingsName;
			mc.Subscribe(string.Empty, string.Empty, this.emailText.text, delegate(XmlDocument doc)
			{
				if (mc.isErrored)
				{
					XmlNodeList elementsByTagName = doc.GetElementsByTagName("code");
					int num = 0;
					if (elementsByTagName.Count > 0)
					{
						num = int.Parse(elementsByTagName[0].InnerText);
					}
					if (num != 214)
					{
						this.StartCoroutine(this.Alert("There was a problem with your submission, try again later.", null));
					}
					else
					{
						this.StartCoroutine(this.Alert("According to our records, you're already registered. Kickass.", null));
					}
				}
				else
				{
					this.isDrawn = false;
					this.form.SetActive(false);
					this.StartCoroutine(this.Alert("You are awesome (and good looking.) We'll be in touch.", delegate
					{
						if (!(this.loadLevelOnSuccess != string.Empty))
						{
							this.isDrawn = false;
							this.form.SetActive(false);
						}
					}));
				}
			});
		}
		else
		{
			base.StartCoroutine(this.Alert("Please enter a valid email address.", null));
		}
	}

	public delegate void Callback();
}
