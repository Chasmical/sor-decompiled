using System;
using UnityEngine;

public class MeleeColliderBox : MonoBehaviour
{
	public GameController gc;

	public Transform tr;

	public MeleeColliders meleeColliders;

	public MeleeHitbox meleeHitbox;

	private void Awake()
	{
		GameController gameController = GameController.gameController;
		this.tr = base.transform;
		this.meleeColliders = this.tr.parent.transform.parent.GetComponent<MeleeColliders>();
		this.meleeHitbox = this.meleeColliders.meleeHitbox;
		this.meleeHitbox.meleeColliderBox = this;
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		this.meleeHitbox.HitObject(other.gameObject, false);
	}
}
