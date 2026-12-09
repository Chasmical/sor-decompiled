using System;
using System.Collections.Generic;

[Serializable]
public class WorldDataFloor
{
	public List<int> xList = new List<int>();

	public List<int> yList = new List<int>();

	public List<bool> destroyedList = new List<bool>();

	public List<floorMaterialType> floorTypeList = new List<floorMaterialType>();
}
