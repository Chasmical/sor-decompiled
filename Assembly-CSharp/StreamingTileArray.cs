using System;
using UnityEngine;

public class StreamingTileArray
{
	public TileData[,] tileArray;

	public Chunk chunk;

	public int chunkID;

	public Vector2 pos;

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
}
