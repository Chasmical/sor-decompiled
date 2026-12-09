using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class SpawnerAgent : Spawner
{
	public string defaultGoal;

	public int protectsProperty;

	public int patrolNum;

	public string direction;

	protected override void Awake()
	{
		base.Awake();
		this.spawnerType = "Agent";
		if (!this.gc.serverPlayer && this.gc.levelType != "HomeBase")
		{
			this.spawned = true;
			base.StartCoroutine(this.WaitToDestroy());
		}
	}

	private IEnumerator WaitToDestroy()
	{
		while (!this.gc.loadLevel.startedSetupMore)
		{
			yield return null;
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
		yield break;
	}

	public override void spawn(string agentName)
	{
		TileData tileData = this.gc.tileInfo.GetTileData(base.transform.position);
		if ((tileData.dangerousToWalk && agentName != "Bouncer") || tileData.hole || tileData.tracks)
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
		if ((agentName == "Gangbanger" || agentName == "GangbangerB") && !chunk.userCreated)
		{
			int i = 0;
			while (i < this.gc.agentList.Count)
			{
				Agent agent = this.gc.agentList[i];
				if (((agentName == "Gangbanger" && agent.agentName == "GangbangerB") || (agentName == "GangbangerB" && agent.agentName == "Gangbanger")) && agent.startingChunk == this.startingChunk)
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
					i++;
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
		if (agentName == "DrugDealer" && !chunk.userCreated)
		{
			int num = 0;
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				if (this.gc.agentList[j].agentName == "DrugDealer" && this.gc.agentList[j].isPlayer == 0)
				{
					num++;
				}
			}
			if (num >= 2 && (this.ownerID == 0 || !(chunk.description == "DrugDen")))
			{
				agentName = "Hobo";
			}
		}
		if (((!this.gc.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevelEndless > 9) || (this.gc.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevelEndless > 6)) && agentName == "Guard")
		{
			agentName = "Guard2";
		}
		Vector3 vector = new Vector3(base.transform.position.x, base.transform.position.y, 0f);
		GameObject gameObject = null;
		if (this.gc.agentPools)
		{
			gameObject = this.gc.poolsScene.SpawnAgent(agentName, vector);
		}
		else
		{
			gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.loadLevel.agentPrefab, vector, Quaternion.Euler(0f, 0f, 0f));
		}
		Agent component = gameObject.GetComponent<Agent>();
		gameObject.name = agentName + " (" + component.UID.ToString() + ")";
		component.agentName = agentName;
		component.objectName = agentName;
		component.mult_NotPlayer = false;
		if (this.ownedByID != 0 && this.ownerID == 0)
		{
			component.ownerID = this.ownedByID;
		}
		else
		{
			component.ownerID = this.ownerID;
		}
		component.SetDefaultGoal(this.defaultGoal);
		component.patrolNum = this.patrolNum;
		component.startingChunk = this.startingChunk;
		component.curChunk = this.startingChunk;
		component.startingChunkReal = chunk;
		if (component.startingChunkReal != null)
		{
			component.hasStartingChunkReal = true;
		}
		component.startingChunkRealDescription = chunk.description;
		component.startingSector = chunk.sector;
		component.chunkFunctionType = chunk.functionType;
		component.startingPosition = base.transform.position;
		component.scenarioChoice = this.scenarioChoice;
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
		component.oma.modProtectsProperty = this.protectsProperty;
		component.important = this.important;
		component.spawnedInChunk = true;
		component.SetTraversable("Normal");
		if (this.gc.scaledDown)
		{
			component.tr.localScale = new Vector3(0.66f, 0.66f, 1f);
		}
		int num2 = 0;
		if (this.direction == "")
		{
			this.skipRotations = true;
			int num3;
			int num4;
			this.tilemapWalls.GetTileAtPosition(new Vector2(base.transform.position.x, base.transform.position.y), out num3, out num4);
			if (num3 > 157 || num4 > 157)
			{
				Agent agent2 = component;
				string text = ((agent2 != null) ? agent2.ToString() : null);
				string text2 = " out of bounds in ";
				Chunk startingChunkReal = component.startingChunkReal;
				Debug.LogError(text + text2 + ((startingChunkReal != null) ? startingChunkReal.ToString() : null));
				this.spawned = true;
				Debug.LogError("DESTROY2");
				global::UnityEngine.Object.Destroy(base.gameObject);
				component.DestroyMe();
				return;
			}
			if (this.tileInfo.tileArray[num3, num4 + 1].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num3, num4 + 2].wallMaterial == wallMaterialType.None)
			{
				this.direction += "N";
			}
			if (this.tileInfo.tileArray[num3, num4 - 1].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num3, num4 - 2].wallMaterial == wallMaterialType.None)
			{
				this.direction += "S";
			}
			if (this.tileInfo.tileArray[num3 + 1, num4].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num3 + 2, num4].wallMaterial == wallMaterialType.None)
			{
				this.direction += "E";
			}
			if (this.tileInfo.tileArray[num3 - 1, num4].wallMaterial == wallMaterialType.None && this.tileInfo.tileArray[num3 - 2, num4].wallMaterial == wallMaterialType.None)
			{
				this.direction += "W";
			}
			if (this.direction == "")
			{
				if (this.tileInfo.tileArray[num3, num4 + 1].wallMaterial == wallMaterialType.None)
				{
					this.direction += "N";
				}
				if (this.tileInfo.tileArray[num3, num4 - 1].wallMaterial == wallMaterialType.None)
				{
					this.direction += "S";
				}
				if (this.tileInfo.tileArray[num3 + 1, num4].wallMaterial == wallMaterialType.None)
				{
					this.direction += "E";
				}
				if (this.tileInfo.tileArray[num3 - 1, num4].wallMaterial == wallMaterialType.None)
				{
					this.direction += "W";
				}
			}
		}
		string text3 = this.direction;
		string text4;
		if (text3 != null)
		{
			uint num5 = <PrivateImplementationDetails>.ComputeStringHash(text3);
			if (num5 <= 1778557231U)
			{
				if (num5 <= 702965234U)
				{
					if (num5 != 635854758U)
					{
						if (num5 != 701244021U)
						{
							if (num5 == 702965234U)
							{
								if (text3 == "NW")
								{
									int num6 = global::UnityEngine.Random.Range(0, 2);
									if (num6 == 0)
									{
										text4 = "N";
										goto IL_0E1C;
									}
									if (num6 != 1)
									{
										text4 = "N";
										goto IL_0E1C;
									}
									text4 = "W";
									goto IL_0E1C;
								}
							}
						}
						else if (text3 == "EW")
						{
							int num6 = global::UnityEngine.Random.Range(0, 2);
							if (num6 == 0)
							{
								text4 = "E";
								goto IL_0E1C;
							}
							if (num6 != 1)
							{
								text4 = "E";
								goto IL_0E1C;
							}
							text4 = "W";
							goto IL_0E1C;
						}
					}
					else if (text3 == "NS")
					{
						int num6 = global::UnityEngine.Random.Range(0, 2);
						if (num6 == 0)
						{
							text4 = "N";
							goto IL_0E1C;
						}
						if (num6 != 1)
						{
							text4 = "N";
							goto IL_0E1C;
						}
						text4 = "S";
						goto IL_0E1C;
					}
				}
				else if (num5 <= 1241613430U)
				{
					if (num5 != 937851900U)
					{
						if (num5 == 1241613430U)
						{
							if (text3 == "SEW")
							{
								switch (global::UnityEngine.Random.Range(0, 3))
								{
								case 0:
									text4 = "S";
									goto IL_0E1C;
								case 1:
									text4 = "E";
									goto IL_0E1C;
								case 2:
									text4 = "W";
									goto IL_0E1C;
								default:
									text4 = "S";
									goto IL_0E1C;
								}
							}
						}
					}
					else if (text3 == "NE")
					{
						int num6 = global::UnityEngine.Random.Range(0, 2);
						if (num6 == 0)
						{
							text4 = "N";
							goto IL_0E1C;
						}
						if (num6 != 1)
						{
							text4 = "N";
							goto IL_0E1C;
						}
						text4 = "E";
						goto IL_0E1C;
					}
				}
				else if (num5 != 1543670565U)
				{
					if (num5 == 1778557231U)
					{
						if (text3 == "SW")
						{
							int num6 = global::UnityEngine.Random.Range(0, 2);
							if (num6 == 0)
							{
								text4 = "S";
								goto IL_0E1C;
							}
							if (num6 != 1)
							{
								text4 = "S";
								goto IL_0E1C;
							}
							text4 = "W";
							goto IL_0E1C;
						}
					}
				}
				else if (text3 == "SE")
				{
					int num6 = global::UnityEngine.Random.Range(0, 2);
					if (num6 == 0)
					{
						text4 = "S";
						goto IL_0E1C;
					}
					if (num6 != 1)
					{
						text4 = "S";
						goto IL_0E1C;
					}
					text4 = "E";
					goto IL_0E1C;
				}
			}
			else if (num5 <= 2866064945U)
			{
				if (num5 != 2359882329U)
				{
					if (num5 != 2594768995U)
					{
						if (num5 == 2866064945U)
						{
							if (text3 == "NEW")
							{
								switch (global::UnityEngine.Random.Range(0, 3))
								{
								case 0:
									text4 = "N";
									goto IL_0E1C;
								case 1:
									text4 = "E";
									goto IL_0E1C;
								case 2:
									text4 = "W";
									goto IL_0E1C;
								default:
									text4 = "N";
									goto IL_0E1C;
								}
							}
						}
					}
					else if (text3 == "NSW")
					{
						switch (global::UnityEngine.Random.Range(0, 3))
						{
						case 0:
							text4 = "N";
							goto IL_0E1C;
						case 1:
							text4 = "S";
							goto IL_0E1C;
						case 2:
							text4 = "W";
							goto IL_0E1C;
						default:
							text4 = "N";
							goto IL_0E1C;
						}
					}
				}
				else if (text3 == "NSE")
				{
					switch (global::UnityEngine.Random.Range(0, 3))
					{
					case 0:
						text4 = "N";
						goto IL_0E1C;
					case 1:
						text4 = "S";
						goto IL_0E1C;
					case 2:
						text4 = "E";
						goto IL_0E1C;
					default:
						text4 = "N";
						goto IL_0E1C;
					}
				}
			}
			else if (num5 <= 3406561745U)
			{
				if (num5 != 3222007936U)
				{
					if (num5 == 3406561745U)
					{
						if (text3 == "N")
						{
							text4 = "N";
							goto IL_0E1C;
						}
					}
				}
				else if (text3 == "E")
				{
					text4 = "E";
					goto IL_0E1C;
				}
			}
			else if (num5 != 3524005078U)
			{
				if (num5 == 3591115554U)
				{
					if (text3 == "S")
					{
						text4 = "S";
						goto IL_0E1C;
					}
				}
			}
			else if (text3 == "W")
			{
				text4 = "W";
				goto IL_0E1C;
			}
		}
		switch (global::UnityEngine.Random.Range(0, 4))
		{
		case 0:
			text4 = "N";
			break;
		case 1:
			text4 = "S";
			break;
		case 2:
			text4 = "E";
			break;
		case 3:
			text4 = "W";
			break;
		default:
			text4 = "N";
			break;
		}
		IL_0E1C:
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
		if (text4 != null)
		{
			if (!(text4 == "N"))
			{
				if (!(text4 == "S"))
				{
					if (!(text4 == "E"))
					{
						if (text4 == "W")
						{
							num2 = 180;
						}
					}
					else
					{
						num2 = 0;
					}
				}
				else
				{
					num2 = 270;
				}
			}
			else
			{
				num2 = 90;
			}
		}
		component.startingDir = text4;
		component.transform.GetComponent<Movement>().RotateToAngleTransform((float)num2);
		component.startingAngle = num2;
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
		this.spawned = true;
		if (component.recyclingAgent)
		{
			component.recyclingAgent = false;
			component.RecycleStart();
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
	}
}
