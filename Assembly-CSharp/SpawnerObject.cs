using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class SpawnerObject : Spawner
{
	public string direction;

	protected override void Awake()
	{
		base.Awake();
		this.spawnerType = "Object";
		if (!this.gc.serverPlayer && !this.gc.clientControlling)
		{
			this.spawned = true;
			this.gc.loadLevel.spawners.Remove(base.gameObject);
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public override void spawn(string objectRealName)
	{
		if (this.gc.tileInfo.GetTileData(base.transform.position).tracks)
		{
			this.spawned = true;
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Chunk chunk = base.transform.parent.GetComponent<Chunk>();
		if (chunk == null)
		{
			chunk = base.transform.parent.transform.parent.GetComponent<Chunk>();
		}
		if (this.gc.levelTheme == 1 && objectRealName == "Generator" && (chunk.description == "Hideout" || chunk.description == "Factory"))
		{
			bool flag = true;
			using (List<ObjectReal>.Enumerator enumerator = this.gc.objectRealList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.objectName == "Generator2")
					{
						flag = false;
					}
				}
			}
			if (flag)
			{
				objectRealName = "Generator2";
			}
		}
		bool flag2 = false;
		if (objectRealName == "SwitchBasic")
		{
			if (this.gc.levelTheme == 2 && (chunk.description == "Hideout" || chunk.description == "Factory"))
			{
				objectRealName = "SlimeBarrel";
				flag2 = true;
			}
			else if (this.gc.levelTheme == 3 && (chunk.description == "Hideout" || chunk.description == "Factory"))
			{
				objectRealName = "ExplodingBarrel";
				flag2 = true;
			}
		}
		int num = 0;
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			if (this.gc.objectRealList[i].objectName == objectRealName)
			{
				num++;
			}
		}
		this.objectRealPrefab = this.gr.objectPrefabDic[objectRealName];
		if (num < this.objectRealPrefab.GetComponent<ObjectReal>().maxCount)
		{
			Vector3 vector = new Vector3(base.transform.position.x, base.transform.position.y, -0.7f);
			GameObject gameObject = null;
			if (this.gc.objectPools)
			{
				gameObject = this.gc.poolsScene.SpawnObjectReal(objectRealName, this.objectRealPrefab, vector);
			}
			else
			{
				gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.objectRealPrefab, vector, Quaternion.Euler(0f, 0f, 0f));
			}
			ObjectReal component = gameObject.GetComponent<ObjectReal>();
			gameObject.name = objectRealName + " (" + component.UID.ToString() + ")";
			component.objectName = objectRealName;
			component.scenarioChoice = this.scenarioChoice;
			component.wasSwitch = flag2;
			string text = "Yes";
			if (component.dontSpawn)
			{
				text = "No";
			}
			if (component.spawnChanceSpecial)
			{
				int num2 = this.gc.FindScenarioDifficulty(component);
				text = this.rnd.RandomSelect(component.objectName + "SpawnChance" + num2.ToString(), "Others");
			}
			if ((objectRealName == "Generator" || objectRealName == "Generator2") && num >= 4)
			{
				text = "No";
			}
			if (component.destroyIfBetweenWalls)
			{
				int num3 = 0;
				int num4 = 0;
				this.gc.tileInfo.tilemapWalls.GetTileAtPosition(new Vector2(component.transform.position.x, component.transform.position.y), out num3, out num4);
				if (num3 > 157 || num4 > 157)
				{
					ObjectReal objectReal = component;
					string text2 = ((objectReal != null) ? objectReal.ToString() : null);
					string text3 = " out of bounds in ";
					Chunk chunk2 = chunk;
					Debug.LogError(text2 + text3 + ((chunk2 != null) ? chunk2.ToString() : null));
					this.spawned = true;
					global::UnityEngine.Object.Destroy(base.gameObject);
					component.DestroyMe();
					return;
				}
				if (this.gc.tileInfo.DestroyIfBetweenWalls(component.transform.position))
				{
					text = "No";
				}
			}
			if (text == "No")
			{
				this.gc.playfieldObjectDic.Remove(component.UID);
				this.gc.objectRealList.Remove(component);
				this.gc.objectRealListActive.Remove(component);
				this.gc.objectRealListAnimator.Remove(component);
				this.gc.objectRealListAnimatedSprite.Remove(component);
				this.gc.objectRealListUpdate.Remove(component);
				this.gc.objectRealListWithDestroyed.Remove(component);
				this.gc.quests.RemoveObjectFromQuestLists(component);
				this.gc.quests.bigQuestObjectList.Remove(component);
				component.graphUpdateScene.Apply();
				if (this.gc.objectPools)
				{
					gameObject.SetActive(false);
				}
				else
				{
					global::UnityEngine.Object.Destroy(gameObject);
				}
			}
			else if (text == "Yes")
			{
				if (this.ownerID != 0 && this.ownedByID == 0)
				{
					component.owner = this.ownerID;
				}
				else
				{
					component.owner = this.ownedByID;
				}
				if (this.gc.levelShape == 2)
				{
					component.owner = 1;
				}
				component.startingChunk = this.startingChunk;
				component.startingChunkReal = chunk;
				if (chunk != null)
				{
					component.hasStartingChunkReal = true;
				}
				component.startingChunkRealDescription = chunk.description;
				component.startingSector = chunk.sector;
				component.chunkFunctionType = chunk.functionType;
				component.startingPosition = base.transform.position;
				component.transform.SetParent(this.gc.objectRealsNest.transform);
				component.extraVar = this.extraVar;
				try
				{
					component.extraVarString = this.extraVarString;
					component.extraVarString2 = this.extraVarString2;
					component.extraVarString3 = this.extraVarString3;
					component.extraVarString4 = this.extraVarString4;
				}
				catch
				{
				}
				component.important = this.important;
				if (!component.movingObject)
				{
					component.gameObject.isStatic = true;
				}
				component.AdjustZ();
				string text4 = "N";
				if (this.direction == "" && (component.objectName == "Door" || component.objectName == "Window"))
				{
					string text5 = "Direction Missing for ";
					ObjectReal objectReal2 = component;
					string text6 = ((objectReal2 != null) ? objectReal2.ToString() : null);
					string text7 = " in ";
					Chunk chunk3 = chunk;
					Debug.LogError(text5 + text6 + text7 + ((chunk3 != null) ? chunk3.ToString() : null));
				}
				else if (this.direction == "" && component.faceAwayFromWalls)
				{
					this.skipRotations = true;
					int num5;
					int num6;
					this.tilemapWalls.GetTileAtPosition(new Vector2(base.transform.position.x, base.transform.position.y), out num5, out num6);
					if (this.tileInfo.tileArray[num5, num6 + 1].wallMaterial != wallMaterialType.None)
					{
						this.direction = "S";
					}
					else if (this.tileInfo.tileArray[num5, num6 - 1].wallMaterial != wallMaterialType.None)
					{
						this.direction = "N";
					}
					else if (this.tileInfo.tileArray[num5 - 1, num6].wallMaterial != wallMaterialType.None)
					{
						this.direction = "E";
					}
					else if (this.tileInfo.tileArray[num5 + 1, num6].wallMaterial != wallMaterialType.None)
					{
						this.direction = "W";
					}
				}
				else if (this.direction == "" && component.faceAwayFromWallsFlipEW)
				{
					this.skipRotations = true;
					int num7;
					int num8;
					this.tilemapWalls.GetTileAtPosition(new Vector2(base.transform.position.x, base.transform.position.y), out num7, out num8);
					if (this.tileInfo.tileArray[num7 - 1, num8].wallMaterial != wallMaterialType.None)
					{
						this.direction = "E";
					}
					else if (this.tileInfo.tileArray[num7 + 1, num8].wallMaterial != wallMaterialType.None)
					{
						this.direction = "W";
						component.transform.localScale = new Vector3(-component.transform.localScale.x, component.transform.localScale.y, component.transform.localScale.z);
					}
					else if (global::UnityEngine.Random.Range(0, 2) == 0)
					{
						this.direction = "E";
					}
					else
					{
						this.direction = "W";
						component.transform.localScale = new Vector3(-component.transform.localScale.x, component.transform.localScale.y, component.transform.localScale.z);
					}
				}
				else if (this.direction == "")
				{
					this.skipRotations = true;
				}
				string colliderSize = this.direction;
				if (colliderSize != null)
				{
					if (colliderSize == "N")
					{
						text4 = "N";
						goto IL_09CB;
					}
					if (colliderSize == "S")
					{
						text4 = "S";
						goto IL_09CB;
					}
					if (colliderSize == "E")
					{
						text4 = "E";
						goto IL_09CB;
					}
					if (colliderSize == "W")
					{
						text4 = "W";
						goto IL_09CB;
					}
				}
				text4 = "S";
				IL_09CB:
				if (chunk.chunkDirX == "Reverse" && !this.skipRotations && text4 != null)
				{
					if (!(text4 == "N"))
					{
						if (!(text4 == "S"))
						{
							if (!(text4 == "E"))
							{
								if (text4 == "W")
								{
									text4 = "E";
								}
							}
							else
							{
								text4 = "W";
							}
						}
						else
						{
							text4 = "S";
						}
					}
					else
					{
						text4 = "N";
					}
				}
				if (chunk.chunkDirY == "Reverse" && !this.skipRotations && text4 != null)
				{
					if (!(text4 == "N"))
					{
						if (!(text4 == "S"))
						{
							if (!(text4 == "E"))
							{
								if (text4 == "W")
								{
									text4 = "W";
								}
							}
							else
							{
								text4 = "E";
							}
						}
						else
						{
							text4 = "N";
						}
					}
					else
					{
						text4 = "S";
					}
				}
				if (chunk.chunkRotate == 1 && !this.skipRotations && text4 != null)
				{
					if (!(text4 == "N"))
					{
						if (!(text4 == "S"))
						{
							if (!(text4 == "E"))
							{
								if (text4 == "W")
								{
									text4 = "S";
								}
							}
							else
							{
								text4 = "N";
							}
						}
						else
						{
							text4 = "E";
						}
					}
					else
					{
						text4 = "W";
					}
				}
				if (this.direction != "" && !this.skipRotations && !component.fourDirection && text4 == "W")
				{
					component.transform.localScale = new Vector3(-component.transform.localScale.x, component.transform.localScale.y, component.transform.localScale.z);
				}
				BoxCollider2D boxCollider2D = component.GetComponent<BoxCollider2D>();
				try
				{
					if (boxCollider2D == null)
					{
						boxCollider2D = component.transform.Find("ObjectColliderChild").GetComponent<BoxCollider2D>();
					}
				}
				catch
				{
				}
				try
				{
					BoxCollider2D component2 = component.transform.GetChild(0).GetComponent<BoxCollider2D>();
					colliderSize = component.colliderSize;
					if (colliderSize != null)
					{
						if (colliderSize == "Wide")
						{
							if (boxCollider2D != null)
							{
								boxCollider2D.size = new Vector2(0.64f, 0.24f);
								boxCollider2D.offset = new Vector2(0f, 0.04f);
							}
							component2.size = new Vector2(0.56f, 0.64f);
							component2.offset = new Vector2(0f, 0f);
							goto IL_0E4C;
						}
						if (colliderSize == "Long")
						{
							if (boxCollider2D != null)
							{
								boxCollider2D.size = new Vector2(0.4f, 0.28f);
								boxCollider2D.offset = new Vector2(0f, -0.18f);
							}
							component2.size = new Vector2(0.56f, 1f);
							component2.offset = new Vector2(0f, -0.08f);
							goto IL_0E4C;
						}
						if (colliderSize == "Huge")
						{
							if (boxCollider2D != null)
							{
								boxCollider2D.size = new Vector2(1.04f, 0.68f);
								boxCollider2D.offset = new Vector2(0f, 0.02f);
							}
							component2.size = new Vector2(1.12f, 1.12f);
							component2.offset = new Vector2(0f, 0f);
							Vector3 vector2 = new Vector3(component.transform.position.x, component.transform.position.y, -2f + (component.transform.position.y + 0.4f) * 100f / 100000f);
							component.transform.position = vector2;
							component.transform.GetChild(0).transform.localPosition = new Vector3(0f, 0f, -1E-06f);
							goto IL_0E4C;
						}
					}
					if (boxCollider2D != null)
					{
						boxCollider2D.size = new Vector2(0.4f, 0.28f);
						boxCollider2D.offset = new Vector2(0f, 0.06f);
					}
					component2.size = new Vector2(0.56f, 0.56f);
					component2.offset = new Vector2(0f, 0f);
					IL_0E4C:;
				}
				catch
				{
				}
				if (component.attachedToWall)
				{
					TileData tileData = this.gc.tileInfo.GetTileData(component.tr.position);
					this.gc.tileInfo.tileArray[tileData.posX, tileData.posY].isNearAttachedObject = true;
					if (text4 == "W")
					{
						this.gc.tileInfo.tileArray[tileData.posX + 1, tileData.posY].isNearAttachedObject = true;
						this.gc.tileInfo.tileArray[tileData.posX + 2, tileData.posY].isNearAttachedObject = true;
					}
					else if (text4 == "E")
					{
						this.gc.tileInfo.tileArray[tileData.posX - 1, tileData.posY].isNearAttachedObject = true;
						this.gc.tileInfo.tileArray[tileData.posX - 2, tileData.posY].isNearAttachedObject = true;
					}
					else if (text4 == "S")
					{
						this.gc.tileInfo.tileArray[tileData.posX, tileData.posY + 1].isNearAttachedObject = true;
						this.gc.tileInfo.tileArray[tileData.posX, tileData.posY + 2].isNearAttachedObject = true;
					}
					else if (text4 == "N")
					{
						this.gc.tileInfo.tileArray[tileData.posX, tileData.posY - 1].isNearAttachedObject = true;
						this.gc.tileInfo.tileArray[tileData.posX, tileData.posY - 2].isNearAttachedObject = true;
					}
				}
				if (component.shiftTowardWalls)
				{
					component.ShiftTowardWalls();
				}
				else if (component.shiftTowardWallsExclusive)
				{
					component.ShiftTowardWallsExclusive(text4);
				}
				else if (component.objectName != "Door" && component.objectName != "Window" && component.objectName != "DoorHelper" && component.objectName != "DoorHelper2" && component.objectName != "WindowHelper" && component.objectName != "Counter" && component.objectName != "Bars")
				{
					component.shiftAmountS = -0.16f;
					int num9;
					int num10;
					this.tilemapWalls.GetTileAtPosition(new Vector2(base.transform.position.x, base.transform.position.y), out num9, out num10);
					if (this.tileInfo.tileArray[num9, num10 - 1].wallMaterial != wallMaterialType.None)
					{
						component.transform.position = new Vector3(component.transform.position.x, component.transform.position.y - component.shiftAmountS, component.transform.position.z);
					}
				}
				if (component.fourDirection)
				{
					BoxCollider2D component3 = component.transform.GetChild(0).GetComponent<BoxCollider2D>();
					if (text4 == "E")
					{
						component.ChangeSprite(component.objectName + "E");
						component.startingObjectSprite = component.objectName + "E";
						if (boxCollider2D != null)
						{
							boxCollider2D.size = new Vector2(0.32f, 0.28f);
							boxCollider2D.offset = new Vector2(-0f, 0.06f);
						}
						component3.size = new Vector2(0.4f, 0.56f);
						component3.offset = new Vector2(0f, 0f);
					}
					else if (text4 == "W")
					{
						component.ChangeSprite(component.objectName + "W");
						component.startingObjectSprite = component.objectName + "W";
						if (boxCollider2D != null)
						{
							boxCollider2D.size = new Vector2(0.32f, 0.28f);
							boxCollider2D.offset = new Vector2(0f, 0.06f);
						}
						component3.size = new Vector2(0.4f, 0.56f);
						component3.offset = new Vector2(0f, 0f);
					}
					else if (text4 == "N")
					{
						component.ChangeSprite(component.objectName + "N");
						component.startingObjectSprite = component.objectName + "N";
					}
					else if (text4 == "S")
					{
						component.ChangeSprite(component.objectName);
						component.startingObjectSprite = component.objectName;
					}
				}
				Vector3 zero = Vector3.zero;
				Vector3 zero2 = Vector3.zero;
				if ((component.objectName == "Door" || component.objectName == "Window") && text4 != null)
				{
					if (!(text4 == "N"))
					{
						if (!(text4 == "S"))
						{
							if (!(text4 == "E"))
							{
								if (text4 == "W")
								{
									zero = new Vector3(base.transform.position.x - 0.64f, base.transform.position.y, component.transform.position.z);
									zero2 = new Vector3(base.transform.position.x - 0.14f, base.transform.position.y, component.transform.position.z);
								}
							}
							else
							{
								zero = new Vector3(base.transform.position.x + 0.64f, base.transform.position.y, component.transform.position.z);
								zero2 = new Vector3(base.transform.position.x + 0.14f, base.transform.position.y, component.transform.position.z);
							}
						}
						else
						{
							zero = new Vector3(base.transform.position.x, base.transform.position.y - 0.64f, component.transform.position.z);
							zero2 = new Vector3(base.transform.position.x, base.transform.position.y + 0f, component.transform.position.z);
						}
					}
					else
					{
						zero = new Vector3(base.transform.position.x, base.transform.position.y + 0.64f, component.transform.position.z);
						zero2 = new Vector3(base.transform.position.x, base.transform.position.y + 0.26f, component.transform.position.z);
					}
				}
				component.direction = text4;
				if (component.objectName == "Door")
				{
					((Door)component).SpawnActions(zero, zero2, this.ownedByID, this.startingChunk, text4, this.extraVar, boxCollider2D, this.tilemapWalls);
				}
				if (component.objectName == "Window")
				{
					((Window)component).SpawnActions(zero, zero2, this.ownedByID, this.startingChunk, text4, this.extraVar, boxCollider2D, this.tilemapWalls);
				}
				if (component.spr != null && component.objectName != "Door" && component.objectName != "Window" && (int)(component.spr.GetBounds().size.y * 100f) == 79)
				{
					component.tr.position = new Vector3(component.tr.position.x, component.tr.position.y + 0.08f, component.tr.position.z);
					boxCollider2D.offset = new Vector2(boxCollider2D.offset.x, boxCollider2D.offset.y - 0.08f);
				}
				if (component.blocksView)
				{
					component.gameObject.layer = 8;
				}
				if (this.gc.multiplayerMode)
				{
					if (boxCollider2D != null)
					{
						component.startingBoxColliderSize = boxCollider2D.size;
						component.startingBoxColliderOffset = boxCollider2D.offset;
					}
					if (component.transform.childCount > 0)
					{
						component.startingObjectSpritePosition = component.transform.GetChild(0).transform.localPosition;
						if (component.transform.GetChild(0).GetComponent<BoxCollider2D>() != null)
						{
							component.startingSpriteBoxColliderSize = component.transform.GetChild(0).GetComponent<BoxCollider2D>().size;
							component.startingSpriteBoxColliderOffset = component.transform.GetChild(0).GetComponent<BoxCollider2D>().offset;
						}
					}
					if (this.gc.serverPlayer && !component.simpleObject)
					{
						if (this.gc.levelType != "HomeBase")
						{
							if (this.gc.objectPools)
							{
								NetworkServer.Spawn(gameObject, gameObject.GetComponent<NetworkIdentity>().assetId);
							}
							else
							{
								NetworkServer.Spawn(gameObject);
							}
						}
					}
					else if (!this.gc.clientControlling)
					{
						component.removeClientVersion = true;
						this.gc.objectRealListTemp.Add(component);
					}
				}
			}
		}
		this.spawned = true;
		global::UnityEngine.Object.Destroy(base.gameObject);
	}
}
