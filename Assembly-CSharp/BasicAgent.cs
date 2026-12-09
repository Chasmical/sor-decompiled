using System;
using UnityEngine;
using UnityEngine.Networking;

public class BasicAgent : MonoBehaviour
{
	private GameController gc;

	private GameResources gr;

	public RandomSelection rnd;

	public GameObject chunkPrefab;

	public LoadLevel loadLevel;

	public TileInfo tileInfo;

	public tk2dTileMap tilemapWalls;

	public void GetInfo()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.rnd = this.gc.scriptObject.GetComponent<RandomSelection>();
		this.loadLevel = this.gc.scriptObject.GetComponent<LoadLevel>();
		this.tileInfo = this.gc.scriptObject.GetComponent<TileInfo>();
		this.tilemapWalls = this.tileInfo.tilemapWalls;
	}

	public void Spawn(SpawnerBasic spawner, string agentName, Vector2 myPos, Vector2 myScale, Chunk startingChunkReal)
	{
		if (this.gc.streamingWorld)
		{
			this.tilemapWalls = this.gc.streamingWorldController.curStreamingTilemaps.tilemapWalls;
		}
		if (!this.gc.serverPlayer && this.gc.levelType != "HomeBase")
		{
			spawner.spawned = true;
			return;
		}
		TileData tileData = this.gc.tileInfo.GetTileData(myPos);
		if ((tileData.dangerousToWalk && agentName != "Bouncer") || tileData.hole || tileData.tracks)
		{
			spawner.spawned = true;
			return;
		}
		if (this.gc.streamingWorld)
		{
			myPos = new Vector2(myPos.x - 0.64f, myPos.y - 0.64f);
		}
		Vector2 vector = myPos;
		SaveCharacterData saveCharacterData = null;
		if (startingChunkReal.customCharacterList != null)
		{
			for (int i = 0; i < startingChunkReal.customCharacterList.Count; i++)
			{
				if (startingChunkReal.customCharacterList[i].characterName == agentName)
				{
					agentName = "Custom";
					saveCharacterData = startingChunkReal.customCharacterList[i];
				}
			}
		}
		if ((agentName == "Gangbanger" || agentName == "GangbangerB") && !startingChunkReal.userCreated)
		{
			int j = 0;
			while (j < this.gc.agentList.Count)
			{
				Agent agent = this.gc.agentList[j];
				if (((agentName == "Gangbanger" && agent.agentName == "GangbangerB") || (agentName == "GangbangerB" && agent.agentName == "Gangbanger")) && agent.startingChunk == spawner.startingChunk)
				{
					if (!this.gc.percentChance(66))
					{
						break;
					}
					if (agentName == "Gangbanger")
					{
						agentName = "GangbangerB";
						break;
					}
					agentName = "Gangbanger";
					break;
				}
				else
				{
					j++;
				}
			}
		}
		else if (agentName == "CopB")
		{
			agentName = "Cop2";
		}
		else if ((this.gc.levelTheme == 4 || this.gc.levelTheme == 5 || this.gc.challenges.Contains("SupercopsReplaceCops")) && agentName == "Cop")
		{
			agentName = "Cop2";
		}
		if (agentName == "Cop2" && this.gc.loadLevel.replaceCopWithGangbanger)
		{
			agentName = "Gangbanger";
		}
		if (agentName == "Gangbanger" || agentName == "GangbangerB")
		{
			if (this.gc.challenges.Contains("NoGangbangers") && !this.gc.challenges.Contains("NoGangbangersB"))
			{
				agentName = "GangbangerB";
			}
			else if (this.gc.challenges.Contains("NoGangbangersB") && !this.gc.challenges.Contains("NoGangbangers"))
			{
				agentName = "Gangbanger";
			}
			else if (this.gc.challenges.Contains("NoGangbangers") && this.gc.challenges.Contains("NoGangbangersB"))
			{
				agentName = this.gc.Choose<string>("Hobo", "DrugDealer", new string[] { "Thief" });
			}
		}
		if (agentName == "DrugDealer" && !startingChunkReal.userCreated)
		{
			int num = 0;
			for (int k = 0; k < this.gc.agentList.Count; k++)
			{
				if (this.gc.agentList[k].agentName == "DrugDealer" && this.gc.agentList[k].isPlayer == 0)
				{
					num++;
				}
			}
			if (num >= 2 && (spawner.ownerID == 0 || !(startingChunkReal.description == "DrugDen")))
			{
				agentName = "Hobo";
			}
		}
		if (((!this.gc.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevelEndless > 9) || (this.gc.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevelEndless > 6)) && agentName == "Guard")
		{
			agentName = "Guard2";
		}
		Vector3 vector2 = new Vector3(myPos.x, myPos.y, 0f);
		GameObject gameObject = null;
		if (this.gc.agentPools)
		{
			gameObject = this.gc.poolsScene.SpawnAgent(agentName, vector2);
		}
		else
		{
			gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.loadLevel.agentPrefab, vector2, Quaternion.Euler(0f, 0f, 0f));
		}
		Agent component = gameObject.GetComponent<Agent>();
		gameObject.name = string.Concat(new object[] { agentName, " (", component.UID, ")" });
		if (agentName == "Custom")
		{
			component.customCharacterData = saveCharacterData;
		}
		component.agentName = agentName;
		component.objectName = agentName;
		component.mult_NotPlayer = false;
		if (spawner.ownedByID != 0 && spawner.ownerID == 0)
		{
			component.ownerID = spawner.ownedByID;
		}
		else
		{
			component.ownerID = spawner.ownerID;
		}
		component.SetDefaultGoal(spawner.defaultGoal);
		component.patrolNum = spawner.patrolNum;
		component.startingChunk = spawner.startingChunk;
		component.curChunk = spawner.startingChunk;
		component.startingChunkReal = startingChunkReal;
		if (component.startingChunkReal != null)
		{
			component.hasStartingChunkReal = true;
		}
		component.startingChunkRealDescription = startingChunkReal.description;
		component.startingSector = startingChunkReal.sector;
		component.chunkFunctionType = startingChunkReal.functionType;
		component.startingPosition = myPos;
		component.originalPosReal = vector;
		component.scenarioChoice = spawner.scenarioChoice;
		component.extraVar = spawner.extraVar;
		try
		{
			component.extraVarString = spawner.extraVarString;
			component.extraVarString2 = spawner.extraVarString2;
			component.extraVarString3 = spawner.extraVarString3;
			component.extraVarString4 = spawner.extraVarString4;
		}
		catch
		{
		}
		component.oma.modProtectsProperty = spawner.protectsProperty;
		component.important = spawner.important;
		component.spawnedInChunk = true;
		if (this.gc.streamingWorld)
		{
			int num2 = -99;
			int num3 = (int)((myPos.x + 0.32f) / 0.64f);
			int num4 = (int)((myPos.y + 0.32f) / 0.64f);
			this.gc.tileInfo.GetTileArray(num3, num4);
			if (this.gc.tileInfo.curStreamingTileArray == null)
			{
				num3--;
				this.gc.tileInfo.GetTileArray(num3, num4);
				if (this.gc.tileInfo.curStreamingTileArray == null)
				{
					num3++;
					num4--;
					this.gc.tileInfo.GetTileArray(num3, num4);
					if (this.gc.tileInfo.curStreamingTileArray == null)
					{
						num3--;
						this.gc.tileInfo.GetTileArray(num3, num4);
						if (this.gc.tileInfo.curStreamingTileArray == null)
						{
							Debug.LogError(string.Concat(new object[] { "Error spawning BasicAgent: ", agentName, " - ", num3, ",", num4 }));
							return;
						}
					}
				}
			}
			StreamingTileArray curStreamingTileArray = this.gc.tileInfo.curStreamingTileArray;
			TileData tileData2 = this.gc.tileInfo.GetTileData32(myPos);
			Vector2 vector3 = new Vector2((float)tileData2.posX, (float)tileData2.posY);
			component.originalSpawnerPos = vector3;
			WorldDataAgent chunkWorldDataAgent = this.gc.saveLoadStreaming.GetChunkWorldDataAgent((int)curStreamingTileArray.worldChunkPos.x, (int)curStreamingTileArray.worldChunkPos.y);
			if (chunkWorldDataAgent != null)
			{
				num2 = this.gc.saveLoadStreaming.GetObjectElementInWorldDataAgent(chunkWorldDataAgent, (float)tileData2.posX, (float)tileData2.posY);
			}
			if (num2 != -99)
			{
				component.LoadWorldData(chunkWorldDataAgent, num2);
			}
			component.streamingChunkObjectID = this.gc.streamingWorldController.streamingChunkObjectID;
			this.gc.tileInfo.curStreamingTileArray = null;
			this.gc.streamingWorldController.agentsInChunkList.Add(component);
		}
		component.SetTraversable("Normal");
		if (this.gc.scaledDown)
		{
			component.tr.localScale = new Vector3(0.66f, 0.66f, 1f);
		}
		int num5 = 0;
		if (spawner.direction == "")
		{
			spawner.skipRotations = true;
			int num6;
			int num7;
			this.tilemapWalls.GetTileAtPosition(new Vector2(myPos.x, myPos.y), out num6, out num7);
			if (num6 > 157 || num7 > 157)
			{
				Debug.LogError(component + " out of bounds in " + component.startingChunkReal);
				spawner.spawned = true;
				component.DestroyMe();
				return;
			}
			if (this.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y + 0.64f)).wallMaterial == wallMaterialType.None && this.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y + 1.28f)).wallMaterial == wallMaterialType.None)
			{
				spawner.direction += "N";
			}
			if (this.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y - 0.64f)).wallMaterial == wallMaterialType.None && this.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y - 1.28f)).wallMaterial == wallMaterialType.None)
			{
				spawner.direction += "S";
			}
			if (this.tileInfo.GetTileData(new Vector2(myPos.x + 0.64f, myPos.y)).wallMaterial == wallMaterialType.None && this.tileInfo.GetTileData(new Vector2(myPos.x + 1.28f, myPos.y)).wallMaterial == wallMaterialType.None)
			{
				spawner.direction += "E";
			}
			if (this.tileInfo.GetTileData(new Vector2(myPos.x - 0.64f, myPos.y)).wallMaterial == wallMaterialType.None && this.tileInfo.GetTileData(new Vector2(myPos.x - 1.28f, myPos.y)).wallMaterial == wallMaterialType.None)
			{
				spawner.direction += "W";
			}
			if (spawner.direction == "")
			{
				if (this.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y + 0.64f)).wallMaterial == wallMaterialType.None)
				{
					spawner.direction += "N";
				}
				if (this.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y - 0.64f)).wallMaterial == wallMaterialType.None)
				{
					spawner.direction += "S";
				}
				if (this.tileInfo.GetTileData(new Vector2(myPos.x + 0.64f, myPos.y)).wallMaterial == wallMaterialType.None)
				{
					spawner.direction += "E";
				}
				if (this.tileInfo.GetTileData(new Vector2(myPos.x - 0.64f, myPos.y)).wallMaterial == wallMaterialType.None)
				{
					spawner.direction += "W";
				}
			}
		}
		string direction = spawner.direction;
		uint num8 = <PrivateImplementationDetails>.ComputeStringHash(direction);
		string text;
		if (num8 <= 1778557231U)
		{
			if (num8 <= 702965234U)
			{
				if (num8 != 635854758U)
				{
					if (num8 != 701244021U)
					{
						if (num8 == 702965234U)
						{
							if (direction == "NW")
							{
								int num9 = global::UnityEngine.Random.Range(0, 2);
								if (num9 == 0)
								{
									text = "N";
									goto IL_1170;
								}
								if (num9 != 1)
								{
									text = "N";
									goto IL_1170;
								}
								text = "W";
								goto IL_1170;
							}
						}
					}
					else if (direction == "EW")
					{
						int num9 = global::UnityEngine.Random.Range(0, 2);
						if (num9 == 0)
						{
							text = "E";
							goto IL_1170;
						}
						if (num9 != 1)
						{
							text = "E";
							goto IL_1170;
						}
						text = "W";
						goto IL_1170;
					}
				}
				else if (direction == "NS")
				{
					int num9 = global::UnityEngine.Random.Range(0, 2);
					if (num9 == 0)
					{
						text = "N";
						goto IL_1170;
					}
					if (num9 != 1)
					{
						text = "N";
						goto IL_1170;
					}
					text = "S";
					goto IL_1170;
				}
			}
			else if (num8 <= 1241613430U)
			{
				if (num8 != 937851900U)
				{
					if (num8 == 1241613430U)
					{
						if (direction == "SEW")
						{
							switch (global::UnityEngine.Random.Range(0, 3))
							{
							case 0:
								text = "S";
								goto IL_1170;
							case 1:
								text = "E";
								goto IL_1170;
							case 2:
								text = "W";
								goto IL_1170;
							default:
								text = "S";
								goto IL_1170;
							}
						}
					}
				}
				else if (direction == "NE")
				{
					int num9 = global::UnityEngine.Random.Range(0, 2);
					if (num9 == 0)
					{
						text = "N";
						goto IL_1170;
					}
					if (num9 != 1)
					{
						text = "N";
						goto IL_1170;
					}
					text = "E";
					goto IL_1170;
				}
			}
			else if (num8 != 1543670565U)
			{
				if (num8 == 1778557231U)
				{
					if (direction == "SW")
					{
						int num9 = global::UnityEngine.Random.Range(0, 2);
						if (num9 == 0)
						{
							text = "S";
							goto IL_1170;
						}
						if (num9 != 1)
						{
							text = "S";
							goto IL_1170;
						}
						text = "W";
						goto IL_1170;
					}
				}
			}
			else if (direction == "SE")
			{
				int num9 = global::UnityEngine.Random.Range(0, 2);
				if (num9 == 0)
				{
					text = "S";
					goto IL_1170;
				}
				if (num9 != 1)
				{
					text = "S";
					goto IL_1170;
				}
				text = "E";
				goto IL_1170;
			}
		}
		else if (num8 <= 2866064945U)
		{
			if (num8 != 2359882329U)
			{
				if (num8 != 2594768995U)
				{
					if (num8 == 2866064945U)
					{
						if (direction == "NEW")
						{
							switch (global::UnityEngine.Random.Range(0, 3))
							{
							case 0:
								text = "N";
								goto IL_1170;
							case 1:
								text = "E";
								goto IL_1170;
							case 2:
								text = "W";
								goto IL_1170;
							default:
								text = "N";
								goto IL_1170;
							}
						}
					}
				}
				else if (direction == "NSW")
				{
					switch (global::UnityEngine.Random.Range(0, 3))
					{
					case 0:
						text = "N";
						goto IL_1170;
					case 1:
						text = "S";
						goto IL_1170;
					case 2:
						text = "W";
						goto IL_1170;
					default:
						text = "N";
						goto IL_1170;
					}
				}
			}
			else if (direction == "NSE")
			{
				switch (global::UnityEngine.Random.Range(0, 3))
				{
				case 0:
					text = "N";
					goto IL_1170;
				case 1:
					text = "S";
					goto IL_1170;
				case 2:
					text = "E";
					goto IL_1170;
				default:
					text = "N";
					goto IL_1170;
				}
			}
		}
		else if (num8 <= 3406561745U)
		{
			if (num8 != 3222007936U)
			{
				if (num8 == 3406561745U)
				{
					if (direction == "N")
					{
						text = "N";
						goto IL_1170;
					}
				}
			}
			else if (direction == "E")
			{
				text = "E";
				goto IL_1170;
			}
		}
		else if (num8 != 3524005078U)
		{
			if (num8 == 3591115554U)
			{
				if (direction == "S")
				{
					text = "S";
					goto IL_1170;
				}
			}
		}
		else if (direction == "W")
		{
			text = "W";
			goto IL_1170;
		}
		switch (global::UnityEngine.Random.Range(0, 4))
		{
		case 0:
			text = "N";
			break;
		case 1:
			text = "S";
			break;
		case 2:
			text = "E";
			break;
		case 3:
			text = "W";
			break;
		default:
			text = "N";
			break;
		}
		IL_1170:
		if (startingChunkReal.chunkDirX == "Reverse" && !spawner.skipRotations)
		{
			if (!(text == "N"))
			{
				if (!(text == "S"))
				{
					if (!(text == "E"))
					{
						if (text == "W")
						{
							text = "E";
						}
					}
					else
					{
						text = "W";
					}
				}
				else
				{
					text = "S";
				}
			}
			else
			{
				text = "N";
			}
		}
		if (startingChunkReal.chunkDirY == "Reverse" && !spawner.skipRotations)
		{
			if (!(text == "N"))
			{
				if (!(text == "S"))
				{
					if (!(text == "E"))
					{
						if (text == "W")
						{
							text = "W";
						}
					}
					else
					{
						text = "E";
					}
				}
				else
				{
					text = "N";
				}
			}
			else
			{
				text = "S";
			}
		}
		if (startingChunkReal.chunkRotate == 1 && !spawner.skipRotations)
		{
			if (!(text == "N"))
			{
				if (!(text == "S"))
				{
					if (!(text == "E"))
					{
						if (text == "W")
						{
							text = "S";
						}
					}
					else
					{
						text = "N";
					}
				}
				else
				{
					text = "E";
				}
			}
			else
			{
				text = "W";
			}
		}
		if (!(text == "N"))
		{
			if (!(text == "S"))
			{
				if (!(text == "E"))
				{
					if (text == "W")
					{
						num5 = 180;
					}
				}
				else
				{
					num5 = 0;
				}
			}
			else
			{
				num5 = 270;
			}
		}
		else
		{
			num5 = 90;
		}
		if (!component.dead || !this.gc.streamingWorld)
		{
			component.startingDir = text;
			component.transform.GetComponent<Movement>().RotateToAngleTransform((float)num5);
			component.startingAngle = num5;
		}
		if (this.gc.multiplayerMode)
		{
			if (!component.objectMult.didSetRelPlayer2)
			{
				component.objectMult.SetRelPlayer(2, 4);
			}
			if (!component.objectMult.didSetRelPlayer3)
			{
				component.objectMult.SetRelPlayer(3, 4);
			}
			if (!component.objectMult.didSetRelPlayer4)
			{
				component.objectMult.SetRelPlayer(4, 4);
			}
			if (this.gc.levelType != "HomeBase")
			{
				if (this.gc.agentPools)
				{
					NetworkServer.Spawn(gameObject, this.gc.poolsScene.agentAssetId);
				}
				else
				{
					NetworkServer.Spawn(gameObject);
				}
			}
		}
		spawner.spawned = true;
		if (component.recyclingAgent)
		{
			component.recyclingAgent = false;
			component.RecycleStart();
		}
	}
}
