using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
	private GameController gc;

	public GameResources gr;

	public Agent agent;

	public GameObject face;

	public Text healthText;

	public bool healthBarChanging;

	public bool healthBar2Changing;

	public Image healthBarStaticImage;

	public Color healthBarStaticColor;

	public GameObject healthBarDynamic;

	public GameObject healthBarDynamic2;

	public Image healthBarDynamicImage;

	public Image healthBarDynamic2Image;

	public Color healthBarDynamic2Color;

	public CanvasGroup healthBarFlash;

	public Transform dTr;

	public Transform dTr2;

	public float healthBar2ChangeTime;

	public bool healthBarFlashingPeriodic;

	public Sprite healthBarYellowSprite;

	public Sprite healthBarOrangeSprite;

	public Sprite healthBarRedSprite;

	public Sprite healthBarYellow_P1Sprite;

	public Sprite healthBarOrange_P1Sprite;

	public Sprite healthBarRed_P1Sprite;

	public Sprite healthBarYellow_P2Sprite;

	public Sprite healthBarOrange_P2Sprite;

	public Sprite healthBarRed_P2Sprite;

	public Sprite healthBarYellow_P3Sprite;

	public Sprite healthBarOrange_P3Sprite;

	public Sprite healthBarRed_P3Sprite;

	public Sprite healthBarYellow_P4Sprite;

	public Sprite healthBarOrange_P4Sprite;

	public Sprite healthBarRed_P4Sprite;

	private string healthName;

	public Vector3 myLocalScale;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
	}

	public void RealAwake()
	{
		this.healthBarStaticImage = base.transform.Find("HealthBarStatic").GetComponent<Image>();
		this.healthBarStaticColor = this.healthBarStaticImage.color;
		this.healthBarFlash = base.transform.Find("HealthBarFlash").GetComponent<CanvasGroup>();
		this.healthBarDynamic = base.transform.Find("HealthBarDynamic").gameObject;
		this.healthBarDynamicImage = base.transform.Find("HealthBarDynamic").GetComponent<Image>();
		this.dTr = this.healthBarDynamic.transform;
		this.healthBarDynamic2 = base.transform.Find("HealthBarDynamic2").gameObject;
		this.healthBarDynamic2Image = base.transform.Find("HealthBarDynamic2").GetComponent<Image>();
		this.healthBarDynamic2Color = this.healthBarDynamic2Image.color;
		this.dTr2 = this.healthBarDynamic2.transform;
		this.healthText = base.transform.Find("HealthBarText").GetComponent<Text>();
		this.agent = base.transform.GetComponentInParent<NonClickableGUI>().agent;
		this.face = base.transform.parent.transform.Find("HealthBarFace").gameObject;
		this.agent.healthBar = this;
		this.healthBarYellowSprite = this.gr.gui[3];
		this.healthBarOrangeSprite = this.gr.gui[1];
		this.healthBarRedSprite = this.gr.gui[2];
		if (this.gc.fourPlayerMode)
		{
			this.healthBarYellow_P1Sprite = this.gr.gui[6];
			this.healthBarOrange_P1Sprite = this.gr.gui[4];
			this.healthBarRed_P1Sprite = this.gr.gui[5];
			this.healthBarYellow_P2Sprite = this.gr.gui[9];
			this.healthBarOrange_P2Sprite = this.gr.gui[7];
			this.healthBarRed_P2Sprite = this.gr.gui[8];
			this.healthBarYellow_P3Sprite = this.gr.gui[12];
			this.healthBarOrange_P3Sprite = this.gr.gui[10];
			this.healthBarRed_P3Sprite = this.gr.gui[11];
			this.healthBarYellow_P4Sprite = this.gr.gui[15];
			this.healthBarOrange_P4Sprite = this.gr.gui[13];
			this.healthBarRed_P4Sprite = this.gr.gui[14];
		}
		this.SetHealthBarSprite();
		this.healthName = this.gc.nameDB.GetName("Health", "Interface");
	}

	public void RealAwakeB()
	{
		this.agent.healthBar = this;
	}

	private void Start()
	{
	}

	public void RealStart()
	{
		this.SetHealthBar();
		this.UpdateHealthText();
		base.StartCoroutine(this.WaitToSetupFace());
	}

	public void RealStartB()
	{
		base.StartCoroutine(this.WaitToSetupFace());
	}

	public void SetHealthBarSprite()
	{
		if (!this.gc.fourPlayerMode)
		{
			this.healthBarStaticImage.sprite = this.healthBarRedSprite;
			this.healthBarDynamicImage.sprite = this.healthBarYellowSprite;
			this.healthBarDynamic2Image.sprite = this.healthBarOrangeSprite;
			return;
		}
		if (this.agent.isPlayer == 1)
		{
			this.healthBarStaticImage.sprite = this.healthBarRed_P1Sprite;
			this.healthBarDynamicImage.sprite = this.healthBarYellow_P1Sprite;
			this.healthBarDynamic2Image.sprite = this.healthBarOrange_P1Sprite;
			return;
		}
		if (this.agent.isPlayer == 2)
		{
			this.healthBarStaticImage.sprite = this.healthBarRed_P2Sprite;
			this.healthBarDynamicImage.sprite = this.healthBarYellow_P2Sprite;
			this.healthBarDynamic2Image.sprite = this.healthBarOrange_P2Sprite;
			return;
		}
		if (this.agent.isPlayer == 3)
		{
			this.healthBarStaticImage.sprite = this.healthBarRed_P3Sprite;
			this.healthBarDynamicImage.sprite = this.healthBarYellow_P3Sprite;
			this.healthBarDynamic2Image.sprite = this.healthBarOrange_P3Sprite;
			return;
		}
		if (this.agent.isPlayer == 4)
		{
			this.healthBarStaticImage.sprite = this.healthBarRed_P4Sprite;
			this.healthBarDynamicImage.sprite = this.healthBarYellow_P4Sprite;
			this.healthBarDynamic2Image.sprite = this.healthBarOrange_P4Sprite;
		}
	}

	public IEnumerator WaitToSetupFace()
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		this.SetupFace();
		yield break;
	}

	public IEnumerator SetupFaceAfterTick()
	{
		yield return null;
		while (this.agent.agentHitboxScript.hairType == "" || this.agent.agentHitboxScript.hairType == null)
		{
			yield return null;
		}
		this.SetupFace();
		yield break;
	}

	public void SetupFace()
	{
		if (this.agent.usesNewHead)
		{
			this.face.transform.Find("Head").GetComponent<Image>().color = AgentHitbox.skinClear;
		}
		else
		{
			this.face.transform.Find("Head").GetComponent<Image>().color = this.agent.agentHitboxScript.skinColor;
		}
		if (this.agent.agentName == "Slavemaster")
		{
			this.face.transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic["SlavemasterMaskSpecialS"];
		}
		else
		{
			this.face.transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic[this.agent.agentHitboxScript.hairType + "S"];
		}
		this.face.transform.Find("Hair").GetComponent<Image>().color = this.agent.agentHitboxScript.hairColor;
		if (this.agent.agentHitboxScript.hairType != null)
		{
			Vector2 vector = new Vector2(this.gr.hairDic[this.agent.agentHitboxScript.hairType + "S"].bounds.size.x * 100f, this.gr.hairDic[this.agent.agentHitboxScript.hairType + "S"].bounds.size.y * 100f);
			this.face.transform.Find("Hair").GetComponent<RectTransform>().sizeDelta = vector;
		}
		if (this.agent.agentHitboxScript.facialHairType == "" || this.agent.agentHitboxScript.facialHairType == "None")
		{
			this.face.transform.Find("FacialHair").gameObject.SetActive(false);
		}
		else
		{
			this.face.transform.Find("FacialHair").gameObject.SetActive(true);
			this.face.transform.Find("FacialHair").GetComponent<Image>().sprite = this.gr.facialHairDic[this.agent.agentHitboxScript.facialHairType + "S"];
		}
		this.face.transform.Find("FacialHair").GetComponent<Image>().color = this.agent.agentHitboxScript.facialHairColor;
		if (this.agent.usesNewHead)
		{
			this.face.transform.Find("Eyes").GetComponent<Image>().color = AgentHitbox.skinClear;
			this.face.transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic["EyesS"];
			this.face.transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["Head"];
			return;
		}
		if (this.agent.agentName == "ShapeShifter")
		{
			this.face.transform.Find("Eyes").GetComponent<Image>().color = Color.red;
			this.face.transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic["EyesS"];
			this.face.transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["Head"];
			return;
		}
		if (this.agent.agentName == "Zombie")
		{
			this.face.transform.Find("Eyes").GetComponent<Image>().color = Color.yellow;
			this.face.transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic["EyesZombieS"];
			this.face.transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["Head"];
			return;
		}
		if (this.agent.agentName == "Cannibal")
		{
			this.face.transform.Find("Eyes").GetComponent<Image>().color = Color.white;
			this.face.transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic["EyesCannibalS"];
			this.face.transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["HeadCannibal"];
			return;
		}
		if (this.agent.agentName == "Custom")
		{
			this.face.transform.Find("Eyes").GetComponent<Image>().color = this.agent.agentHitboxScript.eyesColor;
			if (this.agent.customCharacterData != null)
			{
				try
				{
					this.face.transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic[this.agent.customCharacterData.eyesType + "S"];
				}
				catch
				{
				}
			}
			this.face.transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["Head"];
			return;
		}
		this.face.transform.Find("Eyes").GetComponent<Image>().color = Color.white;
		this.face.transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic["EyesS"];
		this.face.transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["Head"];
	}

	public void StartChange()
	{
		this.healthBarChanging = true;
		this.healthBar2Changing = false;
		this.healthBar2ChangeTime = 0.8f;
		this.UpdateHealthText();
		if (base.gameObject.activeSelf && this.gc.nonClickableGUI.gameObject.activeSelf)
		{
			base.StartCoroutine(this.HealthBarFlash());
		}
	}

	public IEnumerator HealthBarFlash()
	{
		this.healthBarFlash.alpha = 1f;
		yield return null;
		this.healthBarFlash.alpha = 0f;
		yield break;
	}

	public IEnumerator HealthBarFlashPeriodic()
	{
		while (this.healthBarFlashingPeriodic)
		{
			yield return new WaitForSeconds(1f);
			base.StartCoroutine(this.HealthBarFlash());
		}
		yield break;
	}

	public void UpdateHealthText()
	{
		float num = Mathf.Clamp(this.agent.health, 0f, this.agent.healthMax);
		this.healthText.text = string.Concat(new string[]
		{
			this.healthName,
			": ",
			((int)num).ToString(),
			"/",
			this.agent.healthMax.ToString()
		});
	}

	public void SetHealthBar()
	{
		float num = this.agent.health / this.agent.healthMax;
		this.dTr.localScale = new Vector3(num, this.dTr.localScale.y, this.dTr.localScale.z);
		this.dTr2.localScale = new Vector3(num, this.dTr2.localScale.y, this.dTr2.localScale.z);
		if (this.agent.GetComponent<StatusEffects>().hasTrait("SuperchargeHealth"))
		{
			this.dTr.localScale = new Vector3(1f, this.dTr.localScale.y, this.dTr.localScale.z);
			this.dTr2.localScale = new Vector3(1f, this.dTr2.localScale.y, this.dTr2.localScale.z);
		}
		this.myLocalScale = this.dTr.localScale;
	}

	public void HealthBarChange()
	{
		float num = Mathf.Clamp(this.agent.health / this.agent.healthMax, 0f, 1f);
		float num2 = Mathf.Lerp(this.myLocalScale.x, num * 1f, 0.2f);
		this.dTr.localScale = new Vector3(num2, this.myLocalScale.y, this.myLocalScale.z);
		this.myLocalScale = this.dTr.localScale;
		if (this.myLocalScale.x <= num * 1f + 0.001f && this.myLocalScale.x >= num * 1f - 0.001f)
		{
			this.healthBarChanging = false;
		}
		if (this.myLocalScale.x < 0f)
		{
			this.dTr.localScale = new Vector3(0f, this.myLocalScale.y, this.myLocalScale.z);
		}
		if (this.agent.statusEffects.hasTrait("SuperchargeHealth"))
		{
			this.dTr.localScale = new Vector3(1f, this.myLocalScale.y, this.myLocalScale.z);
		}
		this.myLocalScale = this.dTr.localScale;
	}

	public void HealthBar2Change()
	{
		float num = Mathf.Clamp(this.agent.health / this.agent.healthMax, 0f, 1f);
		float num2 = Mathf.Lerp(this.dTr2.localScale.x, num * 1f, 0.1f);
		this.dTr2.localScale = new Vector3(num2, this.dTr2.localScale.y, this.dTr2.localScale.z);
		if (this.dTr2.localScale.x <= num * 1f + 0.001f && this.dTr2.localScale.x >= num * 1f - 0.001f)
		{
			this.healthBar2Changing = false;
		}
		if (this.dTr2.localScale.x < 0f)
		{
			this.dTr2.localScale = new Vector3(0f, this.dTr2.localScale.y, this.dTr2.localScale.z);
		}
		if (this.agent.statusEffects.hasTrait("SuperchargeHealth"))
		{
			this.dTr2.localScale = new Vector3(1f, this.dTr2.localScale.y, this.dTr2.localScale.z);
		}
	}

	public void HealthBar2Set()
	{
		float num = Mathf.Clamp(this.agent.health / this.agent.healthMax, 0f, 1f);
		float num2 = num;
		this.dTr2.localScale = new Vector3(num2, this.dTr2.localScale.y, this.dTr2.localScale.z);
		if (this.dTr2.localScale.x <= num * 1f + 0.001f && this.dTr2.localScale.x >= num * 1f - 0.001f)
		{
			this.healthBar2Changing = false;
		}
		if (this.dTr2.localScale.x < 0f)
		{
			this.dTr2.localScale = new Vector3(0f, this.dTr2.localScale.y, this.dTr2.localScale.z);
		}
		if (this.agent.statusEffects.hasTrait("SuperchargeHealth"))
		{
			this.dTr2.localScale = new Vector3(1f, this.dTr2.localScale.y, this.dTr2.localScale.z);
		}
	}

	public void UpdateStuff()
	{
		if (!this.gc.gameEventsStarted)
		{
			return;
		}
		float num = Mathf.Clamp(this.agent.health / this.agent.healthMax, 0f, 1f);
		if (this.myLocalScale.x > num * 1f + 0.001f || this.myLocalScale.x < num * 1f - 0.001f)
		{
			this.HealthBarChange();
		}
		if (!this.gc.loadComplete)
		{
			this.HealthBar2Set();
		}
		if (this.healthBar2Changing)
		{
			this.HealthBar2Change();
			return;
		}
		if (this.healthBar2ChangeTime > 0f)
		{
			if (Time.timeScale > 0.2f)
			{
				this.healthBar2ChangeTime -= Time.deltaTime;
			}
			else
			{
				this.healthBar2ChangeTime -= Time.deltaTime * 5f;
			}
			if (this.healthBar2ChangeTime <= 0f)
			{
				this.healthBar2Changing = true;
			}
		}
	}

	public void UpdateHealthBar()
	{
		if (Time.timeScale <= 0.2f)
		{
			this.UpdateStuff();
		}
	}

	private void FixedUpdate()
	{
		if (Time.timeScale > 0.2f)
		{
			this.UpdateStuff();
		}
	}
}
