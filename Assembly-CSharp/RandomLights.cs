using System;
using UnityEngine;

public class RandomLights
{
	public void fillLights()
	{
		RandomSelection component = GameObject.Find("ScriptObject").GetComponent<RandomSelection>();
		RandomList randomList = component.CreateRandomList("BarLight", "Lights", "");
		component.CreateRandomElement(randomList, "WhiteLight", 1);
		component.CreateRandomElement(randomList, "HomeLight", 1);
		component.CreateRandomElement(randomList, "RedLight", 1);
		component.CreateRandomElement(randomList, "PinkLight", 1);
		component.CreateRandomElement(randomList, "BlueLight", 1);
		component.CreateRandomElement(randomList, "PurpleLight", 1);
		component.CreateRandomElement(randomList, "CyanLight", 1);
		randomList = component.CreateRandomList("BarMoodLight", "Lights", "");
		component.CreateRandomElement(randomList, "RedLight", 1);
		component.CreateRandomElement(randomList, "PinkLight", 1);
		component.CreateRandomElement(randomList, "BlueLight", 1);
		component.CreateRandomElement(randomList, "PurpleLight", 1);
		component.CreateRandomElement(randomList, "CyanLight", 1);
		randomList = component.CreateRandomList("DanceFloorLight", "Lights", "");
		component.CreateRandomElement(randomList, "RedLight", 1);
		component.CreateRandomElement(randomList, "PinkLight", 1);
		component.CreateRandomElement(randomList, "BlueLight", 1);
		component.CreateRandomElement(randomList, "PurpleLight", 1);
		component.CreateRandomElement(randomList, "CyanLight", 1);
		randomList = component.CreateRandomList("CasinoLight", "Lights", "");
		component.CreateRandomElement(randomList, "RedLight", 1);
		component.CreateRandomElement(randomList, "PinkLight", 1);
		component.CreateRandomElement(randomList, "PurpleLight", 1);
		randomList = component.CreateRandomList("ShadyInteriorLight", "Lights", "");
		component.CreateRandomElement(randomList, "RedLight", 1);
		component.CreateRandomElement(randomList, "PinkLight", 1);
		component.CreateRandomElement(randomList, "BlueLight", 1);
		component.CreateRandomElement(randomList, "PurpleLight", 1);
		component.CreateRandomElement(randomList, "CyanLight", 1);
		randomList = component.CreateRandomList("ShadyInteriorLightLevel3", "Lights", "");
		component.CreateRandomElement(randomList, "CyanGreenLight", 1);
		component.CreateRandomElement(randomList, "GreenLight", 1);
		randomList = component.CreateRandomList("HomeLightVaried", "Lights", "");
		component.CreateRandomElement(randomList, "HomeLight", 1);
		randomList = component.CreateRandomList("PrisonLight", "Lights", "");
		component.CreateRandomElement(randomList, "WhiteLight", 1);
		component.CreateRandomElement(randomList, "LabLight", 1);
		randomList = component.CreateRandomList("ArenaLight", "Lights", "");
		component.CreateRandomElement(randomList, "PinkWhiteLight", 1);
		randomList = component.CreateRandomList("PoliceStationLight", "Lights", "");
		component.CreateRandomElement(randomList, "WhiteLight", 1);
		component.CreateRandomElement(randomList, "LabLight", 1);
		component.CreateRandomElement(randomList, "BlueLight", 1);
		component.CreateRandomElement(randomList, "CyanLight", 1);
		randomList = component.CreateRandomList("CaveLight", "Lights", "");
		component.CreateRandomElement(randomList, "CyanLight", 1);
		component.CreateRandomElement(randomList, "LightBlueLight", 1);
		component.CreateRandomElement(randomList, "CyanGreenLight", 1);
		randomList = component.CreateRandomList("MilitaryOutpostLight", "Lights", "");
		component.CreateRandomElement(randomList, "RedLight", 1);
		component.CreateRandomElement(randomList, "PinkLight", 1);
		component.CreateRandomElement(randomList, "BlueLight", 1);
		component.CreateRandomElement(randomList, "PurpleLight", 1);
		component.CreateRandomElement(randomList, "CyanLight", 1);
	}
}
