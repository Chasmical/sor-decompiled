using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.Xbox;
using UnityEngine;
using UnityEngine.UI;

public class GameSaveSampleLogic : MonoBehaviour
{
	public Text output;

	private GameSaveSampleLogic.PlayerSaveData playerSaveData;

	private void Start()
	{
		this.playerSaveData = new GameSaveSampleLogic.PlayerSaveData();
		this.playerSaveData.name = "Jane Doe";
		this.playerSaveData.level = 2;
	}

	public void Save()
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		using (MemoryStream memoryStream = new MemoryStream())
		{
			binaryFormatter.Serialize(memoryStream, this.playerSaveData);
			Gdk.Helpers.Save(memoryStream.ToArray());
			this.output.text = string.Concat(new object[]
			{
				"\n Saved game data:\n Name: ",
				this.playerSaveData.name,
				"\n Level: ",
				this.playerSaveData.level
			});
		}
	}

	public void Load()
	{
		Gdk.Helpers.OnGameSaveLoaded += this.OnGameSaveLoaded;
		Gdk.Helpers.LoadSaveData();
	}

	private void OnGameSaveLoaded(object sender, GameSaveLoadedArgs saveData)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		using (MemoryStream memoryStream = new MemoryStream(saveData.Data))
		{
			object obj = binaryFormatter.Deserialize(memoryStream);
			this.playerSaveData = obj as GameSaveSampleLogic.PlayerSaveData;
			this.output.text = string.Concat(new object[]
			{
				"\n Loaded save game:\n Name: ",
				this.playerSaveData.name,
				"\n Level: ",
				this.playerSaveData.level
			});
		}
	}

	[Serializable]
	private class PlayerSaveData
	{
		public string name;

		public int level;
	}
}
