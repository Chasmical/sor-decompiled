using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StatusEffectDisplay : MonoBehaviour
{
	private GameController gc;

	public Transform tr;

	public GameObject go;

	public CanvasGroup canvasGroup;

	public Text statusEffectText;

	public Text countText;

	public Agent agent;

	public StatusEffects statusEffects;

	public Vector3 realOriginalPosition;

	public Vector3 originalPosition;

	public Vector3 modPosition;

	public float pieceXPosition;

	public float pieceXPosition2;

	public float pieceYPosition;

	public float pieceYSeparation;

	public List<StatusEffectDisplayPiece> textPieces = new List<StatusEffectDisplayPiece>();

	private bool realStarted;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.go = base.gameObject;
		this.canvasGroup = base.GetComponent<CanvasGroup>();
		this.statusEffectText = base.transform.GetChild(0).GetComponent<Text>();
		this.realOriginalPosition = this.tr.localPosition;
	}

	private void Start()
	{
		this.gc = GameController.gameController;
	}

	public void RealStart()
	{
		this.realStarted = true;
		this.agent = base.transform.GetComponentInParent<NonClickableGUI>().agent;
		this.statusEffects = this.agent.GetComponent<StatusEffects>();
		base.gameObject.SetActive(true);
		this.SetupPosition();
		base.StartCoroutine(this.Start2());
	}

	public void RealStartB()
	{
		this.agent = base.transform.GetComponentInParent<NonClickableGUI>().agent;
		this.statusEffects = this.agent.GetComponent<StatusEffects>();
		this.agent = this.statusEffects.agent;
	}

	public void SetupPosition()
	{
		if (this.gc.fourPlayerMode)
		{
			if (this.agent.isPlayer == 1 || this.agent.isPlayer == 2)
			{
				if (this.gc.splitScreenModeFourPlayer == "Split")
				{
					if (this.agent.isPlayer == 1)
					{
						this.tr.localPosition = new Vector2(this.realOriginalPosition.x - 20f, this.realOriginalPosition.y + 80f);
					}
					else if (this.agent.isPlayer == 2)
					{
						this.tr.localPosition = new Vector2(this.realOriginalPosition.x + 80f, this.realOriginalPosition.y + 80f);
					}
				}
				else
				{
					this.tr.localPosition = new Vector2(this.realOriginalPosition.x, this.realOriginalPosition.y + 30f);
				}
			}
			else if (this.agent.isPlayer == 3 || this.agent.isPlayer == 4)
			{
				if (this.gc.splitScreenModeFourPlayer == "Split")
				{
					if (this.agent.isPlayer == 3)
					{
						this.tr.localPosition = new Vector2(this.realOriginalPosition.x - 20f, this.realOriginalPosition.y - 50f);
					}
					else if (this.agent.isPlayer == 4)
					{
						this.tr.localPosition = new Vector2(this.realOriginalPosition.x + 80f, this.realOriginalPosition.y - 50f);
					}
				}
				else
				{
					this.tr.localPosition = new Vector2(this.realOriginalPosition.x, this.realOriginalPosition.y - 30f);
				}
			}
		}
		else
		{
			this.tr.localPosition = this.realOriginalPosition;
		}
		if (this.agent.isPlayer == 1 || this.agent.isPlayer == 3)
		{
			this.pieceXPosition = -490f;
			this.pieceXPosition2 = 15f;
		}
		else if (this.agent.isPlayer == 2 || this.agent.isPlayer == 4)
		{
			this.pieceXPosition = 535f;
			this.pieceXPosition2 = 30f;
			this.tr.Find("Mask").transform.localPosition = new Vector3(60f, 0f, 0f);
		}
		if (base.name == "TraitDisplay")
		{
			this.pieceYPosition = -396f;
			this.pieceYSeparation = -30f;
		}
		else if (!this.gc.fourPlayerMode)
		{
			this.pieceYPosition = 115f;
			this.pieceYSeparation = 40f;
		}
		else if (this.agent.isPlayer == 1 || this.agent.isPlayer == 2)
		{
			this.pieceYPosition = 115f;
			this.pieceYSeparation = 40f;
		}
		else if (this.agent.isPlayer == 3 || this.agent.isPlayer == 4)
		{
			this.pieceYPosition = 45f;
			this.pieceYSeparation = -40f;
		}
		if (base.name == "TraitDisplay" && this.agent.controllerTypeSpecific != "Keyboard")
		{
			this.tr.localPosition = new Vector3(this.tr.localPosition.x, this.tr.localPosition.y + 66f, this.tr.localPosition.z);
		}
		this.originalPosition = this.tr.localPosition;
		if (base.name == "TraitDisplay")
		{
			if (this.agent.isPlayer == 1)
			{
				if (this.agent.controllerTypeSpecific != "Keyboard")
				{
					this.modPosition = new Vector3(this.originalPosition.x + 380f, this.originalPosition.y - 150f, this.originalPosition.z);
				}
				else
				{
					this.modPosition = new Vector3(this.originalPosition.x + 380f, this.originalPosition.y - 84f, this.originalPosition.z);
				}
			}
			else
			{
				this.modPosition = new Vector3(this.originalPosition.x - 380f, this.originalPosition.y - 150f, this.originalPosition.z);
			}
		}
		else if (this.agent.isPlayer == 1 || this.agent.isPlayer == 3)
		{
			this.modPosition = new Vector3(this.originalPosition.x + 380f, this.originalPosition.y - 60f, this.originalPosition.z);
		}
		else if (this.agent.isPlayer == 2 || this.agent.isPlayer == 4)
		{
			this.modPosition = new Vector3(this.originalPosition.x - 380f, this.originalPosition.y - 60f, this.originalPosition.z);
		}
		if (this.agent.isPlayer == 2 || this.agent.isPlayer == 4)
		{
			this.statusEffectText.alignment = TextAnchor.UpperRight;
		}
	}

	private IEnumerator Start2()
	{
		yield return null;
		this.RefreshStatusEffectText();
		yield break;
	}

	public void AddDisplayPiece(StatusEffect myStatusEffect, Trait myTrait)
	{
		if (myTrait != null && this.gc.fourPlayerMode)
		{
			return;
		}
		if (this.textPieces.Count >= 12)
		{
			return;
		}
		if (myStatusEffect != null)
		{
			for (int i = 0; i < this.textPieces.Count; i++)
			{
				if (myStatusEffect.statusEffectName == this.textPieces[i].statusEffect.statusEffectName && !this.textPieces[i].isDone)
				{
					return;
				}
			}
		}
		if (myTrait != null)
		{
			for (int j = 0; j < this.textPieces.Count; j++)
			{
				if (myTrait.traitName == this.textPieces[j].trait.traitName && !this.textPieces[j].isDone)
				{
					return;
				}
			}
		}
		GameObject gameObject = this.gc.spawnerMain.statusEffectDisplayPiecePrefab.Spawn(this.tr.position, this.tr.rotation);
		StatusEffectDisplayPiece statusEffectDisplayPiece = new StatusEffectDisplayPiece();
		statusEffectDisplayPiece.go = gameObject;
		statusEffectDisplayPiece.myText = gameObject.GetComponent<Text>();
		statusEffectDisplayPiece.tr = gameObject.GetComponent<Transform>();
		statusEffectDisplayPiece.tr.SetParent(this.tr.Find("Mask").transform);
		this.textPieces.Add(statusEffectDisplayPiece);
		statusEffectDisplayPiece.tr.localPosition = new Vector3(this.pieceXPosition, this.pieceYPosition + (float)this.textPieces.Count * -this.pieceYSeparation, 0f);
		statusEffectDisplayPiece.tr.localScale = new Vector3(0.5f, 0.5f, 1f);
		if (this.gc.changeFont)
		{
			this.gc.SetFont(statusEffectDisplayPiece.myText);
		}
		if (myStatusEffect != null)
		{
			statusEffectDisplayPiece.isTrait = false;
			statusEffectDisplayPiece.statusEffect = myStatusEffect;
			statusEffectDisplayPiece.trait = null;
			statusEffectDisplayPiece.myText.fontSize = 80;
			statusEffectDisplayPiece.myText.resizeTextMaxSize = 80;
			if (this.agent.isPlayer == 1 || this.agent.isPlayer == 3)
			{
				statusEffectDisplayPiece.myText.alignment = TextAnchor.UpperLeft;
				return;
			}
			if (this.agent.isPlayer == 2 || this.agent.isPlayer == 4)
			{
				statusEffectDisplayPiece.myText.alignment = TextAnchor.UpperRight;
				return;
			}
		}
		else
		{
			statusEffectDisplayPiece.isTrait = true;
			statusEffectDisplayPiece.trait = myTrait;
			statusEffectDisplayPiece.statusEffect = null;
			statusEffectDisplayPiece.myText.fontSize = 60;
			statusEffectDisplayPiece.myText.resizeTextMaxSize = 60;
			if (this.agent.isPlayer == 1 || this.agent.isPlayer == 3)
			{
				statusEffectDisplayPiece.myText.alignment = TextAnchor.LowerLeft;
				return;
			}
			if (this.agent.isPlayer == 2 || this.agent.isPlayer == 4)
			{
				statusEffectDisplayPiece.myText.alignment = TextAnchor.LowerRight;
			}
		}
	}

	public void RemoveDisplayPiece(StatusEffect myStatusEffect, Trait myTrait)
	{
		if (myTrait != null && this.gc.fourPlayerMode)
		{
			return;
		}
		for (int i = 0; i < this.textPieces.Count; i++)
		{
			if (myStatusEffect != null)
			{
				if ((this.textPieces[i].statusEffect == myStatusEffect || this.textPieces[i].statusEffect.statusEffectName == myStatusEffect.statusEffectName) && !this.textPieces[i].isDone)
				{
					this.textPieces[i].isDone = true;
					return;
				}
			}
			else if (myTrait != null && (this.textPieces[i].trait == myTrait || this.textPieces[i].trait.traitName == myTrait.traitName) && !this.textPieces[i].isDone)
			{
				this.textPieces[i].isDone = true;
				return;
			}
		}
	}

	public void DestroyDisplayPiece(StatusEffectDisplayPiece myPiece)
	{
		this.textPieces.Remove(myPiece);
		myPiece.go.Recycle();
	}

	public void DestroyAllDisplayPieces()
	{
		while (this.textPieces.Count > 0)
		{
			this.DestroyDisplayPiece(this.textPieces[0]);
		}
	}

	public bool HasPiece(string pieceName)
	{
		for (int i = 0; i < this.textPieces.Count; i++)
		{
			if (this.textPieces[i].statusEffect != null && this.textPieces[i].statusEffect.statusEffectName == pieceName)
			{
				return true;
			}
			if (this.textPieces[i].trait != null && this.textPieces[i].trait.traitName == pieceName)
			{
				return true;
			}
		}
		return false;
	}

	public void RefreshStatusEffectText()
	{
		for (int i = 0; i < this.textPieces.Count; i++)
		{
			string text = this.textPieces[i].myText.text;
			this.textPieces[i].myText.text = "";
			if (this.gc.levelType != "HomeBase")
			{
				if (!this.textPieces[i].isTrait)
				{
					StatusEffect statusEffect = this.textPieces[i].statusEffect;
					if (statusEffect.prevTime != statusEffect.curTime || !statusEffect.onDisplay)
					{
						string name = this.gc.nameDB.GetName(statusEffect.statusEffectName, "StatusEffect");
						Text myText = this.textPieces[i].myText;
						myText.text = myText.text + "<color=magenta>" + name;
						if (statusEffect.curTime >= 10)
						{
							Text myText2 = this.textPieces[i].myText;
							myText2.text += " </color><color=white>";
						}
						else
						{
							Text myText3 = this.textPieces[i].myText;
							myText3.text += " </color><color=red>";
						}
						if (statusEffect.infiniteTime)
						{
							Text myText4 = this.textPieces[i].myText;
							myText4.text += "</color>";
						}
						else
						{
							Text myText5 = this.textPieces[i].myText;
							myText5.text = myText5.text + (statusEffect.curTime + 1) + "</color>";
						}
						if (statusEffect.statusEffectName.Contains("InDebt"))
						{
							Text text2 = this.textPieces[i].myText;
							text2.text = string.Concat(new object[]
							{
								text2.text,
								" <color=white>$",
								this.agent.CalculateDebt(),
								"</color>"
							});
						}
						else if (statusEffect.statusEffectName == "Revenue")
						{
							Text text2 = this.textPieces[i].myText;
							text2.text = string.Concat(new object[]
							{
								text2.text,
								" <color=white>$",
								this.gc.sessionData.revenueAmount[this.agent.isPlayer - 1],
								"</color>"
							});
						}
						else if (statusEffect.statusEffectName == "OweCops1")
						{
							Text text2 = this.textPieces[i].myText;
							text2.text = string.Concat(new object[]
							{
								text2.text,
								" <color=white>$",
								this.agent.determineMoneyCost("PayCops1"),
								"</color>"
							});
						}
						else if (statusEffect.statusEffectName == "OweCops2")
						{
							Text text2 = this.textPieces[i].myText;
							text2.text = string.Concat(new object[]
							{
								text2.text,
								" <color=white>$",
								this.agent.determineMoneyCost("PayCops2"),
								"</color>"
							});
						}
						statusEffect.onDisplay = true;
					}
					else
					{
						this.textPieces[i].myText.text = text;
					}
				}
				else
				{
					Trait trait = this.textPieces[i].trait;
					bool flag = false;
					if (!trait.addedInGame)
					{
						flag = true;
					}
					if (this.statusEffects.hasStatusEffect(trait.traitName))
					{
						flag = true;
					}
					if (!flag)
					{
						string name2 = this.gc.nameDB.GetName(trait.traitName, "StatusEffect");
						Text myText6 = this.textPieces[i].myText;
						myText6.text = myText6.text + "<color=cyan>" + name2 + "</color>";
					}
				}
			}
		}
	}

	public void RefreshStatusEffectTextOld()
	{
		this.statusEffectText.text = "";
		if (this.gc.levelType != "HomeBase")
		{
			if (base.name == "StatusEffectDisplay")
			{
				using (List<StatusEffect>.Enumerator enumerator = this.statusEffects.StatusEffectList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						StatusEffect statusEffect = enumerator.Current;
						if (statusEffect.prevTime != statusEffect.curTime || !statusEffect.onDisplay)
						{
							string name = this.gc.nameDB.GetName(statusEffect.statusEffectName, "StatusEffect");
							Text text = this.statusEffectText;
							text.text = text.text + "<color=magenta>" + name;
							if (statusEffect.curTime >= 10)
							{
								Text text2 = this.statusEffectText;
								text2.text += " </color><color=white>";
							}
							else
							{
								Text text3 = this.statusEffectText;
								text3.text += " </color><color=red>";
							}
							if (statusEffect.infiniteTime)
							{
								Text text4 = this.statusEffectText;
								text4.text += "</color>\n";
							}
							else
							{
								Text text5 = this.statusEffectText;
								text5.text = text5.text + (statusEffect.curTime + 1) + "</color>\n";
							}
							statusEffect.onDisplay = true;
						}
					}
					return;
				}
			}
			foreach (Trait trait in this.statusEffects.TraitList)
			{
				bool flag = false;
				if (!trait.addedInGame)
				{
					flag = true;
				}
				if (this.statusEffects.hasStatusEffect(trait.traitName))
				{
					flag = true;
				}
				if (!flag)
				{
					string name2 = this.gc.nameDB.GetName(trait.traitName, "StatusEffect");
					Text text6 = this.statusEffectText;
					text6.text = text6.text + "<color=cyan>" + name2 + "</color>\n";
				}
			}
		}
	}

	public void Update()
	{
		if (Time.timeScale != 0f && this.gc.gameEventsStarted && this.realStarted)
		{
			bool flag = false;
			if ((this.agent.worldSpaceGUI.openedChest || this.agent.worldSpaceGUI.openedNPCChest) && this.agent.mainGUI.curSelected != null)
			{
				if (this.agent.mainGUI.curSelected.name == "TakeAllButton")
				{
					flag = true;
				}
				else
				{
					InvSlot component = this.agent.mainGUI.curSelected.GetComponent<InvSlot>();
					if (component != null && (component.slotType == "Chest" || component.slotType == "NPCChest"))
					{
						flag = true;
					}
				}
			}
			if (this.agent.mainGUI.openedInventory && !flag && !this.gc.fourPlayerMode)
			{
				if (this.agent.mainGUI.uiAnims)
				{
					if (base.name == "TraitDisplay")
					{
						this.tr.localPosition = Vector3.Lerp(this.tr.localPosition, this.modPosition, 0.2f * Time.deltaTime * 60f * (1f / Time.timeScale));
					}
					else if (this.agent.controllerType != "Keyboard" && this.textPieces.Count > 1)
					{
						this.tr.localPosition = Vector3.Lerp(this.tr.localPosition, this.modPosition, 0.2f * Time.deltaTime * 60f * (1f / Time.timeScale));
					}
				}
				else if (base.name == "TraitDisplay")
				{
					this.tr.localPosition = this.modPosition;
				}
				else if (this.agent.controllerType != "Keyboard" && this.textPieces.Count > 1)
				{
					this.tr.localPosition = this.modPosition;
				}
			}
			else if (this.agent.mainGUI.uiAnims)
			{
				this.tr.localPosition = Vector3.Lerp(this.tr.localPosition, this.originalPosition, 0.2f * Time.deltaTime * 60f * (1f / Time.timeScale));
			}
			else
			{
				this.tr.localPosition = this.originalPosition;
			}
			if (this.agent.mainGUI.openedCharacterSheet || this.agent.mainGUI.openedBigImage)
			{
				this.canvasGroup.alpha = 0f;
			}
			else
			{
				this.canvasGroup.alpha = 1f;
			}
			for (int i = 0; i < this.textPieces.Count; i++)
			{
				if (!this.textPieces[i].isDone)
				{
					if (this.agent.mainGUI.uiAnims)
					{
						this.textPieces[i].tr.localPosition = Vector3.Lerp(this.textPieces[i].tr.localPosition, new Vector3(this.pieceXPosition2, this.pieceYPosition + (float)(i + 1) * -this.pieceYSeparation, 0f), 0.2f * Time.deltaTime * 60f * (1f / Time.timeScale));
					}
					else
					{
						this.textPieces[i].tr.localPosition = new Vector3(this.pieceXPosition2, this.pieceYPosition + (float)(i + 1) * -this.pieceYSeparation, 0f);
					}
				}
				else
				{
					if (this.agent.mainGUI.uiAnims)
					{
						this.textPieces[i].tr.localPosition = Vector3.Lerp(this.textPieces[i].tr.localPosition, new Vector3(this.pieceXPosition, this.pieceYPosition + (float)(i + 1) * -this.pieceYSeparation, 0f), 0.2f * Time.deltaTime * 60f * (1f / Time.timeScale));
					}
					else
					{
						this.textPieces[i].tr.localPosition = new Vector3(this.pieceXPosition, this.pieceYPosition + (float)(i + 1) * -this.pieceYSeparation, 0f);
					}
					if ((this.agent.isPlayer == 1 || this.agent.isPlayer == 3) && this.textPieces[i].tr.localPosition.x < this.pieceXPosition + 20f)
					{
						this.DestroyDisplayPiece(this.textPieces[i]);
					}
					else if ((this.agent.isPlayer == 2 || this.agent.isPlayer == 4) && this.textPieces[i].tr.localPosition.x > this.pieceXPosition - 20f)
					{
						this.DestroyDisplayPiece(this.textPieces[i]);
					}
				}
			}
		}
	}
}
