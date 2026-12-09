using System;
using UnityEngine;

public class AgentHealthBar : MonoBehaviour
{
	public GameController gc;

	public Transform tr;

	public PlayfieldObject playfieldObject;

	public Agent agent;

	public CanvasGroup canvasGroup;

	public Canvas canvas;

	public GameObject healthBarDynamic;

	public GameObject healthBarStatic;

	public Transform dTr;

	public bool isActive;

	public float curPosY;

	public float curScale;

	public RectTransform rectTransform;

	public float activeTime;

	public float defaultActiveTime;

	public bool hasSetParent;

	public bool changeHealthWhenVisible;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.healthBarStatic = base.transform.Find("HealthBarStatic").gameObject;
		this.healthBarDynamic = base.transform.Find("HealthBarDynamic").gameObject;
		this.dTr = this.healthBarDynamic.transform;
		this.canvasGroup = base.GetComponent<CanvasGroup>();
		this.canvas = base.GetComponent<Canvas>();
		this.rectTransform = base.GetComponent<RectTransform>();
		this.defaultActiveTime = 5f;
		this.curScale = 0.72f;
	}

	public void SetupStuff()
	{
		this.activeTime = 0f;
		this.isActive = false;
		this.dTr.localScale = Vector3.one;
		this.canvasGroup.alpha = 0f;
		if (this.agent.npcFromPreviousLevel > 0 || this.agent.formerPossessor != null)
		{
			this.ChangeHealth();
		}
	}

	public void ChangeHealth()
	{
		this.ChangeHealth(false, true);
	}

	public void ChangeHealth(bool otherMultPlayer)
	{
		this.ChangeHealth(otherMultPlayer, true);
	}

	public void ChangeHealth(bool otherMultPlayer, bool setActiveTime)
	{
		if (!otherMultPlayer && this.agent.isPlayer != 0)
		{
			return;
		}
		if (!this.agent.dead && !this.agent.ghost && !this.agent.objectAgent && !this.agent.hologram)
		{
			if (!this.agent.invisible && !this.agent.rogueVisionInvisible && (this.agent.cantShowHealthBar <= 0f || !setActiveTime) && this.gc.timeSinceLoad > 1f)
			{
				this.isActive = true;
				this.agent.agentHealthBarIsActive = true;
				if (setActiveTime)
				{
					this.activeTime = this.defaultActiveTime;
				}
			}
			if (this.canvasGroup.alpha == 1f)
			{
				this.ChangeHealthBar();
			}
			else
			{
				this.changeHealthWhenVisible = true;
			}
		}
	}

	public void ChangeHealthBar()
	{
		float num = Mathf.Clamp(this.agent.health / this.agent.healthMax, 0f, 1000f);
		if (num > 1f)
		{
			num = 1f;
		}
		if (this.agent.mechEmpty)
		{
			if (num <= 0f)
			{
				num = 0f;
			}
		}
		else if (num == 0f)
		{
			num = 1f;
		}
		this.dTr.localScale = new Vector3(num, this.dTr.localScale.y, this.dTr.localScale.z);
		this.changeHealthWhenVisible = false;
	}

	public void UpdateAgentHealthBar()
	{
		if (!this.agent.objectAgent && !this.agent.hologram && (this.gc.serverPlayer || !this.gc.clientControlling))
		{
			if ((!this.agent.brain.active && !this.agent.showingObjectInfo) || (this.agent.dead || this.agent.ghost || !this.agent.onCamera) || ((this.agent.invisible || this.agent.rogueVisionInvisible) && this.agent.isPlayer == 0))
			{
				this.isActive = false;
			}
			else if (this.agent.showingObjectInfo)
			{
				this.isActive = true;
			}
			else if (this.agent.showingCursorText)
			{
				this.isActive = true;
			}
			else if (this.activeTime > 0f || this.agent.mostRecentGoal == "Battle" || this.agent.mostRecentGoal == "Flee")
			{
				this.isActive = true;
			}
			else if (this.agent.objectSprite.curHighlight[0] == "Normal" && this.agent.health != this.agent.healthMax)
			{
				this.isActive = true;
			}
			else if (this.agent.objectSprite.curHighlight[1] == "Normal" && this.agent.health != this.agent.healthMax)
			{
				this.isActive = true;
			}
			else
			{
				this.isActive = false;
			}
			if (this.isActive && this.canvasGroup.alpha == 0f)
			{
				this.canvasGroup.alpha = 1f;
			}
			else if (!this.isActive && this.canvasGroup.alpha == 1f)
			{
				this.canvasGroup.alpha = 0f;
			}
			if (this.canvasGroup.alpha == 1f && this.changeHealthWhenVisible)
			{
				this.ChangeHealthBar();
			}
			this.agent.agentHealthBarIsActive = this.isActive;
		}
	}

	public void DestroyMe()
	{
		if (this.agent != null)
		{
			this.agent.agentHealthBar = null;
		}
		base.gameObject.Recycle();
	}

	public void LateUpdateAgentHealthBar()
	{
		if (this.playfieldObject == null)
		{
			return;
		}
		if (this.agent.onCamera)
		{
			if (this.playfieldObject.objectSprite.tr.localScale.x > 1f)
			{
				this.tr.position = new Vector3(this.playfieldObject.objectSprite.tr.position.x, this.playfieldObject.tr.position.y + 0.9f + (this.playfieldObject.objectSprite.tr.localScale.x / 1.6f - 0.625f) + this.curPosY, -8f);
			}
			else
			{
				this.tr.position = new Vector3(this.playfieldObject.tr.position.x, this.playfieldObject.objectSprite.tr.position.y + 0.56f + this.curPosY + (this.playfieldObject.objectSprite.tr.localScale.x / 1.6f - 0.625f), -8f);
			}
		}
		if (this.tr.localScale.x != this.curScale)
		{
			this.tr.localScale = new Vector3(this.curScale, this.curScale, this.curScale);
		}
		if (this.activeTime > 0f)
		{
			this.activeTime -= Time.deltaTime;
		}
	}
}
