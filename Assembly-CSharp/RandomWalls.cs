using System;
using UnityEngine;

public class RandomWalls
{
	public void fillWalls()
	{
		RandomSelection component = GameObject.Find("GameController").GetComponent<RandomSelection>();
		RandomList randomList = component.CreateRandomList("WallsNormal", "Walls", "Wall");
		component.CreateRandomElement(randomList, "Normal", 17);
		component.CreateRandomElement(randomList, "Wood", 3);
		randomList = component.CreateRandomList("WallsWeak", "Walls", "Wall");
		component.CreateRandomElement(randomList, "Normal", 3);
		component.CreateRandomElement(randomList, "Wood", 3);
		randomList = component.CreateRandomList("WallsStrong", "Walls", "Wall");
		component.CreateRandomElement(randomList, "Normal", 3);
		component.CreateRandomElement(randomList, "Steel", 3);
		randomList = component.CreateRandomList("WallsHideout", "Walls", "Wall");
		component.CreateRandomElement(randomList, "Normal", 3);
		component.CreateRandomElement(randomList, "Steel", 3);
	}
}
