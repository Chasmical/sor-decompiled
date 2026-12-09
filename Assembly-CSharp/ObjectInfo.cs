using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ObjectInfo : MonoBehaviour
{
	private GameController gc;

	public Text myText;

	public Text myText2;

	public Text myText3;

	public Text myText4;

	public PlayfieldObject playfieldObject;

	public Agent myAgent;

	public Agent otherAgent;

	public ObjectReal objectReal;

	public Transform tr;

	public Transform tr2;

	public GameObject go;

	public CanvasGroup canvasGroup;

	public CanvasGroup textCanvasGroup;

	public CanvasGroup textCanvasGroup2;

	public CanvasGroup textCanvasGroup3;

	public CanvasGroup textCanvasGroup4;

	public Canvas canvas;

	public bool isActive;

	public RectTransform rectTransform;

	public RectTransform myTextRect;

	public RectTransform myTextRect2;

	public RectTransform myTextRect3;

	public RectTransform myTextRect4;

	public RectTransform backgroundRect;

	public RectTransform backgroundRect2;

	public RectTransform backgroundRect3;

	public RectTransform backgroundRect4;

	public RectTransform myBackgroundRect;

	public float curPosY;

	public float curScale;

	public bool importantText;

	public GameObject backgroundGo;

	public GameObject backgroundGo2;

	public GameObject backgroundGo3;

	public GameObject backgroundGo4;

	public string previousRel;

	public bool previousInnocence;

	public static bool gotPlayerText;

	public static string playerText;

	public static string player1Text;

	public static string player2Text;

	public static string player3Text;

	public static string player4Text;

	private void OnEnable()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.tr2 = base.transform.GetChild(0).transform;
		this.go = base.gameObject;
		this.myText = this.tr2.Find("ObjectInfoText").GetComponent<Text>();
		this.myText2 = this.tr2.Find("ObjectInfoText2").GetComponent<Text>();
		this.myText3 = this.tr2.Find("ObjectInfoText3").GetComponent<Text>();
		this.myText4 = this.tr2.Find("ObjectInfoText4").GetComponent<Text>();
		this.rectTransform = base.GetComponent<RectTransform>();
		this.myTextRect = this.myText.GetComponent<RectTransform>();
		this.myTextRect2 = this.myText2.GetComponent<RectTransform>();
		this.myTextRect3 = this.myText3.GetComponent<RectTransform>();
		this.myTextRect4 = this.myText4.GetComponent<RectTransform>();
		this.canvasGroup = base.GetComponent<CanvasGroup>();
		this.canvas = base.GetComponent<Canvas>();
		this.textCanvasGroup = this.tr2.Find("ObjectInfoText").GetComponent<CanvasGroup>();
		this.textCanvasGroup2 = this.tr2.Find("ObjectInfoText2").GetComponent<CanvasGroup>();
		this.textCanvasGroup3 = this.tr2.Find("ObjectInfoText3").GetComponent<CanvasGroup>();
		this.textCanvasGroup4 = this.tr2.Find("ObjectInfoText4").GetComponent<CanvasGroup>();
		this.backgroundGo = this.tr2.Find("Background").gameObject;
		this.backgroundRect = this.backgroundGo.GetComponent<RectTransform>();
		this.backgroundGo2 = this.tr2.Find("Background2").gameObject;
		this.backgroundRect2 = this.backgroundGo2.GetComponent<RectTransform>();
		this.backgroundGo3 = this.tr2.Find("Background3").gameObject;
		this.backgroundRect3 = this.backgroundGo3.GetComponent<RectTransform>();
		this.backgroundGo4 = this.tr2.Find("Background4").gameObject;
		this.backgroundRect4 = this.backgroundGo4.GetComponent<RectTransform>();
		this.myBackgroundRect = null;
		this.isActive = true;
		this.canvasGroup.alpha = 0f;
		this.textCanvasGroup.alpha = 0f;
		this.textCanvasGroup2.alpha = 0f;
		this.otherAgent = null;
		this.objectReal = null;
		this.previousRel = null;
		this.previousInnocence = false;
		this.rectTransform.localScale = new Vector3(0.0072f, 0.0072f, 0.0072f);
		this.curPosY = -0.14f;
		this.curScale = 0.72f;
		base.StartCoroutine(this.CheckDistance());
		if (!ObjectInfo.gotPlayerText)
		{
			ObjectInfo.playerText = this.gc.nameDB.GetName("PlayerMarker", "Interface");
			ObjectInfo.player1Text = this.gc.nameDB.GetName("PlayerMarker1", "Interface");
			ObjectInfo.player2Text = this.gc.nameDB.GetName("PlayerMarker2", "Interface");
			ObjectInfo.player3Text = this.gc.nameDB.GetName("PlayerMarker3", "Interface");
			ObjectInfo.player4Text = this.gc.nameDB.GetName("PlayerMarker4", "Interface");
			ObjectInfo.gotPlayerText = true;
		}
	}

	private void OnDisable()
	{
	}

	private void Start()
	{
		if (this.gc.changeFont)
		{
			Text[] componentsInChildren = this.tr.GetComponentsInChildren<Text>(true);
			foreach (Text text in componentsInChildren)
			{
				this.gc.SetFont(text);
			}
		}
		this.canvas.overrideSorting = true;
		this.canvas.sortingOrder = -3;
	}

	private IEnumerator CheckDistance()
	{
		while (this.isActive)
		{
			yield return new WaitForSeconds(0.1f);
			if (this.gc.coopMode && !this.gc.splitScreen)
			{
				if (Vector2.Distance(this.playfieldObject.tr.position, this.myAgent.tr.position) >= 30f)
				{
					this.isActive = false;
				}
			}
			else if (this.gc.fourPlayerMode && !this.gc.splitScreen)
			{
				if (Vector2.Distance(this.playfieldObject.tr.position, this.myAgent.tr.position) >= 30f)
				{
					this.isActive = false;
				}
			}
			else if (Vector2.Distance(this.playfieldObject.tr.position, this.myAgent.tr.position) >= 13.44f)
			{
				this.isActive = false;
			}
		}
		yield break;
	}

	public void DestroyMe()
	{
		this.playfieldObject.objectInfo[this.myAgent.isPlayer - 1] = null;
		if (this.playfieldObject.objectInfo[0] == null && this.playfieldObject.objectInfo[1] == null && this.playfieldObject.objectInfo[2] == null && this.playfieldObject.objectInfo[3] == null)
		{
			this.playfieldObject.showingObjectInfo = false;
		}
		this.gc.objectInfoList.Remove(this);
		base.gameObject.Recycle();
	}

	private void LateUpdate()
	{
		if (this.otherAgent != null)
		{
			if (this.otherAgent.isPlayer != 0)
			{
				this.myText.color = Color.white;
				this.myText2.color = Color.white;
				this.myBackgroundRect = this.backgroundRect2;
				this.backgroundGo.SetActive(false);
				this.backgroundGo2.SetActive(true);
				this.backgroundGo3.SetActive(false);
				this.backgroundGo4.SetActive(false);
				if (!this.gc.multiplayerMode)
				{
					if (!this.gc.coopMode && !this.gc.fourPlayerMode)
					{
						this.myText.text = ObjectInfo.playerText;
					}
					else if (this.otherAgent.isPlayer == 1)
					{
						this.myText.text = ObjectInfo.player1Text;
					}
					else if (this.otherAgent.isPlayer == 2)
					{
						this.myText.text = ObjectInfo.player2Text;
					}
					else if (this.otherAgent.isPlayer == 3)
					{
						this.myText.text = ObjectInfo.player3Text;
					}
					else if (this.otherAgent.isPlayer == 4)
					{
						this.myText.text = ObjectInfo.player4Text;
					}
				}
				else
				{
					this.myText.text = this.otherAgent.playerUniqueID;
				}
				this.myText2.text = "(" + this.otherAgent.agentRealName + ")";
			}
			else
			{
				this.myText.text = this.otherAgent.agentRealName;
				if (this.otherAgent.ownerID > 0)
				{
					this.myText.color = new Color32(byte.MaxValue, 225, 0, byte.MaxValue);
				}
				else
				{
					this.myText.color = Color.white;
				}
				string relType = this.otherAgent.relationships.RelDic[this.myAgent.UID].relType;
				bool flag = false;
				if (this.myAgent.enforcer)
				{
					flag = this.otherAgent.statusEffects.IsInnocent(this.myAgent);
				}
				this.backgroundGo.SetActive(false);
				this.backgroundGo2.SetActive(false);
				this.backgroundGo3.SetActive(false);
				this.backgroundGo4.SetActive(false);
				this.myText2.text = string.Empty;
				this.myText3.text = string.Empty;
				this.myText4.text = string.Empty;
				if (this.previousRel != relType || flag != this.previousInnocence)
				{
					if (relType.Contains("Hateful"))
					{
						this.myText2.color = Color.red;
						this.myText2.text = "(" + InvInterface.hatefulName + ")";
						this.myBackgroundRect = this.backgroundRect2;
						this.backgroundGo.SetActive(false);
						this.backgroundGo2.SetActive(true);
						this.backgroundGo3.SetActive(false);
						this.backgroundGo4.SetActive(false);
					}
					else if (relType.Contains("Annoyed"))
					{
						this.myText2.color = new Color32(byte.MaxValue, 155, 0, byte.MaxValue);
						this.myText2.text = "(" + InvInterface.annoyedName + ")";
						this.myBackgroundRect = this.backgroundRect2;
						this.backgroundGo.SetActive(false);
						this.backgroundGo2.SetActive(true);
						this.backgroundGo3.SetActive(false);
						this.backgroundGo4.SetActive(false);
					}
					else if (relType.Contains("Friendly"))
					{
						this.myText2.color = Color.cyan;
						this.myText2.text = "(" + InvInterface.friendlyName + ")";
						this.myBackgroundRect = this.backgroundRect2;
						this.backgroundGo.SetActive(false);
						this.backgroundGo2.SetActive(true);
						this.backgroundGo3.SetActive(false);
						this.backgroundGo4.SetActive(false);
					}
					else if (relType.Contains("Loyal"))
					{
						this.myText2.color = Color.cyan;
						this.myText2.text = "(" + InvInterface.loyalName + ")";
						this.myBackgroundRect = this.backgroundRect2;
						this.backgroundGo.SetActive(false);
						this.backgroundGo2.SetActive(true);
						this.backgroundGo3.SetActive(false);
						this.backgroundGo4.SetActive(false);
					}
					else if (relType.Contains("Aligned"))
					{
						this.myText2.color = Color.green;
						this.myText2.text = "(" + InvInterface.alignedName + ")";
						this.myBackgroundRect = this.backgroundRect2;
						this.backgroundGo.SetActive(false);
						this.backgroundGo2.SetActive(true);
						this.backgroundGo3.SetActive(false);
						this.backgroundGo4.SetActive(false);
					}
					else if (relType.Contains("Submissive"))
					{
						this.myText2.color = Color.green;
						this.myText2.text = "(" + InvInterface.submissiveName + ")";
						this.myBackgroundRect = this.backgroundRect2;
						this.backgroundGo.SetActive(false);
						this.backgroundGo2.SetActive(true);
						this.backgroundGo3.SetActive(false);
						this.backgroundGo4.SetActive(false);
					}
					else
					{
						this.myText2.text = string.Empty;
						this.myBackgroundRect = this.backgroundRect;
						this.backgroundGo.SetActive(true);
						this.backgroundGo2.SetActive(false);
						this.backgroundGo3.SetActive(false);
						this.backgroundGo4.SetActive(false);
					}
					if (this.otherAgent.statusEffects.StatusEffectList.Count > 0)
					{
						if (this.backgroundGo2.activeSelf)
						{
							this.myText3.color = Color.magenta;
							if (this.otherAgent.statusEffects.StatusEffectList.Count > 1)
							{
								this.myText3.text = "(" + this.gc.nameDB.GetName(this.otherAgent.statusEffects.StatusEffectList[0].statusEffectName, "StatusEffect") + "...)";
							}
							else
							{
								this.myText3.text = "(" + this.gc.nameDB.GetName(this.otherAgent.statusEffects.StatusEffectList[0].statusEffectName, "StatusEffect") + ")";
							}
							this.myBackgroundRect = this.backgroundRect3;
							this.backgroundGo.SetActive(false);
							this.backgroundGo2.SetActive(false);
							this.backgroundGo3.SetActive(true);
							this.backgroundGo4.SetActive(false);
						}
						else
						{
							this.myText2.color = Color.magenta;
							if (this.otherAgent.statusEffects.StatusEffectList.Count > 1)
							{
								this.myText2.text = "(" + this.gc.nameDB.GetName(this.otherAgent.statusEffects.StatusEffectList[0].statusEffectName, "StatusEffect") + "...)";
							}
							else
							{
								this.myText2.text = "(" + this.gc.nameDB.GetName(this.otherAgent.statusEffects.StatusEffectList[0].statusEffectName, "StatusEffect") + ")";
							}
							this.myBackgroundRect = this.backgroundRect2;
							this.backgroundGo.SetActive(false);
							this.backgroundGo2.SetActive(true);
							this.backgroundGo3.SetActive(false);
							this.backgroundGo4.SetActive(false);
						}
					}
					if (this.myAgent.enforcer && !flag)
					{
						if (this.backgroundGo3.activeSelf)
						{
							this.myText4.color = new Color32(byte.MaxValue, 155, 0, byte.MaxValue);
							this.myText4.text = "(" + InvInterface.guiltyName + ")";
							this.myBackgroundRect = this.backgroundRect4;
							this.backgroundGo.SetActive(false);
							this.backgroundGo2.SetActive(false);
							this.backgroundGo3.SetActive(false);
							this.backgroundGo4.SetActive(true);
						}
						else if (this.backgroundGo2.activeSelf)
						{
							this.myText3.color = new Color32(byte.MaxValue, 155, 0, byte.MaxValue);
							this.myText3.text = "(" + InvInterface.guiltyName + ")";
							this.myBackgroundRect = this.backgroundRect3;
							this.backgroundGo.SetActive(false);
							this.backgroundGo2.SetActive(false);
							this.backgroundGo3.SetActive(true);
							this.backgroundGo4.SetActive(false);
						}
						else
						{
							this.myText2.color = new Color32(byte.MaxValue, 155, 0, byte.MaxValue);
							this.myText2.text = "(" + InvInterface.guiltyName + ")";
							this.myBackgroundRect = this.backgroundRect2;
							this.backgroundGo.SetActive(false);
							this.backgroundGo2.SetActive(true);
							this.backgroundGo3.SetActive(false);
							this.backgroundGo4.SetActive(false);
						}
					}
				}
			}
		}
		else if (this.objectReal != null)
		{
			this.myText.text = this.objectReal.objectRealRealName;
		}
		this.tr.position = new Vector3(this.playfieldObject.objectSprite.tr.position.x, this.playfieldObject.tr.position.y - 0.72f + this.curPosY, -8f);
		this.tr.localScale = new Vector3(this.curScale, this.curScale, this.curScale);
		float num = this.myTextRect.rect.width;
		if (this.myTextRect2.rect.width > this.myTextRect.rect.width)
		{
			num = this.myTextRect2.rect.width;
		}
		if (this.myTextRect3.rect.width > this.myTextRect.rect.width && this.myTextRect3.rect.width > this.myTextRect2.rect.width)
		{
			num = this.myTextRect3.rect.width;
		}
		if (this.myTextRect4.rect.width > this.myTextRect.rect.width && this.myTextRect4.rect.width > this.myTextRect2.rect.width && this.myTextRect4.rect.width > this.myTextRect3.rect.width)
		{
			num = this.myTextRect4.rect.width;
		}
		this.myBackgroundRect.sizeDelta = new Vector2(num * 0.5f + 30f, this.myBackgroundRect.sizeDelta.y);
		if (this.otherAgent != null && ((this.otherAgent.dead && !this.otherAgent.resurrect) || this.otherAgent.invisible || this.otherAgent.rogueVisionInvisible))
		{
			this.isActive = false;
		}
		if (this.objectReal != null && this.objectReal.destroyed)
		{
			this.isActive = false;
		}
	}

	public void UpdateStuff()
	{
		float num = 0.04f;
		float num2 = 1f;
		if (this.gc.fourPlayerMode && this.gc.splitScreen)
		{
			num = 0.03f;
			num2 = 0.8f;
		}
		if (!this.isActive && Time.timeScale > 0f)
		{
			if (this.canvasGroup.alpha > 0f)
			{
				this.canvasGroup.alpha -= 0.15f * Time.deltaTime * 60f * (1f / Time.timeScale);
				this.textCanvasGroup.alpha -= 0.15f * Time.deltaTime * 60f * (1f / Time.timeScale);
				this.textCanvasGroup2.alpha -= 0.15f * Time.deltaTime * 60f * (1f / Time.timeScale);
				this.curScale -= num * Time.deltaTime * 60f * (1f / Time.timeScale);
				this.curPosY -= 0.02f * Time.deltaTime * 60f * (1f / Time.timeScale);
			}
			if (this.canvasGroup.alpha <= 0f)
			{
				this.canvasGroup.alpha = 0f;
				this.textCanvasGroup.alpha = 0f;
				this.textCanvasGroup2.alpha = 0f;
				this.curScale = this.curScale;
				this.curPosY = -0.14f;
				this.DestroyMe();
			}
		}
		else if (Time.timeScale > 0f)
		{
			if (this.canvasGroup.alpha < 1f)
			{
				this.canvasGroup.alpha += 0.25f * Time.deltaTime * 60f * (1f / Time.timeScale);
				this.textCanvasGroup.alpha += 0.25f * Time.deltaTime * 60f * (1f / Time.timeScale);
				this.textCanvasGroup2.alpha += 0.25f * Time.deltaTime * 60f * (1f / Time.timeScale);
				this.curScale += num * Time.deltaTime * 60f * (1f / Time.timeScale);
				this.curPosY += 0.02f * Time.deltaTime * 60f * (1f / Time.timeScale);
			}
			if (this.canvasGroup.alpha >= 1f)
			{
				this.canvasGroup.alpha = 1f;
				this.textCanvasGroup.alpha = 1f;
				this.textCanvasGroup2.alpha = 1f;
				this.curScale = num2;
				this.curPosY = 0f;
			}
		}
	}

	private void Update()
	{
		this.UpdateStuff();
	}
}
