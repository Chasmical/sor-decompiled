using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using Sony.PS4.SavedGame;
using UnityEngine;

public class SonyPS4SavedGames : MonoBehaviour, IScreen
{
	private string iconPathWithinUnity = "Media/StreamingAssets/SaveIcon.png";

	private int levelNum;

	private int score;

	private const int kSaveDataMaxSize = 5242880;

	private MenuStack menuStack;

	private MenuLayout menuMain;

	private Texture2D savedataIcon;

	private void Start()
	{
		this.menuMain = new MenuLayout(this, 450, 34);
		this.menuStack = new MenuStack();
		this.menuStack.SetMenu(this.menuMain);
		Main.OnLog += this.OnLog;
		Main.OnLogWarning += this.OnLogWarning;
		Main.OnLogError += this.OnLogError;
		Sony.PS4.SavedGame.SaveLoad.OnGameSaved += this.OnSavedGameSaved;
		Sony.PS4.SavedGame.SaveLoad.OnGameLoaded += this.OnSavedGameLoaded;
		Sony.PS4.SavedGame.SaveLoad.OnGameDeleted += this.OnSavedGameDeleted;
		Sony.PS4.SavedGame.SaveLoad.OnCanceled += this.OnSavedGameCanceled;
		Sony.PS4.SavedGame.SaveLoad.OnSaveError += this.OnSaveError;
		Sony.PS4.SavedGame.SaveLoad.OnLoadError += this.OnLoadError;
		Sony.PS4.SavedGame.SaveLoad.OnLoadNoData += this.OnLoadNoData;
		Main.Initialise();
	}

	public void Process(MenuStack stack)
	{
		if (stack.GetMenu() == this.menuMain)
		{
			this.MainMenu();
		}
	}

	private void Update()
	{
		Main.Update();
	}

	private void MainMenu()
	{
		this.menuMain.Update();
		if (this.menuMain.AddItem("Save Data", !Sony.PS4.SavedGame.SaveLoad.IsBusy))
		{
			this.MenuSave(true);
		}
		if (this.menuMain.AddItem("Load Data", !Sony.PS4.SavedGame.SaveLoad.IsBusy))
		{
			this.MenuLoad(true);
		}
		if (this.menuMain.AddItem("Delete Data", !Sony.PS4.SavedGame.SaveLoad.IsBusy))
		{
			this.MenuDelete(true);
		}
		if (this.menuMain.AddItem("AutoSave Data Exists", !Sony.PS4.SavedGame.SaveLoad.IsBusy))
		{
			this.MenuExists();
		}
		if (this.menuMain.AddItem("AutoSave Data", !Sony.PS4.SavedGame.SaveLoad.IsBusy))
		{
			this.MenuSave(false);
		}
		if (this.menuMain.AddItem("AutoLoad Data", !Sony.PS4.SavedGame.SaveLoad.IsBusy))
		{
			this.MenuLoad(false);
		}
		if (this.menuMain.AddItem("Delete Auto Data", !Sony.PS4.SavedGame.SaveLoad.IsBusy))
		{
			this.MenuDelete(false);
		}
		if (this.menuMain.AddItem("SaveData Details", !Sony.PS4.SavedGame.SaveLoad.IsBusy))
		{
			this.MenuDetails();
		}
		if (this.menuMain.AddItem("initialise save game system", !Sony.PS4.SavedGame.SaveLoad.IsBusy))
		{
			Main.Initialise();
		}
		if (this.menuMain.AddItem("terminate save game system", !Sony.PS4.SavedGame.SaveLoad.IsBusy))
		{
			Main.Terminate();
		}
	}

	private void SetupGameParams(ref Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams saveParams)
	{
		saveParams.userId = 0;
		saveParams.titleId = null;
		saveParams.dirName = string.Empty;
		saveParams.fileName = "unitySaveData";
	}

