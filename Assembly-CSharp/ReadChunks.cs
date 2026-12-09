using System;
using System.Collections;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class ReadChunks : MonoBehaviour
{
	private GameController gc;

	public RandomSelection rnd;

	public GameObject chunkPrefab;

	public LoadLevel loadLevel;

	public void GetInfo()
	{
		this.gc = GameController.gameController;
		this.rnd = this.gc.scriptObject.GetComponent<RandomSelection>();
		this.loadLevel = this.gc.scriptObject.GetComponent<LoadLevel>();
	}

	public void ReadChunk(Chunk myChunk)
	{
		ChunkData chunkData = new ChunkData();
		IEnumerator enumerator = myChunk.transform.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				Transform transform = (Transform)obj;
				if (transform.gameObject.activeSelf)
				{
					if (transform.GetComponent<Scenario>())
					{
						IEnumerator enumerator2 = transform.transform.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								object obj2 = enumerator2.Current;
								Transform transform2 = (Transform)obj2;
								if (transform2.GetComponent<Spawner>() && transform2.gameObject.activeSelf)
								{
									SpawnerBasic spawnerBasic = this.ReadChild(myChunk, chunkData, transform2);
									spawnerBasic.scenarioChunk = transform.GetComponent<Scenario>().scenarioChunk;
									spawnerBasic.scenarioChoice = transform.name;
								}
							}
						}
						finally
						{
							IDisposable disposable;
							if ((disposable = enumerator2 as IDisposable) != null)
							{
								disposable.Dispose();
							}
						}
					}
					else if (transform.GetComponent<Spawner>())
					{
						this.ReadChild(myChunk, chunkData, transform);
					}
				}
			}
		}
		finally
		{
			IDisposable disposable2;
			if ((disposable2 = enumerator as IDisposable) != null)
			{
				disposable2.Dispose();
			}
		}
		this.SaveChunkInPrefab(myChunk, chunkData);
	}

	public SpawnerBasic ReadChild(Chunk myChunk, ChunkData data, Transform child)
	{
		if (child.GetComponent<SpawnerWall>())
		{
			SpawnerWall component = child.GetComponent<SpawnerWall>();
			SpawnerBasic spawnerBasic = this.ReadSpawnerInfo(child);
			spawnerBasic.chunkN = component.chunkN;
			spawnerBasic.chunkS = component.chunkS;
			spawnerBasic.chunkE = component.chunkE;
			spawnerBasic.chunkW = component.chunkW;
			spawnerBasic.chunkNE = component.chunkNE;
			spawnerBasic.chunkNW = component.chunkNW;
			spawnerBasic.chunkSE = component.chunkSE;
			spawnerBasic.chunkSW = component.chunkSW;
			spawnerBasic.spawnerType = "Wall";
			spawnerBasic.spawnerName = child.name;
			data.spawnerList.Add(spawnerBasic);
			return spawnerBasic;
		}
		if (child.GetComponent<SpawnerFloor>())
		{
			SpawnerFloor component2 = child.GetComponent<SpawnerFloor>();
			SpawnerBasic spawnerBasic2 = this.ReadSpawnerInfo(child);
			spawnerBasic2.prison = component2.prison;
			spawnerBasic2.floorLayer = component2.floorLayer;
			spawnerBasic2.direction = component2.direction;
			spawnerBasic2.spawnerType = "Floor";
			spawnerBasic2.spawnerName = child.name;
			data.spawnerList.Add(spawnerBasic2);
			return spawnerBasic2;
		}
		if (child.GetComponent<SpawnerAgent>())
		{
			SpawnerAgent component3 = child.GetComponent<SpawnerAgent>();
			SpawnerBasic spawnerBasic3 = this.ReadSpawnerInfo(child);
			spawnerBasic3.defaultGoal = component3.defaultGoal;
			spawnerBasic3.protectsProperty = component3.protectsProperty;
			spawnerBasic3.patrolNum = component3.patrolNum;
			spawnerBasic3.direction = component3.direction;
			spawnerBasic3.spawnerType = "Agent";
			spawnerBasic3.spawnerName = child.name;
			data.spawnerList.Add(spawnerBasic3);
			return spawnerBasic3;
		}
		if (child.GetComponent<SpawnerObject>())
		{
			SpawnerObject component4 = child.GetComponent<SpawnerObject>();
			SpawnerBasic spawnerBasic4 = this.ReadSpawnerInfo(child);
			spawnerBasic4.direction = component4.direction;
			spawnerBasic4.spawnerType = "Object";
			spawnerBasic4.spawnerName = child.name;
			data.spawnerList.Add(spawnerBasic4);
			return spawnerBasic4;
		}
		if (child.GetComponent<SpawnerItem>())
		{
			SpawnerItem component5 = child.GetComponent<SpawnerItem>();
			SpawnerBasic spawnerBasic5 = this.ReadSpawnerInfo(child);
			spawnerBasic5.itemCount = component5.itemCount;
			spawnerBasic5.spawnerType = "Item";
			spawnerBasic5.spawnerName = child.name;
			data.spawnerList.Add(spawnerBasic5);
			return spawnerBasic5;
		}
		if (child.GetComponent<SpawnerLight>())
		{
			SpawnerLight component6 = child.GetComponent<SpawnerLight>();
			SpawnerBasic spawnerBasic6 = this.ReadSpawnerInfo(child);
			spawnerBasic6.lightSize = component6.lightSize;
			spawnerBasic6.lightSizeMedX = component6.lightSizeMedX;
			spawnerBasic6.lightSizeMedY = component6.lightSizeMedY;
			spawnerBasic6.onlyFull = component6.onlyFull;
			spawnerBasic6.onlyMed = component6.onlyMed;
			spawnerBasic6.spawnerType = "Light";
			spawnerBasic6.spawnerName = child.name;
			data.spawnerList.Add(spawnerBasic6);
			return spawnerBasic6;
		}
		if (child.GetComponent<SpawnerPatrolPoint>())
		{
			SpawnerPatrolPoint component7 = child.GetComponent<SpawnerPatrolPoint>();
			SpawnerBasic spawnerBasic7 = this.ReadSpawnerInfo(child);
			spawnerBasic7.patrolNum = component7.patrolNum;
			spawnerBasic7.pointNum = component7.pointNum;
			spawnerBasic7.spawnerType = "PatrolPoint";
			spawnerBasic7.spawnerName = child.name;
			data.spawnerList.Add(spawnerBasic7);
			return spawnerBasic7;
		}
		return null;
	}

	public SpawnerBasic ReadSpawnerInfo(Transform myTr)
	{
		Spawner component = myTr.GetComponent<Spawner>();
		SpawnerBasic spawnerBasic = new SpawnerBasic();
		if (myTr.parent.GetComponent<Scenario>())
		{
			spawnerBasic.myPosX = myTr.localPosition.x + myTr.parent.localPosition.x;
			spawnerBasic.myPosY = myTr.localPosition.y + myTr.parent.localPosition.y;
		}
		else
		{
			spawnerBasic.myPosX = myTr.localPosition.x;
			spawnerBasic.myPosY = myTr.localPosition.y;
		}
		spawnerBasic.myScaleX = myTr.localScale.x;
		spawnerBasic.myScaleY = myTr.localScale.y;
		spawnerBasic.spawnChance = component.spawnChance;
		spawnerBasic.important = component.important;
		spawnerBasic.ownerID = component.ownerID;
		spawnerBasic.ownedByID = component.ownedByID;
		spawnerBasic.extraVar = component.extraVar;
		try
		{
			spawnerBasic.extraVarString = component.extraVarString;
			spawnerBasic.extraVarString2 = component.extraVarString2;
			spawnerBasic.extraVarString3 = component.extraVarString3;
			spawnerBasic.extraVarString4 = component.extraVarString4;
		}
		catch
		{
		}
		spawnerBasic.multipleInChunk = component.multipleInChunk;
		spawnerBasic.multipleInScene = component.multipleInScene;
		spawnerBasic.oneOfEachChunk = component.oneOfEachChunk;
		spawnerBasic.oneOfEachScene = component.oneOfEachScene;
		spawnerBasic.allOrNothingChunk = component.allOrNothingChunk;
		spawnerBasic.allOrNothingScene = component.allOrNothingScene;
		spawnerBasic.scenarioScene = component.scenarioScene;
		spawnerBasic.scenarioChoice = component.scenarioChoice;
		return spawnerBasic;
	}

	public void SaveChunkInPrefab(Chunk myChunk, ChunkData data)
	{
		ChunkLoadBasic component = base.GetComponent<ChunkLoadBasic>();
		data.chunkName = myChunk.name;
		data.shape = myChunk.shape;
		data.description = myChunk.description;
		data.functionType = myChunk.functionType;
		bool flag = false;
		for (int i = 0; i < component.chunkListBasic.Count; i++)
		{
			if (component.chunkListBasic[i].chunkName == data.chunkName)
			{
				component.chunkListBasic[i] = data;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			component.chunkListBasic.Add(data);
		}
	}

	public void SaveAllChunksInPrefab()
	{
		ChunkLoad component = GameObject.Find("ChunkLoad").GetComponent<ChunkLoad>();
		foreach (GameObject gameObject in component.chunkList)
		{
			GameObject gameObject2 = GameObject.Find(gameObject.name);
			if (gameObject2 != null)
			{
				Chunk component2 = gameObject2.GetComponent<Chunk>();
				if (component2 != null)
				{
					this.ReadChunk(component2);
				}
			}
		}
	}

	public void CopySpawnerData(SpawnerBasic originalSpawner, SpawnerBasic newSpawner)
	{
		newSpawner.spawnerName = originalSpawner.spawnerName;
		newSpawner.spawnerType = originalSpawner.spawnerType;
		newSpawner.spawnerID = originalSpawner.spawnerID;
		newSpawner.type = originalSpawner.type;
		newSpawner.startingChunk = originalSpawner.startingChunk;
		newSpawner.startingChunkReal = originalSpawner.startingChunkReal;
		newSpawner.oneOfEachChunk = originalSpawner.oneOfEachChunk;
		newSpawner.oneOfEachScene = originalSpawner.oneOfEachScene;
		newSpawner.allOrNothingChunk = originalSpawner.allOrNothingChunk;
		newSpawner.allOrNothingScene = originalSpawner.allOrNothingScene;
		newSpawner.multipleInChunk = originalSpawner.multipleInChunk;
		newSpawner.multipleInScene = originalSpawner.multipleInScene;
		newSpawner.scenarioChunk = originalSpawner.scenarioChunk;
		newSpawner.scenarioChoice = originalSpawner.scenarioChoice;
		newSpawner.scenarioScene = originalSpawner.scenarioScene;
		newSpawner.scenarioYes = originalSpawner.scenarioYes;
		newSpawner.scenarioYes2 = originalSpawner.scenarioYes2;
		newSpawner.allOrNothingYes = originalSpawner.allOrNothingYes;
		newSpawner.allOrNothingYes2 = originalSpawner.allOrNothingYes2;
		newSpawner.mustSpawn = originalSpawner.mustSpawn;
		newSpawner.skipRotations = originalSpawner.skipRotations;
		newSpawner.simplePosX = originalSpawner.simplePosX;
		newSpawner.simplePosY = originalSpawner.simplePosY;
		newSpawner.myPosX = originalSpawner.myPosX;
		newSpawner.myPosY = originalSpawner.myPosY;
		newSpawner.myScaleX = originalSpawner.myScaleX;
		newSpawner.myScaleY = originalSpawner.myScaleY;
		newSpawner.leftPos = originalSpawner.leftPos;
		newSpawner.rightPos = originalSpawner.rightPos;
		newSpawner.topPos = originalSpawner.topPos;
		newSpawner.bottomPos = originalSpawner.bottomPos;
		newSpawner.spawnChance = originalSpawner.spawnChance;
		newSpawner.spawnChance2 = originalSpawner.spawnChance2;
		newSpawner.spawnChance3 = originalSpawner.spawnChance3;
		newSpawner.important = originalSpawner.important;
		newSpawner.ownerID = originalSpawner.ownerID;
		newSpawner.ownedByID = originalSpawner.ownedByID;
		newSpawner.extraVar = originalSpawner.extraVar;
		try
		{
			newSpawner.extraVarString = originalSpawner.extraVarString;
			newSpawner.extraVarString2 = originalSpawner.extraVarString2;
			newSpawner.extraVarString3 = originalSpawner.extraVarString3;
			newSpawner.extraVarString4 = originalSpawner.extraVarString4;
		}
		catch
		{
		}
		newSpawner.spawned = originalSpawner.spawned;
		newSpawner.chunkN = originalSpawner.chunkN;
		newSpawner.chunkS = originalSpawner.chunkS;
		newSpawner.chunkE = originalSpawner.chunkE;
		newSpawner.chunkW = originalSpawner.chunkW;
		newSpawner.chunkNE = originalSpawner.chunkNE;
		newSpawner.chunkNW = originalSpawner.chunkNW;
		newSpawner.chunkSE = originalSpawner.chunkSE;
		newSpawner.chunkSW = originalSpawner.chunkSW;
		newSpawner.prison = originalSpawner.prison;
		newSpawner.floorLayer = originalSpawner.floorLayer;
		newSpawner.direction = originalSpawner.direction;
		newSpawner.defaultGoal = originalSpawner.defaultGoal;
		newSpawner.protectsProperty = originalSpawner.protectsProperty;
		newSpawner.patrolNum = originalSpawner.patrolNum;
		newSpawner.itemCount = originalSpawner.itemCount;
		newSpawner.lightSize = originalSpawner.lightSize;
		newSpawner.lightSizeMedX = originalSpawner.lightSizeMedX;
		newSpawner.lightSizeMedY = originalSpawner.lightSizeMedY;
		newSpawner.onlyFull = originalSpawner.onlyFull;
		newSpawner.onlyMed = originalSpawner.onlyMed;
		newSpawner.pointNum = originalSpawner.pointNum;
	}

	public void SaveChunk(Chunk myChunk, ChunkData data)
	{
		this.gc = GameObject.Find("GameController").GetComponent<GameController>();
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		Debug.LogError(string.Concat(new object[]
		{
			"HERE1 ",
			text,
			"/Chunks/ - ",
			this.gc.serverPlayer
		}));
		if (!Directory.Exists(text + "/Chunks/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/Chunks/");
		}
		if (!Directory.Exists(text + "/Chunks/"))
		{
			Debug.LogError("Could not create directory");
			return;
		}
		data.chunkName = myChunk.name;
		data.shape = myChunk.shape;
		data.description = myChunk.description;
		data.functionType = myChunk.functionType;
		if (!this.gc.switchVersion)
		{
			if (!this.gc.xboxVersion)
			{
				if (this.gc.usingUWP)
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Create(text + "/Chunks/" + myChunk.name + ".dat");
					binaryFormatter.Serialize(fileStream, data);
					fileStream.Close();
				}
				else
				{
					BinaryFormatter binaryFormatter2 = new BinaryFormatter();
					FileStream fileStream2 = File.Create(text + "/Chunks/Temp.dat");
					if (!File.Exists(text + "/Chunks/" + myChunk.name + ".dat"))
					{
						File.Create(text + "/Chunks/" + myChunk.name + ".dat");
					}
					binaryFormatter2.Serialize(fileStream2, data);
					fileStream2.Close();
					File.Replace(text + "/Chunks/Temp.dat", text + "/Chunks/" + myChunk.name + ".dat", text + "/Chunks/Backup" + myChunk.name + ".dat");
				}
			}
		}
	}

	public void LoadAllChunks()
	{
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/Chunks/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/Chunks/");
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo(text + "/Chunks/");
		FileInfo[] files = directoryInfo2.GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			Debug.Log(fileInfo.Name);
			this.LoadChunk(false, fileInfo.Name);
		}
	}

	public void LoadChunk(bool secondTry, string myFileName)
	{
		this.gc = GameObject.Find("GameController").GetComponent<GameController>();
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (secondTry)
		{
			myFileName = "Backup" + myFileName;
		}
		if (File.Exists(text + "/Chunks/" + myFileName + ".dat"))
		{
			FileStream fileStream = null;
			try
			{
				ChunkData chunkData = null;
				if (!this.gc.switchVersion)
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					fileStream = File.Open(text + "/Chunks/" + myFileName + ".dat", FileMode.Open);
					chunkData = (ChunkData)binaryFormatter.Deserialize(fileStream);
					Debug.LogError(chunkData.chunkName);
					fileStream.Close();
				}
				this.gc.chunkLoadBasic.chunkListBasic.Add(chunkData);
			}
			catch
			{
				if (!secondTry && !this.gc.usingUWP && (!this.gc.consoleVersion || this.gc.fakeConsole))
				{
					Debug.LogError("Failed to Load Chunk, Trying Backup");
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
					this.gc.unlocks.CopyToCorrupted(myFileName, myFileName + ".dat", string.Empty);
					this.LoadChunk(true, myFileName);
				}
				else
				{
					Debug.LogError("Failed to Load Chunk!");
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
					this.gc.unlocks.CopyToCorrupted(myFileName, "Backup" + myFileName + ".dat", string.Empty);
				}
			}
		}
	}
}
