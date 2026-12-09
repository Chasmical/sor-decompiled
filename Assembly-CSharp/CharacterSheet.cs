using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CharacterSheet : MonoBehaviour, IScrollHandler, IEventSystemHandler
{
	private GameController gc;

	private Agent agent;

	private Text charText;

	private StatusEffects statusEffects;

	public StatsScreen statsScreen;

	public GameObject statsScreenGO;

	public Scrollbar scrollBar;

	public ScrollRect scrollRect;

	public RectTransform rectTransform;

	private Image backgroundImage;

	private Image panelEdges;

	private RectTransform TransRef;

	private ScrollRect ScrollRef;

	private RectTransform ContentRef;

	private float ScrollSpeed;

	private GameObject instructionText;

	private Text instructionText1;

	private Image instructionTextImage1;

	public Canvas canvas;

	private GameObject myStatsScreen;

	private float MinScroll = 395f;

	private float MaxScroll;

	private Vector2 backgroundImageSize;

	private Vector2 panelEdgesSize;

	private Vector2 rectTransformSize;

	private Vector2 rectTransformPosition;

	private Vector2 textPosition;

	private Vector2 transRefPosition;

	private Vector2 transRefSize;

	private Vector2 backgroundImagePosition;

	private Vector2 panelEdgesPosition;

	private Vector2 instructionTextPosition;

	private void Awake()
	{
		this.canvas = base.GetComponent<Canvas>();
		this.rectTransform = base.gameObject.transform.Find("ScrollView").GetComponent<RectTransform>();
		this.charText = base.gameObject.transform.Find("ScrollView").transform.Find("Text").GetComponent<Text>();
		this.scrollBar = base.transform.Find("Scrollbar").GetComponent<Scrollbar>();
		this.scrollRect = base.transform.Find("ScrollView").GetComponent<ScrollRect>();
		this.backgroundImage = base.transform.Find("Image").GetComponent<Image>();
		this.panelEdges = base.transform.Find("PanelEdges").GetComponent<Image>();
		this.TransRef = this.scrollBar.GetComponent<RectTransform>();
		this.ContentRef = this.charText.GetComponent<RectTransform>();
		this.instructionText = base.transform.Find("InstructionText").gameObject;
		this.instructionText1 = base.transform.Find("InstructionText").transform.Find("InstructionText1").GetComponent<Text>();
		this.instructionTextImage1 = base.transform.Find("InstructionText").transform.Find("InstructionTextImage1").GetComponent<Image>();
		this.backgroundImageSize = this.backgroundImage.GetComponent<RectTransform>().sizeDelta;
		this.panelEdgesSize = this.panelEdges.GetComponent<RectTransform>().sizeDelta;
		this.rectTransformSize = this.rectTransform.sizeDelta;
		this.rectTransformPosition = this.rectTransform.localPosition;
		this.textPosition = this.rectTransform.Find("Text").GetComponent<RectTransform>().localPosition;
		this.MinScroll = 395f;
		this.transRefPosition = this.TransRef.localPosition;
		this.transRefSize = this.TransRef.sizeDelta;
		this.backgroundImagePosition = this.backgroundImage.rectTransform.localPosition;
		this.panelEdgesPosition = this.panelEdges.rectTransform.localPosition;
		this.instructionTextPosition = this.instructionText.transform.localPosition;
	}

	private void Start()
	{
		this.gc = GameController.gameController;
	}

	public void RealStart()
	{
		this.gc = GameController.gameController;
		this.agent = base.transform.GetComponentInParent<MainGUI>().agent;
		this.statusEffects = this.agent.GetComponent<StatusEffects>();
		if (this.myStatsScreen != null)
		{
			global::UnityEngine.Object.Destroy(this.myStatsScreen);
		}
		this.myStatsScreen = global::UnityEngine.Object.Instantiate<GameObject>(this.statsScreenGO, base.transform.position, base.transform.rotation, base.transform);
		global::UnityEngine.Object.Destroy(this.myStatsScreen.GetComponent<GraphicRaycaster>());
		global::UnityEngine.Object.Destroy(this.myStatsScreen.GetComponent<Canvas>());
		this.statsScreen = this.myStatsScreen.GetComponent<StatsScreen>();
		this.statsScreen.agent = this.agent;
		this.statsScreen.transform.localScale = Vector3.one;
		this.statsScreen.transform.localPosition = new Vector3(407f, 0f, 0f);
		if (this.agent.controllerTypeSpecific != "Keyboard")
		{
			this.instructionText.SetActive(true);
			this.instructionText1.gameObject.SetActive(true);
			this.instructionTextImage1.gameObject.SetActive(true);
			this.instructionText1.text = this.gc.nameDB.GetName("CharacterSheetInstr", "Interface");
			this.instructionTextImage1.sprite = this.gc.playerControl.buttonAnalogL;
		}
		else
		{
			this.instructionText.SetActive(false);
			this.instructionText1.gameObject.SetActive(false);
			this.instructionTextImage1.gameObject.SetActive(false);
		}
		this.ScrollSpeed = 100f;
		if (this.gc.fourPlayerMode)
		{
			if (this.gc.arcadeMode)
			{
				this.statsScreen.gameObject.SetActive(false);
			}
			this.backgroundImage.GetComponent<RectTransform>().sizeDelta = new Vector2(405f, 432f);
			this.panelEdges.GetComponent<RectTransform>().sizeDelta = new Vector2(405f, 432f);
			this.rectTransform.sizeDelta = new Vector2(365f, 370f);
			this.rectTransform.localPosition = new Vector2(0f, 255f);
			this.rectTransform.Find("Text").GetComponent<RectTransform>().localPosition = new Vector2(0f, 185f);
			this.MinScroll = 185f;
			this.TransRef.localPosition = new Vector2(this.TransRef.localPosition.x, 244f);
			this.TransRef.sizeDelta = new Vector2(this.TransRef.sizeDelta.x, 430f);
			RectTransform component = this.TransRef.Find("Background").GetComponent<RectTransform>();
			RectTransform component2 = this.TransRef.Find("PanelEdges").GetComponent<RectTransform>();
			component.localPosition = Vector2.zero;
			component.sizeDelta = new Vector2(40f, 430f);
			component2.localPosition = Vector2.zero;
			component2.sizeDelta = new Vector2(40f, 430f);
			this.backgroundImage.rectTransform.localPosition = new Vector2(20f, 246f);
			this.panelEdges.rectTransform.localPosition = new Vector2(20f, 246f);
			this.instructionText.transform.localPosition = new Vector2(681.5f, -72f);
		}
		else
		{
			this.backgroundImage.GetComponent<RectTransform>().sizeDelta = this.backgroundImageSize;
			this.panelEdges.GetComponent<RectTransform>().sizeDelta = this.panelEdgesSize;
			this.rectTransform.sizeDelta = this.rectTransformSize;
			this.rectTransform.localPosition = this.rectTransformPosition;
			this.rectTransform.Find("Text").GetComponent<RectTransform>().localPosition = this.textPosition;
			this.MinScroll = 395f;
			this.TransRef.localPosition = this.transRefPosition;
			this.TransRef.sizeDelta = this.transRefSize;
			this.backgroundImage.rectTransform.localPosition = this.backgroundImagePosition;
			this.panelEdges.rectTransform.localPosition = this.panelEdgesPosition;
			this.instructionText.transform.localPosition = this.instructionTextPosition;
		}
	}

	public void RealStartB()
	{
		this.agent = base.transform.GetComponentInParent<MainGUI>().agent;
		this.statusEffects = this.agent.GetComponent<StatusEffects>();
		this.statsScreen.agent = this.agent;
		this.ResetScrollBar();
	}

	public void UpdateStats()
	{
		if (!this.gc.gameEventsStarted)
		{
			return;
		}
		int num = this.gc.sessionData.skillLevel[this.agent.isPlayer];
		int num2 = this.gc.sessionData.skillPoints[this.agent.isPlayer];
		int num3 = this.agent.skillPoints.findLevelThreshold(num);
		string text = this.agent.agentRealName;
		if (this.agent.possessing)
		{
			text = this.gc.nameDB.GetName("ShapeShifter", "Agent");
		}
		this.charText.text = string.Empty;
		Text text2 = this.charText;
		string text3 = text2.text;
		text2.text = string.Concat(new object[]
		{
			text3,
			"<color=yellow>- ",
			this.gc.nameDB.GetName("Stats", "Interface"),
			" - </color>\n",
			text,
			"\n",
			this.gc.nameDB.GetName("Level", "Interface"),
			" ",
			num,
			"\n",
			this.gc.nameDB.GetName("SkillPoints", "Interface"),
			": ",
			num2,
			"/",
			num3,
			"\n\n"
		});
		Text text4 = this.charText;
		text3 = text4.text;
		text4.text = string.Concat(new object[]
		{
			text3,
			this.gc.nameDB.GetName("Endurance", "Interface"),
			": ",
			this.agent.enduranceStatMod + 1,
			"/4\n"
		});
		if (this.agent.statusEffects.hasTrait("RollerSkates") || this.agent.statusEffects.hasTrait("RollerSkates2"))
		{
			Text text5 = this.charText;
			text3 = text5.text;
			text5.text = string.Concat(new string[]
			{
				text3,
				this.gc.nameDB.GetName("Speed", "Interface"),
				": ",
				this.gc.nameDB.GetName("RollerSkates", "StatusEffect"),
				"\n"
			});
		}
		else if (this.agent.statusEffects.hasTrait("BigCollider"))
		{
			Text text6 = this.charText;
			text3 = text6.text;
			text6.text = string.Concat(new string[]
			{
				text3,
				this.gc.nameDB.GetName("Speed", "Interface"),
				": ",
				this.gc.nameDB.GetName("BigCollider", "StatusEffect"),
				"\n"
			});
		}
		else
		{
			Text text7 = this.charText;
			text3 = text7.text;
			text7.text = string.Concat(new object[]
			{
				text3,
				this.gc.nameDB.GetName("Speed", "Interface"),
				": ",
				this.agent.speedStatMod + 1,
				"/4\n"
			});
		}
		if (this.agent.statusEffects.hasTrait("CantAttack"))
		{
			Text text8 = this.charText;
			text3 = text8.text;
			text8.text = string.Concat(new string[]
			{
				text3,
				this.gc.nameDB.GetName("Strength", "Interface"),
				": ",
				this.gc.nameDB.GetName("CantAttack", "StatusEffect"),
				"\n"
			});
		}
		else if (this.agent.statusEffects.hasTrait("AttacksOneDamage"))
		{
			Text text9 = this.charText;
			text3 = text9.text;
			text9.text = string.Concat(new string[]
			{
				text3,
				this.gc.nameDB.GetName("Strength", "Interface"),
				": ",
				this.gc.nameDB.GetName("AttacksOneDamage", "StatusEffect"),
				"\n"
			});
		}
		else
		{
			Text text10 = this.charText;
			text3 = text10.text;
			text10.text = string.Concat(new object[]
			{
				text3,
				this.gc.nameDB.GetName("Strength", "Interface"),
				": ",
				this.agent.strengthStatMod + 1,
				"/4\n"
			});
		}
		if (this.agent.statusEffects.hasTrait("CantAttack"))
		{
			Text text11 = this.charText;
			text3 = text11.text;
			text11.text = string.Concat(new string[]
			{
				text3,
				this.gc.nameDB.GetName("Accuracy", "Interface"),
				": ",
				this.gc.nameDB.GetName("CantAttack", "StatusEffect"),
				"\n"
			});
		}
		else if (this.agent.statusEffects.hasTrait("AttacksOneDamage"))
		{
			Text text12 = this.charText;
			text3 = text12.text;
			text12.text = string.Concat(new string[]
			{
				text3,
				this.gc.nameDB.GetName("Accuracy", "Interface"),
				": ",
				this.gc.nameDB.GetName("AttacksOneDamage", "StatusEffect"),
				"\n"
			});
		}
		else
		{
			Text text13 = this.charText;
			text3 = text13.text;
			text13.text = string.Concat(new object[]
			{
				text3,
				this.gc.nameDB.GetName("Accuracy", "Interface"),
				": ",
				this.agent.accuracyStatMod + 1,
				"/4\n"
			});
		}
		if (this.statusEffects.TraitList.Count != 0 || this.agent.inventory.equippedSpecialAbility != null)
		{
			if (this.statusEffects.StatusEffectList.Count != 0)
			{
				Text text14 = this.charText;
				text14.text = text14.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("StatusEffects", "Interface") + " - </color>\n";
				foreach (StatusEffect statusEffect in this.statusEffects.StatusEffectList)
				{
					Text text15 = this.charText;
					text3 = text15.text;
					text15.text = string.Concat(new string[]
					{
						text3,
						"<color=cyan>",
						this.gc.nameDB.GetName(statusEffect.statusEffectName, "StatusEffect"),
						"</color>\n<color=white>",
						this.gc.nameDB.GetName(statusEffect.statusEffectName, "Description"),
						"</color>\n"
					});
				}
			}
			if (this.agent.oma.superSpecialAbility && this.agent.agentName != "Custom")
			{
				string text16 = this.agent.agentName;
				if (this.agent.agentName == "Cop2")
				{
					text16 = "Cop";
				}
				else if (this.agent.agentName == "Guard2")
				{
					text16 = "Guard";
				}
				else if (this.agent.agentName == "UpperCruster")
				{
					text16 = "Hobo";
				}
				Text text17 = this.charText;
				text17.text = text17.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("SuperSpecialAbilityAllcaps", "Interface") + " - </color>\n";
				Text text18 = this.charText;
				text18.text = text18.text + "<color=white>" + this.gc.nameDB.GetName("BQC_" + text16, "Unlock") + "</color>\n";
			}
			if (this.agent.inventory.equippedSpecialAbility != null)
			{
				Text text19 = this.charText;
				text19.text = text19.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("SpecialAbility", "Interface") + " - </color>\n";
				Text text20 = this.charText;
				text3 = text20.text;
				text20.text = string.Concat(new string[]
				{
					text3,
					"<color=cyan>",
					this.gc.nameDB.GetName(this.agent.inventory.equippedSpecialAbility.invItemName, "Item"),
					"</color>\n<color=white>",
					this.gc.nameDB.GetName(this.agent.inventory.equippedSpecialAbility.invItemName, "Description"),
					"</color>\n"
				});
			}
			bool flag = false;
			foreach (Trait trait in this.statusEffects.TraitList)
			{
				if (trait.addedInGame && !this.statusEffects.hasStatusEffect(trait.traitName))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				Text text21 = this.charText;
				text21.text = text21.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("ExtraTraits", "Interface") + " - </color>\n";
				foreach (Trait trait2 in this.statusEffects.TraitList)
				{
					bool flag2 = false;
					if (!trait2.addedInGame)
					{
						flag2 = true;
					}
					if (this.statusEffects.hasStatusEffect(trait2.traitName))
					{
						flag2 = true;
					}
					if (!flag2)
					{
						Text text22 = this.charText;
						text3 = text22.text;
						text22.text = string.Concat(new string[]
						{
							text3,
							"<color=cyan>",
							this.gc.nameDB.GetName(trait2.traitName, "StatusEffect"),
							"</color>\n<color=white>",
							this.gc.nameDB.GetName(trait2.traitName, "Description"),
							"</color>\n"
						});
					}
				}
			}
			bool flag3 = false;
			if (this.agent.possessing || this.agent.transforming)
			{
				foreach (Trait trait3 in this.statusEffects.TraitList)
				{
					if (!trait3.addedInGame)
					{
						flag3 = true;
					}
				}
			}
			if ((!this.agent.possessing && !this.agent.transforming) || flag3)
			{
				Text text23 = this.charText;
				text23.text = text23.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("StartingTraits", "Interface") + " - </color>\n";
				foreach (Trait trait4 in this.statusEffects.TraitList)
				{
					bool flag4 = false;
					if (trait4.addedInGame)
					{
						flag4 = true;
						flag = true;
					}
					if (this.statusEffects.hasStatusEffect(trait4.traitName))
					{
						flag4 = true;
					}
					if (!flag4)
					{
						Text text24 = this.charText;
						text3 = text24.text;
						text24.text = string.Concat(new string[]
						{
							text3,
							"<color=cyan>",
							this.gc.nameDB.GetName(trait4.traitName, "StatusEffect"),
							"</color>\n<color=white>",
							this.gc.nameDB.GetName(trait4.traitName, "Description"),
							"</color>\n"
						});
					}
				}
			}
		}
	}

	public void OnScroll(PointerEventData eventData)
	{
		this.DoScroll(eventData.scrollDelta.y);
	}

	public void DoScroll(float scrollDelta)
	{
		this.MaxScroll = this.ContentRef.rect.height - this.TransRef.rect.height;
		if (this.scrollBar.value > 0f || scrollDelta >= 0f)
		{
			this.ContentRef.anchoredPosition += new Vector2(0f, -scrollDelta * this.ScrollSpeed);
			if (this.ContentRef.anchoredPosition.y < this.MinScroll)
			{
				this.ContentRef.anchoredPosition = new Vector2(0f, this.MinScroll);
			}
			else if (this.ContentRef.anchoredPosition.y > this.MaxScroll)
			{
				this.ContentRef.anchoredPosition = new Vector2(0f, this.MaxScroll);
			}
		}
	}

	public void ResetScrollBar()
	{
		this.scrollBar.value = 1f;
	}

	private void Update()
	{
		if (Time.frameCount % 30 == 0 && this.canvas.enabled)
		{
			this.UpdateStats();
		}
	}
}
