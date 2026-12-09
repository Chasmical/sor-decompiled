using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerIndicator : MonoBehaviour
{
	public GameController gc;

	public GameObject go;

	public Transform tr;

	public PlayfieldObject playfieldObject;

	public Agent agent;

	public CanvasGroup canvasGroup;

	public Canvas canvas;

	public Transform dTr;

	public bool isActive;

	public float curPosY;

	public float curScale;

	public RectTransform rectTransform;

	public float activeTime;

	public float defaultActiveTime;

	public Text myText;

	public float standardLerp;

	public float lerpAmount;

	private float myWidth;

	private float myHeight;

	private float cameraRight;

	private float cameraLeft;

	private float cameraUp;

	private float cameraDown;

	public Animator animator;

	private void Awake()
	{
		this.go = base.gameObject;
		this.animator = base.GetComponent<Animator>();
		this.animator.enabled = false;
	}

	private void Start()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.canvasGroup = base.GetComponent<CanvasGroup>();
		this.canvas = base.GetComponent<Canvas>();
		this.rectTransform = base.GetComponent<RectTransform>();
		this.myText = base.transform.Find("Text").GetComponent<Text>();
		this.defaultActiveTime = 5f;
		this.curScale = 0.72f;
		this.tr.localScale = Vector3.one;
		this.standardLerp = 0.02f;
		this.lerpAmount = this.standardLerp;
		this.canvas.overrideSorting = true;
		this.canvas.sortingOrder = 3;
	}

	private void Update()
	{
		if (this.agent == null)
		{
			return;
		}
		if (this.gc.coopMode && !this.gc.splitScreen)
		{
			this.tr.position = Vector3.Lerp(this.tr.position, new Vector3(this.agent.tr.position.x, this.agent.objectSprite.tr.position.y + 0.64f, 0f), this.lerpAmount);
			this.myHeight = 2f * this.agent.agentCamera.originalCamera.orthographicSize;
			this.myWidth = this.myHeight * this.agent.agentCamera.originalCamera.aspect;
			this.cameraRight = this.agent.agentCamera.originalCamera.transform.position.x + this.myWidth / 2f - 2.5f;
			this.cameraLeft = this.agent.agentCamera.originalCamera.transform.position.x - this.myWidth / 2f + 2.5f;
			this.cameraUp = this.agent.agentCamera.originalCamera.transform.position.y + this.myHeight / 2f - 2.5f;
			this.cameraDown = this.agent.agentCamera.originalCamera.transform.position.y - this.myHeight / 2f + 2.5f;
			if (this.agent.playerIndicator.tr.position.x > this.cameraRight)
			{
				this.agent.playerIndicator.tr.position = new Vector3(this.cameraRight, this.agent.playerIndicator.tr.position.y - 0.48f, 0f);
			}
			else if (this.agent.playerIndicator.tr.position.x < this.cameraLeft)
			{
				this.agent.playerIndicator.tr.position = new Vector3(this.cameraLeft, this.agent.playerIndicator.tr.position.y - 0.48f, 0f);
			}
			if (this.agent.playerIndicator.tr.position.y > this.cameraUp - 0.48f + 1.92f)
			{
				this.agent.playerIndicator.tr.position = new Vector3(this.agent.playerIndicator.tr.position.x, this.cameraUp - 0.48f + 1.92f, 0f);
			}
			else if (this.agent.playerIndicator.tr.position.y < this.cameraDown - 0.48f)
			{
				this.agent.playerIndicator.tr.position = new Vector3(this.agent.playerIndicator.tr.position.x, this.cameraDown - 0.48f, 0f);
			}
			if (this.lerpAmount < 1f)
			{
				this.lerpAmount += 0.01f;
				return;
			}
		}
		else
		{
			this.tr.position = new Vector3(this.agent.tr.position.x, this.agent.tr.position.y + 0.64f, 0f);
		}
	}
}
