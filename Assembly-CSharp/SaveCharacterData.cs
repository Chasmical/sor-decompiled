using System;
using System.Collections.Generic;

[Serializable]
internal class SaveCharacterData
{
	public string characterName;

	public string characterDescription;

	public string bodyType;

	public string bodyColor;

	public string hairType;

	public string hairColor;

	public string facialHair;

	public string skinColor;

	public string legsColor;

	public int endurance;

	public int strength;

	public int accuracy;

	public int speed;

	public string specialAbility;

	public List<string> traits = new List<string>();

	public List<string> items = new List<string>();
}