	private void MenuSave(bool useDialogs)
	{
		SonyPS4SavedGames.GameData gameData = new SonyPS4SavedGames.GameData();
		gameData.level = 1;
		gameData.score = 123456789;
		byte[] array = gameData.WriteToBuffer();
		Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams savedGameSlotParams = new Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams();
		this.SetupGameParams(ref savedGameSlotParams);
		if (!useDialogs)
		{
			savedGameSlotParams.dirName = "autoSaveData";
			savedGameSlotParams.title = "PS4 AutoSaveData";
			savedGameSlotParams.newTitle = string.Empty;
			savedGameSlotParams.subTitle = "Autosave file";
			savedGameSlotParams.detail = "The autosave file for the Save Game test project ";
			savedGameSlotParams.iconPath = this.GetIconPath();
		}
		else
		{
			bool flag = false;
			while (!flag)
			{
				string text = (DateTime.UtcNow - new DateTime(2016, 1, 1)).TotalSeconds.ToString(CultureInfo.InvariantCulture);
				savedGameSlotParams.title = "Unity PS4 Example SaveGame" + text;
				savedGameSlotParams.newTitle = "A new SaveGame " + text;
				savedGameSlotParams.subTitle = "This can contain summary of the save game " + text;
				savedGameSlotParams.detail = "This can contain much more detail about the save game " + text;
				savedGameSlotParams.iconPath = this.GetIconPath();
				savedGameSlotParams.dirName = "SAVEDATA" + text;
				savedGameSlotParams.searchPath = "SAVEDATA%%";
				OnScreenLog.Add(string.Concat(new string[] { "Checking if ", savedGameSlotParams.title, " ( ", savedGameSlotParams.dirName, " ) exists." }));
				uint num = Sony.PS4.SavedGame.SaveLoad.Exists(savedGameSlotParams);
				if (num != 0U)
				{
					flag = true;
				}
			}
		}
		OnScreenLog.Add("Saving Game... " + savedGameSlotParams.title);
		OnScreenLog.Add(" level: " + gameData.level);
		OnScreenLog.Add(" score: " + gameData.score);
		OnScreenLog.Add(" icon: " + savedGameSlotParams.iconPath);
		OnScreenLog.Add(" Directory: " + savedGameSlotParams.dirName);
		OnScreenLog.Add(" Search Path: " + savedGameSlotParams.searchPath);
		savedGameSlotParams.noSpaceSysMsg = Sony.PS4.SavedGame.SaveLoad.DialogSysmsgType.NOSPACE_CONTINUABLE;
		Sony.PS4.SavedGame.SaveLoad.SaveGame(array, savedGameSlotParams, useDialogs);
	}

	private void MenuExists()
	{
		Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams savedGameSlotParams = new Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams();
		this.SetupGameParams(ref savedGameSlotParams);
		savedGameSlotParams.dirName = "autoSaveData";
		uint num = Sony.PS4.SavedGame.SaveLoad.Exists(savedGameSlotParams);
		if (num == 0U)
		{
			OnScreenLog.Add(string.Format("autoSaveData DOES exist", new object[0]));
		}
		else if (num == 2157903880U)
		{
			OnScreenLog.Add(string.Format("autoSaveData DOES NOT exist", new object[0]));
		}
		else
		{
			OnScreenLog.Add(string.Format("autoSaveData Exists returned 0x{0:X} ", num));
		}
	}

	private string GetIconPath()
	{
		string text = string.Empty;
		if (string.IsNullOrEmpty(text))
		{
			text = "/app0/";
		}
		return text + this.iconPathWithinUnity;
	}

	private void MenuDetails()
	{
		Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams savedGameSlotParams = new Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams();
		this.SetupGameParams(ref savedGameSlotParams);
		savedGameSlotParams.dirName = "autoSaveData";
		Sony.PS4.SavedGame.SaveLoad.SaveGameSlotDetails saveGameSlotDetails;
		uint details = Sony.PS4.SavedGame.SaveLoad.GetDetails(savedGameSlotParams, out saveGameSlotDetails);
		if (details == 0U)
		{
			OnScreenLog.Add(string.Format("title:{0}", saveGameSlotDetails.title));
			OnScreenLog.Add(string.Format("subtitle:{0}", saveGameSlotDetails.subTitle));
			OnScreenLog.Add(string.Format("detail:{0}", saveGameSlotDetails.detail));
			OnScreenLog.Add(string.Format("userParam 0x{0:X} ", saveGameSlotDetails.userParam));
			long num = 10L;
			DateTime dateTime = new DateTime((long)(saveGameSlotDetails.time * (ulong)num));
			OnScreenLog.Add(string.Format("time of savedata {0} ", dateTime.ToString()));
			this.savedataIcon = saveGameSlotDetails.icon;
		}
		else if (details == 2157903880U)
		{
			OnScreenLog.Add(string.Format("SaveData DOES NOT exist", new object[0]));
		}
		else
		{
			OnScreenLog.Add(string.Format("SaveData Exists returned 0x{0:X} ", details));
		}
	}

