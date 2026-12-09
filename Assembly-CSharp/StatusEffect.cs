using System;
using UnityEngine;

[Serializable]
public class StatusEffect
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

	public Agent causingAgent;

	public Coroutine effectCoroutine;
}
