using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class SaveConfigs : MonoBehaviour
{
	private GameController gc;

	public string nameChosen;

	public string curDeleting;

	public List<ConfigSaveData> dataList = new List<ConfigSaveData>();

	public string configType;

	public bool savingConfigs;

	public bool loadedConfig;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	public void SaveConfig()
	{
		if (!this.savingConfigs && !this.gc.debugMode)
		{
			this.SaveConfig2();
		}
	}

	public void SaveConfig2()
	{
		try
		{
			bool flag = false;
			string text = Application.persistentDataPath;
			if (!this.gc.consoleVersion || this.gc.fakeConsole)
			{
				if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
				{
					text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
				}
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				if (!Directory.Exists(text + "/CloudData/" + this.configType + "/"))
				{
					Directory.CreateDirectory(text + "/CloudData/" + this.configType + "/");
				}
				if (!Directory.Exists(text + "/CloudData/" + this.configType + "/"))
				{
					Debug.LogError("Could not create directory");
					return;
				}
			}
			ConfigSaveData configSaveData = new ConfigSaveData();
			configSaveData.configName = this.nameChosen;
			configSaveData.configType = this.gc.mainGUI.scrollingMenuScript.menuType;
			this.SaveElements(configSaveData, 0);
			if (this.gc.consoleVersion && !this.gc.fakeConsole)
			{
				this.gc.consoleFunctions.SaveData(configSaveData, "RC_" + this.nameChosen);
			}
			else if (this.gc.usingUWP)
			{
				this.gc.uwpFunctions.SaveData(configSaveData, "RC_" + this.nameChosen, "RC_" + this.nameChosen);
			}
			else
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FileStream fileStream;
				if (!File.Exists(string.Concat(new string[] { text, "/CloudData/", this.configType, "/", this.nameChosen, ".dat" })))
				{
					flag = true;
					fileStream = File.Create(string.Concat(new string[] { text, "/CloudData/", this.configType, "/", this.nameChosen, ".dat" }));
				}
				else if (this.gc.usingUWP)
				{
					fileStream = File.Create(string.Concat(new string[] { text, "/CloudData/", this.configType, "/", this.nameChosen, ".dat" }));
				}
				else
				{
					fileStream = File.Create(text + "/CloudData/" + this.configType + "/Temp.dat");
				}
				binaryFormatter.Serialize(fileStream, configSaveData);
				fileStream.Close();
				if (!flag)
				{
					if (!this.gc.usingUWP)
					{
						File.Replace(text + "/CloudData/" + this.configType + "/Temp.dat", string.Concat(new string[] { text, "/CloudData/", this.configType, "/", this.nameChosen, ".dat" }), text + "/BackupData/Backup" + this.nameChosen + ".dat");
					}
					base.StartCoroutine(this.BackupConfig(text, this.nameChosen, configSaveData));
				}
				this.gc.steamGog.CloudSave(string.Concat(new string[] { text, "/CloudData/", this.configType, "/", this.nameChosen, ".dat" }));
				if (this.gc.usingGDK)
				{
					this.gc.gdkFunctions.SaveData(configSaveData, "RC_" + this.nameChosen, "RC_" + this.nameChosen, binaryFormatter);
				}
			}
		}
		catch
		{
			Debug.LogError("Couldn't save config data!");
		}
	}

	public void SaveElements(ConfigSaveData data, int configSlot)
	{
		if (this.configType == "RewardConfigs")
		{
			if (this.gc.consoleVersion)
			{
				this.gc.sessionDataBig.rewardConfigConsoleList[configSlot].Clear();
			}
			for (int i = 0; i < this.gc.sessionDataBig.itemUnlocks.Count; i++)
			{
				if (this.gc.sessionDataBig.itemUnlocks[i].notActive)
				{
					if (!this.gc.consoleVersion)
					{
						data.activeElements.Add(this.gc.sessionDataBig.itemUnlocks[i].unlockName);
					}
					else
					{
						this.gc.sessionDataBig.rewardConfigConsoleList[configSlot].Add(this.gc.sessionDataBig.itemUnlocks[i].unlockName);
					}
				}
			}
		}
		else if (this.configType == "TraitConfigs")
		{
			if (this.gc.consoleVersion)
			{
				this.gc.sessionDataBig.traitConfigConsoleList[configSlot].Clear();
			}
			for (int j = 0; j < this.gc.sessionDataBig.traitUnlocks.Count; j++)
			{
				if (this.gc.sessionDataBig.traitUnlocks[j].notActive)
				{
					if (!this.gc.consoleVersion)
					{
						data.activeElements.Add(this.gc.sessionDataBig.traitUnlocks[j].unlockName);
					}
					else
					{
						this.gc.sessionDataBig.traitConfigConsoleList[configSlot].Add(this.gc.sessionDataBig.traitUnlocks[j].unlockName);
					}
				}
			}
		}
		else if (this.configType == "MutatorConfigs")
		{
			if (this.gc.consoleVersion)
			{
				this.gc.sessionDataBig.mutatorConfigConsoleList[configSlot].Clear();
			}
			for (int k = 0; k < this.gc.sessionDataBig.challenges.Count; k++)
			{
				if (!this.gc.consoleVersion)
				{
					data.activeElements.Add(this.gc.sessionDataBig.challenges[k]);
				}
				else
				{
					this.gc.sessionDataBig.mutatorConfigConsoleList[configSlot].Add(this.gc.sessionDataBig.challenges[k]);
				}
			}
		}
		if (this.gc.consoleVersion)
		{
			this.gc.unlocks.SaveUnlockData();
		}
	}

	public void LoadConfig(string configName, bool secondTry)
	{
		this.gc = GameController.gameController;
		string text = Application.persistentDataPath;
		if ((!this.gc.consoleVersion || this.gc.fakeConsole) && this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		string text2 = string.Concat(new string[] { "/CloudData/", this.configType, "/", configName, ".dat" });
		if (secondTry)
		{
			text2 = "/BackupData/Backup" + configName + "2.dat";
		}
		if (this.gc.consoleVersion && !this.gc.fakeConsole)
		{
			this.loadedConfig = false;
			this.gc.consoleFunctions.LoadData("RC_" + configName, "LoadConfig", secondTry);
			return;
		}
		if (this.gc.usingUWP)
		{
			this.gc.uwpFunctions.LoadData("RC_" + configName, this.gc.mainGUI.scrollingMenuScript.menuType, secondTry, 0, "", "RC_" + configName);
			return;
		}
		if (this.gc.usingGDK)
		{
			this.gc.gdkFunctions.LoadData("RC_" + configName, this.gc.mainGUI.scrollingMenuScript.menuType, secondTry, 0, "", "RC_" + configName);
			return;
		}
		if (File.Exists(text + text2))
		{
			this.LoadConfig2(configName, secondTry, true, null);
			return;
		}
		this.LoadConfig2(configName, secondTry, false, null);
	}

	private IEnumerator BackupConfig(string myDataPath, string nameChosen, ConfigSaveData data)
	{
		yield return new WaitForSeconds(1f);
		if (this.gc.usingUWP)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream = File.Create(myDataPath + "/BackupData/Backup" + nameChosen + ".dat");
			binaryFormatter.Serialize(fileStream, data);
			fileStream.Close();
		}
		else
		{
			BinaryFormatter binaryFormatter2 = new BinaryFormatter();
			FileStream fileStream2 = File.Create(myDataPath + "/BackupData/Temp.dat");
			binaryFormatter2.Serialize(fileStream2, data);
			fileStream2.Close();
			File.Replace(myDataPath + "/BackupData/Temp.dat", myDataPath + "/BackupData/Backup" + nameChosen + ".dat", myDataPath + "/BackupData/Backup" + nameChosen + "2.dat");
		}
		yield break;
	}

	public void LoadConfig2(string configName, bool secondTry, bool foundFile, object mySaveObject)
	{
		this.gc = GameController.gameController;
		string text = Application.persistentDataPath;
		if ((!this.gc.consoleVersion || this.gc.fakeConsole) && this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		string text2 = string.Concat(new string[] { "/CloudData/", this.configType, "/", configName, ".dat" });
		if (secondTry)
		{
			text2 = "/BackupData/Backup" + configName + "2.dat";
		}
		ConfigSaveData configSaveData = null;
		this.loadedConfig = true;
		if (foundFile)
		{
			FileStream fileStream = null;
			try
			{
				if ((this.gc.consoleVersion || this.gc.usingUWP || mySaveObject != null) && !this.gc.fakeConsole)
				{
					configSaveData = (ConfigSaveData)mySaveObject;
				}
				else
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					fileStream = File.Open(text + text2, FileMode.Open);
					configSaveData = (ConfigSaveData)binaryFormatter.Deserialize(fileStream);
					fileStream.Close();
				}
			}
			catch
			{
				if (!secondTry && !this.gc.usingUWP && (!this.gc.consoleVersion || this.gc.fakeConsole))
				{
					Debug.LogError("Failed to Load Config Data for " + configName + ", Trying Backup");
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
					this.gc.unlocks.CopyToCorrupted(text2, configName + ".dat", "");
					this.LoadConfig(configName, true);
				}
				else
				{
					Debug.LogError("Failed to Load Config Data for " + configName + "!");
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
					this.gc.unlocks.CopyToCorrupted(text2, configName + "2.dat", "");
				}
			}
		}
		if (configSaveData != null)
		{
			this.LoadElements(configSaveData.activeElements);
		}
	}

	public void LoadElements(List<string> activeElements)
	{
		if (this.configType == "RewardConfigs")
		{
			for (int i = 0; i < this.gc.sessionDataBig.itemUnlocks.Count; i++)
			{
				this.gc.sessionDataBig.itemUnlocks[i].notActive = false;
			}
			for (int j = 0; j < activeElements.Count; j++)
			{
				for (int k = 0; k < this.gc.sessionDataBig.itemUnlocks.Count; k++)
				{
					if (this.gc.sessionDataBig.itemUnlocks[k].unlockName == activeElements[j] && this.gc.sessionDataBig.itemUnlocks[k].unlocked)
					{
						this.gc.sessionDataBig.itemUnlocks[k].notActive = true;
					}
				}
			}
			return;
		}
		if (this.configType == "TraitConfigs")
		{
			for (int l = 0; l < this.gc.sessionDataBig.traitUnlocks.Count; l++)
			{
				this.gc.sessionDataBig.traitUnlocks[l].notActive = false;
			}
			for (int m = 0; m < activeElements.Count; m++)
			{
				for (int n = 0; n < this.gc.sessionDataBig.traitUnlocks.Count; n++)
				{
					if (this.gc.sessionDataBig.traitUnlocks[n].unlockName == activeElements[m] && this.gc.sessionDataBig.traitUnlocks[n].unlocked)
					{
						this.gc.sessionDataBig.traitUnlocks[n].notActive = true;
					}
				}
			}
			return;
		}
		if (this.configType == "MutatorConfigs")
		{
			this.gc.challenges.Clear();
			this.gc.originalChallenges.Clear();
			for (int num = 0; num < activeElements.Count; num++)
			{
				Unlock unlock = this.gc.unlocks.GetUnlock(activeElements[num], "Challenge");
				if (unlock != null && unlock.unlocked)
				{
					this.gc.challenges.Add(activeElements[num]);
					this.gc.originalChallenges.Add(activeElements[num]);
				}
			}
			this.gc.mainGUI.characterSelectScript.RefreshSuperSpecials();
			if (this.gc.multiplayerMode && this.gc.serverPlayer)
			{
				this.gc.playerAgent.objectMult.SendChatAnnouncement("LoadedNewChallenges", "", "");
				this.gc.playerAgent.objectMult.LoadedMutators();
			}
			this.gc.sessionDataBig.challenges = this.gc.challenges;
			this.gc.sessionDataBig.originalChallenges = this.gc.originalChallenges;
			this.gc.SetDailyRunText();
		}
	}

	public void DeleteConfigData()
	{
		string text = this.curDeleting;
		if (this.gc.usingUWP)
		{
			this.gc.uwpFunctions.DeleteIndividualDataUWP("RC_" + this.curDeleting);
			return;
		}
		if (this.gc.usingGDK)
		{
			this.gc.gdkFunctions.DeleteIndividualDataGDK("RC_" + this.curDeleting, "playerSlot_1");
			return;
		}
		string text2 = Application.persistentDataPath;
		if ((!this.gc.consoleVersion || this.gc.fakeConsole) && this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		File.Delete(string.Concat(new string[] { text2, "/CloudData/", this.configType, "/", text, ".dat" }));
	}

	public void OpenLoadConfig(string myConfigType)
	{
		this.configType = myConfigType;
		if (this.gc.consoleVersion)
		{
			this.dataList.Clear();
			if (myConfigType != null)
			{
				if (myConfigType == "RewardConfigs")
				{
					for (int i = 0; i < this.gc.sessionDataBig.rewardConfigConsoleList.Length; i++)
					{
						List<string> list = this.gc.sessionDataBig.rewardConfigConsoleList[i];
						ConfigSaveData configSaveData = new ConfigSaveData();
						configSaveData.configName = this.gc.nameDB.GetName("ConfigNum", "Interface") + " #" + (i + 1).ToString();
						configSaveData.activeElements = list;
						this.dataList.Add(configSaveData);
					}
					return;
				}
				if (myConfigType == "TraitConfigs")
				{
					for (int j = 0; j < this.gc.sessionDataBig.traitConfigConsoleList.Length; j++)
					{
						List<string> list2 = this.gc.sessionDataBig.traitConfigConsoleList[j];
						ConfigSaveData configSaveData2 = new ConfigSaveData();
						configSaveData2.configName = this.gc.nameDB.GetName("ConfigNum", "Interface") + " #" + (j + 1).ToString();
						configSaveData2.activeElements = list2;
						this.dataList.Add(configSaveData2);
					}
					return;
				}
				if (!(myConfigType == "MutatorConfigs"))
				{
					return;
				}
				for (int k = 0; k < this.gc.sessionDataBig.mutatorConfigConsoleList.Length; k++)
				{
					List<string> list3 = this.gc.sessionDataBig.mutatorConfigConsoleList[k];
					ConfigSaveData configSaveData3 = new ConfigSaveData();
					configSaveData3.configName = this.gc.nameDB.GetName("ConfigNum", "Interface") + " #" + (k + 1).ToString();
					configSaveData3.activeElements = list3;
					this.dataList.Add(configSaveData3);
				}
				return;
			}
		}
		else
		{
			string text = Application.persistentDataPath;
			if (!this.gc.consoleVersion || this.gc.fakeConsole)
			{
				if (this.gc.usingUWP)
				{
					this.dataList.Clear();
					for (int l = 0; l < this.gc.uwpFunctions.fileNamesMultiple.Count; l++)
					{
						if (this.gc.uwpFunctions.fileNamesMultiple[l].Contains("RC_"))
						{
							ConfigSaveData configSaveData4 = (ConfigSaveData)this.gc.uwpFunctions.fileObjectsMultiple[l];
							if (configSaveData4.configType == this.gc.mainGUI.scrollingMenuScript.menuType)
							{
								this.dataList.Add(configSaveData4);
							}
						}
					}
					return;
				}
				if (this.gc.usingGDK)
				{
					this.dataList.Clear();
					for (int m = 0; m < this.gc.gdkFunctions.fileNamesMultiple.Count; m++)
					{
						if (this.gc.gdkFunctions.fileNamesMultiple[m].Contains("RC_"))
						{
							ConfigSaveData configSaveData5 = (ConfigSaveData)this.gc.gdkFunctions.fileObjectsMultiple[m];
							if (configSaveData5.configType == this.gc.mainGUI.scrollingMenuScript.menuType)
							{
								this.dataList.Add(configSaveData5);
							}
						}
					}
					return;
				}
				if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
				{
					text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
				}
				if (!Directory.Exists(text + "/CloudData/" + this.configType + "/"))
				{
					Directory.CreateDirectory(text + "/CloudData/" + this.configType + "/");
				}
				FileInfo[] files = new DirectoryInfo(text + "/CloudData/" + this.configType + "/").GetFiles();
				this.dataList = new List<ConfigSaveData>();
				for (int n = 0; n < files.Length; n++)
				{
					string text2 = files[n].Name.ToString();
					if (File.Exists(string.Concat(new string[] { text, "/CloudData/", this.configType, "/", text2 })))
					{
						try
						{
							BinaryFormatter binaryFormatter = new BinaryFormatter();
							FileStream fileStream = File.Open(string.Concat(new string[] { text, "/CloudData/", this.configType, "/", text2 }), FileMode.Open);
							this.dataList.Add((ConfigSaveData)binaryFormatter.Deserialize(fileStream));
							fileStream.Close();
						}
						catch
						{
							Debug.LogError("Couldn't load config data!");
						}
					}
				}
			}
		}
	}
}
