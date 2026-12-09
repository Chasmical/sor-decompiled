using System;
using System.Collections.Generic;

public class MatchInfoSnapshot
{
	public string name { get; }

	public int averageEloScore { get; }

	public int maxSize { get; }

	public int currentSize { get; }

	public bool isPrivate { get; }

	public Dictionary<string, long> matchAttributes { get; }

	public List<MatchInfoDirectConnectSnapshot> directConnectInfos { get; }
}
