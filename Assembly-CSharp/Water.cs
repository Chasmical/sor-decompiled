using System;
using UnityEngine;
using UnityEngine.Networking;

public class Water : PlayfieldObject
{
	public TileInfo tileInfo;

	public PlayfieldObject playfieldObject;

	public int agentsInHole;

	public BoxCollider2D noWalkZone;

	public bool holeJustOpened;

	protected override void Awake()
	{
		base.Awake();
	}

	private void Start()
	{
		this.tileInfo = this.gc.GetComponent<TileInfo>();
		base.NetworkobjectName = "Water";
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
