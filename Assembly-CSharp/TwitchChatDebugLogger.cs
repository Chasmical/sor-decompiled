using System;
using TwitchChatter;
using UnityEngine;

[RequireComponent(typeof(TwitchChatClient))]
public class TwitchChatDebugLogger : MonoBehaviour
{
	public bool printChatMessages;

	public bool printServerMessages;

	public bool printWhispers;

	private void Start()
	{
		if (TwitchChatClient.singleton != null)
		{
			TwitchChatClient.singleton.AddChatListener(new ChatMessageNotificationDelegate(this.OnChatMessage));
			TwitchChatClient.singleton.AddServerListener(new ServerMessageNotificationDelegate(this.OnServerMessage));
			TwitchChatClient.singleton.AddWhisperListener(new WhisperMessageNotificationDelegate(this.OnWhisper));
		}
	}

	private void OnDestroy()
	{
		if (TwitchChatClient.singleton != null)
		{
			TwitchChatClient.singleton.RemoveChatListener(new ChatMessageNotificationDelegate(this.OnChatMessage));
			TwitchChatClient.singleton.RemoveServerListener(new ServerMessageNotificationDelegate(this.OnServerMessage));
			TwitchChatClient.singleton.RemoveWhisperListener(new WhisperMessageNotificationDelegate(this.OnWhisper));
		}
	}

	private void OnChatMessage(ref TwitchChatMessage msg)
	{
		if (this.printChatMessages)
		{
			Debug.Log(string.Concat(new string[] { "TwitchChatter: ", msg.userName, "(", msg.channelName, "): ", msg.chatMessagePlainText }));
		}
	}

	private void OnServerMessage(ref TwitchServerMessage msg)
	{
		if (this.printServerMessages)
		{
			Debug.Log("TwitchChatter: " + msg.rawText);
		}
	}

	private void OnWhisper(ref TwitchChatMessage msg)
	{
		if (this.printWhispers)
		{
			Debug.Log("TwitchChatter: " + msg.userName + "(whisper): " + msg.chatMessagePlainText);
		}
	}
}
