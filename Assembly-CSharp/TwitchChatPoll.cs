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
			return;
		}
		Debug.LogWarning("No channel name entered for poll! Enter a channel name and restart the scene.", this);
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
				this._optionOneCountLabel.text = this._optionOneCount.ToString() ?? "";
			}
			else if (msg.chatMessagePlainText.Equals("#2"))
			{
				flag = true;
				this._optionTwoCount++;
				this._optionTwoCountLabel.text = this._optionTwoCount.ToString() ?? "";
			}
			else if (msg.chatMessagePlainText.Equals("#3"))
			{
				flag = true;
				this._optionThreeCount++;
				this._optionThreeCountLabel.text = this._optionThreeCount.ToString() ?? "";
			}
			if (flag)
			{
				this._voterList.Add(msg.userName);
			}
		}
	}

	public void OnResetButtonPressed()
	{
		this._optionOneLabel.text = "";
		this._optionTwoLabel.text = "";
		this._optionThreeLabel.text = "";
		this._optionOneCount = 0;
		this._optionTwoCount = 0;
		this._optionThreeCount = 0;
		this._optionOneCountLabel.text = "0";
		this._optionTwoCountLabel.text = "0";
		this._optionThreeCountLabel.text = "0";
		this._voterList.Clear();
	}
}
