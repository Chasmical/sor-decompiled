using System;
using System.Collections.Generic;

[Serializable]
public class WorldDataObject
{
	public List<int> xList = new List<int>();

	public List<int> yList = new List<int>();

	public List<string> objectNameList = new List<string>();

	public List<int> wallDownListX = new List<int>();

	public List<int> wallDownListY = new List<int>();

	public List<int> intList = new List<int>();

	public List<string> stringList = new List<string>();

	public List<bool> destroyedList = new List<bool>();

	public List<int> damageTotalList = new List<int>();
}
