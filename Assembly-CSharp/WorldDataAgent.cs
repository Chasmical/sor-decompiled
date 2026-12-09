using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class WorldDataAgent
{
	public List<float> xList = new List<float>();

	public List<float> yList = new List<float>();

	public List<string> agentNameList = new List<string>();

	public List<bool> deadList = new List<bool>();

	public List<bool> disappearedList = new List<bool>();

	public List<int> healthList = new List<int>();

	public List<bool> wandererList = new List<bool>();

	public List<int> angleList = new List<int>();

	public List<AgentRels> relsList = new List<AgentRels>();

	public List<Vector2> originalPosList = new List<Vector2>();

	public List<Vector2> newPosList = new List<Vector2>();
}
