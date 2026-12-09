using System;
using UnityEngine;
using UnityEngine.UI;

public class OperatingBar : MonoBehaviour
{
	public GameController gc;

	public GameObject go;

	public Transform tr;

	public Transform tr2;

	public PlayfieldObject playfieldObject;

	public Agent agent;

	public CanvasGroup canvasGroup;

	public Canvas canvas;

	public GameObject operatingBarDynamic;

	public GameObject operatingBarStatic;

	public Image operatingBarStaticImage;

	public Image operatingBarDynamicImage;

	public Image panelEdgesImage;

	public Transform dTr;

	public bool isActive;

	public float curPosY;

	public float curScale;

	public RectTransform rectTransform;

	public float activeTime;

	public float defaultActiveTime;

	public Text myText;

	private void Awake()
	{
		this.go = base.gameObject;
	}

	private void Start()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.tr2 = base.transform.GetChild(0).transform;
		this.operatingBarStatic = this.tr2.FindChild("OperatingBarStatic").gameObject;
		this.operatingBarDynamic = this.tr2.FindChild("OperatingBarDynamic").gameObject;
		this.dTr = this.operatingBarDynamic.transform;
		this.canvasGroup = base.GetComponent<CanvasGroup>();
		this.canvas = base.GetComponent<Canvas>();
		this.rectTransform = base.GetComponent<RectTransform>();
		this.myText = this.tr2.FindChild("Text").GetComponent<Text>();
		this.defaultActiveTime = 5f;
		this.curScale = 0.72f;
		this.tr2.localScale = Vector3.one;
		this.operatingBarStaticImage = this.tr2.FindChild("OperatingBarStatic").GetComponent<Image>();
		this.operatingBarDynamicImage = this.tr2.FindChild("OperatingBarDynamic").GetComponent<Image>();
		this.panelEdgesImage = this.tr2.FindChild("PanelEdges").GetComponent<Image>();
		if (this.agent.isPlayer == 2)
		{
			this.operatingBarStaticImage.color = new Color32(0, 84, 77, 128);
			this.operatingBarDynamicImage.color = new Color32(50, 206, 0, 128);
			this.panelEdgesImage.color = new Color32(161, byte.MaxValue, 170, byte.MaxValue);
		}
		else if (this.gc.fourPlayerMode)
		{
			if (this.agent.isPlayer == 3)
			{
				this.operatingBarStaticImage.color = new Color32(52, 0, 84, 128);
				this.operatingBarDynamicImage.color = new Color32(235, 25, 238, 128);
				this.panelEdgesImage.color = new Color32(byte.MaxValue, 161, 252, byte.MaxValue);
			}
			else if (this.agent.isPlayer == 4)
			{
				this.operatingBarStaticImage.color = new Color32(84, 36, 0, 128);
				this.operatingBarDynamicImage.color = new Color32(227, 185, 50, 128);
				this.panelEdgesImage.color = new Color32(byte.MaxValue, 229, 161, byte.MaxValue);
			}
		}
		this.canvas.overrideSorting = true;
		this.canvas.sortingOrder = 3;
		if (this.gc.changeFont)
		{
			this.gc.SetFont(this.myText);
		}
	}
}
