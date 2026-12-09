using System;
using System.Collections;
using UnityEngine;

public class MouseCursorSet : MonoBehaviour
{
	public GameController gc;

	public GameResources gr;

	public bool showingInterface;

	public bool overInterface;

	public bool itemTargeting;

	public MainGUI mainGUI;

	public WorldSpaceGUI worldSpaceGUI;

	private Texture2D cursorNormal;

	private Texture2D cursorNormalRed;

	private Texture2D cursorTarget;

	private Texture2D cursorTarget2;

	private Texture2D cursorTargetHighlight;

	public string curCursor;

	private bool realStarted;

	private void Start()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		base.StartCoroutine(this.YieldUntilMultStart());
	}

	private IEnumerator YieldUntilMultStart()
	{
		while (!this.gc.gameEventsStarted)
		{
			yield return null;
		}
		this.RealStart();
		yield break;
	}

	public void RealStart()
	{
		this.realStarted = true;
		this.mainGUI = this.gc.playerAgent.mainGUI;
		this.worldSpaceGUI = this.gc.playerAgent.worldSpaceGUI;
		this.cursorNormal = this.gr.mouseCursors[0];
		this.cursorNormalRed = this.gr.mouseCursors[5];
		this.cursorTarget = this.gr.mouseCursors[1];
		this.cursorTarget2 = this.gr.mouseCursors[2];
		this.cursorTargetHighlight = this.gr.mouseCursors[3];
	}

	public void SetCursor(string cursorType)
	{
		if (this.curCursor != cursorType)
		{
			this.curCursor = cursorType;
			if (cursorType != null)
			{
				if (!(cursorType == "Normal"))
				{
					if (!(cursorType == "NormalRed"))
					{
						if (!(cursorType == "Target"))
						{
							if (!(cursorType == "Target2"))
							{
								if (cursorType == "TargetHighlight")
								{
									Cursor.SetCursor(this.cursorTargetHighlight, new Vector2(32f, 32f), CursorMode.Auto);
									this.gc.SetCursorLocked(true);
								}
							}
							else
							{
								Cursor.SetCursor(this.cursorTarget2, new Vector2(32f, 32f), CursorMode.Auto);
								this.gc.SetCursorLocked(true);
							}
						}
						else
						{
							Cursor.SetCursor(this.cursorTarget, new Vector2(32f, 32f), CursorMode.Auto);
							this.gc.SetCursorLocked(true);
						}
					}
					else
					{
						Cursor.SetCursor(this.cursorNormalRed, Vector2.zero, CursorMode.Auto);
						this.gc.SetCursorLocked(false);
					}
				}
				else
				{
					Cursor.SetCursor(this.cursorNormal, Vector2.zero, CursorMode.Auto);
					this.gc.SetCursorLocked(false);
				}
			}
		}
	}

	public void LateUpdatMouseCursorSet()
	{
		if (!this.gc.gameEventsStarted || !this.realStarted || this.gc.consoleVersion)
		{
			if (!this.gc.consoleVersion && this.gc.menuGUI.onMenu)
			{
				this.SetCursor("Normal");
			}
			return;
		}
		if (this.gc.cinematic)
		{
			this.SetCursor("Normal");
		}
		else if (this.gc.levelEditing)
		{
			if (this.gc.levelEditor.mode == "Draw" && !this.gc.levelEditor.overInterface && !this.gc.levelEditor.loadMenu.activeSelf && !this.gc.menuGUI.onMenu)
			{
				this.SetCursor("NormalRed");
			}
			else
			{
				this.SetCursor("Normal");
			}
		}
		else if (this.gc.menuGUI.onMenu)
		{
			this.SetCursor("Normal");
		}
		else if (this.mainGUI.showingTarget)
		{
			if (!this.mainGUI.invInterface.cursorHighlight)
			{
				this.SetCursor("Target2");
				this.mainGUI.invInterface.cursorTextBackgroundImage2.color = this.mainGUI.invInterface.backgroundColorRed;
			}
			else
			{
				this.SetCursor("TargetHighlight");
				this.mainGUI.invInterface.cursorTextBackgroundImage2.color = this.mainGUI.invInterface.backgroundColorGreen;
			}
		}
		else if (!this.mainGUI.showingInterface)
		{
			if (this.mainGUI.overInterface || this.worldSpaceGUI.overInterface || this.mainGUI.menuGUI.controlMapper.isOpen || this.mainGUI.menuGUI.controlMapper2.isOpen)
			{
				this.SetCursor("Normal");
			}
			else
			{
				this.SetCursor("Target");
			}
		}
		else
		{
			this.SetCursor("Normal");
		}
		this.showingInterface = false;
		this.overInterface = false;
		this.itemTargeting = false;
	}
}
