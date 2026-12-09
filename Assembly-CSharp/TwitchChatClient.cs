using System;
using TwitchChatter;
using UnityEngine;

public class TwitchChatClient : MonoBehaviour
{
	[SerializeField]
	[Tooltip("User name to use when connecting to Twitch chat and sending messages.")]
	private string _userName;

	[SerializeField]
	[Tooltip("OAuth password to use when connecting to Twitch chat. Visit https://twitchapps.com/tmi/ to get yours.")]
	private string _oAuthPassword;

	[SerializeField]
	[Tooltip("These channels will be joined when this component's Awake function is called.")]
	private string[] _autoJoinChannels;

	[SerializeField]
	[Tooltip("Enable whispers immediately upon Awake. You must specify a user name and OAuth password for whispers to function.")]
	private bool _autoEnableWhispers;

	private static TwitchChatClient _singleton;

	private TwitchChatClientInternal _internalClient;

	public string userName
	{
		get
		{
			return this._userName;
		}
		set
		{
			this._userName = value;
		}
	}

	public string oAuthPassword
	{
		get
		{
			return this._oAuthPassword;
		}
		set
		{
			this._oAuthPassword = value;
		}
	}

	public string[] autoJoinChannels
	{
		get
		{
			return this._autoJoinChannels;
		}
		set
		{
			this._autoJoinChannels = value;
		}
	}

	public bool autoEnableWhispers
	{
		get
		{
			return this._autoEnableWhispers;
		}
		set
		{
			this._autoEnableWhispers = value;
		}
	}

	public bool isConnected
	{
		get
		{
			return this._internalClient != null && this._internalClient.isConnected;
		}
	}

	public bool isWhispersEnabled
	{
		get
		{
			return this._internalClient != null && this._internalClient.isWhispersEnabled;
		}
	}

	public static TwitchChatClient singleton
	{
		get
		{
			return TwitchChatClient._singleton;
		}
	}

	public void AddChatListener(ChatMessageNotificationDelegate func)
	{
		this._internalClient.AddChatListener(func);
	}

	public void RemoveChatListener(ChatMessageNotificationDelegate func)
	{
		this._internalClient.RemoveChatListener(func);
	}

	public void AddServerListener(ServerMessageNotificationDelegate func)
	{
		this._internalClient.AddServerListener(func);
	}

	public void RemoveServerListener(ServerMessageNotificationDelegate func)
	{
		this._internalClient.RemoveServerListener(func);
	}

	public void AddChannelJoinedListener(ChannelJoinedNotificationDelegate func)
	{
		this._internalClient.AddChannelJoinedListener(func);
	}

	public void RemoveChannelJoinedListener(ChannelJoinedNotificationDelegate func)
	{
		this._internalClient.RemoveChannelJoinedListener(func);
	}

	public void JoinChannel(string channelName)
	{
		this._internalClient.JoinChannel(this._userName, this._oAuthPassword, channelName);
	}

	public void LeaveChannel(string channelName)
	{
		this._internalClient.LeaveChannel(channelName);
	}

	public void SendMessage(string channelName, string msg)
	{
		this._internalClient.SendMessage(channelName, msg);
	}

	public void EnableWhispers()
	{
		if (string.IsNullOrEmpty(this._userName) || string.IsNullOrEmpty(this._oAuthPassword))
		{
			Debug.LogWarning("A valid user name and OAuth password must be provided to receive whispers. Ensure the _userName and _oAuthPassword members in TwitchChatClient are initialized.", this);
		}
		else
		{
			this._internalClient.EnableWhispers(this._userName, this._oAuthPassword);
		}
	}

	public void AddWhisperListener(WhisperMessageNotificationDelegate func)
	{
		this._internalClient.AddWhisperListener(func);
	}

	public void RemoveWhisperListener(WhisperMessageNotificationDelegate func)
	{
		this._internalClient.RemoveWhisperListener(func);
	}

	public void AddWhispersEnabledListener(WhispersEnabledNotificationDelegate func)
	{
		this._internalClient.AddWhispersEnabledListener(func);
	}

	public void RemoveWhispersEnabledListener(WhispersEnabledNotificationDelegate func)
	{
		this._internalClient.RemoveWhispersEnabledListener(func);
	}

	public void SendWhisper(string userName, string msg)
	{
		this._internalClient.SendWhisper(userName, msg);
	}

	public void Disconnect()
	{
		this._internalClient.Disconnect();
	}

	private void Awake()
	{
		TwitchChatClient._singleton = this;
		this._internalClient = TwitchChatClientInternal.singleton;
		this._internalClient.Awake();
		if (this._autoJoinChannels != null && this._autoJoinChannels.Length > 0)
		{
			foreach (string text in this._autoJoinChannels)
			{
				this.JoinChannel(text);
			}
		}
		if (this._autoEnableWhispers && !string.IsNullOrEmpty(this._userName) && !string.IsNullOrEmpty(this._oAuthPassword))
		{
			this.EnableWhispers();
		}
	}

	private void Update()
	{
		if (this._internalClient != null)
		{
			this._internalClient.Update();
		}
	}

	private void OnDestroy()
	{
		if (this._internalClient != null)
		{
			this._internalClient.OnDestroy();
			this._internalClient = null;
		}
		TwitchChatClient._singleton = null;
	}
}
