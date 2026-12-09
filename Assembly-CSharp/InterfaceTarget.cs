using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class InterfaceTarget : MonoBehaviour
{
	public GameController gc;

	public GameResources gr;

	public GameObject go;

	public Transform tr;

	public Image myImage;

	public Text myText;

	public Text myText2;

	public MainGUI mainGUI;

	public static bool spritesLoaded;

	public static Sprite normalSprite;

	public static Sprite highlightedSprite;

	public static Sprite negativeSprite;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.go = base.gameObject;
		this.tr = base.transform;
		this.myImage = base.GetComponent<Image>();
		this.myText = this.tr.Find("InterfaceTargetText").GetComponent<Text>();
		this.myText2 = this.tr.Find("InterfaceTargetText2").GetComponent<Text>();
		this.mainGUI = this.gc.playerAgent.mainGUI;
		if (!InterfaceTarget.spritesLoaded)
		{
			InterfaceTarget.normalSprite = this.gr.gamepadCursors[0];
			InterfaceTarget.highlightedSprite = this.gr.gamepadCursors[2];
			InterfaceTarget.negativeSprite = this.gr.gamepadCursors[1];
		}
	}

	private void Start()
	{
	}

	public IEnumerator UpdateCoroutine()
	{
		bool canContinue = false;
		if (this.gc.playerAgent.mainGUI.openedQuestSheet)
		{
			canContinue = true;
		}
		else
		{
			if (this.gc.playerAgent2 != null && this.gc.playerAgent2.mainGUI.openedQuestSheet)
			{
				canContinue = true;
			}
			if (this.gc.playerAgent3 != null && this.gc.playerAgent3.mainGUI.openedQuestSheet)
			{
				canContinue = true;
			}
			if (this.gc.playerAgent4 != null && this.gc.playerAgent4.mainGUI.openedQuestSheet)
			{
				canContinue = true;
			}
		}
		if (this.gc.mainGUI.questSheetScript.otherAgent != null)
		{
			this.tr.localPosition = new Vector2(764f, 114f);
		}
		else
		{
			this.tr.localPosition = Vector2.zero;
		}
		while (canContinue)
		{
			float vectorX = this.gc.playerControl.heldAxisX[this.gc.mainGUI.questSheetScript.lastOpenedByPlayer.isPlayer - 1] * Time.unscaledDeltaTime * 60f;
			float vectorY = this.gc.playerControl.heldAxisY[this.gc.mainGUI.questSheetScript.lastOpenedByPlayer.isPlayer - 1] * Time.unscaledDeltaTime * 60f;
			float myDeadZone = 0.18f;
			if (this.gc.switchVersion)
			{
				myDeadZone = 0.22f;
			}
			if (Mathf.Abs(vectorX) < myDeadZone)
			{
				vectorX = 0f;
			}
			if (Mathf.Abs(vectorY) < myDeadZone)
			{
				vectorY = 0f;
			}
			Vector2 stickInput = new Vector2(vectorX, vectorY);
			this.tr.localPosition = this.tr.localPosition + new Vector3(stickInput.x * 23f, stickInput.y * 23f, 0f);
			if (this.tr.localPosition.x > 960f)
			{
				this.tr.localPosition = new Vector3(960f, this.tr.localPosition.y, this.tr.localPosition.z);
			}
			else if (this.tr.localPosition.x < -960f)
			{
				this.tr.localPosition = new Vector3(-960f, this.tr.localPosition.y, this.tr.localPosition.z);
			}
			if (this.tr.localPosition.y > 540f)
			{
				this.tr.localPosition = new Vector3(this.tr.localPosition.x, 540f, this.tr.localPosition.z);
			}
			else if (this.tr.localPosition.y < -540f)
			{
				this.tr.localPosition = new Vector3(this.tr.localPosition.x, -540f, this.tr.localPosition.z);
			}
			canContinue = false;
			if (this.gc.playerAgent.mainGUI.openedQuestSheet)
			{
				canContinue = true;
			}
			else
			{
				if (this.gc.playerAgent2 != null && this.gc.playerAgent2.mainGUI.openedQuestSheet)
				{
					canContinue = true;
				}
				if (this.gc.playerAgent3 != null && this.gc.playerAgent3.mainGUI.openedQuestSheet)
				{
					canContinue = true;
				}
				if (this.gc.playerAgent4 != null && this.gc.playerAgent4.mainGUI.openedQuestSheet)
				{
					canContinue = true;
				}
			}
			Collider2D[] myCollider = Physics2D.OverlapCircleAll(this.tr.position, 8f);
			this.myText.text = string.Empty;
			this.myText2.text = string.Empty;
			bool showingTooltip = false;
			bool showingCursorText = false;
			this.myImage.sprite = InterfaceTarget.normalSprite;
			if (myCollider.Length > 0 && canContinue)
			{
				Collider2D collider2D = null;
				float num = 100000f;
				for (int i = 0; i < myCollider.Length; i++)
				{
					if (Vector2.Distance(this.tr.position, myCollider[i].transform.position) < num && (myCollider[i].tag == "QuestMarkerSmall" || myCollider[i].tag == "QuestInvSlot"))
					{
						collider2D = myCollider[i];
						num = Vector2.Distance(this.tr.position, myCollider[i].transform.position);
					}
				}
				if (collider2D != null)
				{
					if (collider2D.tag == "QuestMarkerSmall")
					{
						QuestMarkerSmall component = collider2D.GetComponent<QuestMarkerSmall>();
						if (component.minimapBig)
						{
							bool flag = true;
							if (component.questMarker != null && component.myImage.color == component.questMarker.invis)
							{
								flag = false;
							}
							if (flag)
							{
								this.gc.mainGUI.invInterface.ShowCursorText(component.markerName);
								showingCursorText = true;
								component.highlighted = true;
								if (this.gc.mainGUI.questSheetScript.teleportMessage == "Yes")
								{
									string text = component.TeleportToMarker(this.gc.mainGUI.questSheetScript.lastOpenedByPlayer, true);
									if (text == "Yes")
									{
										this.myImage.sprite = InterfaceTarget.highlightedSprite;
										if (this.gc.playerControl.pressButtonDown(this.gc.playerControl.interactStr[this.gc.mainGUI.questSheetScript.lastOpenedByPlayer.isPlayer - 1], this.gc.mainGUI.questSheetScript.lastOpenedByPlayer))
										{
											component.TeleportToMarker(this.gc.mainGUI.questSheetScript.lastOpenedByPlayer, false);
										}
									}
									else
									{
										this.myImage.sprite = InterfaceTarget.negativeSprite;
										this.gc.mainGUI.invInterface.ShowCursorText(component.markerName, text);
										showingCursorText = true;
										if (this.gc.playerControl.pressButtonDown(this.gc.playerControl.interactStr[this.gc.mainGUI.questSheetScript.lastOpenedByPlayer.isPlayer - 1], this.gc.mainGUI.questSheetScript.lastOpenedByPlayer))
										{
											this.gc.audioHandler.Play(this.gc.playerAgent, "CantDo");
										}
									}
								}
								else
								{
									this.myImage.sprite = InterfaceTarget.negativeSprite;
									if (this.gc.playerControl.pressButtonDown(this.gc.playerControl.interactStr[this.gc.mainGUI.questSheetScript.lastOpenedByPlayer.isPlayer - 1], this.gc.mainGUI.questSheetScript.lastOpenedByPlayer))
									{
										this.gc.audioHandler.Play(this.gc.playerAgent, "CantDo");
										this.gc.mainGUI.questSheetScript.FlashTeleportMessage();
									}
								}
							}
						}
					}
					else if (collider2D.tag == "QuestInvSlot")
					{
						InvSlot component2 = collider2D.GetComponent<InvSlot>();
						bool flag2 = false;
						if (component2.item != null && component2.item.invItemName != string.Empty)
						{
							this.mainGUI.invInterface.ShowTooltip(this.tr.position, component2);
							this.mainGUI.invInterface.TooltipUpdate();
							showingTooltip = true;
						}
						if (!flag2)
						{
							if (component2.slotAgent != null)
							{
								component2.invInterface.ShowCursorText(component2.slotAgent.agentRealName);
								showingCursorText = true;
							}
							else if (component2.slotObject != null)
							{
								component2.invInterface.ShowCursorText(component2.slotObject.objectRealRealName);
								showingCursorText = true;
							}
						}
					}
				}
			}
			if (!showingTooltip && this.mainGUI.invInterface.tooltipCanvas.enabled)
			{
				this.mainGUI.invInterface.HideTooltip();
			}
			if (!showingCursorText && this.mainGUI.invInterface.cursorTextCanvas.enabled)
			{
				this.mainGUI.invInterface.HideCursorText();
			}
			yield return null;
		}
		this.mainGUI.invInterface.HideTooltip();
		yield break;
	}
}
