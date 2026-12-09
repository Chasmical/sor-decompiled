using System;
using System.Collections.Generic;

[Serializable]
public class ConfigSaveData
{
	public string configName;

	public List<string> activeElements = new List<string>();
}
