using System;
using System.Collections.Generic;

[Serializable]
public class WorldDataItem
{
	public List<float> xList = new List<float>();

	public List<float> yList = new List<float>();

	public List<string> itemNameList = new List<string>();

	public List<int> itemCountList = new List<int>();

	public List<int> streamingChunkObjectIDList = new List<int>();
}