	private void MenuLoad(bool useDialogs)
	{
		Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams savedGameSlotParams = new Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams();
		this.SetupGameParams(ref savedGameSlotParams);
		if (!useDialogs)
		{
			savedGameSlotParams.dirName = "autoSaveData";
		}
		else
		{
			savedGameSlotParams.searchPath = "SAVEDATA%%";
		}
		Sony.PS4.SavedGame.SaveLoad.LoadGame(savedGameSlotParams, useDialogs);
	}

	private void MenuDelete(bool useDialogs)
	{
		Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams savedGameSlotParams = new Sony.PS4.SavedGame.SaveLoad.SavedGameSlotParams();
		this.SetupGameParams(ref savedGameSlotParams);
		if (!useDialogs)
		{
			savedGameSlotParams.dirName = "autoSaveData";
		}
		Sony.PS4.SavedGame.SaveLoad.Delete(savedGameSlotParams, useDialogs);
	}

	private void OnGUI()
	{
		MenuLayout menu = this.menuStack.GetMenu();
		menu.GetOwner().Process(this.menuStack);
		this.ShowDialogState();
		if (this.savedataIcon != null)
		{
			GUI.DrawTexture(new Rect(64f, 64f, (float)this.savedataIcon.width, (float)this.savedataIcon.height), this.savedataIcon);
		}
	}

	private void ShowDialogState()
	{
		GUIStyle style = GUI.skin.GetStyle("Label");
		style.fontSize = 16;
		style.alignment = TextAnchor.UpperLeft;
		style.wordWrap = false;
		string text = ((!Sony.PS4.SavedGame.SaveLoad.IsDialogOpen) ? "Dlg Closed" : "Dlg Open");
		GUI.Label(new Rect((float)(Screen.width - 100), 0f, (float)(Screen.width - 1), style.lineHeight * 2f), text, style);
		text = ((!Sony.PS4.SavedGame.SaveLoad.IsBusy) ? "Not Busy" : "Busy");
		GUI.Label(new Rect((float)(Screen.width - 100), style.lineHeight * 2f, (float)(Screen.width - 1), style.lineHeight * 2f), text, style);
	}

	private void OnLog(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("OnLog: " + msg.Text);
	}

	private void OnLogWarning(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("WARNING: " + msg.Text);
	}

	private void OnLogError(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("OnLogError: " + msg.Text);
	}

	private void OnSavedGameSaved(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Game Saved!");
	}

	private void OnSavedGameDeleted(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Game deleted!");
	}

	private void OnSavedGameLoaded(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Game Loaded...");
		byte[] loadedGame = Sony.PS4.SavedGame.SaveLoad.GetLoadedGame();
		if (loadedGame != null)
		{
			SonyPS4SavedGames.GameData gameData = new SonyPS4SavedGames.GameData();
			gameData.ReadFromBuffer(loadedGame);
			OnScreenLog.Add(" level: " + gameData.level);
			OnScreenLog.Add(" score: " + gameData.score);
		}
		else
		{
			OnScreenLog.Add(" ERROR: No data");
		}
	}

	private void OnSavedGameCanceled(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Canceled");
	}

	private void OnSaveError(Messages.PluginMessage msg)
	{
		if (msg.data != IntPtr.Zero)
		{
			OnScreenLog.Add("save result code : 0x" + Marshal.ReadInt32(msg.data).ToString("X"));
		}
		OnScreenLog.Add(string.Format("OnSaveError : {0}", msg.type.ToString()));
	}

	private void OnLoadError(Messages.PluginMessage msg)
	{
		if (msg.data != IntPtr.Zero)
		{
			OnScreenLog.Add("load result code : 0x" + Marshal.ReadInt32(msg.data).ToString("X"));
		}
		OnScreenLog.Add("Failed to load");
	}

	private void OnLoadNoData(Messages.PluginMessage msg)
	{
		OnScreenLog.Add("Nothing to load");
	}

	private class GameData
	{
		public int level;

		public int score;

		public byte[] WriteToBuffer()
		{
			MemoryStream memoryStream = new MemoryStream(5242880);
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write(this.level);
			binaryWriter.Write(this.score);
			binaryWriter.Close();
			return memoryStream.GetBuffer();
		}

		public void ReadFromBuffer(byte[] buffer)
		{
			MemoryStream memoryStream = new MemoryStream(buffer);
			BinaryReader binaryReader = new BinaryReader(memoryStream);
			this.level = binaryReader.ReadInt32();
			this.score = binaryReader.ReadInt32();
			binaryReader.Close();
		}
	}

	private struct SaveResult
	{
		public int resultCode;
	}
}
