using System;
using System.Collections.Generic;

[Serializable]
internal class UnlockSaveData
{
	public List<Unlock> unlocks = new List<Unlock>();

	public List<HighScore> highScores = new List<HighScore>();

	public List<string> customCharacterSlots = new List<string>();

	public int totalDeaths;

	public int totalWins;

	public int nuggets;

	public string lastDailyRun;

	public bool finishedTutorial;

	public bool viewedReadThis;

	public string currentVersion;
}
