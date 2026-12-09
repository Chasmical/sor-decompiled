using System;
using System.Collections.Generic;

[Serializable]
public class TileData
{
	public int chunkID;

	public int privateProperty;

	public int prison;

	public bool prisonOpened;

	public bool hole;

	public bool conveyorBelt;

	public bool tracks;

	public bool dangerousToWalk;

	public bool water;

	public bool ice;

	public bool organic;

	public bool lake;

	public bool incinerator;

	public bool poisonWaterFake;

	public List<string> poisonWaterType = new List<string>();

	public Water waterReal;

	public string direction = string.Empty;

	public int owner;

	public int barsOwner;

	public string wallMaterial = string.Empty;

	public int wallTileBeforeOffset;

	public int wallTileBeforeOffsetTop = -1;

	public int wallMaterialOffset;

	public int wallMaterialOffsetTop;

	public string wallSide = string.Empty;

	public string floorMaterial = string.Empty;

	public string floorMaterial3 = string.Empty;

	public string floorMaterial4 = string.Empty;

	public int floorTileBeforeOffset;

	public int floorTileBeforeOffset3;

	public int floorTileBeforeOffset4;

	public int floorMaterialOffset;

	public int floorMaterialOffset3;

	public int floorMaterialOffset4;

	public bool wallFrontVariation;

	public int isNearDoor;

	public bool isNearDoorGeneral;

	public int isNearWindowS;

	public int posX;

	public int posY;

	public bool destroyedWall;

	public bool destroyedWindow;

	public bool spillWater;

	public bool spillOil;

	public bool groundFire;
}
