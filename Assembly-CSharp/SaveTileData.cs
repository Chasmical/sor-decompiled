using System;
using System.Collections.Generic;

[Serializable]
public class SaveTileData
{
	public Dictionary<string, WorldDataWall> saveWorldDataWall;

	public Dictionary<string, WorldDataFloor> saveWorldDataFloor;

	public Dictionary<string, WorldDataObject> saveWorldDataObject;

	public Dictionary<string, WorldDataAgent> saveWorldDataAgent;

	public Dictionary<string, WorldDataItem> saveWorldDataItem;

	public Dictionary<string, WorldDataLight> saveWorldDataLight;

	public int streamingChunkObjectIDScattered;

	public List<QuestLight> questLights = new List<QuestLight>();
}
