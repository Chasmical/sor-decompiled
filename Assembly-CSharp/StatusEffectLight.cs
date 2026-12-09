using System;

[Serializable]
public class StatusEffectLight
{
	public string statusEffectName;

	public int curTime;

	public int prevTime;

	public bool onDisplay;

	public int startTime;

	public bool infiniteTime;

	public bool keepBetweenLevels = true;

	public bool dontRemoveOnDeath;

	public bool removeOnKnockout;
}
