using System;
using UnityEngine;

[Serializable]
public class TechSettingsSaveData
{
	public bool setupFirstTime;

	public string lightingType;

	public bool vSyncEnabled;

	public bool softwareCursor;

	public int monitorNum;

	public int resNum;

	public bool fullScreen;

	public FullScreenMode fullScreenMode;

	public string player1Controller;

	public string player2Controller;

	public ControllerScheme player1Keyboard;

	public ControllerScheme player1Gamepad;

	public ControllerScheme player2Gamepad;

	public string currentVersion;

	public int saveSlot;
}
