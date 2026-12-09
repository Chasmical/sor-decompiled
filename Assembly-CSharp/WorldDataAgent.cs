using System;
using System.Collections.Generic;

[Serializable]
public class WorldDataAgent
{
	public List<float> xList = new List<float>();

	public List<float> yList = new List<float>();

	public List<bool> saveToFile = new List<bool>();

	public List<string> agentNameList = new List<string>();

	public List<bool> deadList = new List<bool>();

	public List<bool> disappearedList = new List<bool>();

	public List<int> healthList = new List<int>();

	public List<bool> wandererList = new List<bool>();

	public List<int> angleList = new List<int>();

	public List<int> streamingChunkObjectIDList = new List<int>();

	public List<AgentRels> relsList = new List<AgentRels>();

	public List<float> originalPosListX = new List<float>();

	public List<float> originalPosListY = new List<float>();

	public List<float> newPosListX = new List<float>();

	public List<float> newPosListY = new List<float>();

	public List<string>[] invItemList = new List<string>[5];

	public List<int>[] invItemCountList = new List<int>[5];
}
