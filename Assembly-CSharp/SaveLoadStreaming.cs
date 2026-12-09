using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class SaveLoadStreaming : MonoBehaviour
{
	private GameController gc;

	public Dictionary<string, WorldDataWall> allWorldDataWall = new Dictionary<string, WorldDataWall>();

	public Dictionary<string, WorldDataFloor> allWorldDataFloor = new Dictionary<string, WorldDataFloor>();

	public Dictionary<string, WorldDataObject> allWorldDataObject = new Dictionary<string, WorldDataObject>();

	public Dictionary<string, WorldDataAgent> allWorldDataAgent = new Dictionary<string, WorldDataAgent>();

	public Dictionary<string, WorldDataItem> allWorldDataItem = new Dictionary<string, WorldDataItem>();

	public Dictionary<string, WorldDataLight> allWorldDataLight = new Dictionary<string, WorldDataLight>();

	public Dictionary<string, WorldDataUnmodified> allWorldDataUnmodified = new Dictionary<string, WorldDataUnmodified>();

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	public void UpdateTileWall(float wallTileRealPosX, float wallTileRealPosY, int tileDataPosX, int tileDataPosY, bool destroy, wallMaterialType wallType)
	{
		if (this.gc.streamingWorld)
		{
			int num = (int)((wallTileRealPosX + 0.01f) / 10.24f);
			int num2 = (int)((wallTileRealPosY + 0.01f) / 10.24f);
			if (wallTileRealPosX < 0f)
			{
				num--;
			}
			if (wallTileRealPosY < 0f)
			{
				num2--;
			}
			int worldChunkPos = this.gc.streamingWorldController.GetWorldChunkPos(num);
			int worldChunkPos2 = this.gc.streamingWorldController.GetWorldChunkPos(num2);
			string text = worldChunkPos.ToString() + "," + worldChunkPos2.ToString();
			WorldDataWall worldDataWall = new WorldDataWall();
			if (this.allWorldDataWall.ContainsKey(text))
			{
				worldDataWall = this.allWorldDataWall[text];
			}
			else
			{
				this.allWorldDataWall[text] = worldDataWall;
			}
			int num3 = -1;
			for (int i = 0; i < worldDataWall.xList.Count; i++)
			{
				if (tileDataPosX == worldDataWall.xList[i] && tileDataPosY == worldDataWall.yList[i])
				{
					num3 = i;
					break;
				}
			}
			if (num3 == -1)
			{
				worldDataWall.xList.Add(tileDataPosX);
				worldDataWall.yList.Add(tileDataPosY);
				worldDataWall.destroyedList.Add(destroy);
				worldDataWall.wallTypeList.Add(wallType);
			}
			else
			{
				worldDataWall.destroyedList[num3] = destroy;
				worldDataWall.wallTypeList[num3] = wallType;
			}
		}
	}

	public void UpdateTileFloor(float floorTileRealPosX, float floorTileRealPosY, int tileDataPosX, int tileDataPosY, bool destroy, floorMaterialType floorType)
	{
		if (this.gc.streamingWorld)
		{
			int num = (int)((floorTileRealPosX + 0.01f) / 10.24f);
			int num2 = (int)((floorTileRealPosY + 0.01f) / 10.24f);
			if (floorTileRealPosX < 0f)
			{
				num--;
			}
			if (floorTileRealPosY < 0f)
			{
				num2--;
			}
			int worldChunkPos = this.gc.streamingWorldController.GetWorldChunkPos(num);
			int worldChunkPos2 = this.gc.streamingWorldController.GetWorldChunkPos(num2);
			string text = worldChunkPos.ToString() + "," + worldChunkPos2.ToString();
			WorldDataFloor worldDataFloor = new WorldDataFloor();
			if (this.allWorldDataFloor.ContainsKey(text))
			{
				worldDataFloor = this.allWorldDataFloor[text];
			}
			else
			{
				this.allWorldDataFloor[text] = worldDataFloor;
			}
			int num3 = -1;
			for (int i = 0; i < worldDataFloor.xList.Count; i++)
			{
				if (tileDataPosX == worldDataFloor.xList[i] && tileDataPosY == worldDataFloor.yList[i])
				{
					num3 = i;
					break;
				}
			}
			if (num3 == -1)
			{
				worldDataFloor.xList.Add(tileDataPosX);
				worldDataFloor.yList.Add(tileDataPosY);
				worldDataFloor.destroyedList.Add(destroy);
				worldDataFloor.floorTypeList.Add(floorType);
			}
			else
			{
				worldDataFloor.destroyedList[num3] = destroy;
				worldDataFloor.floorTypeList[num3] = floorType;
			}
		}
	}

	public void UpdateTileObject(ObjectReal myObject)
	{
		if (this.gc.streamingWorld)
		{
			myObject.streamingModified = true;
			int num = (int)(myObject.originalPosReal.x / 10.24f);
			int num2 = (int)(myObject.originalPosReal.y / 10.24f);
			if (myObject.originalPosReal.x < 0f)
			{
				num--;
			}
			if (myObject.originalPosReal.y < 0f)
			{
				num2--;
			}
			int worldChunkPos = this.gc.streamingWorldController.GetWorldChunkPos(num);
			int worldChunkPos2 = this.gc.streamingWorldController.GetWorldChunkPos(num2);
			int num3 = (int)myObject.originalSpawnerPos.x;
			int num4 = (int)myObject.originalSpawnerPos.y;
			Debug.LogError(string.Concat(new object[]
			{
				"SAVE OBJECT: ",
				myObject,
				" - ",
				myObject.originalSpawnerPos.x,
				",",
				myObject.originalSpawnerPos.y,
				" - ",
				worldChunkPos,
				",",
				worldChunkPos2,
				" - ",
				myObject.destroying,
				" - ",
				myObject.damageTotal
			}));
			string text = worldChunkPos.ToString() + "," + worldChunkPos2.ToString();
			WorldDataObject worldDataObject = new WorldDataObject();
			if (this.allWorldDataObject.ContainsKey(text))
			{
				worldDataObject = this.allWorldDataObject[text];
			}
			else
			{
				this.allWorldDataObject[text] = worldDataObject;
			}
			int num5 = -1;
			for (int i = 0; i < worldDataObject.xList.Count; i++)
			{
				if (num3 == worldDataObject.xList[i] && num4 == worldDataObject.yList[i])
				{
					num5 = i;
					break;
				}
			}
			if (num5 == -1)
			{
				worldDataObject.xList.Add(num3);
				worldDataObject.yList.Add(num4);
				worldDataObject.objectNameList.Add(myObject.objectName);
				worldDataObject.destroyedList.Add(myObject.destroying);
				worldDataObject.disappearedList.Add(myObject.notInOriginalLocation);
				worldDataObject.functionalList.Add(myObject.functional);
				worldDataObject.playerAddedList.Add(myObject.playerAdded);
				worldDataObject.damageTotalList.Add((int)myObject.damageTotal);
				worldDataObject.intList.Add(0);
				worldDataObject.intList2.Add(0);
				worldDataObject.boolList.Add(false);
				worldDataObject.boolList2.Add(false);
				worldDataObject.boolList3.Add(false);
				worldDataObject.boolList4.Add(false);
				worldDataObject.stringList.Add(string.Empty);
				myObject.SaveWorldData(worldDataObject, worldDataObject.xList.Count - 1);
			}
			else
			{
				worldDataObject.objectNameList[num5] = myObject.objectName;
				worldDataObject.destroyedList[num5] = myObject.destroying;
				worldDataObject.disappearedList[num5] = myObject.notInOriginalLocation;
				worldDataObject.functionalList[num5] = myObject.functional;
				worldDataObject.playerAddedList[num5] = myObject.playerAdded;
				worldDataObject.damageTotalList[num5] = (int)myObject.damageTotal;
				myObject.SaveWorldData(worldDataObject, num5);
			}
		}
	}

	public void UpdateTileAgent(Agent myAgent)
	{
		if (this.gc.streamingWorld)
		{
			int num = (int)(myAgent.originalPosReal.x / 10.24f);
			int num2 = (int)(myAgent.originalPosReal.y / 10.24f);
			if (myAgent.originalPosReal.x < 0f)
			{
				num--;
			}
			if (myAgent.originalPosReal.y < 0f)
			{
				num2--;
			}
			int worldChunkPos = this.gc.streamingWorldController.GetWorldChunkPos(num);
			int worldChunkPos2 = this.gc.streamingWorldController.GetWorldChunkPos(num2);
			int num3 = (int)myAgent.originalSpawnerPos.x;
			int num4 = (int)myAgent.originalSpawnerPos.y;
			Debug.LogError(string.Concat(new object[]
			{
				"SAVE AGENT: ",
				myAgent.originalSpawnerPos.x,
				",",
				myAgent.originalSpawnerPos.y,
				" - ",
				worldChunkPos,
				",",
				worldChunkPos2
			}));
			string text = worldChunkPos.ToString() + "," + worldChunkPos2.ToString();
			WorldDataAgent worldDataAgent = new WorldDataAgent();
			if (this.allWorldDataAgent.ContainsKey(text))
			{
				worldDataAgent = this.allWorldDataAgent[text];
			}
			else
			{
				this.allWorldDataAgent[text] = worldDataAgent;
			}
			int num5 = -1;
			for (int i = 0; i < worldDataAgent.xList.Count; i++)
			{
				if (num3 == worldDataAgent.xList[i] && num4 == worldDataAgent.yList[i])
				{
					num5 = i;
					break;
				}
			}
			if (num5 == -1)
			{
				worldDataAgent.xList.Add(num3);
				worldDataAgent.yList.Add(num4);
				worldDataAgent.deadList.Add(myAgent.dead);
			}
			else
			{
				worldDataAgent.deadList[num5] = myAgent.dead;
			}
		}
	}

	public void UpdateTileItem(Item myItem, bool destroying)
	{
		if (this.gc.streamingWorld)
		{
			int num = (int)(myItem.streamingSavePos.x / 10.24f);
			int num2 = (int)(myItem.streamingSavePos.y / 10.24f);
			if (myItem.streamingSavePos.x < 0f)
			{
				num--;
			}
			if (myItem.streamingSavePos.y < 0f)
			{
				num2--;
			}
			int worldChunkPos = this.gc.streamingWorldController.GetWorldChunkPos(num);
			int worldChunkPos2 = this.gc.streamingWorldController.GetWorldChunkPos(num2);
			Chunk chunk = null;
			for (int i = 0; i < this.gc.streamingWorldController.chunksLoaded.Count; i++)
			{
				Chunk chunk2 = this.gc.streamingWorldController.chunksLoaded[i];
				if (chunk2.worldChunkPos == new Vector2((float)worldChunkPos, (float)worldChunkPos2))
				{
					chunk = chunk2;
					break;
				}
			}
			if (chunk != null)
			{
				Vector2 vector = new Vector2(myItem.streamingSavePos.x - chunk.transform.position.x, myItem.streamingSavePos.y - chunk.transform.position.y);
				Debug.LogError(string.Concat(new object[]
				{
					"SAVE ITEM: ",
					myItem.streamingSavePos.x,
					",",
					myItem.streamingSavePos.y,
					" - ",
					worldChunkPos,
					",",
					worldChunkPos2
				}));
				float x = vector.x;
				float y = vector.y;
				string text = worldChunkPos.ToString() + "," + worldChunkPos2.ToString();
				WorldDataItem worldDataItem = new WorldDataItem();
				if (this.allWorldDataItem.ContainsKey(text))
				{
					worldDataItem = this.allWorldDataItem[text];
				}
				else
				{
					this.allWorldDataItem[text] = worldDataItem;
				}
				int num3 = -1;
				for (int j = 0; j < worldDataItem.xList.Count; j++)
				{
					if (x == worldDataItem.xList[j] && y == worldDataItem.yList[j])
					{
						num3 = j;
						break;
					}
				}
				if (destroying)
				{
					if (num3 != -1)
					{
						worldDataItem.xList.RemoveAt(num3);
						worldDataItem.yList.RemoveAt(num3);
						worldDataItem.itemNameList.RemoveAt(num3);
						worldDataItem.itemCountList.RemoveAt(num3);
					}
				}
				else if (num3 == -1)
				{
					worldDataItem.xList.Add(x);
					worldDataItem.yList.Add(y);
					worldDataItem.itemNameList.Add(myItem.itemName);
					worldDataItem.itemCountList.Add(myItem.itemCount);
				}
				else
				{
					worldDataItem.itemNameList[num3] = myItem.itemName;
					worldDataItem.itemCountList[num3] = myItem.itemCount;
				}
			}
		}
	}

	public void UpdateTileLight(float lightTileRealPosX, float lightTileRealPosY, int tileDataPosX, int tileDataPosY, bool destroy)
	{
		if (this.gc.streamingWorld)
		{
			int num = (int)(lightTileRealPosX / 10.24f);
			int num2 = (int)(lightTileRealPosY / 10.24f);
			if (lightTileRealPosX < 0f)
			{
				num--;
			}
			if (lightTileRealPosY < 0f)
			{
				num2--;
			}
			int worldChunkPos = this.gc.streamingWorldController.GetWorldChunkPos(num);
			int worldChunkPos2 = this.gc.streamingWorldController.GetWorldChunkPos(num2);
			string text = worldChunkPos.ToString() + "," + worldChunkPos2.ToString();
			WorldDataLight worldDataLight = new WorldDataLight();
			if (this.allWorldDataLight.ContainsKey(text))
			{
				worldDataLight = this.allWorldDataLight[text];
			}
			else
			{
				this.allWorldDataLight[text] = worldDataLight;
			}
			int num3 = -1;
			for (int i = 0; i < worldDataLight.xList.Count; i++)
			{
				if (tileDataPosX == worldDataLight.xList[i] && tileDataPosY == worldDataLight.yList[i])
				{
					num3 = i;
					break;
				}
			}
			if (num3 == -1)
			{
				worldDataLight.xList.Add(tileDataPosX);
				worldDataLight.yList.Add(tileDataPosY);
				worldDataLight.destroyedList.Add(destroy);
			}
			else
			{
				worldDataLight.destroyedList[num3] = destroy;
			}
		}
	}

	public WorldDataWall GetChunkWorldDataWall(int chunkPosX, int chunkPosY)
	{
		string text = chunkPosX.ToString() + "," + chunkPosY.ToString();
		if (this.allWorldDataWall.ContainsKey(text))
		{
			return this.allWorldDataWall[text];
		}
		return null;
	}

	public WorldDataFloor GetChunkWorldDataFloor(int chunkPosX, int chunkPosY)
	{
		string text = chunkPosX.ToString() + "," + chunkPosY.ToString();
		if (this.allWorldDataFloor.ContainsKey(text))
		{
			return this.allWorldDataFloor[text];
		}
		return null;
	}

	public WorldDataObject GetChunkWorldDataObject(int chunkPosX, int chunkPosY)
	{
		string text = chunkPosX.ToString() + "," + chunkPosY.ToString();
		if (this.allWorldDataObject.ContainsKey(text))
		{
			return this.allWorldDataObject[text];
		}
		return null;
	}

	public WorldDataAgent GetChunkWorldDataAgent(int chunkPosX, int chunkPosY)
	{
		string text = chunkPosX.ToString() + "," + chunkPosY.ToString();
		if (this.allWorldDataAgent.ContainsKey(text))
		{
			return this.allWorldDataAgent[text];
		}
		return null;
	}

	public WorldDataItem GetChunkWorldDataItem(int chunkPosX, int chunkPosY)
	{
		string text = chunkPosX.ToString() + "," + chunkPosY.ToString();
		if (this.allWorldDataItem.ContainsKey(text))
		{
			return this.allWorldDataItem[text];
		}
		return null;
	}

	public WorldDataLight GetChunkWorldDataLight(int chunkPosX, int chunkPosY)
	{
		string text = chunkPosX.ToString() + "," + chunkPosY.ToString();
		if (this.allWorldDataLight.ContainsKey(text))
		{
			return this.allWorldDataLight[text];
		}
		return null;
	}

	public int GetObjectElementInWorldDataWall(WorldDataWall worldData, int wallPosX, int wallPosY)
	{
		for (int i = 0; i < worldData.xList.Count; i++)
		{
			if (worldData.xList[i] == wallPosX && worldData.yList[i] == wallPosY)
			{
				return i;
			}
		}
		return -99;
	}

	public int GetObjectElementInWorldDataFloor(WorldDataFloor worldData, int floorPosX, int floorPosY)
	{
		for (int i = 0; i < worldData.xList.Count; i++)
		{
			if (worldData.xList[i] == floorPosX && worldData.yList[i] == floorPosY)
			{
				return i;
			}
		}
		return -99;
	}

	public int GetObjectElementInWorldDataObject(WorldDataObject worldData, int objectPosX, int objectPosY)
	{
		for (int i = 0; i < worldData.xList.Count; i++)
		{
			if (worldData.xList[i] == objectPosX && worldData.yList[i] == objectPosY)
			{
				return i;
			}
		}
		return -99;
	}

	public int GetObjectElementInWorldDataAgent(WorldDataAgent worldData, int agentPosX, int agentPosY)
	{
		for (int i = 0; i < worldData.xList.Count; i++)
		{
			if (worldData.xList[i] == agentPosX && worldData.yList[i] == agentPosY)
			{
				return i;
			}
		}
		return -99;
	}

	public int GetObjectElementInWorldDataItem(WorldDataItem worldData, int itemPosX, int itemPosY)
	{
		for (int i = 0; i < worldData.xList.Count; i++)
		{
			if (worldData.xList[i] == (float)itemPosX && worldData.yList[i] == (float)itemPosY)
			{
				return i;
			}
		}
		return -99;
	}

	public int GetObjectElementInWorldDataLight(WorldDataLight worldData, int lightPosX, int lightPosY)
	{
		for (int i = 0; i < worldData.xList.Count; i++)
		{
			if (worldData.xList[i] == lightPosX && worldData.yList[i] == lightPosY)
			{
				return i;
			}
		}
		return -99;
	}

	public void SaveTiles()
	{
		SaveTileData saveTileData = new SaveTileData();
		saveTileData.saveWorldDataWall = this.allWorldDataWall;
		saveTileData.saveWorldDataFloor = this.allWorldDataFloor;
		saveTileData.saveWorldDataObject = this.allWorldDataObject;
		saveTileData.saveWorldDataAgent = this.allWorldDataAgent;
		saveTileData.saveWorldDataItem = this.allWorldDataItem;
		saveTileData.saveWorldDataLight = this.allWorldDataLight;
		string persistentDataPath = Application.persistentDataPath;
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = File.Create(persistentDataPath + "/WorldData.dat");
		binaryFormatter.Serialize(fileStream, saveTileData);
		fileStream.Close();
		Debug.Log("SAVE: " + persistentDataPath + "/WorldData.dat");
	}

	public void LoadTiles()
	{
		string persistentDataPath = Application.persistentDataPath;
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = File.Open(persistentDataPath + "/WorldData.dat", FileMode.Open);
		SaveTileData saveTileData = (SaveTileData)binaryFormatter.Deserialize(fileStream);
		this.allWorldDataWall = saveTileData.saveWorldDataWall;
		this.allWorldDataFloor = saveTileData.saveWorldDataFloor;
		this.allWorldDataObject = saveTileData.saveWorldDataObject;
		this.allWorldDataAgent = saveTileData.saveWorldDataAgent;
		this.allWorldDataItem = saveTileData.saveWorldDataItem;
		this.allWorldDataLight = saveTileData.saveWorldDataLight;
		fileStream.Close();
		Debug.Log("LOAD: " + persistentDataPath + "/WorldData.dat");
	}

	private void TestSaveLoad()
	{
		for (int i = 0; i < 99999; i++)
		{
			WorldDataObject worldDataObject = new WorldDataObject();
			worldDataObject.intList[i] = global::UnityEngine.Random.Range(0, 100);
			for (int j = 0; j < 10; j++)
			{
				worldDataObject.xList.Add(4);
				worldDataObject.yList.Add(4);
				worldDataObject.stringList.Add("testString");
				worldDataObject.destroyedList.Add(true);
				worldDataObject.damageTotalList.Add(1);
			}
			string text = i + "," + i;
			this.allWorldDataObject[text] = worldDataObject;
		}
		base.StartCoroutine(this.TestSaveLoad2());
	}

	private IEnumerator TestSaveLoad2()
	{
		yield return null;
		yield break;
	}
}
