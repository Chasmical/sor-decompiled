using System;
using System.Collections.Generic;

[Serializable]
public class LevelData
{
	public string levelName;

	public List<ChunkData> chunkList = new List<ChunkData>();

	public List<LevelEditorTileChunk> chunkTiles = new List<LevelEditorTileChunk>();

	public List<string> levelFeatures = new List<string>();

	public List<string> levelMutators = new List<string>();

	public string levelDisaster;

	public string levelMusic;

	public int levelDifficulty;

	public bool randomizeLevelContent;

	public bool randomizeQuests;

	public int levelTheme;
}
