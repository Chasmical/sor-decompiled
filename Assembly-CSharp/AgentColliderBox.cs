using System;
using UnityEngine;

public class AgentColliderBox : MonoBehaviour
{
	public GameController gc;

	public Transform tr;

	public AgentHitbox agentHitbox;

	public ObjectSprite objectSprite;

	private void Awake()
	{
		GameController gameController = GameController.gameController;
		this.tr = base.transform;
		this.agentHitbox = this.tr.parent.transform.parent.GetComponent<AgentHitbox>();
		this.objectSprite = this.agentHitbox.GetComponent<ObjectSprite>();
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		this.agentHitbox.HitAgent(other.gameObject, false);
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		this.agentHitbox.TriggerStay(other);
	}
}
