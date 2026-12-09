using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

[Serializable]
public class Unlock : IComparable<Unlock>
{
	public static int extraCount;

	public static int homeBaseCount;

	public static int agentCount;

	public static int bigQuestCount;

	public static int challengeCount;

	public static int floorCount;

	public static int traitCount;

	public static int traitCountCharacterCreation;

	public static int abilityCount;

	public static int itemCount;

	public static int itemCountCharacterCreation;

	public static int itemCountFree;

	public static int loadoutCount;

	public static int achievementCount;

	public string unlockName;

	public string unlockNameType;

	public string unlockDescriptionType;

	public string unlockType;

	public bool unlocked;

	public bool nowAvailable;

	public bool onlyInCharacterCreation;

	public bool freeItem;

	public bool notActive;

	public bool unavailable;

	public bool removal;

	public string replacing;

	public bool isUpgrade;

	public bool cantSwap;

	public bool cantLose;

	public bool dcUnlock;

	public int progressCount;

	public List<string> progressList = new List<string>();

	public List<string> agents = new List<string>();

	public List<string> categories = new List<string>();

	public List<string> specialAbilities = new List<string>();

	public List<string> leadingTraits = new List<string>();

	public List<string> leadingItems = new List<string>();

	public List<string> leadingBigQuests = new List<string>();

	public List<string> prerequisites = new List<string>();

	public List<string> cancellations = new List<string>();

	public List<string> recommendations = new List<string>();

	public string upgrade;

	public int cost;

	public int cost2;

	public int cost3;

	public bool notOnClient;

	public Unlock(string myName, string myType, bool isUnlocked)
	{
		this.CreateUnlock(myName, myType, isUnlocked, 0, 0, 0);
	}

	public Unlock(string myName, string myType, bool isUnlocked, int myCost)
	{
		this.CreateUnlock(myName, myType, isUnlocked, myCost, 0, 0);
	}

	public Unlock(string myName, string myType, bool isUnlocked, int myCost, int myCost2)
	{
		this.CreateUnlock(myName, myType, isUnlocked, myCost, myCost2, 0);
	}

	public Unlock(string myName, string myType, bool isUnlocked, int myCost, int myCost2, int myCost3)
	{
		this.CreateUnlock(myName, myType, isUnlocked, myCost, myCost2, myCost3);
	}

	public void CreateUnlock(string myName, string myType, bool isUnlocked, int myCost, int myCost2, int myCost3)
	{
		this.unlockName = myName;
		this.unlockType = myType;
		this.unlocked = isUnlocked;
		this.cost = myCost;
		this.cost2 = myCost2;
		this.cost3 = myCost3;
		switch (myType)
		{
		case "Item":
			this.unlockNameType = "Item";
			this.unlockDescriptionType = "Description";
			break;
		case "Challenge":
			this.unlockNameType = "Unlock";
			this.unlockDescriptionType = "Unlock";
			break;
		case "Agent":
			this.unlockNameType = "Agent";
			this.unlockDescriptionType = "Description";
			break;
		case "BigQuest":
			this.unlockNameType = "Unlock";
			this.unlockDescriptionType = "Description";
			break;
		case "Loadout":
			this.unlockNameType = "Item";
			this.unlockDescriptionType = "Description";
			break;
		case "Ability":
			this.unlockNameType = "Item";
			this.unlockDescriptionType = "Description";
			break;
		case "Trait":
			this.unlockNameType = "StatusEffect";
			this.unlockDescriptionType = "Description";
			break;
		case "Floor":
			this.unlockNameType = "Interface";
			this.unlockDescriptionType = "Unlock";
			break;
		}
	}

	public int CompareTo(Unlock otherUnlock)
	{
		GameController gameController = GameController.gameController;
		if (gameController.mainGUI.openedCharacterCreation)
		{
			if (this.unlockNameType == "Agent")
			{
				return gameController.nameDB.GetName(this.unlockName, "Agent").CompareTo(gameController.nameDB.GetName(otherUnlock.unlockName, "Agent"));
			}
			if (gameController.mainGUI.characterCreationScript.sortByName)
			{
				return gameController.nameDB.GetName(this.unlockName, this.unlockNameType).CompareTo(gameController.nameDB.GetName(otherUnlock.unlockName, this.unlockNameType));
			}
			if (this.cost3 > otherUnlock.cost3)
			{
				return 1;
			}
			if (this.cost3 == otherUnlock.cost3)
			{
				return gameController.nameDB.GetName(this.unlockName, this.unlockNameType).CompareTo(gameController.nameDB.GetName(otherUnlock.unlockName, this.unlockNameType));
			}
			return -1;
		}
		else if (gameController.mainGUI.scrollingMenuScript.loadingLoadouts)
		{
			if (this.cost2 > otherUnlock.cost2)
			{
				return 1;
			}
			if (this.cost2 == otherUnlock.cost2)
			{
				return gameController.nameDB.GetName(this.unlockName, this.unlockNameType).CompareTo(gameController.nameDB.GetName(otherUnlock.unlockName, this.unlockNameType));
			}
			return -1;
		}
		else
		{
			if (this.unlocked || this.cost == 0)
			{
				string text = this.unlockName;
				string text2 = otherUnlock.unlockName;
				if (text.Contains("NoD_"))
				{
					string text3 = Regex.Replace(text, "NoD_", string.Empty);
					text = gameController.nameDB.GetName("Remove", "Interface") + " - " + gameController.nameDB.GetName("LevelFeeling" + text3 + "_Name", "Interface");
				}
				else
				{
					text = gameController.nameDB.GetName(this.unlockName, this.unlockNameType);
				}
				if (text2.Contains("NoD_"))
				{
					string text4 = Regex.Replace(text2, "NoD_", string.Empty);
					text2 = gameController.nameDB.GetName("Remove", "Interface") + " - " + gameController.nameDB.GetName("LevelFeeling" + text4 + "_Name", "Interface");
				}
				else
				{
					text2 = gameController.nameDB.GetName(otherUnlock.unlockName, this.unlockNameType);
				}
				return text.CompareTo(text2);
			}
			if (this.cost > otherUnlock.cost)
			{
				return 1;
			}
			if (this.cost == otherUnlock.cost)
			{
				return gameController.nameDB.GetName(this.unlockName, this.unlockNameType).CompareTo(gameController.nameDB.GetName(otherUnlock.unlockName, this.unlockNameType));
			}
			return -1;
		}
	}
}
