using System;
using UnityEngine;
using UnityEngine.UI;

public class WarningLinearColorSpace : MonoBehaviour
{
	public Text warningText;

	public void Start()
	{
		this.warningText.enabled = QualitySettings.activeColorSpace != ColorSpace.Linear;
	}
}
