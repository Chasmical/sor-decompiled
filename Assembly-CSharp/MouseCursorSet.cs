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

	public float cursorScale;

	private CursorMode cursorMode;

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
	}

	public void SetupCursors()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		if (this.gc.consoleVersion)
		{
			return;
		}
		if (this.gc.sessionDataBig.softwareCursor)
		{
			this.cursorMode = CursorMode.ForceSoftware;
			this.cursorScale = 0.5f;
			float num = (float)Screen.currentResolution.height / 1080f;
			this.cursorScale *= num;
			for (int i = 0; i < 6; i++)
			{
				switch (i)
				{
				case 0:
					this.cursorNormal = this.gr.mouseCursors[i];
					break;
				case 1:
					this.cursorTarget = this.gr.mouseCursors[i];
					break;
				case 2:
					this.cursorTarget2 = this.gr.mouseCursors[i];
					break;
				case 3:
					this.cursorTargetHighlight = this.gr.mouseCursors[i];
					break;
				case 5:
					this.cursorNormalRed = this.gr.mouseCursors[i];
					break;
				}
				Texture2D texture2D = global::UnityEngine.Object.Instantiate<Texture2D>(this.gr.mouseCursors[i]);
				TextureScale.Bilinear(texture2D, (int)((float)this.gr.mouseCursors[i].width * this.cursorScale), (int)((float)this.gr.mouseCursors[i].height * this.cursorScale));
				switch (i)
				{
				case 0:
					this.cursorNormal = texture2D;
					break;
				case 1:
					this.cursorTarget = texture2D;
					break;
				case 2:
					this.cursorTarget2 = texture2D;
					break;
				case 3:
					this.cursorTargetHighlight = texture2D;
					break;
				case 5:
					this.cursorNormalRed = texture2D;
					break;
				}
			}
		}
		else
		{
			this.cursorNormal = this.gr.mouseCursors[0];
			this.cursorTarget = this.gr.mouseCursors[1];
			this.cursorTarget2 = this.gr.mouseCursors[2];
			this.cursorTargetHighlight = this.gr.mouseCursors[3];
			this.cursorNormalRed = this.gr.mouseCursors[5];
			this.cursorMode = CursorMode.Auto;
			this.cursorScale = 1f;
		}
		this.SetCursor("Normal", true);
	}

	public void SetCursor(string cursorType)
	{
		this.SetCursor(cursorType, false);
	}

	public void SetCursor(string cursorType, bool forceChange)
	{
		if (this.curCursor != cursorType || forceChange)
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
									Cursor.SetCursor(this.cursorTargetHighlight, new Vector2(32f * this.cursorScale, 32f * this.cursorScale), this.cursorMode);
									this.gc.SetCursorLocked(false);
								}
							}
							else
							{
								Cursor.SetCursor(this.cursorTarget2, new Vector2(32f * this.cursorScale, 32f * this.cursorScale), this.cursorMode);
								this.gc.SetCursorLocked(false);
							}
						}
						else
						{
							Cursor.SetCursor(this.cursorTarget, new Vector2(32f * this.cursorScale, 32f * this.cursorScale), this.cursorMode);
							this.gc.SetCursorLocked(false);
						}
					}
					else
					{
						Cursor.SetCursor(this.cursorNormalRed, Vector2.zero, this.cursorMode);
						this.gc.SetCursorLocked(false);
					}
				}
				else
				{
					Cursor.SetCursor(this.cursorNormal, Vector2.zero, this.cursorMode);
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
