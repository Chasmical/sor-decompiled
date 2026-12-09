using System;
using System.Collections.Generic;
using Steamworks;

[Serializable]
public class SaveCharacterData
{
	public string characterName;

	public string characterDescription;

	public string bodyType;

	public string bodyColorName;

	public string hairType;

	public string hairColorName;

	public string facialHair = "None";

	public string skinColorName;

	public string legsColorName;

	public string eyesType;

	public string eyesColorName;

	public int endurance;

	public int strength;

	public int accuracy;

	public int speed;

	public string specialAbility;

	public string bigQuest;

	public List<string> traits = new List<string>();

	public List<string> items = new List<string>();

	public string startingHeadPiece;

	public bool exceededPoints;

	public PublishedFileId_t publishedFileID;
}
