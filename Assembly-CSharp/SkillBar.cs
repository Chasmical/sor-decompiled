using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillBar : MonoBehaviour
{
	private GameController gc;

	public GameResources gr;

	public Agent agent;

	public GameObject face;

	public Text skillText;

	public Text skillBarDynamicText;

	public Text skillBarLevelNum;

	public bool skillBarChanging;

	public bool skillBar2Changing;

	public Image skillBarStaticImage;

	public Color skillBarStaticColor;

	public GameObject skillBarDynamic;

	public Image skillBarDynamicImage;

	public Color skillBarDynamicColor;

	public GameObject skillBarDynamic2;

	public Image skillBarDynamic2Image;

	public Color skillBarDynamic2Color;

	public Transform dTr;

	public Transform dTr2;

	public float skillBar2ChangeTime;

	public Sprite skillBarYellowSprite;

	public Sprite skillBarOrangeSprite;

	public Sprite skillBarRedSprite;

	public Animator animator;

	public GameObject dynamicTextHolder;

	public bool noChanges;

	public List<string> DynamicTextQueue = new List<string>();

	public List<Color32> ColorQueue = new List<Color32>();

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
	}

	public void RealAwake()
	{
		this.gc = GameController.gameController;
		this.skillBarStaticImage = base.transform.Find("SkillBarStatic").GetComponent<Image>();
		this.skillBarStaticColor = this.skillBarStaticImage.color;
		this.skillBarDynamic = base.transform.Find("SkillBarDynamic").gameObject;
		this.skillBarDynamicImage = base.transform.Find("SkillBarDynamic").GetComponent<Image>();
		this.skillBarDynamicColor = this.skillBarDynamicImage.color;
		this.dTr = this.skillBarDynamic.transform;
		this.skillText = base.transform.Find("SkillBarText").GetComponent<Text>();
		this.skillBarLevelNum = base.transform.parent.transform.Find("SkillBarLevelNum").GetComponent<Text>();
		this.skillBarDynamicText = base.transform.Find("SkillBarDynamicTextHolder").transform.Find("SkillBarDynamicText").transform.Find("Text").GetComponent<Text>();
		this.agent = base.transform.GetComponentInParent<NonClickableGUI>().agent;
		this.face = base.transform.GetChild(0).gameObject;
		this.agent.skillBar = this;
		this.skillBarYellowSprite = this.gr.gui[50];
		this.skillBarOrangeSprite = this.gr.gui[1];
		this.skillBarRedSprite = this.gr.gui[49];
		this.dynamicTextHolder = base.transform.Find("SkillBarDynamicTextHolder").gameObject;
		this.animator = this.dynamicTextHolder.transform.Find("SkillBarDynamicText").GetComponent<Animator>();
		if (this.agent.isPlayer == 2)
		{
			this.skillBarDynamicText.alignment = TextAnchor.UpperRight;
			Transform transform = this.skillBarDynamicText.transform.parent.transform.parent.transform;
			transform.localPosition = new Vector3(-202.1f, transform.localPosition.y, transform.localPosition.z);
			Transform transform2 = this.skillBarDynamicText.transform.parent.transform;
			transform2.localPosition = new Vector3(245f, transform2.localPosition.y, transform2.localPosition.z);
		}
		int isPlayer = this.agent.isPlayer;
		if (this.agent.isPlayer == 4)
		{
			this.skillBarDynamicText.alignment = TextAnchor.UpperRight;
			Transform transform3 = this.skillBarDynamicText.transform.parent.transform.parent.transform;
			transform3.localPosition = new Vector3(-202.1f, transform3.localPosition.y, transform3.localPosition.z);
			Transform transform4 = this.skillBarDynamicText.transform.parent.transform;
			transform4.localPosition = new Vector3(245f, transform4.localPosition.y, transform4.localPosition.z);
		}
		if (this.gc.fourPlayerMode)
		{
			base.GetComponent<CanvasGroup>().alpha = 0f;
			this.skillBarLevelNum.GetComponent<CanvasGroup>().alpha = 0f;
			this.skillText.GetComponent<CanvasGroup>().alpha = 0f;
			return;
		}
		base.GetComponent<CanvasGroup>().alpha = 1f;
		this.skillBarLevelNum.GetComponent<CanvasGroup>().alpha = 1f;
		this.skillText.GetComponent<CanvasGroup>().alpha = 1f;
	}

	public void RealAwakeB()
	{
		this.agent.skillBar = this;
	}

	private void Start()
	{
	}

	public void RealStart()
	{
		this.SetSkillBar();
		this.UpdateSkillText();
	}

	public void RealStartB()
	{
		this.SetSkillBar();
		this.UpdateSkillText();
		this.SkillBarChange();
	}

	public void StartChange(bool newLevel)
	{
		if (newLevel)
		{
			this.noChanges = true;
		}
		this.skillBarChanging = true;
		this.gc.StartCoroutine(this.SkillBarFlash(newLevel));
	}

	public IEnumerator SkillBarFlash(bool newLevel)
	{
		this.SetBarWhite();
		yield return null;
		this.SetBarNormal();
		if (newLevel)
		{
			int num;
			for (int i = 0; i < 15; i = num + 1)
			{
				yield return null;
				this.SetBarWhite();
				yield return null;
				this.SetBarNormal();
				num = i;
			}
			this.noChanges = false;
		}
		yield break;
	}

	public void SetBarWhite()
	{
		this.skillBarStaticImage.sprite = null;
		this.skillBarDynamicImage.sprite = null;
		this.skillBarStaticImage.color = Color.white;
		this.skillBarDynamicImage.color = Color.white;
	}

	public void SetBarNormal()
	{
		this.skillBarStaticImage.color = this.skillBarStaticColor;
		this.skillBarDynamicImage.color = this.skillBarDynamicColor;
		this.skillBarStaticImage.sprite = this.skillBarRedSprite;
		this.skillBarDynamicImage.sprite = this.skillBarYellowSprite;
	}

	public void UpdateSkillText()
	{
		int num = this.gc.sessionData.skillLevel[this.agent.isPlayer];
		int num2 = this.gc.sessionData.skillPoints[this.agent.isPlayer];
		int num3 = this.agent.skillPoints.findLevelThreshold(num);
		this.skillText.text = string.Concat(new string[]
		{
			this.gc.nameDB.GetName("SkillPoints", "Interface"),
			": ",
			num2.ToString(),
			"/",
			num3.ToString()
		});
		this.skillBarLevelNum.text = num.ToString() ?? "";
	}

	public void StartAnim(int myPoints, string pointsType, Color32 myColor)
	{
		string text = this.gc.nameDB.GetName(pointsType, "Interface");
		if (myPoints >= 0)
		{
			text = text + " +" + myPoints.ToString();
		}
		else
		{
			text = text + " " + myPoints.ToString();
		}
		if (this.DynamicTextQueue.Count == 0)
		{
			this.DynamicTextQueue.Add(text);
			this.ColorQueue.Add(myColor);
			this.skillBarDynamicText.text = text;
			this.skillBarDynamicText.color = myColor;
			this.animator.enabled = true;
			if (this.agent.isPlayer == 1 || this.agent.isPlayer == 3)
			{
				this.animator.Play("SkillPoints", -1, 0f);
				return;
			}
			if (this.agent.isPlayer == 2 || this.agent.isPlayer == 4)
			{
				this.animator.Play("SkillPoints2", -1, 0f);
				return;
			}
		}
		else
		{
			this.DynamicTextQueue.Add(text);
			this.ColorQueue.Add(myColor);
		}
	}

	public void TextAnimationEnded()
	{
		if (this.DynamicTextQueue.Count > 0)
		{
			this.DynamicTextQueue.RemoveAt(0);
		}
		if (this.ColorQueue.Count > 0)
		{
			this.ColorQueue.RemoveAt(0);
		}
		if (this.DynamicTextQueue.Count > 0)
		{
			this.skillBarDynamicText.text = this.DynamicTextQueue[0];
			this.skillBarDynamicText.color = this.ColorQueue[0];
			if (this.agent.isPlayer == 1 || this.agent.isPlayer == 3)
			{
				this.animator.Play("SkillPoints", -1, 0f);
				return;
			}
			if (this.agent.isPlayer == 2 || this.agent.isPlayer == 4)
			{
				this.animator.Play("SkillPoints2", -1, 0f);
				return;
			}
		}
		else
		{
			this.animator.enabled = false;
			this.skillBarDynamicText.text = "";
		}
	}

	public void SetSkillBar()
	{
		int num = this.gc.sessionData.skillLevel[this.agent.isPlayer];
		float num2 = (float)this.gc.sessionData.skillPoints[this.agent.isPlayer];
		int num3 = this.agent.skillPoints.findLevelThreshold(num);
		int num4 = this.agent.skillPoints.findLevelThreshold(num - 1);
		float num5 = (num2 - (float)num4) / (float)(num3 - num4);
		this.dTr.localScale = new Vector3(num5, this.dTr.localScale.y, this.dTr.localScale.z);
	}

	public void SkillBarChange()
	{
		int num = this.gc.sessionData.skillLevel[this.agent.isPlayer];
		float num2 = (float)this.gc.sessionData.skillPoints[this.agent.isPlayer];
		int num3 = this.agent.skillPoints.findLevelThreshold(num);
		int num4 = this.agent.skillPoints.findLevelThreshold(num - 1);
		float num5 = (num2 - (float)num4) / (float)(num3 - num4);
		float num6 = Mathf.Lerp(this.dTr.localScale.x, num5 * 1f, 0.2f);
		this.dTr.localScale = new Vector3(num6, this.dTr.localScale.y, this.dTr.localScale.z);
		if (this.dTr.localScale.x <= num5 * 1f + 0.001f && this.dTr.localScale.x >= num5 * 1f - 0.001f)
		{
			this.skillBarChanging = false;
		}
		if (this.dTr.localScale.x < 0f)
		{
			this.dTr.localScale = new Vector3(0f, this.dTr.localScale.y, this.dTr.localScale.z);
		}
	}

	public void UpdateStuff()
	{
		if (!this.noChanges && this.gc.gameEventsStarted && this.skillBarChanging)
		{
			this.SkillBarChange();
		}
	}

	public void UpdateSkillBar()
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
