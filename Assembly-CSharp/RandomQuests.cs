using System;
using UnityEngine;

public class RandomQuests
{
	public void fillQuests()
	{
		RandomSelection component = GameObject.Find("GameController").GetComponent<RandomSelection>();
		RandomList randomList = component.CreateRandomList("DrugDealerQuests", "Quests", string.Empty);
		component.CreateRandomElement(randomList, "Deliver", 3);
		component.CreateRandomElement(randomList, "Destroy", 3);
		component.CreateRandomElement(randomList, "DestroyAndRetrieve", 3);
		component.CreateRandomElement(randomList, "Escort", 3);
		component.CreateRandomElement(randomList, "GiveStatusEffect", 3);
		component.CreateRandomElement(randomList, "Kill", 3);
		component.CreateRandomElement(randomList, "KillAndRetrieve", 3);
		component.CreateRandomElement(randomList, "PrisonBreak", 3);
		component.CreateRandomElement(randomList, "Rescue", 3);
		component.CreateRandomElement(randomList, "Retrieve", 3);
		component.CreateRandomElement(randomList, "RestrieveDontKill", 3);
		component.CreateRandomElement(randomList, "RoughUp", 3);
		component.CreateRandomElement(randomList, "UseObject", 3);
		randomList = component.CreateRandomList("GangbangerQuests", "Quests", string.Empty);
		component.CreateRandomElement(randomList, "Deliver", 3);
		component.CreateRandomElement(randomList, "Destroy", 3);
		component.CreateRandomElement(randomList, "DestroyAndRetrieve", 3);
		component.CreateRandomElement(randomList, "Escort", 3);
		component.CreateRandomElement(randomList, "GiveStatusEffect", 3);
		component.CreateRandomElement(randomList, "Kill", 3);
		component.CreateRandomElement(randomList, "KillAndRetrieve", 3);
		component.CreateRandomElement(randomList, "PrisonBreak", 3);
		component.CreateRandomElement(randomList, "Rescue", 3);
		component.CreateRandomElement(randomList, "Retrieve", 3);
		component.CreateRandomElement(randomList, "RestrieveDontKill", 3);
		component.CreateRandomElement(randomList, "RoughUp", 3);
		component.CreateRandomElement(randomList, "UseObject", 3);
		randomList = component.CreateRandomList("GangbangerBQuests", "Quests", string.Empty);
		component.CreateRandomElement(randomList, "Deliver", 3);
		component.CreateRandomElement(randomList, "Destroy", 3);
		component.CreateRandomElement(randomList, "DestroyAndRetrieve", 3);
		component.CreateRandomElement(randomList, "Escort", 3);
		component.CreateRandomElement(randomList, "GiveStatusEffect", 3);
		component.CreateRandomElement(randomList, "Kill", 3);
		component.CreateRandomElement(randomList, "KillAndRetrieve", 3);
		component.CreateRandomElement(randomList, "PrisonBreak", 3);
		component.CreateRandomElement(randomList, "Rescue", 3);
		component.CreateRandomElement(randomList, "Retrieve", 3);
		component.CreateRandomElement(randomList, "RestrieveDontKill", 3);
		component.CreateRandomElement(randomList, "RoughUp", 3);
		component.CreateRandomElement(randomList, "UseObject", 3);
		randomList = component.CreateRandomList("ShopkeeperQuests", "Quests", string.Empty);
		component.CreateRandomElement(randomList, "Deliver", 3);
		component.CreateRandomElement(randomList, "Destroy", 3);
		component.CreateRandomElement(randomList, "DestroyAndRetrieve", 3);
		component.CreateRandomElement(randomList, "Escort", 3);
		component.CreateRandomElement(randomList, "GiveStatusEffect", 3);
		component.CreateRandomElement(randomList, "Kill", 3);
		component.CreateRandomElement(randomList, "KillAndRetrieve", 3);
		component.CreateRandomElement(randomList, "PrisonBreak", 3);
		component.CreateRandomElement(randomList, "Rescue", 3);
		component.CreateRandomElement(randomList, "Retrieve", 3);
		component.CreateRandomElement(randomList, "RestrieveDontKill", 3);
		component.CreateRandomElement(randomList, "RoughUp", 3);
		component.CreateRandomElement(randomList, "UseObject", 3);
	}
}
