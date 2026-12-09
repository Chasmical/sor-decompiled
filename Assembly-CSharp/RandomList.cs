using System;
using System.Collections.Generic;

[Serializable]
public class RandomList
{
	public string rName;

	public string rCategory;

	public string rObjectType;

	public List<RandomElement> elementList = new List<RandomElement>();

	public List<RandomElement> elementListDefinition = new List<RandomElement>();
}
