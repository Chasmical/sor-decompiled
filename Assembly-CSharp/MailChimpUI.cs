using System;
using System.Collections;
using System.Xml;
using UnityEngine;

public class MailChimpUI : MonoBehaviour
{
	public string apiKey;

	public string listId;

	public string dataCenter;

	public string groupingsName;

	public string groupValue;

	public string loadLevelOnSuccess = string.Empty;

	public string formTitle = "Register to Receive Updates";

	public bool isDrawn;

	public bool isShowingAlert;

	private Hashtable options = new Hashtable();

	private string alertMessage = string.Empty;

	private void OnGUI()
	{
		if (this.options == null)
		{
			this.options = new Hashtable();
		}
		if (this.isDrawn)
		{
			GUILayout.BeginArea(new Rect((float)Screen.width * 0.25f, (float)Screen.height * 0.25f, (float)Screen.width * 0.4f, (float)Screen.height * 0.25f));
			GUILayout.BeginVertical("box", new GUILayoutOption[0]);
			GUILayout.Box(this.formTitle, new GUILayoutOption[0]);
			this.Field("First Name", "FNAME");
			GUILayout.FlexibleSpace();
			this.Field("Last Name", "LNAME");
			GUILayout.FlexibleSpace();
			this.Field("Email", "email_address");
			GUILayout.FlexibleSpace();
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			GUILayout.FlexibleSpace();
			if (GUILayout.Button("Sign Up!", new GUILayoutOption[0]))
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
					mc.Subscribe(this.options["FNAME"].ToString(), this.options["LNAME"].ToString(), this.options["email_address"].ToString(), delegate(XmlDocument doc)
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
								this.StartCoroutine(this.Alert("According to our records, you're already registered. Also, You Rock!", null));
							}
						}
						else
						{
							this.isDrawn = false;
							this.StartCoroutine(this.Alert("You are awesome (and good looking.) We'll be in touch.", delegate
							{
								if (this.loadLevelOnSuccess != string.Empty)
								{
									Application.LoadLevel(this.loadLevelOnSuccess);
								}
								else
								{
									this.isDrawn = false;
								}
							}));
						}
					});
				}
				else
				{
					base.StartCoroutine(this.Alert("There seems to be a problem with some of the values you entered, did you fill out the whole form?", null));
				}
			}
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
			GUILayout.EndVertical();
			GUILayout.EndArea();
		}
		if (this.isShowingAlert)
		{
			GUILayout.BeginArea(new Rect((float)Screen.width * 0.3f, (float)Screen.height * 0.2f, (float)Screen.width * 0.4f, (float)Screen.height * 0.2f));
			GUILayout.BeginVertical("box", new GUILayoutOption[0]);
			GUILayout.FlexibleSpace();
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			GUILayout.FlexibleSpace();
			GUILayout.Label(this.alertMessage, new GUILayoutOption[0]);
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
			GUILayout.FlexibleSpace();
			GUILayout.EndVertical();
			GUILayout.EndArea();
		}
	}

	private bool Validate()
	{
		bool flag = false;
		if (this.options.Contains("email_address") && this.options.Contains("FNAME") && this.options.Contains("LNAME") && this.options["email_address"].ToString().IndexOf("@") > 0 && this.options["FNAME"].ToString() != string.Empty && this.options["LNAME"].ToString() != string.Empty)
		{
			flag = true;
		}
		return flag;
	}

	private void Field(string label, string name)
	{
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.Label(label, new GUILayoutOption[] { GUILayout.Width((float)Screen.width * 0.2f) });
		if (!this.options.Contains(name))
		{
			this.options[name] = string.Empty;
		}
		this.options[name] = GUILayout.TextField(this.options[name].ToString(), new GUILayoutOption[0]);
		GUILayout.EndHorizontal();
	}

	private IEnumerator Alert(string message, MailChimpUI.Callback cb)
	{
		this.alertMessage = message;
		this.isShowingAlert = true;
		this.isDrawn = false;
		yield return new WaitForSeconds(3f);
		this.isShowingAlert = false;
		this.isDrawn = true;
		this.alertMessage = string.Empty;
		if (cb != null)
		{
			cb();
		}
		yield break;
	}

	public delegate void Callback();
}
