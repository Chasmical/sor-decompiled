using System;
using UnityEngine.UI;

[Serializable]
public class LevelEditorTile
{
	public Image icon;

	private Image selectionBox;

	public Image selectionIcon;

	private Text text1;

	private Text text2;

	public bool tileFilled;

	public string tileType;

	public string tileTypeSpecific;

	public float posX;

	public float posY;

	public int totalNum;

	public tk2dTileMap tileMap;

	public tk2dSpriteCollectionData spriteCollectionData;

	public string tileName;

	public int spawnChance;

	public int spawnChance2;

	public int spawnChance3;

	public int important;

	public int ownedByID;

	public int ownerID;

	public int extraVar;

	public string extraVarString;

	public string extraVarString2;

	public string extraVarString3;

	public string extraVarString4;

	public int multipleInChunk;

	public int prison;

	public int floorLayer;

	public int protectsProperty;

	public int patrolNum;

	public int pointNum;

	public int objectCount;

	public string oneOfEachScene;

	public string direction;

	public string defaultGoal;

	public int lightSize;

	public int lightSizeMedX;

	public int lightSizeMedY;

	public int onlyFull;

	public int onlyMed;

	public int rotation;

	public int directionX;

	public int directionY;

	public string scenarioChunk;

	public string scenarioChoice;

	public bool spawnDifficulty1;

	public int chunkID;

	public int chunkShape;

	public bool chunkMainTile;

	public string description;

	public string specificQuest;

	public int groupNum;
}
