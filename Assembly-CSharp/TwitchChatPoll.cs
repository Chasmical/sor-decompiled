using System;
using System.Collections.Generic;
using TwitchChatter;
using UnityEngine;
using UnityEngine.UI;

public class TwitchChatPoll : MonoBehaviour
{
	public string _pollChannelName;

	public InputField _optionOneLabel;

	public InputField _optionTwoLabel;

	public InputField _optionThreeLabel;

	public Text _optionOneCountLabel;

	public Text _optionTwoCountLabel;

	public Text _optionThreeCountLabel;

	private int _optionOneCount;

	private int _optionTwoCount;

	private int _optionThreeCount;

	private List<string> _voterList;

	private void Awake()
	{
		this._voterList = new List<string>();
	}

	private void Start()
	{
		if (TwitchChatClient.singleton != null)
		{
			TwitchChatClient.singleton.AddChatListener(new ChatMessageNotificationDelegate(this.OnChatMessage));
		}
		if (!string.IsNullOrEmpty(this._pollChannelName))
		{
			TwitchChatClient.singleton.JoinChannel(this._pollChannelName);
		}
		else
		{
			Debug.LogWarning("No channel name entered for poll! Enter a channel name and restart the scene.", this);
		}
	}

	private void OnDestroy()
	{
		if (TwitchChatClient.singleton != null)
		{
			TwitchChatClient.singleton.RemoveChatListener(new ChatMessageNotificationDelegate(this.OnChatMessage));
		}
	}

	private void OnChatMessage(ref TwitchChatMessage msg)
	{
		if (!this._voterList.Contains(msg.userName))
		{
			bool flag = false;
			if (msg.chatMessagePlainText.Equals("#1"))
			{
				flag = true;
				this._optionOneCount++;
				this._optionOneCountLabel.text = string.Empty + this._optionOneCount;
			}
			else if (msg.chatMessagePlainText.Equals("#2"))
			{
				flag = true;
				this._optionTwoCount++;
				this._optionTwoCountLabel.text = string.Empty + this._optionTwoCount;
			}
			else if (msg.chatMessagePlainText.Equals("#3"))
			{
				flag = true;
				this._optionThreeCount++;
				this._optionThreeCountLabel.text = string.Empty + this._optionThreeCount;
			}
			if (flag)
			{
				this._voterList.Add(msg.userName);
			}
		}
	}

	public void OnResetButtonPressed()
	{
		this._optionOneLabel.text = string.Empty;
		this._optionTwoLabel.text = string.Empty;
		this._optionThreeLabel.text = string.Empty;
		this._optionOneCount = 0;
		this._optionTwoCount = 0;
		this._optionThreeCount = 0;
		this._optionOneCountLabel.text = "0";
		this._optionTwoCountLabel.text = "0";
		this._optionThreeCountLabel.text = "0";
		this._voterList.Clear();
	}
}
