using System;
using UnityEngine;

public class SwitchMenus : MonoBehaviour
{
	private GameController gc;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	public bool AccessVirtualKeyboard(string interfaceName, uint maxCharacterCount, string currentText)
	{
		return false;
	}

	public void DismissVirtualKeyboard()
	{
		bool flag = false;
		string empty = string.Empty;
		this.gc.menuGUI.DismissVirtualKeyboard(flag, empty);
	}
}
