using System;
using System.Collections.Generic;

[Serializable]
public class UnlockSaveData
{
	public List<Unlock> unlocks = new List<Unlock>();

	public List<HighScore> highScores = new List<HighScore>();

	public List<string> customCharacterSlots = new List<string>();

	public InvItemLight storedItem;

	public InvItemLight storedItem2;

	public InvItemLight storedItem3;

	public InvItemLight storedItem4;

	public InvItemLight storedItem5;

	public int totalDeaths;

	public int totalWins;

	public int totalGamesPlayed;

	public int nuggets;

	public string lastDailyRun;

	public bool finishedTutorial;

	public bool viewedReadThis;

	public string currentVersion;

	public List<Unlock>[] loadoutList;

	public List<string>[] rewardConfigConsoleList;

	public List<string>[] traitConfigConsoleList;

	public List<string>[] mutatorConfigConsoleList;
}
