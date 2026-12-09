using System;
using System.Collections.Generic;

[Serializable]
public class WorldDataWall
{
	public List<int> xList = new List<int>();

	public List<int> yList = new List<int>();

	public List<bool> destroyedList = new List<bool>();

	public List<wallMaterialType> wallTypeList = new List<wallMaterialType>();
}
