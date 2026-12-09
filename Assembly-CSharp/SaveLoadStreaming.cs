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

	public Dictionary<string, WorldDataAgent> allWorldDataAgentSave = new Dictionary<string, WorldDataAgent>();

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
			Vector2 chunkWorldDataPos = this.GetChunkWorldDataPos(new Vector2(wallTileRealPosX, wallTileRealPosY));
			int num = (int)chunkWorldDataPos.x;
			int num2 = (int)chunkWorldDataPos.y;
			string text = num.ToString() + "," + num2.ToString();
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
			Vector2 chunkWorldDataPos = this.GetChunkWorldDataPos(new Vector2(floorTileRealPosX, floorTileRealPosY));
			int num = (int)chunkWorldDataPos.x;
			int num2 = (int)chunkWorldDataPos.y;
			string text = num.ToString() + "," + num2.ToString();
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
			Vector2 chunkWorldDataPos = this.GetChunkWorldDataPos(myObject.originalPosReal);
			int num = (int)chunkWorldDataPos.x;
			int num2 = (int)chunkWorldDataPos.y;
			float num3 = myObject.originalSpawnerPos.x;
			float num4 = myObject.originalSpawnerPos.y;
			string[] array = new string[16];
			array[0] = "SAVE OBJECT: ";
			array[1] = ((myObject != null) ? myObject.ToString() : null);
			array[2] = " - ";
			int num5 = 3;
			Vector2 originalPosReal = myObject.originalPosReal;
			array[num5] = originalPosReal.ToString();
			array[4] = " - ";
			array[5] = myObject.originalSpawnerPos.x.ToString();
			array[6] = ",";
			array[7] = myObject.originalSpawnerPos.y.ToString();
			array[8] = " - ";
			array[9] = num.ToString();
			array[10] = ",";
			array[11] = num2.ToString();
			array[12] = " - ";
			array[13] = myObject.destroying.ToString();
			array[14] = " - ";
			array[15] = myObject.damageTotal.ToString();
			Debug.Log(string.Concat(array));
			string text = num.ToString() + "," + num2.ToString();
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
					Vector2 worldChunkPos = this.gc.streamingWorldController.tilemaps[i].worldChunkPos;
					Vector2 vector = this.gc.streamingWorldController.tilemaps[i].chunk.transform.position;
					if (worldChunkPos == new Vector2((float)num, (float)num2))
					{
						Vector2 vector2 = new Vector2(myObject.originalPosReal.x - vector.x, myObject.originalPosReal.y - vector.y);
						num3 = vector2.x;
						num4 = vector2.y;
						break;
					}
				}
			}
			int num6 = -1;
			for (int j = 0; j < worldDataObject.xList.Count; j++)
			{
				if (num3 == worldDataObject.xList[j] && num4 == worldDataObject.yList[j])
				{
					num6 = j;
					break;
				}
			}
			if (num6 == -1)
			{
				worldDataObject.xList.Add(num3);
				worldDataObject.yList.Add(num4);
				worldDataObject.objectNameList.Add(myObject.objectName);
				worldDataObject.destroyedList.Add(myObject.destroying);
				worldDataObject.disappearedList.Add(myObject.notInOriginalLocation);
				worldDataObject.functionalList.Add(myObject.functional);
				worldDataObject.playerAddedList.Add(myObject.playerAdded);
				worldDataObject.damageTotalList.Add((int)myObject.damageTotal);
				worldDataObject.streamingChunkObjectIDList.Add(0);
				for (int k = 0; k < 3; k++)
				{
					if (worldDataObject.invItemList[k] == null)
					{
						worldDataObject.invItemList[k] = new List<string>();
					}
					if (worldDataObject.invItemCountList[k] == null)
					{
						worldDataObject.invItemCountList[k] = new List<int>();
					}
					worldDataObject.invItemList[k].Add("");
					worldDataObject.invItemCountList[k].Add(0);
				}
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
			myObject.SaveWorldData(worldDataObject, num6);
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
		worldData.streamingChunkObjectIDList.RemoveAt(elementNum);
		for (int i = 0; i < 3; i++)
		{
			worldData.invItemList[i].RemoveAt(elementNum);
			worldData.invItemCountList[i].RemoveAt(elementNum);
		}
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
			if (!myAgent.fakeStreaming)
			{
				if (this.gc.loadLevel.quittingToMainMenu && myAgent.startingChunkWander != 0 && !myAgent.dead && !myAgent.hasEmployer && (myAgent.startingChunkWander == 0 || !myAgent.spawnedInChunk))
				{
					myAgent.originalPosReal = myAgent.startingPosition;
				}
				else if (myAgent.dead || (myAgent.startingChunkWander != 0 && myAgent.spawnedInChunk))
				{
					myAgent.originalPosReal = myAgent.tr.position;
					this.UpdateTileAgent(new Agent
					{
						fakeStreaming = true,
						originalPosReal = myAgent.startingPosition,
						originalSpawnerPos = myAgent.originalSpawnerPos,
						startingChunkWander = myAgent.startingChunkWander,
						streamingChunkObjectID = myAgent.streamingChunkObjectID
					});
					if (myAgent.startingChunkWander == 0)
					{
						myAgent.startingChunkWander = myAgent.startingChunk;
					}
				}
			}
			Vector2 chunkWorldDataPos = this.GetChunkWorldDataPos(myAgent.originalPosReal);
			int num = (int)chunkWorldDataPos.x;
			int num2 = (int)chunkWorldDataPos.y;
			float num3 = myAgent.originalSpawnerPos.x;
			float num4 = myAgent.originalSpawnerPos.y;
			string[] array = new string[12];
			array[0] = "SAVE AGENT: ";
			array[1] = ((myAgent != null) ? myAgent.ToString() : null);
			array[2] = " - ";
			int num5 = 3;
			Vector2 originalPosReal = myAgent.originalPosReal;
			array[num5] = originalPosReal.ToString();
			array[4] = " - ";
			array[5] = myAgent.originalSpawnerPos.x.ToString();
			array[6] = ",";
			array[7] = myAgent.originalSpawnerPos.y.ToString();
			array[8] = " - ";
			array[9] = num.ToString();
			array[10] = ",";
			array[11] = num2.ToString();
			Debug.Log(string.Concat(array));
			string text = num.ToString() + "," + num2.ToString();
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
					Vector2 worldChunkPos = this.gc.streamingWorldController.tilemaps[i].worldChunkPos;
					Vector2 vector = this.gc.streamingWorldController.tilemaps[i].chunk.transform.position;
					if (worldChunkPos == new Vector2((float)num, (float)num2))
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
						Vector2 worldChunkPos2 = this.gc.streamingWorldController.removedTilemaps[j].worldChunkPos;
						Vector2 vector3 = this.gc.streamingWorldController.removedTilemaps[j].chunk.transform.position;
						if (worldChunkPos2 == new Vector2((float)num, (float)num2))
						{
							Vector2 vector4 = new Vector2(myAgent.originalPosReal.x - vector3.x, myAgent.originalPosReal.y - vector3.y);
							num3 = vector4.x;
							num4 = vector4.y;
							break;
						}
					}
				}
				int num6 = 0;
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
					num6++;
				}
				while (flag2 && num6 < 50);
			}
			int num7 = -1;
			for (int m = 0; m < worldDataAgent.xList.Count; m++)
			{
				if (num3 == worldDataAgent.xList[m] && num4 == worldDataAgent.yList[m])
				{
					num7 = m;
					break;
				}
			}
			if (num7 == -1)
			{
				worldDataAgent.xList.Add(num3);
				worldDataAgent.yList.Add(num4);
				worldDataAgent.saveToFile.Add(false);
				worldDataAgent.agentNameList.Add("");
				worldDataAgent.deadList.Add(false);
				worldDataAgent.disappearedList.Add(false);
				worldDataAgent.healthList.Add(0);
				worldDataAgent.wandererList.Add(false);
				worldDataAgent.angleList.Add(0);
				worldDataAgent.streamingChunkObjectIDList.Add(0);
				for (int n = 0; n < 5; n++)
				{
					if (worldDataAgent.invItemList[n] == null)
					{
						worldDataAgent.invItemList[n] = new List<string>();
					}
					if (worldDataAgent.invItemCountList[n] == null)
					{
						worldDataAgent.invItemCountList[n] = new List<int>();
					}
					worldDataAgent.invItemList[n].Add("");
					worldDataAgent.invItemCountList[n].Add(0);
				}
				worldDataAgent.relsList.Add(new AgentRels());
				worldDataAgent.originalPosListX.Add(0f);
				worldDataAgent.originalPosListY.Add(0f);
				worldDataAgent.newPosListX.Add(0f);
				worldDataAgent.newPosListY.Add(0f);
				if (myAgent.fakeStreaming)
				{
					worldDataAgent.saveToFile[worldDataAgent.xList.Count - 1] = true;
					worldDataAgent.wandererList[worldDataAgent.xList.Count - 1] = true;
					worldDataAgent.streamingChunkObjectIDList[worldDataAgent.xList.Count - 1] = myAgent.streamingChunkObjectID;
				}
				else
				{
					myAgent.SaveWorldData(worldDataAgent, worldDataAgent.xList.Count - 1);
				}
			}
			else if (myAgent.fakeStreaming)
			{
				worldDataAgent.saveToFile[worldDataAgent.xList.Count - 1] = true;
				worldDataAgent.wandererList[worldDataAgent.xList.Count - 1] = true;
				worldDataAgent.streamingChunkObjectIDList[worldDataAgent.xList.Count - 1] = myAgent.streamingChunkObjectID;
			}
			else
			{
				myAgent.SaveWorldData(worldDataAgent, num7);
			}
			if (worldDataAgent.saveToFile[worldDataAgent.xList.Count - 1])
			{
				Debug.LogError(string.Concat(new string[]
				{
					"SAVE AGENT TO FILE: ",
					(myAgent != null) ? myAgent.ToString() : null,
					" - ",
					num.ToString(),
					",",
					num2.ToString(),
					" - ",
					num3.ToString(),
					",",
					num4.ToString()
				}));
				this.allWorldDataAgentSave[text] = worldDataAgent;
			}
		}
	}

	public void RemoveAgent(WorldDataAgent worldData, int elementNum)
	{
		worldData.xList.RemoveAt(elementNum);
		worldData.yList.RemoveAt(elementNum);
		worldData.saveToFile.RemoveAt(elementNum);
		worldData.agentNameList.RemoveAt(elementNum);
		worldData.deadList.RemoveAt(elementNum);
		worldData.disappearedList.RemoveAt(elementNum);
		worldData.healthList.RemoveAt(elementNum);
		worldData.wandererList.RemoveAt(elementNum);
		worldData.angleList.RemoveAt(elementNum);
		worldData.streamingChunkObjectIDList.RemoveAt(elementNum);
		for (int i = 0; i < 5; i++)
		{
			worldData.invItemList[i].RemoveAt(elementNum);
			worldData.invItemCountList[i].RemoveAt(elementNum);
		}
		worldData.relsList.RemoveAt(elementNum);
		worldData.originalPosListX.RemoveAt(elementNum);
		worldData.originalPosListY.RemoveAt(elementNum);
		worldData.newPosListX.RemoveAt(elementNum);
		worldData.newPosListY.RemoveAt(elementNum);
	}

	public void UpdateTileItem(Item myItem, bool destroying)
	{
		if (this.gc.streamingWorld)
		{
			Vector2 chunkWorldDataPos = this.GetChunkWorldDataPos(myItem.streamingSavePos);
			int num = (int)chunkWorldDataPos.x;
			int num2 = (int)chunkWorldDataPos.y;
			Chunk chunk = null;
			Vector2 zero = Vector2.zero;
			bool flag = false;
			for (int i = 0; i < this.gc.streamingWorldController.tilemaps.Count; i++)
			{
				Vector2 worldChunkPos = this.gc.streamingWorldController.tilemaps[i].worldChunkPos;
				Vector2 vector = this.gc.streamingWorldController.tilemaps[i].chunk.transform.position;
				if (worldChunkPos == new Vector2((float)num, (float)num2))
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
					Vector2 worldChunkPos2 = this.gc.streamingWorldController.removedTilemaps[j].worldChunkPos;
					Vector2 vector2 = this.gc.streamingWorldController.removedTilemaps[j].chunk.transform.position;
					if (worldChunkPos2 == new Vector2((float)num, (float)num2))
					{
						chunk = this.gc.streamingWorldController.removedTilemaps[j].chunk;
						zero = new Vector2(myItem.streamingSavePos.x - vector2.x, myItem.streamingSavePos.y - vector2.y);
						break;
					}
				}
			}
			if (chunk != null)
			{
				Debug.Log(string.Concat(new string[]
				{
					"SAVE ITEM: ",
					myItem.streamingSavePos.x.ToString(),
					",",
					myItem.streamingSavePos.y.ToString(),
					" - ",
					num.ToString(),
					",",
					num2.ToString(),
					" - ",
					zero.x.ToString(),
					",",
					zero.y.ToString()
				}));
				float x = zero.x;
				float y = zero.y;
				string text = num.ToString() + "," + num2.ToString();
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
						worldDataItem.streamingChunkObjectIDList.RemoveAt(num3);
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
						worldDataItem.streamingChunkObjectIDList.Add(myItem.streamingChunkObjectID);
						return;
					}
					worldDataItem.itemNameList[num3] = myItem.itemName;
					worldDataItem.itemCountList[num3] = myItem.itemCount;
					worldDataItem.streamingChunkObjectIDList[num3] = myItem.streamingChunkObjectID;
				}
			}
		}
	}

	public void RemoveItem(WorldDataItem worldData, int elementNum)
	{
		worldData.xList.RemoveAt(elementNum);
		worldData.yList.RemoveAt(elementNum);
		worldData.itemNameList.RemoveAt(elementNum);
		worldData.itemCountList.RemoveAt(elementNum);
		worldData.streamingChunkObjectIDList.RemoveAt(elementNum);
	}

	public void UpdateTileLight(float lightTileRealPosX, float lightTileRealPosY, int tileDataPosX, int tileDataPosY, bool destroy)
	{
		if (this.gc.streamingWorld)
		{
			Vector2 chunkWorldDataPos = this.GetChunkWorldDataPos(new Vector2(lightTileRealPosX, lightTileRealPosY));
			int num = (int)chunkWorldDataPos.x;
			int num2 = (int)chunkWorldDataPos.y;
			string text = num.ToString() + "," + num2.ToString();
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

	public Vector2 GetChunkWorldDataPos(Vector2 myPos)
	{
		float num = 0f;
		int num2 = (int)((myPos.x - num + 0.01f) / 10.24f);
		int num3 = (int)((myPos.y - num + 0.01f) / 10.24f);
		if (myPos.x - num < 0f)
		{
			num2--;
		}
		if (myPos.y - num < 0f)
		{
			num3--;
		}
		float worldChunkPos = (float)this.gc.streamingWorldController.GetWorldChunkPos(num2);
		int worldChunkPos2 = this.gc.streamingWorldController.GetWorldChunkPos(num3);
		return new Vector2(worldChunkPos, (float)worldChunkPos2);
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

	public void UpdateCurrentAgentsObjects()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (!agent.objectAgent && agent.isPlayer == 0)
			{
				agent.CheckSaveWorldData();
			}
		}
		for (int j = 0; j < this.gc.objectRealListWithDestroyed.Count; j++)
		{
			this.gc.objectRealListWithDestroyed[j].CheckSaveWorldData();
		}
	}

	public void SaveTiles()
	{
		SaveTileData saveTileData = new SaveTileData();
		saveTileData.saveWorldDataWall = this.allWorldDataWall;
		saveTileData.saveWorldDataFloor = this.allWorldDataFloor;
		saveTileData.saveWorldDataObject = this.allWorldDataObject;
		saveTileData.saveWorldDataAgent = this.allWorldDataAgentSave;
		saveTileData.saveWorldDataItem = this.allWorldDataItem;
		saveTileData.saveWorldDataLight = this.allWorldDataLight;
		saveTileData.streamingChunkObjectIDScattered = this.gc.streamingWorldController.streamingChunkObjectIDScattered;
		for (int i = 0; i < this.gc.quests.mainQuestList.Count; i++)
		{
			saveTileData.questLights.Add(this.gc.quests.ConvertToQuestLight(this.gc.quests.mainQuestList[i]));
		}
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
		this.allWorldDataAgentSave = saveTileData.saveWorldDataAgent;
		this.allWorldDataItem = saveTileData.saveWorldDataItem;
		this.allWorldDataLight = saveTileData.saveWorldDataLight;
		this.gc.streamingWorldController.streamingChunkObjectIDScattered = saveTileData.streamingChunkObjectIDScattered;
		for (int i = 0; i < saveTileData.questLights.Count; i++)
		{
			this.gc.quests.mainQuestListLight.Add(saveTileData.questLights[i]);
		}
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
			string text = i.ToString() + "," + i.ToString();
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
