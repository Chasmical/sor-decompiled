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
				return;
			}
			worldDataWall.destroyedList[num3] = destroy;
			worldDataWall.wallTypeList[num3] = wallType;
		}
	}

	public void RemoveWall(WorldDataWall worldData, int elementNum)
	{
		worldData.xList.RemoveAt(elementNum);
		worldData.yList.RemoveAt(elementNum);
		worldData.destroyedList.RemoveAt(elementNum);
		worldData.wallTypeList.RemoveAt(elementNum);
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
				return;
			}
			worldDataFloor.destroyedList[num3] = destroy;
			worldDataFloor.floorTypeList[num3] = floorType;
		}
	}

	public void RemoveFloor(WorldDataFloor worldData, int elementNum)
	{
		worldData.xList.RemoveAt(elementNum);
		worldData.yList.RemoveAt(elementNum);
		worldData.destroyedList.RemoveAt(elementNum);
		worldData.floorTypeList.RemoveAt(elementNum);
	}

	public void UpdateTileObject(ObjectReal myObject)
	{
		if (this.gc.streamingWorld)
		{
			myObject.streamingModified = true;
			int num = (int)((myObject.originalPosReal.x + 0.01f) / 10.24f);
			int num2 = (int)((myObject.originalPosReal.y + 0.01f) / 10.24f);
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
			float num3 = myObject.originalSpawnerPos.x;
			float num4 = myObject.originalSpawnerPos.y;
			Debug.LogError(string.Concat(new object[]
			{
				"SAVE OBJECT: ",
				myObject,
				" - ",
				myObject.originalPosReal,
				" - ",
				myObject.originalSpawnerPos.x,
				",",
				myObject.originalSpawnerPos.y,
				" - ",
				worldChunkPos,
				",",
				worldChunkPos2,
				" - ",
				myObject.destroying.ToString(),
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
			Vector2 zero = Vector2.zero;
			if (myObject.playerAdded)
			{
				for (int i = 0; i < this.gc.streamingWorldController.tilemaps.Count; i++)
				{
					Vector2 worldChunkPos3 = this.gc.streamingWorldController.tilemaps[i].worldChunkPos;
					Vector2 vector = this.gc.streamingWorldController.tilemaps[i].chunk.transform.position;
					if (worldChunkPos3 == new Vector2((float)worldChunkPos, (float)worldChunkPos2))
					{
						Vector2 vector2 = new Vector2(myObject.originalPosReal.x - vector.x, myObject.originalPosReal.y - vector.y);
						num3 = vector2.x;
						num4 = vector2.y;
						break;
					}
				}
			}
			int num5 = -1;
			for (int j = 0; j < worldDataObject.xList.Count; j++)
			{
				if (num3 == worldDataObject.xList[j] && num4 == worldDataObject.yList[j])
				{
					num5 = j;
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
				worldDataObject.stringList.Add("");
				worldDataObject.stringList2.Add("");
				myObject.SaveWorldData(worldDataObject, worldDataObject.xList.Count - 1);
				return;
			}
			myObject.SaveWorldData(worldDataObject, num5);
		}
	}

	public void RemoveObject(WorldDataObject worldData, int elementNum)
	{
		worldData.xList.RemoveAt(elementNum);
		worldData.yList.RemoveAt(elementNum);
		worldData.objectNameList.RemoveAt(elementNum);
		worldData.destroyedList.RemoveAt(elementNum);
		worldData.disappearedList.RemoveAt(elementNum);
		worldData.functionalList.RemoveAt(elementNum);
		worldData.playerAddedList.RemoveAt(elementNum);
		worldData.damageTotalList.RemoveAt(elementNum);
		worldData.intList.RemoveAt(elementNum);
		worldData.intList2.RemoveAt(elementNum);
		worldData.boolList.RemoveAt(elementNum);
		worldData.boolList2.RemoveAt(elementNum);
		worldData.boolList3.RemoveAt(elementNum);
		worldData.boolList4.RemoveAt(elementNum);
		worldData.stringList.RemoveAt(elementNum);
		worldData.stringList2.RemoveAt(elementNum);
	}

	public void UpdateTileAgent(Agent myAgent)
	{
		if (this.gc.streamingWorld)
		{
			myAgent.streamingModified = true;
			int num = (int)((myAgent.originalPosReal.x + 0.01f) / 10.24f);
			int num2 = (int)((myAgent.originalPosReal.y + 0.01f) / 10.24f);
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
			float num3 = myAgent.originalSpawnerPos.x;
			float num4 = myAgent.originalSpawnerPos.y;
			Debug.LogError(string.Concat(new object[]
			{
				"SAVE AGENT: ",
				myAgent,
				" - ",
				myAgent.originalPosReal,
				" - ",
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
			Vector2 zero = Vector2.zero;
			if (myAgent.startingChunkWander != 0)
			{
				bool flag = false;
				for (int i = 0; i < this.gc.streamingWorldController.tilemaps.Count; i++)
				{
					Vector2 worldChunkPos3 = this.gc.streamingWorldController.tilemaps[i].worldChunkPos;
					Vector2 vector = this.gc.streamingWorldController.tilemaps[i].chunk.transform.position;
					if (worldChunkPos3 == new Vector2((float)worldChunkPos, (float)worldChunkPos2))
					{
						Vector2 vector2 = new Vector2(myAgent.originalPosReal.x - vector.x, myAgent.originalPosReal.y - vector.y);
						num3 = vector2.x;
						num4 = vector2.y;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					for (int j = 0; j < this.gc.streamingWorldController.removedTilemaps.Count; j++)
					{
						Vector2 worldChunkPos4 = this.gc.streamingWorldController.removedTilemaps[j].worldChunkPos;
						Vector2 vector3 = this.gc.streamingWorldController.removedTilemaps[j].chunk.transform.position;
						if (worldChunkPos4 == new Vector2((float)worldChunkPos, (float)worldChunkPos2))
						{
							Vector2 vector4 = new Vector2(myAgent.originalPosReal.x - vector3.x, myAgent.originalPosReal.y - vector3.y);
							num3 = vector4.x;
							num4 = vector4.y;
							break;
						}
					}
				}
				int num5 = 0;
				bool flag2;
				do
				{
					flag2 = false;
					for (int k = 0; k < worldDataAgent.xList.Count; k++)
					{
						if (num3 == worldDataAgent.xList[k])
						{
							for (int l = 0; l < worldDataAgent.yList.Count; l++)
							{
								if (num4 == worldDataAgent.yList[l])
								{
									flag2 = true;
									num3 += 0.01f;
									break;
								}
							}
						}
					}
					num5++;
				}
				while (flag2 && num5 < 50);
			}
			int num6 = -1;
			for (int m = 0; m < worldDataAgent.xList.Count; m++)
			{
				if (num3 == worldDataAgent.xList[m] && num4 == worldDataAgent.yList[m])
				{
					num6 = m;
					break;
				}
			}
			if (num6 == -1)
			{
				worldDataAgent.xList.Add(num3);
				worldDataAgent.yList.Add(num4);
				worldDataAgent.agentNameList.Add("");
				worldDataAgent.deadList.Add(false);
				worldDataAgent.disappearedList.Add(false);
				worldDataAgent.healthList.Add(0);
				worldDataAgent.wandererList.Add(false);
				worldDataAgent.angleList.Add(0);
				worldDataAgent.relsList.Add(new AgentRels());
				worldDataAgent.originalPosList.Add(Vector2.zero);
				worldDataAgent.newPosList.Add(Vector2.zero);
				myAgent.SaveWorldData(worldDataAgent, worldDataAgent.xList.Count - 1);
				return;
			}
			myAgent.SaveWorldData(worldDataAgent, num6);
		}
	}

	public void RemoveAgent(WorldDataAgent worldData, int elementNum)
	{
		worldData.xList.RemoveAt(elementNum);
		worldData.yList.RemoveAt(elementNum);
		worldData.agentNameList.RemoveAt(elementNum);
		worldData.deadList.RemoveAt(elementNum);
		worldData.disappearedList.RemoveAt(elementNum);
		worldData.healthList.RemoveAt(elementNum);
		worldData.wandererList.RemoveAt(elementNum);
		worldData.angleList.RemoveAt(elementNum);
		worldData.relsList.RemoveAt(elementNum);
		worldData.originalPosList.RemoveAt(elementNum);
		worldData.newPosList.RemoveAt(elementNum);
	}

	public void UpdateTileItem(Item myItem, bool destroying)
	{
		if (this.gc.streamingWorld)
		{
			int num = (int)((myItem.streamingSavePos.x + 0.01f) / 10.24f);
			int num2 = (int)((myItem.streamingSavePos.y + 0.01f) / 10.24f);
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
			Vector2 zero = Vector2.zero;
			bool flag = false;
			for (int i = 0; i < this.gc.streamingWorldController.tilemaps.Count; i++)
			{
				Vector2 worldChunkPos3 = this.gc.streamingWorldController.tilemaps[i].worldChunkPos;
				Vector2 vector = this.gc.streamingWorldController.tilemaps[i].chunk.transform.position;
				if (worldChunkPos3 == new Vector2((float)worldChunkPos, (float)worldChunkPos2))
				{
					chunk = this.gc.streamingWorldController.tilemaps[i].chunk;
					zero = new Vector2(myItem.streamingSavePos.x - vector.x, myItem.streamingSavePos.y - vector.y);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				for (int j = 0; j < this.gc.streamingWorldController.removedTilemaps.Count; j++)
				{
					Vector2 worldChunkPos4 = this.gc.streamingWorldController.removedTilemaps[j].worldChunkPos;
					Vector2 vector2 = this.gc.streamingWorldController.removedTilemaps[j].chunk.transform.position;
					if (worldChunkPos4 == new Vector2((float)worldChunkPos, (float)worldChunkPos2))
					{
						chunk = this.gc.streamingWorldController.removedTilemaps[j].chunk;
						zero = new Vector2(myItem.streamingSavePos.x - vector2.x, myItem.streamingSavePos.y - vector2.y);
						break;
					}
				}
			}
			if (chunk != null)
			{
				Debug.LogError(string.Concat(new object[]
				{
					"SAVE ITEM: ",
					myItem.streamingSavePos.x,
					",",
					myItem.streamingSavePos.y,
					" - ",
					worldChunkPos,
					",",
					worldChunkPos2,
					" - ",
					zero.x,
					",",
					zero.y
				}));
				float x = zero.x;
				float y = zero.y;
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
				for (int k = 0; k < worldDataItem.xList.Count; k++)
				{
					if (x == worldDataItem.xList[k] && y == worldDataItem.yList[k])
					{
						num3 = k;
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
						return;
					}
				}
				else
				{
					if (num3 == -1)
					{
						worldDataItem.xList.Add(x);
						worldDataItem.yList.Add(y);
						worldDataItem.itemNameList.Add(myItem.itemName);
						worldDataItem.itemCountList.Add(myItem.itemCount);
						return;
					}
					worldDataItem.itemNameList[num3] = myItem.itemName;
					worldDataItem.itemCountList[num3] = myItem.itemCount;
				}
			}
		}
	}

	public void RemoveObject(WorldDataItem worldData, int elementNum)
	{
		worldData.xList.RemoveAt(elementNum);
		worldData.yList.RemoveAt(elementNum);
		worldData.itemNameList.RemoveAt(elementNum);
		worldData.itemCountList.RemoveAt(elementNum);
	}

	public void UpdateTileLight(float lightTileRealPosX, float lightTileRealPosY, int tileDataPosX, int tileDataPosY, bool destroy)
	{
		if (this.gc.streamingWorld)
		{
			int num = (int)((lightTileRealPosX + 0.01f) / 10.24f);
			int num2 = (int)((lightTileRealPosY + 0.01f) / 10.24f);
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
				return;
			}
			worldDataLight.destroyedList[num3] = destroy;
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

	public int GetObjectElementInWorldDataObject(WorldDataObject worldData, float objectPosX, float objectPosY)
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

	public int GetObjectElementInWorldDataAgent(WorldDataAgent worldData, float agentPosX, float agentPosY)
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

	public int GetObjectElementInWorldDataItem(WorldDataItem worldData, float itemPosX, float itemPosY)
	{
		for (int i = 0; i < worldData.xList.Count; i++)
		{
			if (worldData.xList[i] == itemPosX && worldData.yList[i] == itemPosY)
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
				worldDataObject.xList.Add(4f);
				worldDataObject.yList.Add(4f);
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
