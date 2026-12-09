using System;
using UnityEngine;

public class StreamingTileArray
{
	public TileData[,] tileArray;

	public Chunk chunk;

	public int chunkID;

	public int chunkShape;

	public int chunkDirX;

	public int chunkDirY;

	public int chunkRotate;

	public Vector2 pos;

	public Vector2 worldChunkPos;

	public StreamingTileArray tileArrayN;

	public StreamingTileArray tileArrayS;

	public StreamingTileArray tileArrayE;

	public StreamingTileArray tileArrayW;

	public StreamingTileArray tileArrayNE;

	public StreamingTileArray tileArrayNW;

	public StreamingTileArray tileArraySE;

	public StreamingTileArray tileArraySW;

	public bool hasTileArrayN;

	public bool hasTileArrayS;

	public bool hasTileArrayE;

	public bool hasTileArrayW;

	public bool hasTileArrayNE;

	public bool hasTileArrayNW;

	public bool hasTileArraySE;

	public bool hasTileArraySW;

	public StreamingTilemaps streamingTileMaps;

	public void RevertAllVars()
	{
		this.chunk = null;
		this.chunkID = 0;
		this.chunkShape = 0;
		this.chunkDirX = 0;
		this.chunkDirY = 0;
		this.chunkRotate = 0;
		this.pos = Vector2.zero;
		this.worldChunkPos = Vector2.zero;
		this.tileArrayN = null;
		this.tileArrayS = null;
		this.tileArrayE = null;
		this.tileArrayW = null;
		this.tileArrayNE = null;
		this.tileArrayNW = null;
		this.tileArraySE = null;
		this.tileArraySW = null;
		this.hasTileArrayN = false;
		this.hasTileArrayS = false;
		this.hasTileArrayE = false;
		this.hasTileArrayW = false;
		this.hasTileArrayNE = false;
		this.hasTileArrayNW = false;
		this.hasTileArraySE = false;
		this.hasTileArraySW = false;
		this.streamingTileMaps = null;
	}
}
