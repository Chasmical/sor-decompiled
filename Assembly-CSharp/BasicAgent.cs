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

	public void Spawn(SpawnerBasic spawner, string agentName, Vector2 myPos, Vector2 myScale)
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
		Chunk startingChunkReal = spawner.startingChunkReal;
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
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				Agent agent = this.gc.agentList[j];
				if (((agentName == "Gangbanger" && agent.agentName == "GangbangerB") || (agentName == "GangbangerB" && agent.agentName == "Gangbanger")) && agent.startingChunk == spawner.startingChunk)
				{
					if (this.gc.percentChance(66))
					{
						if (agentName == "Gangbanger")
						{
							agentName = "GangbangerB";
						}
						else
						{
							agentName = "Gangbanger";
						}
					}
					break;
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
		Vector3 vector = new Vector3(myPos.x, myPos.y, 0f);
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
			component.streamingChunkObjectID = this.gc.streamingWorldController.streamingChunkObjectID;
		}
		component.SetTraversable("Normal");
		if (this.gc.scaledDown)
		{
			component.tr.localScale = new Vector3(0.66f, 0.66f, 1f);
		}
		int num2 = 0;
		string text = string.Empty;
		if (spawner.direction == string.Empty)
		{
			spawner.skipRotations = true;
			int num3;
			int num4;
			this.tilemapWalls.GetTileAtPosition(new Vector2(myPos.x, myPos.y), out num3, out num4);
			if (num3 > 157 || num4 > 157)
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
			if (spawner.direction == string.Empty)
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
		switch (direction)
		{
		case "N":
			text = "N";
			goto IL_100E;
		case "S":
			text = "S";
			goto IL_100E;
		case "E":
			text = "E";
			goto IL_100E;
		case "W":
			text = "W";
			goto IL_100E;
		case "NSE":
			switch (global::UnityEngine.Random.Range(0, 3))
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
			default:
				text = "N";
				break;
			}
			goto IL_100E;
		case "NSW":
			switch (global::UnityEngine.Random.Range(0, 3))
			{
			case 0:
				text = "N";
				break;
			case 1:
				text = "S";
				break;
			case 2:
				text = "W";
				break;
			default:
				text = "N";
				break;
			}
			goto IL_100E;
		case "NEW":
			switch (global::UnityEngine.Random.Range(0, 3))
			{
			case 0:
				text = "N";
				break;
			case 1:
				text = "E";
				break;
			case 2:
				text = "W";
				break;
			default:
				text = "N";
				break;
			}
			goto IL_100E;
		case "SEW":
			switch (global::UnityEngine.Random.Range(0, 3))
			{
			case 0:
				text = "S";
				break;
			case 1:
				text = "E";
				break;
			case 2:
				text = "W";
				break;
			default:
				text = "S";
				break;
			}
			goto IL_100E;
		case "NE":
		{
			int num6 = global::UnityEngine.Random.Range(0, 2);
			if (num6 != 0)
			{
				if (num6 != 1)
				{
					text = "N";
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
			goto IL_100E;
		}
		case "NW":
		{
			int num6 = global::UnityEngine.Random.Range(0, 2);
			if (num6 != 0)
			{
				if (num6 != 1)
				{
					text = "N";
				}
				else
				{
					text = "W";
				}
			}
			else
			{
				text = "N";
			}
			goto IL_100E;
		}
		case "SE":
		{
			int num6 = global::UnityEngine.Random.Range(0, 2);
			if (num6 != 0)
			{
				if (num6 != 1)
				{
					text = "S";
				}
				else
				{
					text = "E";
				}
			}
			else
			{
				text = "S";
			}
			goto IL_100E;
		}
		case "SW":
		{
			int num6 = global::UnityEngine.Random.Range(0, 2);
			if (num6 != 0)
			{
				if (num6 != 1)
				{
					text = "S";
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
			goto IL_100E;
		}
		case "NS":
		{
			int num6 = global::UnityEngine.Random.Range(0, 2);
			if (num6 != 0)
			{
				if (num6 != 1)
				{
					text = "N";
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
			goto IL_100E;
		}
		case "EW":
		{
			int num6 = global::UnityEngine.Random.Range(0, 2);
			if (num6 != 0)
			{
				if (num6 != 1)
				{
					text = "E";
				}
				else
				{
					text = "W";
				}
			}
			else
			{
				text = "E";
			}
			goto IL_100E;
		}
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
		IL_100E:
		if (startingChunkReal.chunkDirX == "Reverse" && !spawner.skipRotations && text != null)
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
		if (startingChunkReal.chunkDirY == "Reverse" && !spawner.skipRotations && text != null)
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
		if (startingChunkReal.chunkRotate == 1 && !spawner.skipRotations && text != null)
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
		if (text != null)
		{
			if (!(text == "N"))
			{
				if (!(text == "S"))
				{
					if (!(text == "E"))
					{
						if (text == "W")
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
		component.startingDir = text;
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
		spawner.spawned = true;
		if (component.recyclingAgent)
		{
			component.recyclingAgent = false;
			component.RecycleStart();
		}
	}
}
