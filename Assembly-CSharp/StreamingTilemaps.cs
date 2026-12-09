using System;
using System.Collections.Generic;
using UnityEngine;

public class StreamingTilemaps
{
	public List<GameObject> tilemapStreamingObjects = new List<GameObject>();

	public tk2dTileMap tilemapWalls;

	public tk2dTileMap tilemapWallTops;

	public tk2dTileMap tilemapFloors;

	public tk2dTileMap tilemapFloors2;

	public tk2dTileMap tilemapFloors3;

	public tk2dTileMap tilemapFloors4;

	public tk2dTileMap tilemapLiquid;

	public tk2dTileMap tilemapShadows;

	public StreamingTilemaps tilemapsN;

	public StreamingTilemaps tilemapsS;

	public StreamingTilemaps tilemapsE;

	public StreamingTilemaps tilemapsW;

	public StreamingTilemaps tilemapsNE;

	public StreamingTilemaps tilemapsNW;

	public StreamingTilemaps tilemapsSE;

	public StreamingTilemaps tilemapsSW;

	public bool hasTilemapsN;

	public bool hasTilemapsS;

	public bool hasTilemapsE;

	public bool hasTilemapsW;

	public bool hasTilemapsNE;

	public bool hasTilemapsNW;

	public bool hasTilemapsSE;

	public bool hasTilemapsSW;

	public StreamingTileArray streamingTileArray;

	public Chunk chunk;

	public int chunkID;

	public int chunkShape;

	public int chunkDirX;

	public int chunkDirY;

	public int chunkRotate;

	public Vector2 pos;

	public Vector2 worldChunkPos;
}
