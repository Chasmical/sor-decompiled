using System;
using UnityEngine;
using UnityEngine.UI;

public class TalkText : MonoBehaviour
{
	private GameController gc;

	public Text myText;

	public PlayfieldObject playfieldObject;

	public Transform tr;

	public Transform tr2;

	public GameObject go;

	public float textTimer;

	public bool setTalkTextTime;

	public CanvasGroup canvasGroup;

	public CanvasGroup textCanvasGroup;

	public Canvas canvas;

	public bool isActive;

	public RectTransform rectTransform;

	public RectTransform myTextRect;

	public RectTransform panelEdgesRect;

	public RectTransform backgroundRect;

	public float curPosY;

	public float curScale;

	public bool importantText;

	public Transform panelEdgesTr;

	public GameObject backgroundGo;

	public Transform backgroundTr;

	public ContentSizeFitter contentSizeFitter;

	public bool justSpawnedNewText;

	public bool fakeActive;

	public bool hasSetParent;

	private void OnEnable()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.tr2 = base.transform.GetChild(0).transform;
		this.go = base.gameObject;
		this.myText = base.GetComponentInChildren<Text>();
		this.contentSizeFitter = base.GetComponentInChildren<ContentSizeFitter>();
		this.rectTransform = base.GetComponent<RectTransform>();
		this.myTextRect = this.myText.GetComponent<RectTransform>();
		this.textTimer = 3f;
		this.setTalkTextTime = false;
		this.canvasGroup = base.GetComponent<CanvasGroup>();
		this.canvas = base.GetComponent<Canvas>();
		this.textCanvasGroup = this.tr2.Find("TalkTextReal").GetComponent<CanvasGroup>();
		this.panelEdgesTr = this.tr2.Find("PanelEdges").transform;
		this.backgroundTr = this.tr2.Find("Background").transform;
		this.backgroundGo = this.backgroundTr.gameObject;
		this.panelEdgesRect = this.panelEdgesTr.GetComponent<RectTransform>();
		this.backgroundRect = this.backgroundTr.GetComponent<RectTransform>();
		this.isActive = false;
		this.canvasGroup.alpha = 0f;
		this.textCanvasGroup.alpha = 0f;
		this.rectTransform.localScale = new Vector3(0.0072f, 0.0072f, 0.0072f);
		this.curPosY = -0.14f;
		this.curScale = 0.72f;
	}

	private void OnDisable()
	{
	}

	private void Start()
	{
		this.canvas.overrideSorting = true;
		this.canvas.sortingOrder = 0;
		if (this.gc.changeFont)
		{
			this.gc.SetFont(this.myText);
		}
	}

	public void DestroyMe()
	{
		this.playfieldObject.talkText = null;
		this.playfieldObject.hasTalkText = false;
		base.gameObject.Recycle();
	}

	private void LateUpdate()
	{
		if (!this.fakeActive)
		{
			return;
		}
		this.UpdateStuff();
		if (this.playfieldObject == null)
		{
			return;
		}
		if (this.playfieldObject.tr == null)
		{
			return;
		}
		this.tr.position = new Vector3(this.playfieldObject.objectSprite.tr.position.x, this.playfieldObject.tr.position.y + 0.9f + (this.playfieldObject.objectSprite.tr.localScale.x / 1.6f - 0.625f) + this.curPosY, -8f);
		this.tr.localScale = new Vector3(this.curScale, this.curScale, this.curScale);
		if (this.textTimer > 0f)
		{
			if (Time.timeScale > 0f)
			{
				this.textTimer -= Time.deltaTime * (1f / Time.timeScale);
			}
		}
		else
		{
			this.isActive = false;
		}
		if (this.justSpawnedNewText)
		{
			if (!this.contentSizeFitter.enabled)
			{
				this.contentSizeFitter.enabled = true;
			}
			this.contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.myTextRect);
			this.justSpawnedNewText = false;
			float num = this.myTextRect.rect.width;
			float num2 = 55f;
			if (num > 1400f)
			{
				num = 1400f;
				this.contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
				this.myTextRect.sizeDelta = new Vector2(1400f, 1080f);
				int num3 = 0;
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.myTextRect);
				if (this.myTextRect.rect.height >= 320f)
				{
					num3 = 72;
					num2 = 184f;
					this.backgroundTr.localPosition = new Vector2(0f, 71f);
				}
				else if (this.myTextRect.rect.height >= 240f)
				{
					num3 = 48;
					num2 = 143f;
					this.backgroundTr.localPosition = new Vector2(0f, 49f);
				}
				else if (this.myTextRect.rect.height >= 160f)
				{
					num3 = 24;
					num2 = 99f;
					this.backgroundTr.localPosition = new Vector2(0f, 27f);
				}
				this.myTextRect.localPosition = new Vector2(this.myTextRect.localPosition.x, (float)num3);
				if (!this.setTalkTextTime)
				{
					this.textTimer = 5f;
					this.setTalkTextTime = true;
				}
			}
			else
			{
				this.myTextRect.localPosition = Vector2.zero;
				this.backgroundTr.localPosition = new Vector2(0f, 5f);
				if (!this.setTalkTextTime)
				{
					if (this.gc.cinematic)
					{
						this.textTimer = 5f;
					}
					else
					{
						this.textTimer = 3f;
					}
					this.setTalkTextTime = true;
				}
			}
			this.panelEdgesRect.sizeDelta = new Vector2(num * 0.5f + 50f, num2);
			this.backgroundRect.sizeDelta = new Vector2(num * 0.5f + 50f, num2);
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
				this.curScale -= num * Time.deltaTime * 60f * (1f / Time.timeScale);
				this.curPosY -= 0.02f * Time.deltaTime * 60f * (1f / Time.timeScale);
			}
			if (this.canvasGroup.alpha <= 0f)
			{
				this.canvasGroup.alpha = 0f;
				this.textCanvasGroup.alpha = 0f;
				this.curScale -= 0f;
				this.curPosY = -0.14f;
				this.DestroyMe();
				return;
			}
		}
		else if (Time.timeScale > 0f)
		{
			if (this.canvasGroup.alpha < 1f)
			{
				this.canvasGroup.alpha += 0.25f * Time.deltaTime * 60f * (1f / Time.timeScale);
				this.textCanvasGroup.alpha += 0.25f * Time.deltaTime * 60f * (1f / Time.timeScale);
				this.curScale += num * Time.deltaTime * 60f * (1f / Time.timeScale);
				this.curPosY += 0.02f * Time.deltaTime * 60f * (1f / Time.timeScale);
			}
			if (this.canvasGroup.alpha >= 1f)
			{
				this.canvasGroup.alpha = 1f;
				this.textCanvasGroup.alpha = 1f;
				this.curScale = num2;
				this.curPosY = 0f;
			}
		}
	}
}
