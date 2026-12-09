using System;
using System.Collections.Generic;
using UnityEngine;

public class OnScreenLog : MonoBehaviour
{
	private static int msgCount = 0;

	private static List<string> log = new List<string>();

	private static int maxLines = 16;

	private static int fontSize = 24;

	private int frameCount;

	private void Start()
	{
	}

	private void Update()
	{
		this.frameCount++;
	}

	private void OnGUI()
	{
		GUIStyle style = GUI.skin.GetStyle("Label");
		style.fontSize = OnScreenLog.fontSize;
		style.alignment = TextAnchor.UpperLeft;
		style.wordWrap = false;
		float num = 0f;
		string text = string.Empty;
		foreach (string text2 in OnScreenLog.log)
		{
			text = text + " " + text2;
			text += "\n";
			num += style.lineHeight;
		}
		num += 6f;
		GUI.Label(new Rect(0f, 0f, (float)(Screen.width - 1), num), text, style);
		num = style.lineHeight + 4f;
		GUI.Label(new Rect((float)(Screen.width - 100), (float)(Screen.height - 100), (float)(Screen.width - 1), num), this.frameCount.ToString());
	}

	public static void Add(string msg)
	{
		string text = msg.Replace("\r", " ");
		text = text.Replace("\n", " ");
		Console.WriteLine("[APP] " + text);
		OnScreenLog.log.Add(text);
		OnScreenLog.msgCount++;
		if (OnScreenLog.msgCount > OnScreenLog.maxLines)
		{
			OnScreenLog.log.RemoveAt(0);
		}
	}
}
