using System;
using System.Collections;
using System.Xml;
using UnityEngine;

public class MailChimpCore : MonoBehaviour
{
	public string apiKey;

	public string listId;

	public string dataCenter;

	public string groupingsName;

	public string groupValue;

	public bool isErrored;

	public bool showLists;

	public static string uri = "http://<dc>.api.mailchimp.com/1.3/?output=xml&method=";

	private Hashtable options;

	private string method;

	private MailChimpCore.Callback cb;

	public static MailChimpCore Instance()
	{
		GameObject gameObject = GameObject.Find("MailChimpBlob");
		MailChimpCore mailChimpCore;
		if (gameObject == null)
		{
			gameObject = new GameObject("MailChimpBlob");
			mailChimpCore = gameObject.AddComponent<MailChimpCore>();
		}
		else if (gameObject.GetComponent<MailChimpCore>() == null)
		{
			mailChimpCore = gameObject.AddComponent<MailChimpCore>();
		}
		else
		{
			mailChimpCore = gameObject.GetComponent<MailChimpCore>();
		}
		return mailChimpCore;
	}

	public void Start()
	{
		if (this.apiKey.IndexOf("-") > 0)
		{
			string[] array = this.apiKey.Split(new char[] { '-' });
			this.apiKey = array[0];
			this.dataCenter = array[1];
		}
		if (this.showLists)
		{
			this.Lists();
		}
	}

	public void Subscribe(string firstname, string lastname, string email, MailChimpCore.Callback cb)
	{
		this.options = new Hashtable();
		this.options["email_address"] = email;
		this.options["merge_vars[FNAME]"] = firstname;
		this.options["merge_vars[LNAME]"] = lastname;
		if (this.groupValue != string.Empty && this.groupingsName != string.Empty)
		{
			this.options["merge_vars[GROUPINGS][0][name]"] = this.groupingsName;
			this.options["merge_vars[GROUPINGS][0][groups]"] = this.groupValue;
		}
		this.method = "listSubscribe";
		this.cb = cb;
		try
		{
			base.StartCoroutine("Finish");
		}
		catch (Exception ex)
		{
			Debug.LogWarning(ex);
		}
	}

	public void Lists()
	{
		this.options = new Hashtable();
		this.options["start"] = 0;
		this.options["limit"] = 25;
		this.options["sortField"] = "created";
		this.options["sortDir"] = "DESC";
		try
		{
			this.method = "lists";
			this.cb = delegate(XmlDocument response)
			{
				XmlNodeList elementsByTagName = response.GetElementsByTagName("struct");
				IEnumerator enumerator = elementsByTagName.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						XmlNode xmlNode = (XmlNode)obj;
						Debug.Log(xmlNode.SelectNodes("id")[0].InnerText + " // " + xmlNode.SelectNodes("name")[0].InnerText);
					}
				}
				finally
				{
					IDisposable disposable;
					if ((disposable = enumerator as IDisposable) != null)
					{
						disposable.Dispose();
					}
				}
			};
			base.StartCoroutine("Finish");
		}
		catch (Exception ex)
		{
			Debug.LogWarning(ex);
		}
	}

	private IEnumerator Finish()
	{
		if (this.apiKey == null)
		{
			Debug.Log("Exception");
			throw new Exception("Cannot call MailChimp without an API Key. Sorry.");
		}
		if (this.dataCenter == null)
		{
			Debug.Log("Exception");
			throw new Exception("Cannot call MailChimp without an API Key. Sorry.");
		}
		string requestUrl = MailChimpCore.uri.Replace("<dc>", this.dataCenter) + this.method;
		Debug.Log("To Request URL " + requestUrl);
		WWWForm post = new WWWForm();
		IDictionaryEnumerator enumerator = this.options.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				post.AddField(dictionaryEntry.Key.ToString(), dictionaryEntry.Value.ToString());
			}
		}
		finally
		{
			IDisposable disposable;
			if ((disposable = enumerator as IDisposable) != null)
			{
				disposable.Dispose();
			}
		}
		post.AddField("apikey", this.apiKey);
		if (this.listId != null)
		{
			post.AddField("id", this.listId);
		}
		WWW connection = new WWW(requestUrl, post);
		yield return connection;
		XmlDocument doc = new XmlDocument();
		doc.LoadXml(connection.text);
		XmlNodeList errors = doc.GetElementsByTagName("error");
		if (errors.Count > 0)
		{
			this.isErrored = true;
		}
		else
		{
			this.isErrored = false;
		}
		Debug.Log(connection.text);
		this.cb(doc);
		yield break;
	}

	public delegate void Callback(XmlDocument response);
}
