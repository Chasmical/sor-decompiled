using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.Serialization.Formatters.Binary;
using Rewired;
using UnityEngine;

public class SaveLoad : MonoBehaviour
{
	private GameController gc;

	public List<string> buildsToBeCleared = new List<string>();

	public List<string> controlsToBeCleared = new List<string>();

	public int couldNotCreateFile;

	public int settingsLoadTries;

	public int techSettingsLoadTries;

	public bool savingSettings;

	public bool savingTechSettings;

	public bool loadedSettings;

	public bool loadedTechSettings;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	public void SetBuildsToBeCleared()
	{
		this.buildsToBeCleared.Add("IGF Alpha");
		this.buildsToBeCleared.Add("Alpha 2");
		this.buildsToBeCleared.Add("Alpha 3");
		this.buildsToBeCleared.Add("Alpha 4");
		this.buildsToBeCleared.Add("Alpha 5");
		this.buildsToBeCleared.Add("Alpha 6");
		this.buildsToBeCleared.Add("Alpha 7");
		this.buildsToBeCleared.Add("Alpha 8");
		this.buildsToBeCleared.Add("Alpha 9");
		this.buildsToBeCleared.Add("Alpha 10");
		this.buildsToBeCleared.Add("Alpha 11");
		this.buildsToBeCleared.Add("Alpha 12");
		this.buildsToBeCleared.Add("Alpha 13");
		this.buildsToBeCleared.Add("Alpha 14");
		this.buildsToBeCleared.Add("Alpha 14.9");
		this.buildsToBeCleared.Add("Alpha 14.91");
		this.buildsToBeCleared.Add("Alpha 15b1");
		this.buildsToBeCleared.Add("Alpha 15b2");
		this.buildsToBeCleared.Add("Alpha 15b3");
		this.buildsToBeCleared.Add("Alpha 15b4");
		this.buildsToBeCleared.Add("Alpha 15b5");
		this.buildsToBeCleared.Add("Alpha 15b6");
		this.buildsToBeCleared.Add("Alpha 15b7");
		this.buildsToBeCleared.Add("Alpha 15b8");
		this.buildsToBeCleared.Add("Alpha 15b9");
		this.buildsToBeCleared.Add("Alpha 15b10");
		this.buildsToBeCleared.Add("Alpha 15b11");
		this.buildsToBeCleared.Add("Alpha 15b12");
		this.buildsToBeCleared.Add("Alpha 15b13");
		this.buildsToBeCleared.Add("Alpha 15b14");
		this.buildsToBeCleared.Add("Alpha 15b15");
		this.buildsToBeCleared.Add("Alpha 15b16");
		this.buildsToBeCleared.Add("Alpha 15b17");
		this.buildsToBeCleared.Add("Free 16");
		this.buildsToBeCleared.Add("Free 19");
		this.buildsToBeCleared.Add("Free 28");
		this.buildsToBeCleared.Add("Free 31");
		this.buildsToBeCleared.Add("Free 36");
		this.buildsToBeCleared.Add("Free 55");
		this.controlsToBeCleared.Add("IGF Alpha");
		this.controlsToBeCleared.Add("Alpha 2");
		this.controlsToBeCleared.Add("Alpha 3");
		this.controlsToBeCleared.Add("Alpha 4");
		this.controlsToBeCleared.Add("Alpha 5");
		this.controlsToBeCleared.Add("Alpha 6");
		this.controlsToBeCleared.Add("Alpha 7");
		this.controlsToBeCleared.Add("Alpha 8");
		this.controlsToBeCleared.Add("Alpha 9");
		this.controlsToBeCleared.Add("Alpha 10");
		this.controlsToBeCleared.Add("Alpha 11");
		this.controlsToBeCleared.Add("Alpha 12");
		this.controlsToBeCleared.Add("Alpha 13");
		this.controlsToBeCleared.Add("Alpha 14");
		this.controlsToBeCleared.Add("Alpha 14.9");
		this.controlsToBeCleared.Add("Alpha 14.91");
		this.controlsToBeCleared.Add("Alpha 15b1");
		this.controlsToBeCleared.Add("Alpha 15b2");
		this.controlsToBeCleared.Add("Alpha 15b3");
		this.controlsToBeCleared.Add("Alpha 15b4");
		this.controlsToBeCleared.Add("Alpha 15b5");
		this.controlsToBeCleared.Add("Alpha 15b6");
		this.controlsToBeCleared.Add("Alpha 15b7");
		this.controlsToBeCleared.Add("Alpha 15b8");
		this.controlsToBeCleared.Add("Alpha 15b9");
		this.controlsToBeCleared.Add("Alpha 15b10");
		this.controlsToBeCleared.Add("Alpha 15b11");
		this.controlsToBeCleared.Add("Alpha 15b12");
		this.controlsToBeCleared.Add("Alpha 15b13");
		this.controlsToBeCleared.Add("Alpha 15b14");
		this.controlsToBeCleared.Add("Alpha 15b15");
		this.controlsToBeCleared.Add("Alpha 15b16");
		this.controlsToBeCleared.Add("Alpha 15b17");
		this.controlsToBeCleared.Add("Free 16");
		this.controlsToBeCleared.Add("Free 19");
		this.controlsToBeCleared.Add("Free 28");
		this.controlsToBeCleared.Add("Free 31");
		this.controlsToBeCleared.Add("Free 36");
		this.controlsToBeCleared.Add("Free 55");
		this.controlsToBeCleared.Add("Alpha 20");
		this.controlsToBeCleared.Add("Alpha 20b");
		this.controlsToBeCleared.Add("Alpha 20c");
		this.controlsToBeCleared.Add("Alpha 20d");
		this.controlsToBeCleared.Add("Alpha 20e");
		this.controlsToBeCleared.Add("Alpha 20f");
		this.controlsToBeCleared.Add("Alpha 20g");
		this.controlsToBeCleared.Add("Alpha 20h");
		this.controlsToBeCleared.Add("Alpha 20i");
		this.controlsToBeCleared.Add("Alpha 21");
		this.controlsToBeCleared.Add("Alpha 21b");
		this.controlsToBeCleared.Add("Alpha 22f");
		this.controlsToBeCleared.Add("Alpha 23");
		this.controlsToBeCleared.Add("Alpha 23b");
		this.controlsToBeCleared.Add("Alpha 23c");
		this.controlsToBeCleared.Add("Alpha 23d");
		this.controlsToBeCleared.Add("Alpha 23e");
		this.controlsToBeCleared.Add("Alpha 23f");
		this.controlsToBeCleared.Add("Alpha 24");
		this.controlsToBeCleared.Add("Alpha 24b");
		this.controlsToBeCleared.Add("Alpha 24c");
		this.controlsToBeCleared.Add("Alpha 25");
		this.controlsToBeCleared.Add("Alpha 25b");
		this.controlsToBeCleared.Add("Alpha 25c");
		this.controlsToBeCleared.Add("Alpha 26");
		this.controlsToBeCleared.Add("Alpha 27");
		this.controlsToBeCleared.Add("Alpha 28");
		this.controlsToBeCleared.Add("Alpha 28b");
		this.controlsToBeCleared.Add("Alpha 28c");
		this.controlsToBeCleared.Add("Alpha 28d");
		this.controlsToBeCleared.Add("Alpha 29");
		this.controlsToBeCleared.Add("Alpha 29b");
		this.controlsToBeCleared.Add("Alpha 29c");
		this.controlsToBeCleared.Add("Alpha 29d");
		this.controlsToBeCleared.Add("Alpha 29e");
		this.controlsToBeCleared.Add("Alpha 29f");
		this.controlsToBeCleared.Add("Alpha 29f1");
		this.controlsToBeCleared.Add("Alpha 29f2");
	}

	public void SaveSettings()
	{
		if (!this.savingSettings && !this.gc.debugMode)
		{
			this.savingSettings = true;
			base.StartCoroutine(this.SaveSettings2());
		}
	}

