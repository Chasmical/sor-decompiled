using System;
using System.Collections.Generic;

[Serializable]
public class ChunkData
{
	public string chunkName;

	public int shape;

	public string description;

	public string functionType;

	public List<SpawnerBasic> spawnerList = new List<SpawnerBasic>();

	public List<SaveCharacterData> customCharacterList = new List<SaveCharacterData>();

	public bool userCreated;
}
