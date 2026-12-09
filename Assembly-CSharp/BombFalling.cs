using System;
using System.Collections;
using Light2D;
using UnityEngine;
using UnityEngine.Networking;

public class BombFalling : PlayfieldObject
{
	public int bombID;

	public Transform bombImageTr;

	public Transform shadowTr;

	public LightSprite lightSprite;

	public float brightness;

	public float timePassed;

	private void OnEnable()
	{
		this.bombID = 0;
		this.bombImageTr = base.transform.Find("BombFallingImage").transform;
		this.bombImageTr.localPosition = new Vector3(0f, 30f, 0f);
		this.lightSprite = base.transform.GetComponentInChildren<LightSprite>();
		this.lightSprite.Color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0);
		this.lightSprite.animatedLight = true;
		this.brightness = 0f;
		this.timePassed = 0f;
		this.gc.bombsFallingList.Add(this);
	}

	private void OnDisable()
	{
		this.gc.bombsFallingList.Remove(this);
	}

	private void Start()
	{
		base.NetworkobjectName = "BombFalling";
	}

	public void EnterRange(GameObject myObject)
	{
	}

	public IEnumerator DropBomb()
	{
		Vector3 originalPosition = this.bombImageTr.localPosition;
		Vector3 finalPosition = new Vector3(this.bombImageTr.localPosition.x, 0f, this.bombImageTr.localPosition.z);
		float totalTime = 3f;
		float elapsedTime = 0f;
		while (elapsedTime < totalTime)
		{
			this.bombImageTr.localPosition = Vector3.Lerp(originalPosition, finalPosition, elapsedTime / totalTime);
			if (Time.timeScale != 0f)
			{
				elapsedTime += Time.deltaTime;
			}
			yield return null;
		}
		this.bombImageTr.localPosition = finalPosition;
		if (this.gc.serverPlayer)
		{
			this.gc.spawnerMain.SpawnExplosion(this, this.tr.position, "Normal");
		}
		this.DestroyMe();
		yield break;
	}

	private void Update()
	{
		if (this.brightness < 220f)
		{
			this.brightness += Time.deltaTime * 400f;
			if (this.brightness > 220f)
			{
				this.brightness = 220f;
			}
		}
		this.lightSprite.Color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(Mathf.Sin(12f * this.timePassed) * 30f + this.brightness));
		this.timePassed += Time.deltaTime;
	}

	private void FixedUpdate()
	{
	}

	private void UNetVersion()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		bool flag2;
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
	}
}
