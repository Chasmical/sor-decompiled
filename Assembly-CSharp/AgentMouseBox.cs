using System;
using UnityEngine;

public class AgentMouseBox : MonoBehaviour
{
	private ObjectSprite objectSprite;

	public Transform tr;

	public Transform parentTr;

	public BoxCollider2D mouseBoxCollider;

	public Agent agent;

	private void Awake()
	{
		this.tr = base.transform;
		this.parentTr = this.tr.parent;
		this.mouseBoxCollider = base.GetComponent<BoxCollider2D>();
	}

	private void Start()
	{
		this.agent = base.transform.parent.transform.parent.GetComponent<Agent>();
		this.objectSprite = this.agent.objectSprite;
		this.parentTr.position = new Vector3(this.agent.tr.position.x, this.agent.tr.position.y, -9.5f);
		if (this.agent.name == "Playerr2" && GameController.gameController.debugMode)
		{
			this.parentTr.position = new Vector3(this.agent.tr.position.x, this.agent.tr.position.y, -10.5f);
		}
		if (this.agent.gc.consoleVersion)
		{
			this.parentTr.gameObject.SetActive(false);
			return;
		}
		if (base.name == "MouseBoxDead")
		{
			base.gameObject.SetActive(false);
		}
	}

	private void OnMouseEnter()
	{
	}

	private void OnMouseOver()
	{
		this.objectSprite.MouseOverAgent();
	}

	private void OnMouseExit()
	{
		this.objectSprite.MouseExitAgent();
	}

	public virtual void OnMouseDown()
	{
		this.objectSprite.MouseDownAgent();
	}
}
