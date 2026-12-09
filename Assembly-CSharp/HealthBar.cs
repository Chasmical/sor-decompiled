using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
	private GameController gc;

	private Agent agent;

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

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	public void RealAwake()
	{
		this.healthBarStaticImage = base.transform.FindChild("HealthBarStatic").GetComponent<Image>();
		this.healthBarStaticColor = this.healthBarStaticImage.color;
		this.healthBarDynamic = base.transform.FindChild("HealthBarDynamic").gameObject;
		this.healthBarDynamicImage = base.transform.FindChild("HealthBarDynamic").GetComponent<Image>();
		this.dTr = this.healthBarDynamic.transform;
		this.healthBarDynamic2 = base.transform.FindChild("HealthBarDynamic2").gameObject;
		this.healthBarDynamic2Image = base.transform.FindChild("HealthBarDynamic2").GetComponent<Image>();
		this.healthBarDynamic2Color = this.healthBarDynamic2Image.color;
		this.dTr2 = this.healthBarDynamic2.transform;
		this.healthText = base.transform.FindChild("HealthBarText").GetComponent<Text>();
		this.agent = base.transform.GetComponentInParent<NonClickableGUI>().agent;
		this.face = base.transform.parent.transform.FindChild("HealthBarFace").gameObject;
		this.agent.healthBar = this;
		this.healthBarYellowSprite = Resources.Load<Sprite>("HealthBarYellow");
		this.healthBarOrangeSprite = Resources.Load<Sprite>("HealthBarOrange");
		this.healthBarRedSprite = Resources.Load<Sprite>("HealthBarRed");
		if (this.gc.fourPlayerMode)
		{
			this.healthBarYellow_P1Sprite = Resources.Load<Sprite>("HealthBarYellow_P1");
			this.healthBarOrange_P1Sprite = Resources.Load<Sprite>("HealthBarOrange_P1");
			this.healthBarRed_P1Sprite = Resources.Load<Sprite>("HealthBarRed_P1");
			this.healthBarYellow_P2Sprite = Resources.Load<Sprite>("HealthBarYellow_P2");
			this.healthBarOrange_P2Sprite = Resources.Load<Sprite>("HealthBarOrange_P2");
			this.healthBarRed_P2Sprite = Resources.Load<Sprite>("HealthBarRed_P2");
			this.healthBarYellow_P3Sprite = Resources.Load<Sprite>("HealthBarYellow_P3");
			this.healthBarOrange_P3Sprite = Resources.Load<Sprite>("HealthBarOrange_P3");
			this.healthBarRed_P3Sprite = Resources.Load<Sprite>("HealthBarRed_P3");
			this.healthBarYellow_P4Sprite = Resources.Load<Sprite>("HealthBarYellow_P4");
			this.healthBarOrange_P4Sprite = Resources.Load<Sprite>("HealthBarOrange_P4");
			this.healthBarRed_P4Sprite = Resources.Load<Sprite>("HealthBarRed_P4");
		}
		this.SetHealthBarSprite();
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

	public void SetHealthBarSprite()
	{
		if (!this.gc.fourPlayerMode)
		{
			this.healthBarStaticImage.sprite = this.healthBarRedSprite;
			this.healthBarDynamic2Image.sprite = this.healthBarOrangeSprite;
		}
		else if (this.agent.isPlayer == 1)
		{
			this.healthBarStaticImage.sprite = this.healthBarRed_P1Sprite;
			this.healthBarDynamicImage.sprite = this.healthBarYellow_P1Sprite;
			this.healthBarDynamic2Image.sprite = this.healthBarOrange_P1Sprite;
		}
		else if (this.agent.isPlayer == 2)
		{
			this.healthBarStaticImage.sprite = this.healthBarRed_P2Sprite;
			this.healthBarDynamicImage.sprite = this.healthBarYellow_P2Sprite;
			this.healthBarDynamic2Image.sprite = this.healthBarOrange_P2Sprite;
		}
		else if (this.agent.isPlayer == 3)
		{
			this.healthBarStaticImage.sprite = this.healthBarRed_P3Sprite;
			this.healthBarDynamicImage.sprite = this.healthBarYellow_P3Sprite;
			this.healthBarDynamic2Image.sprite = this.healthBarOrange_P3Sprite;
		}
		else if (this.agent.isPlayer == 4)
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
		while (this.agent.agentHitboxScript.hairType == string.Empty || this.agent.agentHitboxScript.hairType == null)
		{
			yield return null;
		}
		this.SetupFace();
		yield break;
	}

	public void SetupFace()
	{
		this.face.transform.FindChild("Head").GetComponent<Image>().color = this.agent.agentHitboxScript.skinColor;
		this.face.transform.FindChild("Hair").GetComponent<Image>().sprite = Resources.Load<Sprite>(this.agent.agentHitboxScript.hairType + "S");
		this.face.transform.FindChild("Hair").GetComponent<Image>().color = this.agent.agentHitboxScript.hairColor;
		if (this.agent.agentHitboxScript.hairType != null)
		{
			Vector2 vector = new Vector2((float)Resources.Load<Texture>(this.agent.agentHitboxScript.hairType + "S").width, (float)Resources.Load<Texture>(this.agent.agentHitboxScript.hairType + "S").height);
			this.face.transform.FindChild("Hair").GetComponent<RectTransform>().sizeDelta = vector;
		}
		if (this.agent.agentHitboxScript.facialHairType == string.Empty || this.agent.agentHitboxScript.facialHairType == "None")
		{
			this.face.transform.FindChild("FacialHair").gameObject.SetActive(false);
		}
		else
		{
			this.face.transform.FindChild("FacialHair").gameObject.SetActive(true);
			this.face.transform.FindChild("FacialHair").GetComponent<Image>().sprite = Resources.Load<Sprite>(this.agent.agentHitboxScript.facialHairType + "S");
		}
		this.face.transform.FindChild("FacialHair").GetComponent<Image>().color = this.agent.agentHitboxScript.facialHairColor;
		if (this.agent.agentName == "ShapeShifter")
		{
			this.face.transform.FindChild("Eyes").GetComponent<Image>().color = Color.red;
		}
		else
		{
			this.face.transform.FindChild("Eyes").GetComponent<Image>().color = Color.white;
		}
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
		this.healthBarStaticImage.sprite = null;
		this.healthBarDynamic2Image.sprite = null;
		this.healthBarStaticImage.color = Color.white;
		this.healthBarDynamic2Image.color = Color.white;
		yield return null;
		this.healthBarStaticImage.color = this.healthBarStaticColor;
		this.healthBarDynamic2Image.color = this.healthBarDynamic2Color;
		this.SetHealthBarSprite();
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
		float num = Mathf.Clamp(this.agent.health, 0f, 500f);
		this.healthText.text = string.Concat(new object[]
		{
			this.gc.nameDB.GetName("Health", "Interface"),
			": ",
			(int)num,
			"/",
			this.agent.healthMax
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
	}

	public void HealthBarChange()
	{
		float num = Mathf.Clamp(this.agent.health / this.agent.healthMax, 0f, 1000f);
		float num2 = Mathf.Lerp(this.dTr.localScale.x, num * 1f, 0.2f);
		this.dTr.localScale = new Vector3(num2, this.dTr.localScale.y, this.dTr.localScale.z);
		if (this.dTr.localScale.x <= num * 1f + 0.001f && this.dTr.localScale.x >= num * 1f - 0.001f)
		{
			this.healthBarChanging = false;
		}
		if (this.dTr.localScale.x < 0f)
		{
			this.dTr.localScale = new Vector3(0f, this.dTr.localScale.y, this.dTr.localScale.z);
		}
		if (this.agent.statusEffects.hasTrait("SuperchargeHealth"))
		{
			this.dTr.localScale = new Vector3(1f, this.dTr.localScale.y, this.dTr.localScale.z);
		}
	}

	public void HealthBar2Change()
	{
		float num = Mathf.Clamp(this.agent.health / this.agent.healthMax, 0f, 1000f);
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
		float num = Mathf.Clamp(this.agent.health / this.agent.healthMax, 0f, 1000f);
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
		this.HealthBarChange();
		if (!this.gc.loadComplete)
		{
			this.HealthBar2Set();
		}
		if (this.healthBar2Changing)
		{
			this.HealthBar2Change();
		}
		else if (this.healthBar2ChangeTime > 0f)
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

	private void Update()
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
