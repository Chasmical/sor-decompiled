using System;
using System.Collections.Generic;
using TwitchChatter;
using UnityEngine;
using UnityEngine.UI;

public class TwitchChatRaffle : MonoBehaviour
{
	public string _raffleChannelName;

	public Text _keywordLabel;

	public Text _buttonLabel;

	public Text _output;

	private List<string> _raffleEntrants;

	private bool _isRaffleStarted;

	private void Awake()
	{
		this._raffleEntrants = new List<string>();
	}

	private void Start()
	{
		if (TwitchChatClient.singleton != null)
		{
			TwitchChatClient.singleton.AddChatListener(new ChatMessageNotificationDelegate(this.OnChatMessage));
		}
		if (!string.IsNullOrEmpty(this._raffleChannelName))
		{
			TwitchChatClient.singleton.JoinChannel(this._raffleChannelName);
		}
		else
		{
			Debug.LogWarning("No channel name entered for raffle! Enter a channel name and restart the scene.", this);
		}
	}

	private void OnDestroy()
	{
		if (TwitchChatClient.singleton != null)
		{
			TwitchChatClient.singleton.RemoveChatListener(new ChatMessageNotificationDelegate(this.OnChatMessage));
		}
	}

	public void OnButtonPress()
	{
		if (this._isRaffleStarted)
		{
			this._isRaffleStarted = false;
			if (this._raffleEntrants.Count > 0)
			{
				this._output.text = this._raffleEntrants[global::UnityEngine.Random.Range(0, this._raffleEntrants.Count)] + " wins!";
			}
			else
			{
				this._output.text = "No winner!";
			}
			this._buttonLabel.text = "Start raffle!";
		}
		else
		{
			this._isRaffleStarted = true;
			this._raffleEntrants.Clear();
			this._buttonLabel.text = "Pick winner!";
		}
	}

	private void Update()
	{
		if (this._isRaffleStarted)
		{
			this._output.text = string.Empty + this._raffleEntrants.Count + " entrants!";
		}
	}

	private void OnChatMessage(ref TwitchChatMessage msg)
	{
		if (this._isRaffleStarted && msg.chatMessagePlainText.ToLower().Equals(this._keywordLabel.text.ToLower()) && !this._raffleEntrants.Contains(msg.userName))
		{
			this._raffleEntrants.Add(msg.userName);
		}
	}
}
