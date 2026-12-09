using System;

[Serializable]
public class LevelEditorTileChunk
{
	public bool tileFilled;

	public float posX;

	public float posY;

	public string tileName;

	public int rotation;

	public int directionX;

	public int directionY;

	public int chunkID;

	public int chunkShape;

	public bool chunkMainTile;

	public string description;

	public string specificQuest;
}
