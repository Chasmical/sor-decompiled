using System;
using System.Collections.Generic;

[Serializable]
public class WorldDataObject
{
	public List<float> xList = new List<float>();

	public List<float> yList = new List<float>();

	public List<string> objectNameList = new List<string>();

	public List<int> wallDownListX = new List<int>();

	public List<int> wallDownListY = new List<int>();

	public List<int> intList = new List<int>();

	public List<int> intList2 = new List<int>();

	public List<string> stringList = new List<string>();

	public List<string> stringList2 = new List<string>();

	public List<bool> boolList = new List<bool>();

	public List<bool> boolList2 = new List<bool>();

	public List<bool> boolList3 = new List<bool>();

	public List<bool> boolList4 = new List<bool>();

	public List<bool> destroyedList = new List<bool>();

	public List<bool> disappearedList = new List<bool>();

	public List<bool> functionalList = new List<bool>();

	public List<bool> playerAddedList = new List<bool>();

	public List<int> damageTotalList = new List<int>();

	public List<int> streamingChunkObjectIDList = new List<int>();

	public List<string>[] invItemList = new List<string>[3];

	public List<int>[] invItemCountList = new List<int>[3];
}
