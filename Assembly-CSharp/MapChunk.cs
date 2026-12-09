using System;

[Serializable]
public class MapChunk
{
	public int posX;

	public int posY;

	public bool filled;

	public bool exitN;

	public bool exitS;

	public bool exitE;

	public bool exitW;

	public bool blockedN;

	public bool blockedS;

	public bool blockedE;

	public bool blockedW;

	public bool doorN;

	public bool doorS;

	public bool doorE;

	public bool doorW;

	public int chunkID;

	public string special = string.Empty;

	public string functionType = string.Empty;

	public string challenge;

	public int sector;

	public bool customLevelChunk;

	public bool chunkMainTile;

	public string chunkName;

	public int chunkShape;

	public string chunkDirX;

	public string chunkDirY;

	public int chunkRotate;

	public bool randomTile;

	public string specificQuest;
}
