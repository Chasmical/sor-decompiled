using System;
using System.Collections.Generic;

[Serializable]
public class LevelData
{
	public string levelName;

	public List<ChunkData> chunkList = new List<ChunkData>();

	public List<LevelEditorTile> chunkTiles = new List<LevelEditorTile>();
}
