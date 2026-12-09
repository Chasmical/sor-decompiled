using System;
using UnityEngine;

public class GunContainer : MonoBehaviour
{
	public Gun gun;

	private void Start()
	{
		this.gun = base.transform.GetChild(0).transform.GetChild(0).GetComponent<Gun>();
	}

	public void stopShootAnim()
	{
		this.gun.shootAnimPlaying = false;
		this.gun.gunContainerAnim.Play("GunContainerNoAnim");
		this.gun.firstShotCompleted = false;
	}
}
