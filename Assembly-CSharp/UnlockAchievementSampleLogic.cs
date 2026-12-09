using System;
using Microsoft.Xbox;
using UnityEngine;
using UnityEngine.UI;

public class UnlockAchievementSampleLogic : MonoBehaviour
{
	public Text output;

	public void UnlockAchievement()
	{
		XboxSdk.Helpers.UnlockAchievement("1");
		this.output.text = "Unlocking achievement...";
	}
}
