using System;
using UnityEngine;

public class RandomObjectItems
{
	public void fillObjectItems()
	{
		RandomSelection component = GameObject.Find("ScriptObject").GetComponent<RandomSelection>();
		RandomList randomList = component.CreateRandomList("ChestBasic1", "Items", "Object");
		component.CreateRandomElement(randomList, "ItemTier2", 6);
		component.CreateRandomElement(randomList, "ItemTier3", 3);
		randomList = component.CreateRandomList("ChestBasic2", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", component.emptyStandard2);
		component.CreateRandomElement(randomList, "ItemTier2", (int)Mathf.Round((float)(10 - component.emptyStandard2) * 0.6666667f));
		component.CreateRandomElement(randomList, "ItemTier3", (int)Mathf.Round((float)(10 - component.emptyStandard2) * 0.33333334f));
		randomList = component.CreateRandomList("ChestBasic3", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", component.emptyStandard3);
		component.CreateRandomElement(randomList, "ItemTier2", (int)Mathf.Round((float)(10 - component.emptyStandard3) * 0.6666667f));
		component.CreateRandomElement(randomList, "ItemTier3", (int)Mathf.Round((float)(10 - component.emptyStandard3) * 0.33333334f));
		randomList = component.CreateRandomList("Fountain1", "Items", "Object");
		component.CreateRandomElement(randomList, "Money", 3);
		randomList = component.CreateRandomList("Fountain2", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", component.emptyStandard2);
		component.CreateRandomElement(randomList, "Money", 10 - component.emptyStandard2);
		randomList = component.CreateRandomList("Fountain3", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", component.emptyStandard3);
		randomList = component.CreateRandomList("Refrigerator1", "Items", "Object");
		component.CreateRandomElement(randomList, "Food", 3);
		randomList = component.CreateRandomList("Refrigerator2", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", component.emptyStandard2);
		component.CreateRandomElement(randomList, "Food", 10 - component.emptyStandard2);
		randomList = component.CreateRandomList("Refrigerator3", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", component.emptyStandard3);
		component.CreateRandomElement(randomList, "Food", 10 - component.emptyStandard3);
		randomList = component.CreateRandomList("RefrigeratorCannibal1", "Items", "Object");
		component.CreateRandomElement(randomList, "Alcohol", 3);
		randomList = component.CreateRandomList("RefrigeratorCannibal2", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", component.emptyStandard2);
		component.CreateRandomElement(randomList, "Alcohol", 10 - component.emptyStandard2);
		randomList = component.CreateRandomList("RefrigeratorCannibal3", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", component.emptyStandard3);
		component.CreateRandomElement(randomList, "Alcohol", 10 - component.emptyStandard3);
		randomList = component.CreateRandomList("Safe1", "Items", "Object");
		component.CreateRandomElement(randomList, "ItemTier3", 3);
		randomList = component.CreateRandomList("Safe2", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", component.emptyStandard2);
		component.CreateRandomElement(randomList, "ItemTier3", 10 - component.emptyStandard2);
		randomList = component.CreateRandomList("Safe3", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", component.emptyStandard3);
		component.CreateRandomElement(randomList, "ItemTier3", 10 - component.emptyStandard3);
		randomList = component.CreateRandomList("SlotMachine1", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", 3);
		randomList = component.CreateRandomList("SlotMachine2", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", component.emptyStandard2);
		randomList = component.CreateRandomList("SlotMachine3", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", component.emptyStandard3);
		randomList = component.CreateRandomList("TrashCan1", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", 4);
		component.CreateRandomElement(randomList, "ItemTier1", 6);
		randomList = component.CreateRandomList("TrashCan2", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", component.emptyStandard2 + 3);
		randomList = component.CreateRandomList("TrashCan3", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", component.emptyStandard3 + 3);
		randomList = component.CreateRandomList("Lamp1", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", 8);
		component.CreateRandomElement(randomList, "ItemTier1", 3);
		randomList = component.CreateRandomList("Lamp2", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", component.emptyStandard2 + 3);
		randomList = component.CreateRandomList("Lamp3", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", component.emptyStandard3 + 3);
		randomList = component.CreateRandomList("VendorCart1", "Items", "Object");
		component.CreateRandomElement(randomList, "Food", 3);
		component.CreateRandomElement(randomList, "Alcohol", 3);
		randomList = component.CreateRandomList("VendorCart2", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", component.emptyStandard2 + 3);
		randomList = component.CreateRandomList("VendorCart3", "Items", "Object");
		component.CreateRandomElement(randomList, "Empty", component.emptyStandard3 + 3);
	}
}
