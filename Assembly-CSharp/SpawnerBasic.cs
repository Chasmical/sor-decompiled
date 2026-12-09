using System;

[Serializable]
public class SpawnerBasic
{
	public string spawnerName;

	public string spawnerType;

	public int spawnerID;

	public string type = string.Empty;

	public bool levelEditorSpawner;

	public int startingChunk;

	public Chunk startingChunkReal;

	public int oneOfEachChunk;

	public string oneOfEachScene = string.Empty;

	public int allOrNothingChunk;

	public string allOrNothingScene = string.Empty;

	public int multipleInChunk;

	public string multipleInScene = string.Empty;

	public string scenarioChunk = string.Empty;

	public string scenarioChoice = string.Empty;

	public string scenarioScene = string.Empty;

	public int scenarioYes;

	public int scenarioYes2;

	public int allOrNothingYes;

	public int allOrNothingYes2;

	public string mustSpawn = string.Empty;

	public bool skipRotations;

	public int totalNum;

	public float simplePosX;

	public float simplePosY;

	public float myPosX;

	public float myPosY;

	public float myScaleX;

	public float myScaleY;

	public int leftPos;

	public int rightPos;

	public int topPos;

	public int bottomPos;

	public int spawnChance = 100;

	public int spawnChance2;

	public int spawnChance3;

	public bool important;

	public int ownerID;

	public int ownedByID;

	public int extraVar;

	public string extraVarString;

	public string extraVarString2;

	public string extraVarString3;

	public string extraVarString4;

	public bool spawned;

	public bool chunkN;

	public bool chunkS;

	public bool chunkE;

	public bool chunkW;

	public bool chunkNE;

	public bool chunkNW;

	public bool chunkSE;

	public bool chunkSW;

	public int prison;

	public int floorLayer;

	public string direction;

	public string defaultGoal;

	public int protectsProperty;

	public int patrolNum;

	public int itemCount = 1;

	public int lightSize;

	public int lightSizeMedX;

	public int lightSizeMedY;

	public bool onlyFull;

	public bool onlyMed;

	public int pointNum;
}
