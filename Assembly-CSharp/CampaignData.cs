using System;
using System.Collections.Generic;

[Serializable]
public class CampaignData
{
	public string campaignName;

	public string campaignDescription;

	public int numLevels;

	public List<string> levelNameList = new List<string>();

	public List<int> levelThemeList = new List<int>();

	public List<LevelData> levelList = new List<LevelData>();

	public List<string> mutatorList = new List<string>();

	public string character;

	public SaveCharacterData customCharacterData;
}