	public IEnumerator SaveSettings2()
	{
		yield return new WaitForEndOfFrame();
		this.savingSettings = false;
		bool flag = true;
		this.gc = GameController.gameController;
		string text = Application.persistentDataPath;
		if (!this.gc.consoleVersion || this.gc.fakeConsole)
		{
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
				if (!Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder + "/"))
				{
					Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder + "/");
				}
			}
			if (!Directory.Exists(text + "/CloudData/"))
			{
				Directory.CreateDirectory(text + "/CloudData/");
			}
			if (!Directory.Exists(text + "/CloudData/"))
			{
				Debug.LogError("Could not create directory");
				flag = false;
			}
		}
		if (flag)
		{
			try
			{
				SettingsSaveData settingsSaveData = new SettingsSaveData();
				settingsSaveData.musicVolume = this.gc.sessionDataBig.musicVolume;
				settingsSaveData.SFXVolume = this.gc.sessionDataBig.SFXVolume;
				settingsSaveData.gameLanguage = this.gc.sessionDataBig.gameLanguage;
				settingsSaveData.screenShakeDisabled = this.gc.sessionDataBig.screenShakeDisabled;
				try
				{
					settingsSaveData.screenShakeHalved = this.gc.sessionDataBig.screenShakeHalved;
				}
				catch
				{
				}
				settingsSaveData.freezeFramesDisabled = this.gc.sessionDataBig.freezeFramesDisabled;
				settingsSaveData.damageNumbersDisabled = this.gc.sessionDataBig.damageNumbersDisabled;
				settingsSaveData.objectGlowDisabled = this.gc.sessionDataBig.objectGlowDisabled;
				settingsSaveData.autoSortInventory = this.gc.sessionDataBig.autoSortInventory;
				settingsSaveData.autoAim = this.gc.sessionDataBig.autoAim;
				settingsSaveData.pvp = this.gc.sessionDataBig.pvp;
				settingsSaveData.trackpadMode = this.gc.sessionDataBig.trackpadMode;
				settingsSaveData.showPlayerIdentifier = this.gc.sessionDataBig.showPlayerIdentifier;
				try
				{
					settingsSaveData.noShowNPCIdentifier = this.gc.sessionDataBig.noShowNPCIdentifier;
				}
				catch
				{
				}
				settingsSaveData.timerOn = this.gc.sessionDataBig.timerOn;
				try
				{
					settingsSaveData.profanityFilter = this.gc.sessionDataBig.profanityFilter;
				}
				catch
				{
				}
				settingsSaveData.multLANPlayerName = this.gc.sessionDataBig.multLANPlayerName;
				settingsSaveData.multLANLevelSetting = this.gc.sessionDataBig.multLANLevelSetting;
				settingsSaveData.multInternetLevelSetting = this.gc.sessionDataBig.multInternetLevelSetting;
				settingsSaveData.multHostPort = this.gc.sessionDataBig.multHostPort;
				settingsSaveData.multIPAddress = this.gc.sessionDataBig.multIPAddress;
				settingsSaveData.multClientPort = this.gc.sessionDataBig.multClientPort;
				settingsSaveData.multGameTitle = this.gc.sessionDataBig.multGameTitle;
				settingsSaveData.multPassword = this.gc.sessionDataBig.multPassword;
				settingsSaveData.multPlayerLimit = this.gc.sessionDataBig.multPlayerLimit;
				settingsSaveData.multFilter = this.gc.sessionDataBig.multFilter;
				settingsSaveData.slowMotionMenus = this.gc.sessionDataBig.slowMotionMenus;
				settingsSaveData.slowMotionCinematic = this.gc.sessionDataBig.slowMotionCinematic;
				settingsSaveData.autoEquipWeapons = this.gc.sessionDataBig.autoEquipWeapons;
				settingsSaveData.bloodEnabled = this.gc.sessionDataBig.bloodEnabled;
				settingsSaveData.soundWhenUnfocused = this.gc.sessionDataBig.soundWhenUnfocused;
				settingsSaveData.alienFXEnabled = this.gc.sessionDataBig.alienFXEnabled;
				settingsSaveData.fontSelection = this.gc.sessionDataBig.fontSelection;
				settingsSaveData.endLevelTimer = this.gc.sessionDataBig.endLevelTimer;
				settingsSaveData.splitScreenMode = this.gc.sessionDataBig.splitScreenMode;
				settingsSaveData.splitScreenModeFourPlayer = this.gc.sessionDataBig.splitScreenModeFourPlayer;
				settingsSaveData.cameraSpeedKeyboard = this.gc.sessionDataBig.cameraSpeedKeyboard;
				settingsSaveData.cameraSpeedG1 = this.gc.sessionDataBig.cameraSpeedG1;
				settingsSaveData.cameraSpeedG2 = this.gc.sessionDataBig.cameraSpeedG2;
				settingsSaveData.cameraSpeedG3 = this.gc.sessionDataBig.cameraSpeedG3;
				settingsSaveData.cameraSpeedG4 = this.gc.sessionDataBig.cameraSpeedG4;
				settingsSaveData.vibrationG1 = this.gc.sessionDataBig.vibrationG1;
				settingsSaveData.vibrationG2 = this.gc.sessionDataBig.vibrationG2;
				settingsSaveData.vibrationG3 = this.gc.sessionDataBig.vibrationG3;
				settingsSaveData.vibrationG4 = this.gc.sessionDataBig.vibrationG4;
				settingsSaveData.buttonImagesG1 = this.gc.sessionDataBig.buttonImagesG1;
				settingsSaveData.buttonImagesG2 = this.gc.sessionDataBig.buttonImagesG2;
				settingsSaveData.buttonImagesG3 = this.gc.sessionDataBig.buttonImagesG3;
				settingsSaveData.buttonImagesG4 = this.gc.sessionDataBig.buttonImagesG4;
				settingsSaveData.swapMouseButtons = this.gc.sessionDataBig.swapMouseButtons;
				settingsSaveData.minimapSetting = this.gc.sessionDataBig.minimapSetting;
				settingsSaveData.twitchOn = this.gc.sessionDataBig.twitchOn;
				settingsSaveData.twitchName = this.gc.sessionDataBig.twitchName;
				settingsSaveData.twitchChannel = this.gc.sessionDataBig.twitchChannel;
				settingsSaveData.twitchOAuth = this.gc.sessionDataBig.twitchOAuth;
				settingsSaveData.twitchVoteDuration = this.gc.sessionDataBig.twitchVoteDuration;
				settingsSaveData.twitchTraits = this.gc.sessionDataBig.twitchTraits;
				settingsSaveData.twitchLevelFeelings = this.gc.sessionDataBig.twitchLevelFeelings;
				settingsSaveData.twitchRewards = this.gc.sessionDataBig.twitchRewards;
				settingsSaveData.fanTranslationsOn = this.gc.sessionDataBig.fanTranslationsOn;
				settingsSaveData.specialCharacterSizeFitting = this.gc.sessionDataBig.specialCharacterSizeFitting;
				settingsSaveData.usePolishCharacters = this.gc.sessionDataBig.usePolishCharacters;
				settingsSaveData.regionSetting = this.gc.sessionDataBig.regionSetting;
				settingsSaveData.joystickAssignments = this.gc.sessionDataBig.joystickAssignments;
				settingsSaveData.proTips = this.gc.sessionDataBig.proTips;
				settingsSaveData.earlyProTips = this.gc.sessionDataBig.earlyProTips;
				settingsSaveData.finishedEarlyProTips = this.gc.sessionDataBig.finishedEarlyProTips;
				string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
				if (this.gc.consoleVersion && !this.gc.fakeConsole)
				{
					this.gc.consoleFunctions.SaveData(settingsSaveData, saveSlotText + "GameSettings");
				}
				else if (this.gc.usingUWP)
				{
					this.gc.uwpFunctions.SaveData(settingsSaveData, saveSlotText + "GameSettings");
				}
				else
				{
					if (this.gc.usingUWP)
					{
						BinaryFormatter binaryFormatter = new BinaryFormatter();
						FileStream fileStream = File.Create(text + "/CloudData/" + saveSlotText + "GameSettings.dat");
						binaryFormatter.Serialize(fileStream, settingsSaveData);
						fileStream.Close();
					}
					else
					{
						BinaryFormatter binaryFormatter2 = new BinaryFormatter();
						FileStream fileStream2 = File.Create(text + "/CloudData/Temp.dat");
						if (!File.Exists(text + "/CloudData/" + saveSlotText + "GameSettings.dat"))
						{
							File.Create(text + "/CloudData/" + saveSlotText + "GameSettings.dat");
						}
						binaryFormatter2.Serialize(fileStream2, settingsSaveData);
						fileStream2.Close();
						File.Replace(text + "/CloudData/Temp.dat", text + "/CloudData/" + saveSlotText + "GameSettings.dat", text + "/BackupData/" + saveSlotText + "BackupGameSettings.dat");
						if (this.gc.usingGDK)
						{
							this.gc.gdkFunctions.SaveData(settingsSaveData, saveSlotText + "GameSettings", binaryFormatter2);
						}
					}
					base.StartCoroutine(this.BackupGameSettings(text, saveSlotText, settingsSaveData));
					this.gc.steamGog.CloudSave(text + "/CloudData/" + saveSlotText + "GameSettings.dat");
				}
				yield break;
			}
			catch
			{
				Debug.LogError("Couldn't save settings data!");
				yield break;
			}
		}
		yield break;
	}

	private IEnumerator BackupGameSettings(string myDataPath, string saveSlot, SettingsSaveData data)
	{
		yield return new WaitForSeconds(1f);
		if (this.gc.usingUWP)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream = File.Create(myDataPath + "/BackupData/" + saveSlot + "BackupGameSettings.dat");
			binaryFormatter.Serialize(fileStream, data);
			fileStream.Close();
		}
		else
		{
			BinaryFormatter binaryFormatter2 = new BinaryFormatter();
			FileStream fileStream2 = File.Create(myDataPath + "/BackupData/Temp.dat");
			binaryFormatter2.Serialize(fileStream2, data);
			fileStream2.Close();
			File.Replace(myDataPath + "/BackupData/Temp.dat", myDataPath + "/BackupData/" + saveSlot + "BackupGameSettings.dat", myDataPath + "/BackupData/" + saveSlot + "BackupGameSettings2.dat");
		}
		yield break;
	}

	public void SaveTechSettings()
	{
		this.SaveTechSettings(false);
	}

	public void SaveTechSettings(bool firstTime)
	{
		if (!this.savingTechSettings && !this.gc.debugMode)
		{
			this.savingTechSettings = true;
			base.StartCoroutine(this.SaveTechSettings2(firstTime));
		}
	}

	public IEnumerator SaveTechSettings2(bool firstTime)
	{
		yield return new WaitForEndOfFrame();
		this.savingTechSettings = false;
		this.gc = GameController.gameController;
		try
		{
			TechSettingsSaveData techSettingsSaveData = new TechSettingsSaveData();
			if (firstTime || this.gc.sessionDataBig.setupFirstTime)
			{
				techSettingsSaveData.setupFirstTime = true;
				this.gc.sessionDataBig.setupFirstTime = true;
			}
			techSettingsSaveData.lightingType = this.gc.sessionDataBig.lightingType;
			techSettingsSaveData.vSyncEnabled = this.gc.sessionDataBig.vSyncEnabled;
			techSettingsSaveData.softwareCursor = this.gc.sessionDataBig.softwareCursor;
			techSettingsSaveData.monitorNum = this.gc.sessionDataBig.monitorNum;
			techSettingsSaveData.resNum = this.gc.sessionDataBig.resNum;
			techSettingsSaveData.fullScreen = this.gc.sessionDataBig.fullScreen;
			techSettingsSaveData.fullScreenMode = this.gc.sessionDataBig.fullScreenMode;
			techSettingsSaveData.player1Controller = this.gc.sessionDataBig.player1Controller;
			techSettingsSaveData.player2Controller = this.gc.sessionDataBig.player2Controller;
			techSettingsSaveData.player1Keyboard = this.gc.sessionDataBig.player1Keyboard;
			techSettingsSaveData.player1Gamepad = this.gc.sessionDataBig.player1Gamepad;
			techSettingsSaveData.player2Gamepad = this.gc.sessionDataBig.player2Gamepad;
			techSettingsSaveData.currentVersion = this.gc.version;
			techSettingsSaveData.saveSlot = this.gc.sessionDataBig.saveSlot;
			if (this.gc.consoleVersion && !this.gc.fakeConsole)
			{
				ConsoleFunctions consoleFunctions = this.gc.consoleFunctions;
				object obj = techSettingsSaveData;
				TechSettingsSaveData techSettingsSaveData2 = techSettingsSaveData;
				consoleFunctions.SaveData(obj, ((techSettingsSaveData2 != null) ? techSettingsSaveData2.ToString() : null) + "TechSettings");
			}
			else if (this.gc.usingUWP)
			{
				this.gc.uwpFunctions.SaveData(techSettingsSaveData, "TechSettings");
			}
			else
			{
				string text = Application.persistentDataPath;
				if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
				{
					text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
				}
				if (this.gc.usingUWP)
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Create(text + "/TechSettings.dat");
					binaryFormatter.Serialize(fileStream, techSettingsSaveData);
					fileStream.Close();
				}
				else
				{
					BinaryFormatter binaryFormatter2 = new BinaryFormatter();
					FileStream fileStream2 = File.Create(text + "/Temp.dat");
					if (!File.Exists(text + "/TechSettings.dat"))
					{
						File.Create(text + "/TechSettings.dat");
					}
					binaryFormatter2.Serialize(fileStream2, techSettingsSaveData);
					fileStream2.Close();
					File.Replace(text + "/Temp.dat", text + "/TechSettings.dat", text + "/BackupData/BackupTechSettings.dat");
					if (this.gc.usingGDK)
					{
						this.gc.gdkFunctions.SaveData(techSettingsSaveData, "TechSettings", binaryFormatter2);
					}
				}
				base.StartCoroutine(this.BackupTechSettings(text, techSettingsSaveData));
			}
			yield break;
		}
		catch
		{
			Debug.LogError("Couldn't save tech settings data!");
			yield break;
		}
		yield break;
	}

	private IEnumerator BackupTechSettings(string myDataPath, TechSettingsSaveData data)
	{
		yield return new WaitForSeconds(1f);
		if (this.gc.usingUWP)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream = File.Create(myDataPath + "/BackupData/BackupTechSettings.dat");
			binaryFormatter.Serialize(fileStream, data);
			fileStream.Close();
		}
		else
		{
			BinaryFormatter binaryFormatter2 = new BinaryFormatter();
			FileStream fileStream2 = File.Create(myDataPath + "/BackupData/Temp.dat");
			binaryFormatter2.Serialize(fileStream2, data);
			fileStream2.Close();
			File.Replace(myDataPath + "/BackupData/Temp.dat", myDataPath + "/BackupData/BackupTechSettings.dat", myDataPath + "/BackupData/BackupTechSettings2.dat");
		}
		yield break;
	}

	public void LoadSettings(bool secondTry)
	{
		this.gc = GameController.gameController;
		string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
		string text = "/CloudData/" + saveSlotText + "GameSettings.dat";
		if (secondTry)
		{
			text = "/BackupData/" + saveSlotText + "BackupGameSettings2.dat";
		}
		if (this.gc.consoleVersion && !this.gc.fakeConsole)
		{
			this.gc.consoleFunctions.LoadData(saveSlotText + "GameSettings", "LoadSettings", secondTry);
			return;
		}
		if (this.gc.usingUWP)
		{
			this.gc.uwpFunctions.LoadData(saveSlotText + "GameSettings", "LoadSettings", secondTry);
			return;
		}
		if (this.gc.usingGDK)
		{
			this.gc.gdkFunctions.LoadData(saveSlotText + "GameSettings", "LoadSettings", secondTry);
			return;
		}
		string text2 = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (File.Exists(text2 + text))
		{
			this.LoadSettings2(secondTry, true, null);
			return;
		}
		this.LoadSettings2(secondTry, false, null);
	}

	public void LoadSettings2(bool secondTry, bool foundFile, object mySaveObject)
	{
		this.gc = GameController.gameController;
		string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
		string text = "/CloudData/" + saveSlotText + "GameSettings.dat";
		if (secondTry)
		{
			text = "/BackupData/" + saveSlotText + "BackupGameSettings2.dat";
		}
		Debug.Log("LOADSETTINGS2: " + foundFile.ToString());
		if (foundFile || (!this.gc.usingUWP && !this.gc.usingGDK))
		{
			this.loadedSettings = true;
		}
		if (foundFile)
		{
			FileStream fileStream = null;
			try
			{
				SettingsSaveData settingsSaveData = null;
				if ((this.gc.consoleVersion || this.gc.usingUWP || mySaveObject != null) && !this.gc.fakeConsole)
				{
					Debug.Log("SET LOAD SETTINGS DATA");
					settingsSaveData = (SettingsSaveData)mySaveObject;
				}
				else
				{
					string text2 = Application.persistentDataPath;
					if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
					{
						text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
					}
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					fileStream = File.Open(text2 + text, FileMode.Open);
					settingsSaveData = (SettingsSaveData)binaryFormatter.Deserialize(fileStream);
					fileStream.Close();
				}
				this.gc.sessionDataBig.musicVolume = settingsSaveData.musicVolume;
				this.gc.sessionDataBig.SFXVolume = settingsSaveData.SFXVolume;
				this.gc.sessionDataBig.gameLanguage = settingsSaveData.gameLanguage;
				this.gc.sessionDataBig.screenShakeDisabled = settingsSaveData.screenShakeDisabled;
				try
				{
					this.gc.sessionDataBig.screenShakeHalved = settingsSaveData.screenShakeHalved;
				}
				catch
				{
				}
				this.gc.sessionDataBig.freezeFramesDisabled = settingsSaveData.freezeFramesDisabled;
				this.gc.sessionDataBig.damageNumbersDisabled = settingsSaveData.damageNumbersDisabled;
				this.gc.sessionDataBig.objectGlowDisabled = settingsSaveData.objectGlowDisabled;
				this.gc.sessionDataBig.autoSortInventory = settingsSaveData.autoSortInventory;
				this.gc.sessionDataBig.autoAim = settingsSaveData.autoAim;
				if (this.gc.sessionDataBig.autoAim == "Full")
				{
					this.gc.sessionDataBig.autoAim = "On";
				}
				this.gc.sessionDataBig.pvp = settingsSaveData.pvp;
				this.gc.sessionDataBig.trackpadMode = settingsSaveData.trackpadMode;
				this.gc.sessionDataBig.showPlayerIdentifier = settingsSaveData.showPlayerIdentifier;
				try
				{
					this.gc.sessionDataBig.noShowNPCIdentifier = settingsSaveData.noShowNPCIdentifier;
				}
				catch
				{
				}
				this.gc.sessionDataBig.timerOn = settingsSaveData.timerOn;
				try
				{
					this.gc.sessionDataBig.profanityFilter = settingsSaveData.profanityFilter;
				}
				catch
				{
				}
				this.gc.sessionDataBig.multLANPlayerName = settingsSaveData.multLANPlayerName;
				this.gc.sessionDataBig.multLANLevelSetting = settingsSaveData.multLANLevelSetting;
				this.gc.sessionDataBig.multInternetLevelSetting = settingsSaveData.multInternetLevelSetting;
				this.gc.sessionDataBig.multHostPort = settingsSaveData.multHostPort;
				this.gc.sessionDataBig.multIPAddress = settingsSaveData.multIPAddress;
				this.gc.sessionDataBig.multClientPort = settingsSaveData.multClientPort;
				this.gc.sessionDataBig.multGameTitle = settingsSaveData.multGameTitle;
				this.gc.sessionDataBig.multPassword = settingsSaveData.multPassword;
				this.gc.sessionDataBig.multPlayerLimit = settingsSaveData.multPlayerLimit;
				this.gc.sessionDataBig.multFilter = settingsSaveData.multFilter;
				this.gc.sessionDataBig.slowMotionMenus = settingsSaveData.slowMotionMenus;
				this.gc.sessionDataBig.slowMotionCinematic = settingsSaveData.slowMotionCinematic;
				this.gc.sessionDataBig.autoEquipWeapons = settingsSaveData.autoEquipWeapons;
				this.gc.sessionDataBig.bloodEnabled = settingsSaveData.bloodEnabled;
				this.gc.sessionDataBig.soundWhenUnfocused = settingsSaveData.soundWhenUnfocused;
				this.gc.sessionDataBig.alienFXEnabled = settingsSaveData.alienFXEnabled;
				try
				{
					this.gc.sessionDataBig.fontSelection = settingsSaveData.fontSelection;
					this.gc.sessionDataBig.endLevelTimer = settingsSaveData.endLevelTimer;
				}
				catch
				{
				}
				this.gc.sessionDataBig.splitScreenMode = settingsSaveData.splitScreenMode;
				this.gc.sessionDataBig.splitScreenModeFourPlayer = settingsSaveData.splitScreenModeFourPlayer;
				this.gc.sessionDataBig.cameraSpeedKeyboard = settingsSaveData.cameraSpeedKeyboard;
				this.gc.sessionDataBig.cameraSpeedG1 = settingsSaveData.cameraSpeedG1;
				this.gc.sessionDataBig.cameraSpeedG2 = settingsSaveData.cameraSpeedG2;
				this.gc.sessionDataBig.cameraSpeedG3 = settingsSaveData.cameraSpeedG3;
				this.gc.sessionDataBig.cameraSpeedG4 = settingsSaveData.cameraSpeedG4;
				this.gc.sessionDataBig.vibrationG1 = settingsSaveData.vibrationG1;
				this.gc.sessionDataBig.vibrationG2 = settingsSaveData.vibrationG2;
				this.gc.sessionDataBig.vibrationG3 = settingsSaveData.vibrationG3;
				this.gc.sessionDataBig.vibrationG4 = settingsSaveData.vibrationG4;
				this.gc.sessionDataBig.buttonImagesG1 = settingsSaveData.buttonImagesG1;
				this.gc.sessionDataBig.buttonImagesG2 = settingsSaveData.buttonImagesG2;
				this.gc.sessionDataBig.buttonImagesG3 = settingsSaveData.buttonImagesG3;
				this.gc.sessionDataBig.buttonImagesG4 = settingsSaveData.buttonImagesG4;
				this.gc.sessionDataBig.swapMouseButtons = settingsSaveData.swapMouseButtons;
				this.gc.sessionDataBig.minimapSetting = settingsSaveData.minimapSetting;
				this.gc.sessionDataBig.twitchOn = settingsSaveData.twitchOn;
				this.gc.sessionDataBig.twitchName = settingsSaveData.twitchName;
				this.gc.sessionDataBig.twitchChannel = settingsSaveData.twitchChannel;
				this.gc.sessionDataBig.twitchOAuth = settingsSaveData.twitchOAuth;
				this.gc.sessionDataBig.twitchVoteDuration = settingsSaveData.twitchVoteDuration;
				this.gc.sessionDataBig.twitchTraits = settingsSaveData.twitchTraits;
				this.gc.sessionDataBig.twitchLevelFeelings = settingsSaveData.twitchLevelFeelings;
				this.gc.sessionDataBig.twitchRewards = settingsSaveData.twitchRewards;
				this.gc.sessionDataBig.fanTranslationsOn = settingsSaveData.fanTranslationsOn;
				this.gc.sessionDataBig.specialCharacterSizeFitting = settingsSaveData.specialCharacterSizeFitting;
				this.gc.sessionDataBig.usePolishCharacters = settingsSaveData.usePolishCharacters;
				this.gc.sessionDataBig.regionSetting = settingsSaveData.regionSetting;
				this.gc.sessionDataBig.joystickAssignments = settingsSaveData.joystickAssignments;
				this.gc.sessionDataBig.proTips = settingsSaveData.proTips;
				this.gc.sessionDataBig.earlyProTips = settingsSaveData.earlyProTips;
				this.gc.sessionDataBig.finishedEarlyProTips = settingsSaveData.finishedEarlyProTips;
				return;
			}
			catch
			{
				if (!secondTry && !this.gc.usingUWP && (!this.gc.consoleVersion || this.gc.fakeConsole))
				{
					Debug.LogError("Failed to Load GameSettings, Trying Backup");
					try
					{
						if (fileStream != null)
						{
							fileStream.Close();
						}
					}
					catch
					{
					}
					this.gc.unlocks.CopyToCorrupted(text, "GameSettings.dat", "");
					this.LoadSettings(true);
				}
				else if (!this.gc.consoleVersion && !this.gc.fakeConsole)
				{
					Debug.LogError("Failed to Load GameSettings, Creating New One");
					try
					{
						if (fileStream != null)
						{
							fileStream.Close();
						}
					}
					catch
					{
					}
					this.gc.unlocks.CopyToCorrupted(text, "BackupGameSettings2.dat", "");
					this.CreateSettingsFile();
				}
				else
				{
					Debug.LogError("Failed to Load GameSettings, loading default settings");
					this.LoadNormalSettingsNoFile();
				}
				return;
			}
		}
		this.CreateSettingsFile();
	}

	public void LoadTechSettings(bool secondTry)
	{
		this.gc = GameController.gameController;
		string text = "/TechSettings.dat";
		if (secondTry)
		{
			text = "/BackupData/BackupTechSettings2.dat";
		}
		if (this.gc.consoleVersion && !this.gc.fakeConsole)
		{
			this.gc.consoleFunctions.LoadData("TechSettings", "LoadTechSettings", secondTry);
			return;
		}
		if (this.gc.usingUWP)
		{
			this.gc.uwpFunctions.LoadData("TechSettings", "LoadTechSettings", secondTry);
			return;
		}
		if (this.gc.usingGDK)
		{
			this.gc.gdkFunctions.LoadData("TechSettings", "LoadTechSettings", secondTry);
			return;
		}
		string text2 = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (File.Exists(text2 + text))
		{
			this.LoadTechSettings2(secondTry, true, null);
			return;
		}
		this.LoadTechSettings2(secondTry, false, null);
	}

	public void LoadTechSettings2(bool secondTry, bool foundFile, object mySaveObject)
	{
		this.gc = GameController.gameController;
		string text = "/TechSettings.dat";
		if (secondTry)
		{
			text = "/BackupData/BackupTechSettings2.dat";
		}
		Debug.Log("LOADTECHSETTINGS2: " + foundFile.ToString());
		if (foundFile || (!this.gc.usingUWP && !this.gc.usingGDK))
		{
			this.loadedTechSettings = true;
		}
		if (foundFile)
		{
			FileStream fileStream = null;
			try
			{
				TechSettingsSaveData techSettingsSaveData = null;
				if ((this.gc.consoleVersion || this.gc.usingUWP || mySaveObject != null) && !this.gc.fakeConsole)
				{
					techSettingsSaveData = (TechSettingsSaveData)mySaveObject;
				}
				else
				{
					string text2 = Application.persistentDataPath;
					if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
					{
						text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
					}
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					fileStream = File.Open(text2 + text, FileMode.Open);
					techSettingsSaveData = (TechSettingsSaveData)binaryFormatter.Deserialize(fileStream);
					fileStream.Close();
				}
				this.gc.sessionDataBig.setupFirstTime = techSettingsSaveData.setupFirstTime;
				this.gc.sessionDataBig.lightingType = techSettingsSaveData.lightingType;
				this.gc.sessionDataBig.vSyncEnabled = techSettingsSaveData.vSyncEnabled;
				try
				{
					this.gc.sessionDataBig.softwareCursor = techSettingsSaveData.softwareCursor;
					this.gc.mouseCursorSet.SetupCursors();
				}
				catch
				{
				}
				this.gc.sessionDataBig.monitorNum = techSettingsSaveData.monitorNum;
				this.gc.sessionDataBig.fullScreen = techSettingsSaveData.fullScreen;
				try
				{
					this.gc.sessionDataBig.fullScreenMode = techSettingsSaveData.fullScreenMode;
				}
				catch
				{
					if (this.gc.sessionDataBig.fullScreen)
					{
						this.gc.sessionDataBig.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
					}
					else
					{
						this.gc.sessionDataBig.fullScreenMode = FullScreenMode.Windowed;
					}
				}
				Resolution[] resolutions = Screen.resolutions;
				int num = 0;
				foreach (Resolution resolution in resolutions)
				{
					if (resolution.width == Screen.width && resolution.height == Screen.height)
					{
						techSettingsSaveData.resNum = num;
					}
					num++;
				}
				this.gc.sessionDataBig.player1Controller = techSettingsSaveData.player1Controller;
				this.gc.sessionDataBig.player2Controller = techSettingsSaveData.player2Controller;
				this.gc.sessionDataBig.player1Keyboard = techSettingsSaveData.player1Keyboard;
				this.gc.sessionDataBig.player1Gamepad = techSettingsSaveData.player1Gamepad;
				this.gc.sessionDataBig.player2Gamepad = techSettingsSaveData.player2Gamepad;
				try
				{
					this.gc.sessionDataBig.saveSlot = techSettingsSaveData.saveSlot;
				}
				catch
				{
					this.gc.sessionDataBig.saveSlot = 1;
				}
				if (this.gc.sessionDataBig.saveSlot == 0)
				{
					this.gc.sessionDataBig.saveSlot = 1;
				}
				if (techSettingsSaveData.currentVersion != this.gc.version || techSettingsSaveData.currentVersion == null || techSettingsSaveData.currentVersion == "")
				{
					string currentVersion = techSettingsSaveData.currentVersion;
					this.SaveTechSettings();
					if (this.buildsToBeCleared.Contains(currentVersion) || currentVersion == null)
					{
						this.CreateSettingsFile();
						this.CreateTechSettingsFile();
						this.gc.saveGame.Invalidate(false);
						this.gc.saveGame.Invalidate(true);
					}
					if (this.controlsToBeCleared.Contains(currentVersion) || currentVersion == null)
					{
						this.gc.playerControl.resetControls = true;
					}
				}
				if (!techSettingsSaveData.setupFirstTime)
				{
					if (this.gc.specialShowVersion)
					{
						GameObject.Find("MainGUI").transform.Find("DemoMenu").GetComponent<MenuGUI>().firstStartup = false;
						techSettingsSaveData.setupFirstTime = true;
					}
					else if (this.gc.demoMode)
					{
						GameObject.Find("MainGUI").transform.Find("DemoMenu").GetComponent<MenuGUI>().firstStartup = true;
					}
					else
					{
						GameObject.Find("MainGUI").transform.Find("MainMenu").GetComponent<MenuGUI>().firstStartup = true;
					}
				}
				return;
			}
			catch
			{
				if (!secondTry && !this.gc.usingUWP && (!this.gc.consoleVersion || this.gc.fakeConsole))
				{
					Debug.LogError("Failed to Load TechSettings, Trying Backup");
					try
					{
						if (fileStream != null)
						{
							fileStream.Close();
						}
					}
					catch
					{
					}
					this.gc.unlocks.CopyToCorrupted(text, "TechSettings.dat", "");
					this.LoadTechSettings(true);
				}
				else if (!this.gc.consoleVersion)
				{
					Debug.LogError("Failed to Load TechSettings, Creating New One");
					try
					{
						if (fileStream != null)
						{
							fileStream.Close();
						}
					}
					catch
					{
					}
					this.gc.unlocks.CopyToCorrupted(text, "BackupTechSettings2.dat", "");
					this.CreateTechSettingsFile();
				}
				else
				{
					Debug.LogError("Failed to Load TechSettings, loading default settings");
					this.LoadTechSettingsNoFile();
				}
				return;
			}
		}
		if (this.couldNotCreateFile < 5 && (!this.gc.consoleVersion || this.gc.fakeConsole))
		{
			this.CreateTechSettingsFile();
		}
	}

	public void LoadSettingsNoFile()
	{
		Debug.LogError("LoadSettingsNoFile");
		this.gc = GameController.gameController;
		if (this.gc.consoleVersion)
		{
			this.gc.sessionDataBig.lightingType = "Med";
		}
		else
		{
			this.gc.sessionDataBig.lightingType = "Full";
		}
		this.gc.sessionDataBig.musicVolume = 60;
		this.gc.sessionDataBig.SFXVolume = 70;
		this.gc.sessionDataBig.gameLanguage = "";
		this.gc.sessionDataBig.screenShakeDisabled = false;
		this.gc.sessionDataBig.screenShakeHalved = false;
		this.gc.sessionDataBig.freezeFramesDisabled = false;
		this.gc.sessionDataBig.damageNumbersDisabled = false;
		this.gc.sessionDataBig.objectGlowDisabled = false;
		this.gc.sessionDataBig.autoSortInventory = true;
		this.gc.sessionDataBig.autoAim = "On";
		this.gc.sessionDataBig.pvp = true;
		this.gc.sessionDataBig.trackpadMode = false;
		this.gc.sessionDataBig.showPlayerIdentifier = false;
		this.gc.sessionDataBig.noShowNPCIdentifier = false;
		this.gc.sessionDataBig.timerOn = false;
		this.gc.sessionDataBig.profanityFilter = false;
		this.gc.sessionDataBig.multLANPlayerName = "";
		this.gc.sessionDataBig.multLANLevelSetting = "NewGame";
		this.gc.sessionDataBig.multInternetLevelSetting = "NewGame";
		this.gc.sessionDataBig.multHostPort = "7777";
		this.gc.sessionDataBig.multIPAddress = this.FindIPAddress();
		this.gc.sessionDataBig.multClientPort = "7777";
		this.gc.sessionDataBig.multGameTitle = "";
		this.gc.sessionDataBig.multPassword = "";
		this.gc.sessionDataBig.multPlayerLimit = 4;
		if (this.gc.usingGalaxy || this.gc.usingUWP || this.gc.usingUWPFake)
		{
			this.gc.sessionDataBig.multFilter = "VersionNum";
		}
		else
		{
			this.gc.sessionDataBig.multFilter = "None";
		}
		this.gc.sessionDataBig.slowMotionMenus = true;
		this.gc.sessionDataBig.slowMotionCinematic = true;
		this.gc.sessionDataBig.autoEquipWeapons = true;
		this.gc.sessionDataBig.bloodEnabled = true;
		this.gc.sessionDataBig.soundWhenUnfocused = false;
		this.gc.sessionDataBig.alienFXEnabled = true;
		this.gc.sessionDataBig.fontSelection = "NormalFont";
		this.gc.sessionDataBig.endLevelTimer = false;
		this.gc.sessionDataBig.splitScreenMode = "FullAndSplit";
		this.gc.sessionDataBig.splitScreenModeFourPlayer = "Full";
		this.gc.sessionDataBig.vSyncEnabled = true;
		if (this.gc.usingUWP)
		{
			this.gc.sessionDataBig.softwareCursor = true;
		}
		else
		{
			this.gc.sessionDataBig.softwareCursor = false;
		}
		this.gc.mouseCursorSet.SetupCursors();
		this.gc.sessionDataBig.monitorNum = 0;
		this.gc.sessionDataBig.cameraSpeedKeyboard = 0.1f;
		this.gc.sessionDataBig.saveSlot = 1;
		this.gc.sessionDataBig.cameraSpeedG1 = 0.025f;
		this.gc.sessionDataBig.cameraSpeedG2 = 0.025f;
		this.gc.sessionDataBig.cameraSpeedG3 = 0.025f;
		this.gc.sessionDataBig.cameraSpeedG4 = 0.025f;
		this.gc.sessionDataBig.vibrationG1 = 100;
		this.gc.sessionDataBig.vibrationG2 = 100;
		this.gc.sessionDataBig.vibrationG3 = 100;
		this.gc.sessionDataBig.vibrationG4 = 100;
		this.gc.sessionDataBig.buttonImagesG1 = "Recommended";
		this.gc.sessionDataBig.buttonImagesG2 = "Recommended";
		this.gc.sessionDataBig.buttonImagesG3 = "Recommended";
		this.gc.sessionDataBig.buttonImagesG4 = "Recommended";
		this.gc.sessionDataBig.swapMouseButtons = false;
		this.gc.sessionDataBig.minimapSetting = "AlwaysOn";
		this.gc.sessionDataBig.fullScreen = true;
		this.gc.sessionDataBig.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
		this.gc.sessionDataBig.twitchOn = false;
		this.gc.sessionDataBig.twitchName = "";
		this.gc.sessionDataBig.twitchChannel = "";
		this.gc.sessionDataBig.twitchOAuth = "";
		this.gc.sessionDataBig.twitchVoteDuration = 30;
		this.gc.sessionDataBig.twitchTraits = true;
		this.gc.sessionDataBig.twitchLevelFeelings = true;
		this.gc.sessionDataBig.twitchRewards = true;
		this.gc.sessionDataBig.fanTranslationsOn = false;
		this.gc.sessionDataBig.specialCharacterSizeFitting = false;
		this.gc.sessionDataBig.usePolishCharacters = false;
		this.gc.sessionDataBig.regionSetting = "Far";
		Resolution[] resolutions = Screen.resolutions;
		int num = 0;
		foreach (Resolution resolution in resolutions)
		{
			if (resolution.width == Screen.width && resolution.height == Screen.height)
			{
				this.gc.sessionDataBig.resNum = num;
			}
			num++;
		}
		this.gc.sessionDataBig.joystickAssignments = new List<int>();
		this.gc.sessionDataBig.joystickAssignments.Add(0);
		this.gc.sessionDataBig.joystickAssignments.Add(0);
		this.gc.sessionDataBig.joystickAssignments.Add(1);
		this.gc.sessionDataBig.joystickAssignments.Add(2);
		this.gc.sessionDataBig.joystickAssignments.Add(3);
		this.gc.sessionDataBig.proTips = new List<string>();
		this.gc.sessionDataBig.earlyProTips = new List<string>();
		this.gc.sessionDataBig.finishedEarlyProTips = false;
	}

	public void LoadTechSettingsNoFile()
	{
		Debug.LogError("LoadTechSettingsNoFile");
		this.gc = GameController.gameController;
		if (this.gc.consoleVersion)
		{
			this.gc.sessionDataBig.lightingType = "Med";
		}
		else
		{
			this.gc.sessionDataBig.lightingType = "Full";
		}
		this.gc.sessionDataBig.vSyncEnabled = true;
		if (this.gc.usingUWP)
		{
			this.gc.sessionDataBig.softwareCursor = true;
		}
		else
		{
			this.gc.sessionDataBig.softwareCursor = false;
		}
		this.gc.mouseCursorSet.SetupCursors();
		this.gc.sessionDataBig.monitorNum = 0;
		Resolution[] resolutions = Screen.resolutions;
		int num = 0;
		foreach (Resolution resolution in resolutions)
		{
			if (resolution.width == Screen.width && resolution.height == Screen.height)
			{
				this.gc.sessionDataBig.resNum = num;
			}
			num++;
		}
		this.gc.sessionDataBig.fullScreen = true;
		this.gc.sessionDataBig.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
		this.gc.sessionDataBig.saveSlot = 1;
	}

	public void LoadNormalSettingsNoFile()
	{
		this.gc.sessionDataBig.musicVolume = 60;
		this.gc.sessionDataBig.SFXVolume = 70;
		this.gc.sessionDataBig.gameLanguage = "";
		this.gc.sessionDataBig.screenShakeDisabled = false;
		this.gc.sessionDataBig.screenShakeHalved = false;
		this.gc.sessionDataBig.freezeFramesDisabled = false;
		this.gc.sessionDataBig.damageNumbersDisabled = false;
		this.gc.sessionDataBig.objectGlowDisabled = false;
		this.gc.sessionDataBig.autoSortInventory = true;
		this.gc.sessionDataBig.autoAim = "On";
		this.gc.sessionDataBig.pvp = true;
		this.gc.sessionDataBig.trackpadMode = false;
		this.gc.sessionDataBig.showPlayerIdentifier = false;
		this.gc.sessionDataBig.noShowNPCIdentifier = false;
		this.gc.sessionDataBig.timerOn = false;
		this.gc.sessionDataBig.profanityFilter = false;
		this.gc.sessionDataBig.multLANPlayerName = "";
		this.gc.sessionDataBig.multLANLevelSetting = "NewGame";
		this.gc.sessionDataBig.multInternetLevelSetting = "NewGame";
		this.gc.sessionDataBig.multHostPort = "7777";
		this.gc.sessionDataBig.multIPAddress = this.FindIPAddress();
		this.gc.sessionDataBig.multClientPort = "7777";
		this.gc.sessionDataBig.multGameTitle = "";
		this.gc.sessionDataBig.multPassword = "";
		this.gc.sessionDataBig.multPlayerLimit = 4;
		if (this.gc.usingGalaxy || this.gc.usingUWP || this.gc.usingUWPFake)
		{
			this.gc.sessionDataBig.multFilter = "VersionNum";
		}
		else
		{
			this.gc.sessionDataBig.multFilter = "None";
		}
		this.gc.sessionDataBig.slowMotionMenus = true;
		this.gc.sessionDataBig.slowMotionCinematic = true;
		this.gc.sessionDataBig.autoEquipWeapons = true;
		this.gc.sessionDataBig.bloodEnabled = true;
		this.gc.sessionDataBig.soundWhenUnfocused = false;
		this.gc.sessionDataBig.alienFXEnabled = true;
		this.gc.sessionDataBig.fontSelection = "NormalFont";
		this.gc.sessionDataBig.endLevelTimer = false;
		this.gc.sessionDataBig.splitScreenMode = "FullAndSplit";
		this.gc.sessionDataBig.splitScreenModeFourPlayer = "Full";
		this.gc.sessionDataBig.cameraSpeedKeyboard = 0.1f;
		this.gc.sessionDataBig.cameraSpeedG1 = 0.025f;
		this.gc.sessionDataBig.cameraSpeedG2 = 0.025f;
		this.gc.sessionDataBig.cameraSpeedG3 = 0.025f;
		this.gc.sessionDataBig.cameraSpeedG4 = 0.025f;
		this.gc.sessionDataBig.vibrationG1 = 100;
		this.gc.sessionDataBig.vibrationG2 = 100;
		this.gc.sessionDataBig.vibrationG3 = 100;
		this.gc.sessionDataBig.vibrationG4 = 100;
		this.gc.sessionDataBig.buttonImagesG1 = "Recommended";
		this.gc.sessionDataBig.buttonImagesG2 = "Recommended";
		this.gc.sessionDataBig.buttonImagesG3 = "Recommended";
		this.gc.sessionDataBig.buttonImagesG4 = "Recommended";
		this.gc.sessionDataBig.swapMouseButtons = false;
		this.gc.sessionDataBig.minimapSetting = "AlwaysOn";
		this.gc.sessionDataBig.twitchOn = false;
		this.gc.sessionDataBig.twitchName = "";
		this.gc.sessionDataBig.twitchChannel = "";
		this.gc.sessionDataBig.twitchOAuth = "";
		this.gc.sessionDataBig.twitchVoteDuration = 30;
		this.gc.sessionDataBig.twitchTraits = true;
		this.gc.sessionDataBig.twitchLevelFeelings = true;
		this.gc.sessionDataBig.twitchRewards = true;
		this.gc.sessionDataBig.fanTranslationsOn = false;
		this.gc.sessionDataBig.specialCharacterSizeFitting = false;
		this.gc.sessionDataBig.usePolishCharacters = false;
		this.gc.sessionDataBig.regionSetting = "Far";
		this.gc.sessionDataBig.joystickAssignments = new List<int>();
		this.gc.sessionDataBig.joystickAssignments.Add(0);
		this.gc.sessionDataBig.joystickAssignments.Add(0);
		this.gc.sessionDataBig.joystickAssignments.Add(1);
		this.gc.sessionDataBig.joystickAssignments.Add(2);
		this.gc.sessionDataBig.joystickAssignments.Add(3);
		this.gc.sessionDataBig.proTips = new List<string>();
		this.gc.sessionDataBig.earlyProTips = new List<string>();
		this.gc.sessionDataBig.finishedEarlyProTips = false;
	}

	public void CreateSettingsFile()
	{
		Debug.Log("CREATE SETTINGS FILE");
		this.gc = GameController.gameController;
		if (this.gc.usingGDK)
		{
			this.gc.gdkFunctions.loadingData = false;
		}
		Debug.Log("CreateSettings -5");
		string text = Application.persistentDataPath;
		if (!this.gc.consoleVersion || this.gc.fakeConsole)
		{
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
				if (!Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder + "/"))
				{
					Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder + "/");
				}
			}
			if (!Directory.Exists(text + "/CloudData/"))
			{
				Debug.Log("CreateSettings -4");
				Directory.CreateDirectory(text + "/CloudData/");
			}
			Debug.Log("CreateSettings -3");
			if (!Directory.Exists(text + "/CloudData/"))
			{
				Debug.Log("CreateSettings -2");
				Debug.LogError("Could not create directory");
				this.LoadSettingsNoFile();
			}
		}
		Debug.Log("CreateSettings -1");
		try
		{
			SettingsSaveData settingsSaveData = new SettingsSaveData();
			settingsSaveData.musicVolume = 60;
			settingsSaveData.SFXVolume = 70;
			settingsSaveData.gameLanguage = "";
			settingsSaveData.screenShakeDisabled = false;
			settingsSaveData.screenShakeHalved = false;
			settingsSaveData.freezeFramesDisabled = false;
			settingsSaveData.damageNumbersDisabled = false;
			settingsSaveData.objectGlowDisabled = false;
			settingsSaveData.autoSortInventory = true;
			settingsSaveData.autoAim = "On";
			settingsSaveData.pvp = true;
			settingsSaveData.trackpadMode = false;
			settingsSaveData.showPlayerIdentifier = false;
			settingsSaveData.noShowNPCIdentifier = false;
			settingsSaveData.timerOn = false;
			settingsSaveData.profanityFilter = false;
			settingsSaveData.multLANPlayerName = "";
			settingsSaveData.multLANLevelSetting = "NewGame";
			settingsSaveData.multInternetLevelSetting = "NewGame";
			settingsSaveData.multHostPort = "7777";
			settingsSaveData.multIPAddress = this.FindIPAddress();
			settingsSaveData.multClientPort = "7777";
			settingsSaveData.multGameTitle = "";
			settingsSaveData.multPassword = "";
			settingsSaveData.multPlayerLimit = 4;
			if (this.gc.usingGalaxy || this.gc.usingUWP || this.gc.usingUWPFake)
			{
				settingsSaveData.multFilter = "VersionNum";
			}
			else
			{
				settingsSaveData.multFilter = "None";
			}
			settingsSaveData.slowMotionMenus = true;
			settingsSaveData.slowMotionCinematic = true;
			settingsSaveData.autoEquipWeapons = true;
			settingsSaveData.bloodEnabled = true;
			settingsSaveData.soundWhenUnfocused = false;
			settingsSaveData.alienFXEnabled = true;
			settingsSaveData.fontSelection = "NormalFont";
			settingsSaveData.endLevelTimer = false;
			settingsSaveData.splitScreenMode = "FullAndSplit";
			settingsSaveData.splitScreenModeFourPlayer = "Full";
			settingsSaveData.cameraSpeedKeyboard = 0.1f;
			settingsSaveData.cameraSpeedG1 = 0.025f;
			settingsSaveData.cameraSpeedG2 = 0.025f;
			settingsSaveData.cameraSpeedG3 = 0.025f;
			settingsSaveData.cameraSpeedG4 = 0.025f;
			settingsSaveData.vibrationG1 = 100;
			settingsSaveData.vibrationG2 = 100;
			settingsSaveData.vibrationG3 = 100;
			settingsSaveData.vibrationG4 = 100;
			settingsSaveData.buttonImagesG1 = "Recommended";
			settingsSaveData.buttonImagesG2 = "Recommended";
			settingsSaveData.buttonImagesG3 = "Recommended";
			settingsSaveData.buttonImagesG4 = "Recommended";
			settingsSaveData.swapMouseButtons = false;
			settingsSaveData.minimapSetting = "AlwaysOn";
			settingsSaveData.twitchOn = false;
			settingsSaveData.twitchName = "";
			settingsSaveData.twitchChannel = "";
			settingsSaveData.twitchOAuth = "";
			settingsSaveData.twitchVoteDuration = 30;
			settingsSaveData.twitchTraits = true;
			settingsSaveData.twitchLevelFeelings = true;
			settingsSaveData.twitchRewards = true;
			settingsSaveData.fanTranslationsOn = false;
			settingsSaveData.specialCharacterSizeFitting = false;
			settingsSaveData.usePolishCharacters = false;
			settingsSaveData.regionSetting = "Far";
			settingsSaveData.joystickAssignments = new List<int>();
			settingsSaveData.joystickAssignments.Add(0);
			settingsSaveData.joystickAssignments.Add(0);
			settingsSaveData.joystickAssignments.Add(1);
			settingsSaveData.joystickAssignments.Add(2);
			settingsSaveData.joystickAssignments.Add(3);
			string saveSlotText = this.gc.sessionDataBig.GetSaveSlotText();
			if (this.gc.consoleVersion && !this.gc.fakeConsole)
			{
				this.gc.consoleFunctions.SaveData(settingsSaveData, saveSlotText + "GameSettings");
			}
			else if (this.gc.usingUWP)
			{
				this.gc.uwpFunctions.SaveData(settingsSaveData, saveSlotText + "GameSettings");
			}
			else
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FileStream fileStream = File.Create(text + "/CloudData/" + saveSlotText + "GameSettings.dat");
				binaryFormatter.Serialize(fileStream, settingsSaveData);
				Debug.Log("CreateSettings 3");
				fileStream.Close();
				this.gc.steamGog.CloudSave(text + "/CloudData/" + saveSlotText + "GameSettings.dat");
				if (this.gc.usingGDK)
				{
					this.gc.gdkFunctions.SaveData(settingsSaveData, saveSlotText + "GameSettings", binaryFormatter);
				}
				Debug.Log("CreateSettings 4");
			}
			if (this.settingsLoadTries < 3)
			{
				this.settingsLoadTries++;
				this.LoadSettings(false);
			}
			else
			{
				this.LoadSettingsNoFile();
			}
			this.settingsLoadTries = 0;
		}
		catch
		{
			Debug.LogError("Couldn't create new file!");
			this.LoadSettingsNoFile();
			this.couldNotCreateFile++;
		}
		this.gc.playerControl.resetControls = true;
	}

	public void CreateTechSettingsFile()
	{
		this.gc = GameController.gameController;
		if (this.gc.usingGDK)
		{
			this.gc.gdkFunctions.loadingData = false;
		}
		try
		{
			TechSettingsSaveData techSettingsSaveData = new TechSettingsSaveData();
			if (this.gc.consoleVersion)
			{
				techSettingsSaveData.lightingType = "Med";
			}
			else
			{
				techSettingsSaveData.lightingType = "Full";
			}
			techSettingsSaveData.vSyncEnabled = true;
			if (this.gc.usingUWP)
			{
				techSettingsSaveData.softwareCursor = true;
			}
			else
			{
				techSettingsSaveData.softwareCursor = false;
			}
			techSettingsSaveData.monitorNum = 0;
			techSettingsSaveData.fullScreen = true;
			techSettingsSaveData.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
			Resolution[] resolutions = Screen.resolutions;
			int num = 0;
			foreach (Resolution resolution in resolutions)
			{
				if (resolution.width == Screen.width && resolution.height == Screen.height)
				{
					techSettingsSaveData.resNum = num;
				}
				num++;
			}
			techSettingsSaveData.currentVersion = this.gc.version;
			techSettingsSaveData.saveSlot = 1;
			if (this.gc.consoleVersion && !this.gc.fakeConsole)
			{
				this.gc.consoleFunctions.SaveData(techSettingsSaveData, "TechSettings");
			}
			else if (this.gc.usingUWP)
			{
				this.gc.uwpFunctions.SaveData(techSettingsSaveData, "TechSettings");
			}
			else
			{
				string text = Application.persistentDataPath;
				if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
				{
					text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
				}
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FileStream fileStream = File.Create(text + "/TechSettings.dat");
				binaryFormatter.Serialize(fileStream, techSettingsSaveData);
				fileStream.Close();
				if (this.gc.usingGDK)
				{
					this.gc.gdkFunctions.SaveData(techSettingsSaveData, "TechSettings", binaryFormatter);
				}
			}
		}
		catch
		{
			Debug.LogError("Couldn't create new file!");
			this.LoadSettingsNoFile();
			this.couldNotCreateFile++;
		}
		if (this.techSettingsLoadTries < 3)
		{
			this.techSettingsLoadTries++;
			this.LoadTechSettings(false);
		}
		else
		{
			this.LoadTechSettingsNoFile();
		}
		this.techSettingsLoadTries = 0;
		if (this.gc.specialShowVersion)
		{
			GameObject.Find("MainGUI").transform.Find("DemoMenu").GetComponent<MenuGUI>().firstStartup = false;
		}
		else if (this.gc.demoMode)
		{
			GameObject.Find("MainGUI").transform.Find("DemoMenu").GetComponent<MenuGUI>().firstStartup = true;
		}
		else
		{
			GameObject.Find("MainGUI").transform.Find("MainMenu").GetComponent<MenuGUI>().firstStartup = true;
		}
		this.gc.playerControl.resetControls = true;
	}

	private IEnumerator CreateFile2()
	{
		yield return new WaitForSeconds(3f);
		ReInput.players.GetPlayer(0).controllers.maps.LoadDefaultMaps(ControllerType.Joystick);
		ReInput.players.GetPlayer(0).controllers.maps.LoadDefaultMaps(ControllerType.Keyboard);
		ReInput.players.GetPlayer(0).controllers.maps.LoadDefaultMaps(ControllerType.Mouse);
		ReInput.players.GetPlayer(1).controllers.maps.LoadDefaultMaps(ControllerType.Joystick);
		ReInput.players.GetPlayer(1).controllers.maps.LoadDefaultMaps(ControllerType.Keyboard);
		ReInput.players.GetPlayer(1).controllers.maps.LoadDefaultMaps(ControllerType.Mouse);
		yield break;
	}

	public void ConsoleDataLoadCompleted(object o, string loadedFileName, string purposeName, bool secondTry, int extraNum, string extraString)
	{
		if (purposeName != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(purposeName);
			if (num <= 1109339636U)
			{
				if (num <= 672597221U)
				{
					if (num != 175221954U)
					{
						if (num != 248455224U)
						{
							if (num != 672597221U)
							{
								return;
							}
							if (!(purposeName == "OpenLoad"))
							{
								return;
							}
							if (this.gc.mainGUI.characterCreationScript == null)
							{
								this.gc.mainGUI.characterCreationScript = GameObject.Find("CharacterCreation").GetComponent<CharacterCreation>();
							}
							this.gc.mainGUI.characterCreationScript.OpenLoad2(extraNum, o);
							return;
						}
						else
						{
							if (!(purposeName == "LoadTechSettings"))
							{
								return;
							}
							this.gc.saveLoad.LoadTechSettings2(secondTry, true, o);
							return;
						}
					}
					else
					{
						if (!(purposeName == "LoadClient"))
						{
							return;
						}
						this.gc.saveGame.LoadClient2(secondTry, true, o);
						return;
					}
				}
				else if (num != 750550885U)
				{
					if (num != 758310432U)
					{
						if (num != 1109339636U)
						{
							return;
						}
						if (!(purposeName == "LoadSettings"))
						{
							return;
						}
						this.gc.saveLoad.LoadSettings2(secondTry, true, o);
						return;
					}
					else
					{
						if (!(purposeName == "LoadCharacterLight"))
						{
							return;
						}
						if (this.gc.mainGUI.characterCreationScript == null)
						{
							this.gc.mainGUI.characterCreationScript = GameObject.Find("CharacterCreation").GetComponent<CharacterCreation>();
						}
						this.gc.mainGUI.characterCreationScript.LoadCharacterLight2(extraNum, secondTry, true, o);
						return;
					}
				}
				else
				{
					if (!(purposeName == "RewardConfigs"))
					{
						return;
					}
					this.gc.saveConfigs.LoadConfig2(purposeName, secondTry, true, o);
					return;
				}
			}
			else if (num <= 1889933848U)
			{
				if (num != 1109940505U)
				{
					if (num != 1756340745U)
					{
						if (num != 1889933848U)
						{
							return;
						}
						if (!(purposeName == "MutatorConfigs"))
						{
							return;
						}
						this.gc.saveConfigs.LoadConfig2(purposeName, secondTry, true, o);
					}
					else
					{
						if (!(purposeName == "Load"))
						{
							return;
						}
						if (loadedFileName.Contains("SavedGameHost"))
						{
							this.gc.saveGame.Load2(secondTry, true, o, true);
							return;
						}
						this.gc.saveGame.Load2(secondTry, true, o, false);
						return;
					}
				}
				else
				{
					if (!(purposeName == "LoadUnlockData"))
					{
						return;
					}
					this.gc.unlocks.LoadUnlockData2(secondTry, true, o);
					return;
				}
			}
			else if (num <= 2728712350U)
			{
				if (num != 2405246919U)
				{
					if (num != 2728712350U)
					{
						return;
					}
					if (!(purposeName == "TraitConfigs"))
					{
						return;
					}
					this.gc.saveConfigs.LoadConfig2(purposeName, secondTry, true, o);
					return;
				}
				else
				{
					if (!(purposeName == "DepleteContinue"))
					{
						return;
					}
					this.gc.saveGame.DepleteContinue2(true, o);
					return;
				}
			}
			else if (num != 3384771457U)
			{
				if (num != 4286231452U)
				{
					return;
				}
				if (!(purposeName == "LoadCharacter"))
				{
					return;
				}
				if (this.gc.mainGUI.characterCreationScript == null)
				{
					this.gc.mainGUI.characterCreationScript = GameObject.Find("CharacterCreation").GetComponent<CharacterCreation>();
				}
				this.gc.mainGUI.characterCreationScript.LoadCharacter2(extraString, secondTry, true, o);
				return;
			}
			else
			{
				if (!(purposeName == "IsValid"))
				{
					return;
				}
				if (loadedFileName.Contains("SavedGameHost"))
				{
					this.gc.saveGame.IsValid2(true, o, true, false);
					return;
				}
				if (loadedFileName.Contains("SavedGameClient"))
				{
					this.gc.saveGame.IsValid2(true, o, true, true);
					return;
				}
				this.gc.saveGame.IsValid2(true, o, false, false);
				return;
			}
		}
	}

	public void ConsoleDataLoadFailed(string loadedFileName, string purposeName, bool secondTry, int extraNum, string extraString)
	{
		if (purposeName != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(purposeName);
			if (num <= 1109339636U)
			{
				if (num <= 672597221U)
				{
					if (num != 175221954U)
					{
						if (num != 248455224U)
						{
							if (num != 672597221U)
							{
								return;
							}
							if (!(purposeName == "OpenLoad"))
							{
								return;
							}
							if (this.gc.mainGUI.characterCreationScript == null)
							{
								this.gc.mainGUI.characterCreationScript = GameObject.Find("CharacterCreation").GetComponent<CharacterCreation>();
							}
							if (this.gc.usingGDK)
							{
								this.gc.mainGUI.characterCreationScript.OpenLoad2(extraNum, null);
								return;
							}
							this.gc.mainGUI.characterCreationScript.OpenLoad2(0, null);
							return;
						}
						else
						{
							if (!(purposeName == "LoadTechSettings"))
							{
								return;
							}
							this.gc.saveLoad.LoadTechSettings2(secondTry, false, null);
							return;
						}
					}
					else
					{
						if (!(purposeName == "LoadClient"))
						{
							return;
						}
						this.gc.saveGame.LoadClient2(secondTry, false, null);
						return;
					}
				}
				else if (num != 750550885U)
				{
					if (num != 758310432U)
					{
						if (num != 1109339636U)
						{
							return;
						}
						if (!(purposeName == "LoadSettings"))
						{
							return;
						}
						this.gc.saveLoad.LoadSettings2(secondTry, false, null);
						return;
					}
					else
					{
						if (!(purposeName == "LoadCharacterLight"))
						{
							return;
						}
						if (this.gc.mainGUI.characterCreationScript == null)
						{
							this.gc.mainGUI.characterCreationScript = GameObject.Find("CharacterCreation").GetComponent<CharacterCreation>();
						}
						if (this.gc.usingGDK)
						{
							this.gc.mainGUI.characterCreationScript.LoadCharacterLight2(extraNum, secondTry, false, null);
							return;
						}
						this.gc.mainGUI.characterCreationScript.LoadCharacterLight2(0, secondTry, false, null);
						return;
					}
				}
				else
				{
					if (!(purposeName == "RewardConfigs"))
					{
						return;
					}
					this.gc.saveConfigs.LoadConfig2(purposeName, secondTry, false, null);
					return;
				}
			}
			else if (num <= 1889933848U)
			{
				if (num != 1109940505U)
				{
					if (num != 1756340745U)
					{
						if (num != 1889933848U)
						{
							return;
						}
						if (!(purposeName == "MutatorConfigs"))
						{
							return;
						}
						this.gc.saveConfigs.LoadConfig2(purposeName, secondTry, false, null);
					}
					else
					{
						if (!(purposeName == "Load"))
						{
							return;
						}
						if (loadedFileName.Contains("SavedGameHost"))
						{
							this.gc.saveGame.Load2(secondTry, false, null, true);
							return;
						}
						this.gc.saveGame.Load2(secondTry, false, null, false);
						return;
					}
				}
				else
				{
					if (!(purposeName == "LoadUnlockData"))
					{
						return;
					}
					this.gc.unlocks.LoadUnlockData2(secondTry, false, null);
					return;
				}
			}
			else if (num <= 2728712350U)
			{
				if (num != 2405246919U)
				{
					if (num != 2728712350U)
					{
						return;
					}
					if (!(purposeName == "TraitConfigs"))
					{
						return;
					}
					this.gc.saveConfigs.LoadConfig2(purposeName, secondTry, false, null);
					return;
				}
				else
				{
					if (!(purposeName == "DepleteContinue"))
					{
						return;
					}
					this.gc.saveGame.DepleteContinue2(false, null);
					return;
				}
			}
			else if (num != 3384771457U)
			{
				if (num != 4286231452U)
				{
					return;
				}
				if (!(purposeName == "LoadCharacter"))
				{
					return;
				}
				if (this.gc.mainGUI.characterCreationScript == null)
				{
					this.gc.mainGUI.characterCreationScript = GameObject.Find("CharacterCreation").GetComponent<CharacterCreation>();
				}
				this.gc.mainGUI.characterCreationScript.LoadCharacter2("", secondTry, false, null);
				return;
			}
			else
			{
				if (!(purposeName == "IsValid"))
				{
					return;
				}
				if (loadedFileName.Contains("SavedGameHost"))
				{
					this.gc.saveGame.IsValid2(false, null, true, false);
					return;
				}
				if (loadedFileName.Contains("SavedGameClient"))
				{
					this.gc.saveGame.IsValid2(false, null, true, true);
					return;
				}
				this.gc.saveGame.IsValid2(false, null, false, false);
				return;
			}
		}
	}

	public string FindIPAddress()
	{
		string text = "192.168.0.2";
		foreach (NetworkInterface networkInterface in NetworkInterface.GetAllNetworkInterfaces())
		{
			if (networkInterface.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 || networkInterface.NetworkInterfaceType == NetworkInterfaceType.Ethernet)
			{
				foreach (UnicastIPAddressInformation unicastIPAddressInformation in networkInterface.GetIPProperties().UnicastAddresses)
				{
					if (unicastIPAddressInformation.Address.AddressFamily == AddressFamily.InterNetwork && unicastIPAddressInformation.Address.ToString().Contains("192"))
					{
						text = unicastIPAddressInformation.Address.ToString();
						return text;
					}
				}
			}
		}
		return text;
	}

	public string GetPS4SaveName(string nameType, string myLanguage)
	{
		if (myLanguage != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(myLanguage);
			if (num <= 2499415067U)
			{
				if (num <= 505713757U)
				{
					if (num != 380651494U)
					{
						if (num == 505713757U)
						{
							if (myLanguage == "brazilian")
							{
								if (nameType == null)
								{
									goto IL_058C;
								}
								if (nameType == "GameUnlocks")
								{
									return "Jogo Desbloqueia";
								}
								if (nameType == "GameSettings")
								{
									return "Configurações do jogo";
								}
								if (nameType == "TechSettings")
								{
									return "Configurações tecnológicas";
								}
								if (nameType == "SavedGame")
								{
									return "Jogo salvo";
								}
								if (nameType == "SavedGameHost")
								{
									return "Jogo salvo pelo gospedeira";
								}
								if (!(nameType == "SavedGameClient"))
								{
									goto IL_058C;
								}
								return "Jogo salvo pelo cliente";
							}
						}
					}
					else if (myLanguage == "russian")
					{
						if (nameType == null)
						{
							goto IL_058C;
						}
						if (nameType == "GameUnlocks")
						{
							return "Игра разблокирует";
						}
						if (nameType == "GameSettings")
						{
							return "Настройки игры";
						}
						if (nameType == "TechSettings")
						{
							return "Технические настройкиs";
						}
						if (nameType == "SavedGame")
						{
							return "Сохраненная игра";
						}
						if (nameType == "SavedGameHost")
						{
							return "Хост Сохраненная игра";
						}
						if (!(nameType == "SavedGameClient"))
						{
							goto IL_058C;
						}
						return "Клиент Сохраненная Игра";
					}
				}
				else if (num != 599131013U)
				{
					if (num == 2499415067U)
					{
						if (myLanguage == "english")
						{
							if (nameType == null)
							{
								goto IL_058C;
							}
							if (nameType == "GameUnlocks")
							{
								return "Game Unlocks";
							}
							if (nameType == "GameSettings")
							{
								return "Game Settings";
							}
							if (nameType == "TechSettings")
							{
								return "Tech Settings";
							}
							if (nameType == "SavedGame")
							{
								return "Saved Game";
							}
							if (nameType == "SavedGameHost")
							{
								return "Host Saved Game";
							}
							if (!(nameType == "SavedGameClient"))
							{
								goto IL_058C;
							}
							return "Client Saved Game";
						}
					}
				}
				else if (myLanguage == "french")
				{
					if (nameType == null)
					{
						goto IL_058C;
					}
					if (nameType == "GameUnlocks")
					{
						return "Déverrouillage du jeu";
					}
					if (nameType == "GameSettings")
					{
						return "Paramètres de jeu";
					}
					if (nameType == "TechSettings")
					{
						return "Paramètres techniques";
					}
					if (nameType == "SavedGame")
					{
						return "Jeu sauvegardé";
					}
					if (nameType == "SavedGameHost")
					{
						return "Hôte Sauvegardé Jeu";
					}
					if (!(nameType == "SavedGameClient"))
					{
						goto IL_058C;
					}
					return "Jeu enregistré par le client";
				}
			}
			else if (num <= 3210859552U)
			{
				if (num != 2805355685U)
				{
					if (num == 3210859552U)
					{
						if (myLanguage == "koreana")
						{
							if (nameType == null)
							{
								goto IL_058C;
							}
							if (nameType == "GameUnlocks")
							{
								return "게임 잠금 해제";
							}
							if (nameType == "GameSettings")
							{
								return "게임 설정";
							}
							if (nameType == "TechSettings")
							{
								return "기술 설정";
							}
							if (nameType == "SavedGame")
							{
								return "저장된 게임";
							}
							if (nameType == "SavedGameHost")
							{
								return "저장된 게임 호스트";
							}
							if (!(nameType == "SavedGameClient"))
							{
								goto IL_058C;
							}
							return "클라이언트 저장된 게임";
						}
					}
				}
				else if (myLanguage == "schinese")
				{
					if (nameType == null)
					{
						goto IL_058C;
					}
					if (nameType == "GameUnlocks")
					{
						return "游戏解锁";
					}
					if (nameType == "GameSettings")
					{
						return "游戏设置";
					}
					if (nameType == "TechSettings")
					{
						return "技术设置";
					}
					if (nameType == "SavedGame")
					{
						return "保存了游戏";
					}
					if (nameType == "SavedGameHost")
					{
						return "主持人保存的游戏";
					}
					if (!(nameType == "SavedGameClient"))
					{
						goto IL_058C;
					}
					return "客户保存游戏";
				}
			}
			else if (num != 3405445907U)
			{
				if (num == 3719199419U)
				{
					if (myLanguage == "spanish")
					{
						if (nameType == null)
						{
							goto IL_058C;
						}
						if (nameType == "GameUnlocks")
						{
							return "Juego desbloqueado";
						}
						if (nameType == "GameSettings")
						{
							return "Configuraciones de juego";
						}
						if (nameType == "TechSettings")
						{
							return "Configuraciones tecnológicas";
						}
						if (nameType == "SavedGame")
						{
							return "Juego guardado";
						}
						if (nameType == "SavedGameHost")
						{
							return "Juego guardado por el anfitrión";
						}
						if (!(nameType == "SavedGameClient"))
						{
							goto IL_058C;
						}
						return "Juego guardado por el cliente";
					}
				}
			}
			else if (myLanguage == "german")
			{
				if (nameType == null)
				{
					goto IL_058C;
				}
				if (nameType == "GameUnlocks")
				{
					return "Spiel schaltet sich frei";
				}
				if (nameType == "GameSettings")
				{
					return "Spieleinstellungen";
				}
				if (nameType == "TechSettings")
				{
					return "Tech-Einstellungen";
				}
				if (nameType == "SavedGame")
				{
					return "Spiel gespeichert";
				}
				if (nameType == "SavedGameHost")
				{
					return "Host Gespeichertes Spiel";
				}
				if (!(nameType == "SavedGameClient"))
				{
					goto IL_058C;
				}
				return "Client gespeichertes Spiel";
			}
		}
		if (nameType != null)
		{
			if (nameType == "GameUnlocks")
			{
				return "Game Unlocks";
			}
			if (nameType == "GameSettings")
			{
				return "Game Settings";
			}
			if (nameType == "TechSettings")
			{
				return "Tech Settings";
			}
			if (nameType == "SavedGame")
			{
				return "Saved Game";
			}
			if (nameType == "SavedGameHost")
			{
				return "Host Saved Game";
			}
			if (nameType == "SavedGameClient")
			{
				return "Client Saved Game";
			}
		}
		IL_058C:
		return "";
	}
}
