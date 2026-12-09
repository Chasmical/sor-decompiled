using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class SwitchSaveLoad : MonoBehaviour
{
	private void Awake()
	{
	}

	public void CreateSettingsFile(SettingsSaveData data)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = File.Create(Application.persistentDataPath + "/CloudData/GameSettings.dat");
		binaryFormatter.Serialize(fileStream, data);
		fileStream.Close();
	}

	public void SaveSettings(SettingsSaveData data)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = File.Create(Application.persistentDataPath + "/CloudData/Temp.dat");
		if (!File.Exists(Application.persistentDataPath + "/CloudData/GameSettings.dat"))
		{
			File.Create(Application.persistentDataPath + "/CloudData/GameSettings.dat");
		}
		binaryFormatter.Serialize(fileStream, data);
		fileStream.Close();
		File.Replace(Application.persistentDataPath + "/CloudData/Temp.dat", Application.persistentDataPath + "/CloudData/GameSettings.dat", Application.persistentDataPath + "/CloudData/BackupGameSettings.dat");
	}

	public SettingsSaveData LoadSettings()
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = File.Open(Application.persistentDataPath + "/CloudData/GameSettings.dat", FileMode.Open);
		SettingsSaveData settingsSaveData = (SettingsSaveData)binaryFormatter.Deserialize(fileStream);
		fileStream.Close();
		return settingsSaveData;
	}

	public void CreateTechSettingsFile(TechSettingsSaveData data)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = File.Create(Application.persistentDataPath + "/TechSettings.dat");
		binaryFormatter.Serialize(fileStream, data);
		fileStream.Close();
	}

	public void SaveTechSettings(TechSettingsSaveData data)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = File.Create(Application.persistentDataPath + "/Temp.dat");
		if (!File.Exists(Application.persistentDataPath + "/TechSettings.dat"))
		{
			File.Create(Application.persistentDataPath + "/TechSettings.dat");
		}
		binaryFormatter.Serialize(fileStream, data);
		fileStream.Close();
		File.Replace(Application.persistentDataPath + "/Temp.dat", Application.persistentDataPath + "/TechSettings.dat", Application.persistentDataPath + "/BackupTechSettings.dat");
	}

	public TechSettingsSaveData LoadTechSettings()
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = File.Open(Application.persistentDataPath + "/TechSettings.dat", FileMode.Open);
		TechSettingsSaveData techSettingsSaveData = (TechSettingsSaveData)binaryFormatter.Deserialize(fileStream);
		fileStream.Close();
		return techSettingsSaveData;
	}

	public void SaveGame(SaveGameData data)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = File.Create(Application.persistentDataPath + "/CloudData/Temp.dat");
		if (!File.Exists(Application.persistentDataPath + "/CloudData/SavedGame.dat"))
		{
			File.Create(Application.persistentDataPath + "/CloudData/SavedGame.dat");
		}
		binaryFormatter.Serialize(fileStream, data);
		fileStream.Close();
		File.Replace(Application.persistentDataPath + "/CloudData/Temp.dat", Application.persistentDataPath + "/CloudData/SavedGame.dat", Application.persistentDataPath + "/CloudData/BackupSavedGame.dat");
	}

	public void CreateSavedGameClient(SaveGameData data)
	{
	}

	public SaveGameData LoadSavedGame()
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = File.Open(Application.persistentDataPath + "/CloudData/SavedGame.dat", FileMode.Open);
		SaveGameData saveGameData = (SaveGameData)binaryFormatter.Deserialize(fileStream);
		fileStream.Close();
		return saveGameData;
	}

	public void DepleteContinue(SaveGameData data)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = File.Create(Application.persistentDataPath + "/CloudData/SavedGame.dat");
		binaryFormatter.Serialize(fileStream, data);
		fileStream.Close();
	}

	public void InvalidateSaveGame(SaveGameData data)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = File.Create(Application.persistentDataPath + "/CloudData/SavedGame.dat");
		binaryFormatter.Serialize(fileStream, data);
		fileStream.Close();
	}

	public void SaveUnlocks(UnlockSaveData data)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = File.Create(Application.persistentDataPath + "/CloudData/Temp.dat");
		if (!File.Exists(Application.persistentDataPath + "/CloudData/GameUnlocks.dat"))
		{
			File.Create(Application.persistentDataPath + "/CloudData/GameUnlocks.dat");
		}
		binaryFormatter.Serialize(fileStream, data);
		fileStream.Close();
		File.Replace(Application.persistentDataPath + "/CloudData/Temp.dat", Application.persistentDataPath + "/CloudData/GameUnlocks.dat", Application.persistentDataPath + "/CloudData/BackupGameUnlocks.dat");
	}

	public UnlockSaveData LoadUnlocks()
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = File.Open(Application.persistentDataPath + "/CloudData/GameUnlocks.dat", FileMode.Open);
		UnlockSaveData unlockSaveData = (UnlockSaveData)binaryFormatter.Deserialize(fileStream);
		fileStream.Close();
		return unlockSaveData;
	}

	public void DoInitialUnlocks(UnlockSaveData data)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = File.Create(Application.persistentDataPath + "/CloudData/GameUnlocks.dat");
		binaryFormatter.Serialize(fileStream, data);
		fileStream.Close();
	}

	public void DeleteUnlockData()
	{
		File.Delete(Application.persistentDataPath + "/CloudData/GameUnlocks.dat");
		File.Delete(Application.persistentDataPath + "/CloudData/SavedGame.dat");
	}

	public void SaveCharacter(SaveCharacterData data, string nameChosen)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		string empty = string.Empty;
		bool flag = false;
		FileStream fileStream;
		if (!File.Exists(string.Concat(new string[] { empty, "/Characters/", nameChosen, "/", nameChosen, ".dat" })))
		{
			flag = true;
			fileStream = File.Create(string.Concat(new string[] { empty, "/Characters/", nameChosen, "/", nameChosen, ".dat" }));
		}
		else
		{
			fileStream = File.Create(empty + "/Characters/" + nameChosen + "/Temp.dat");
		}
		binaryFormatter.Serialize(fileStream, data);
		fileStream.Close();
		if (!flag)
		{
			File.Replace(empty + "/Characters/" + nameChosen + "/Temp.dat", string.Concat(new string[] { empty, "/Characters/", nameChosen, "/", nameChosen, ".dat" }), string.Concat(new string[] { empty, "/Characters/", nameChosen, "/Backup", nameChosen, ".dat" }));
		}
	}

	public SaveCharacterData LoadCharacter(string nameChosen)
	{
		string empty = string.Empty;
		SaveCharacterData saveCharacterData = null;
		if (File.Exists(string.Concat(new string[] { empty, "/Characters/", nameChosen, "/", nameChosen, ".dat" })))
		{
			try
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FileStream fileStream = File.Open(string.Concat(new string[] { empty, "/Characters/", nameChosen, "/", nameChosen, ".dat" }), FileMode.Open);
				saveCharacterData = (SaveCharacterData)binaryFormatter.Deserialize(fileStream);
				fileStream.Close();
			}
			catch
			{
				Debug.LogError("Couldn't load character data!");
			}
		}
		return saveCharacterData;
	}
}
