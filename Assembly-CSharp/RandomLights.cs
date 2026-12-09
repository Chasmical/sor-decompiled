using System;
using UnityEngine;

public class RandomLights
{
	public void fillLights()
	{
		RandomSelection component = GameObject.Find("GameController").GetComponent<RandomSelection>();
		RandomList randomList = component.CreateRandomList("BarLight", "Lights", string.Empty);
		component.CreateRandomElement(randomList, "WhiteLight", 1);
		component.CreateRandomElement(randomList, "HomeLight", 1);
		component.CreateRandomElement(randomList, "RedLight", 1);
		component.CreateRandomElement(randomList, "PinkLight", 1);
		component.CreateRandomElement(randomList, "BlueLight", 1);
		component.CreateRandomElement(randomList, "PurpleLight", 1);
		component.CreateRandomElement(randomList, "CyanLight", 1);
		randomList = component.CreateRandomList("BarMoodLight", "Lights", string.Empty);
		component.CreateRandomElement(randomList, "RedLight", 1);
		component.CreateRandomElement(randomList, "PinkLight", 1);
		component.CreateRandomElement(randomList, "BlueLight", 1);
		component.CreateRandomElement(randomList, "PurpleLight", 1);
		component.CreateRandomElement(randomList, "CyanLight", 1);
		randomList = component.CreateRandomList("DanceFloorLight", "Lights", string.Empty);
		component.CreateRandomElement(randomList, "RedLight", 1);
		component.CreateRandomElement(randomList, "PinkLight", 1);
		component.CreateRandomElement(randomList, "BlueLight", 1);
		component.CreateRandomElement(randomList, "PurpleLight", 1);
		component.CreateRandomElement(randomList, "CyanLight", 1);
		randomList = component.CreateRandomList("CasinoLight", "Lights", string.Empty);
		component.CreateRandomElement(randomList, "RedLight", 1);
		component.CreateRandomElement(randomList, "PinkLight", 1);
		component.CreateRandomElement(randomList, "PurpleLight", 1);
		randomList = component.CreateRandomList("ShadyInteriorLight", "Lights", string.Empty);
		component.CreateRandomElement(randomList, "RedLight", 1);
		component.CreateRandomElement(randomList, "PinkLight", 1);
		component.CreateRandomElement(randomList, "BlueLight", 1);
		component.CreateRandomElement(randomList, "PurpleLight", 1);
		component.CreateRandomElement(randomList, "CyanLight", 1);
		randomList = component.CreateRandomList("ShadyInteriorLightLevel3", "Lights", string.Empty);
		component.CreateRandomElement(randomList, "CyanGreenLight", 1);
		component.CreateRandomElement(randomList, "GreenLight", 1);
		randomList = component.CreateRandomList("HomeLightVaried", "Lights", string.Empty);
		component.CreateRandomElement(randomList, "HomeLight", 1);
		randomList = component.CreateRandomList("PrisonLight", "Lights", string.Empty);
		component.CreateRandomElement(randomList, "WhiteLight", 1);
		component.CreateRandomElement(randomList, "LabLight", 1);
		randomList = component.CreateRandomList("ArenaLight", "Lights", string.Empty);
		component.CreateRandomElement(randomList, "WhiteLight", 1);
		component.CreateRandomElement(randomList, "LabLight", 1);
		component.CreateRandomElement(randomList, "HomeLight", 1);
		randomList = component.CreateRandomList("PoliceStationLight", "Lights", string.Empty);
		component.CreateRandomElement(randomList, "WhiteLight", 1);
		component.CreateRandomElement(randomList, "LabLight", 1);
		component.CreateRandomElement(randomList, "BlueLight", 1);
		component.CreateRandomElement(randomList, "CyanLight", 1);
		randomList = component.CreateRandomList("CaveLight", "Lights", string.Empty);
		component.CreateRandomElement(randomList, "RedLight", 1);
		component.CreateRandomElement(randomList, "PinkLight", 1);
		component.CreateRandomElement(randomList, "BlueLight", 1);
		component.CreateRandomElement(randomList, "PurpleLight", 1);
		component.CreateRandomElement(randomList, "CyanLight", 1);
		randomList = component.CreateRandomList("MilitaryOutpostLight", "Lights", string.Empty);
		component.CreateRandomElement(randomList, "RedLight", 1);
		component.CreateRandomElement(randomList, "PinkLight", 1);
		component.CreateRandomElement(randomList, "BlueLight", 1);
		component.CreateRandomElement(randomList, "PurpleLight", 1);
		component.CreateRandomElement(randomList, "CyanLight", 1);
	}
}
