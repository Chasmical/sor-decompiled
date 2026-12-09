using System;
using System.Collections.Generic;
using Steamworks;

[Serializable]
public class CampaignData
{
	public string campaignName;

	public string campaignDescription;

	public int numLevels;

	public List<string> levelNameList = new List<string>();

	public List<int> levelThemeList = new List<int>();

	public List<LevelData> levelList = new List<LevelData>();

	public List<ChunkPackData> chunkPackToCampaignList = new List<ChunkPackData>();

	public List<string> mutatorList = new List<string>();

	public bool useOnlyChunkPacks;

	public string character;

	public string character2;

	public string character3;

	public string character4;

	public SaveCharacterData customCharacterData;

	public SaveCharacterData customCharacterData2;

	public SaveCharacterData customCharacterData3;

	public SaveCharacterData customCharacterData4;

	public PublishedFileId_t publishedFileID;

	public string publishedFileName;

	public int versionNum;
}
