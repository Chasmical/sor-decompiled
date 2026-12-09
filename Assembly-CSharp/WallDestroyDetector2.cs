using System;
using UnityEngine;

public class WallDestroyDetector2 : MonoBehaviour
{
	public GameController gc;

	public Agent agent;

	public Rigidbody2D rb;

	public CircleCollider2D circleCollider;

	public WallDestroyDetector myWallDestroyDetector;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.agent = base.transform.parent.GetComponent<Agent>();
		this.rb = base.GetComponent<Rigidbody2D>();
		this.circleCollider = base.GetComponent<CircleCollider2D>();
		this.myWallDestroyDetector = base.transform.parent.transform.FindChild("WallDestroyDetector").GetComponent<WallDestroyDetector>();
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		this.myWallDestroyDetector.collided(other, false, true);
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		if (this.agent.agentSpriteTransform.localScale.x != 3f || other.CompareTag("Wall"))
		{
			this.myWallDestroyDetector.collided(other, false, true);
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
