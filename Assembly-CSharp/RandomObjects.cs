using System;
using UnityEngine;

public class RandomObjects
{
	public void fillObjects()
	{
		RandomSelection component = GameObject.Find("GameController").GetComponent<RandomSelection>();
		RandomList randomList = component.CreateRandomList("ChestGood", "Objects", "Objects");
		component.CreateRandomElement(randomList, "ChestBasic", 15);
		component.CreateRandomElement(randomList, "Safe", 5);
		randomList = component.CreateRandomList("ImportantObject", "Objects", "Objects");
		component.CreateRandomElement(randomList, "ChestGood", 5);
		component.CreateRandomElement(randomList, "Generator", 5);
		component.CreateRandomElement(randomList, "Crate", 5);
		randomList = component.CreateRandomList("ImportantObjectNoChests", "Objects", "Objects");
		component.CreateRandomElement(randomList, "Generator", 5);
		randomList = component.CreateRandomList("VendingMachine", "Objects", "Objects");
		component.CreateRandomElement(randomList, "PawnShopMachine", 9);
		component.CreateRandomElement(randomList, "AmmoDispenser", 9);
		component.CreateRandomElement(randomList, "CloneMachine", 3);
		component.CreateRandomElement(randomList, "SlotMachine", 6);
		component.CreateRandomElement(randomList, "CapsuleMachine", 3);
		component.CreateRandomElement(randomList, "LoadoutMachine", 3);
		component.CreateRandomElement(randomList, "ATMMachine", 3);
		randomList = component.CreateRandomList("WellFountain", "Objects", "Objects");
		component.CreateRandomElement(randomList, "Well", 9);
		component.CreateRandomElement(randomList, "Fountain", 9);
	}
}
