using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class TileData
{
	public int chunkID;

	public int privateProperty;

	public int privateProperty2;

	public int prison;

	public bool prisonOpened;

	public bool hole;

	public bool solidObject;

	public bool notRealObject;

	public bool conveyorBelt;

	public bool tracks;

	public bool bush;

	public bool lockdownWall;

	public bool lockdownWallJustWentUp;

	public bool dangerousToWalk;

	public bool water;

	public bool waterEdge;

	public bool ice;

	public bool organic;

	public bool lake;

	public bool arenaFloor;

	public bool incinerator;

	public bool futureHole;

	public bool poisonWaterFake;

	public bool bridge;

	public bool panicRoom;

	public bool wallJustDestroyed;

	public List<string> poisonWaterType = new List<string>();

	public Water waterReal;

	public int waterRealID;

	public string direction = "";

	public int owner;

	public int barsOwner;

	public wallMaterialType wallMaterial;

	public wallMaterialType wallMaterialOriginal;

	public int wallTileBeforeOffset;

	public int wallTileBeforeOffsetTop = -1;

	public int wallMaterialOffset;

	public int wallMaterialOffsetTop;

	public wallSideType wallSide;

	public floorMaterialType floorMaterial;

	public floorMaterialType floorMaterial3;

	public floorMaterialType floorMaterial4;

	public int floorTileBeforeOffset;

	public int floorTileBeforeOffset3;

	public int floorTileBeforeOffset4;

	public int floorMaterialOffset;

	public int floorMaterialOffset3;

	public int floorMaterialOffset4;

	public bool wallFrontVariation;

	public int isNearDoor;

	public bool isNearDoorGeneral;

	public bool isNearAttachedObject;

	public int isNearWindowS;

	public int posX;

	public int posY;

	public bool destroyedWall;

	public bool destroyedWindow;

	public bool spillWater;

	public bool spillOil;

	public bool spillOoze;

	public bool groundFire;

	public int lockdownZone;

	public Vector2 wallSize;

	public Vector2 wallOffset;

	public BoxCollider2D wallCollider;

	public BoxCollider2D wallColliderUnreachable;
}
