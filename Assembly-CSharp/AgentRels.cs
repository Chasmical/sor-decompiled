using System;
using System.Collections.Generic;

[Serializable]
public class AgentRels
{
	public List<int> alignedList = new List<int>();

	public List<int> loyalList = new List<int>();

	public List<int> friendlyList = new List<int>();

	public List<int> submissiveList = new List<int>();

	public List<int> neutralList = new List<int>();

	public List<int> annoyedList = new List<int>();

	public List<int> hostileList = new List<int>();
}
