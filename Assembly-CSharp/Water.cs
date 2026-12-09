using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class Water : PlayfieldObject
{
	public TileInfo tileInfo;

	public PlayfieldObject playfieldObject;

	public int agentsInHole;

	public BoxCollider2D noWalkZone;

	public bool holeJustOpened;

	public int lakeNTile;

	public int lakeSTile;

	public int lakeETile;

	public int lakeWTile;

	public List<string> effectContents = new List<string>();

	public List<string> syringeContents = new List<string>();

	public WaterPump waterPump;

	public List<Vector2> waterTiles = new List<Vector2>();

	protected override void Awake()
	{
		base.Awake();
	}

	private void Start()
	{
		this.tileInfo = this.gc.GetComponent<TileInfo>();
		base.NetworkobjectName = "Water";
	}

	public void EffectCountdown(string effectName, string effectType)
	{
		base.StartCoroutine(this.EffectCountdown2(effectName, effectType));
	}

	private IEnumerator EffectCountdown2(string effectName, string effectType)
	{
		if (effectType == "Effect")
		{
			if (this.effectContents.Contains(effectName))
			{
				this.effectContents.Remove(effectName);
			}
			this.effectContents.Add(effectName);
		}
		else if (effectType == "Syringe")
		{
			if (this.syringeContents.Contains(effectName))
			{
				this.syringeContents.Remove(effectName);
			}
			this.syringeContents.Add(effectName);
		}
		yield return new WaitForSeconds(90f);
		if (effectType == "Effect")
		{
			this.effectContents.Remove(effectName);
		}
		else if (effectType == "Syringe")
		{
			this.syringeContents.Remove(effectName);
		}
		if (this.syringeContents.Count == 0 && this.effectContents.Count == 0)
		{
			this.waterPump.SpreadPoisonStart(null, true);
		}
		yield break;
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		this.EnterRange(other.gameObject);
	}

	private void OnTriggerStay2D(Collider2D other)
	{
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		this.ExitRange(other.gameObject);
	}

	public void EnterRange(GameObject myObject)
	{
	}

	public void ExitRange(GameObject myObject)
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
