using System;
using System.Collections;
using System.Runtime.InteropServices;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class Manhole : ObjectReal
{
	[SyncVar]
	public bool opened;

	public Hole hole;

	protected override void Awake()
	{
		base.Awake();
		this.OnFloor = true;
		base.Networkinteractable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		base.NetworkdamageAccumulates = false;
		this.noInterest = true;
		base.NetworkfireProof = true;
		base.NetworkdamageAccumulates = false;
		this.noShadow = true;
		if (this.gc.levelTheme != 3)
		{
			base.RemoveMe();
		}
		this.pathingHelper = this.tr.Find("PathingHelper").GetComponent<PlayfieldObject>();
	}

	protected override void Start()
	{
		base.Start();
		Vector3 position = this.tr.position;
		position = new Vector3(this.tr.position.x, this.tr.position.y - 0.24f, this.tr.position.z);
		this.hole = this.gc.spawnerMain.SpawnHole(this, position, new Vector3(1.5f, 1.5f, 1f), Quaternion.identity, false);
		this.hole.spr.SetSprite("ManholeHole");
		this.hole.smallHole = true;
		this.hole.noWalkZone.size = new Vector2(1.12f, 1.12f);
		this.hole.noWalkZone.GetComponent<MeshRenderer>().enabled = true;
		this.hole.noWalkZone.transform.localPosition = new Vector3(0f, 0f, 1f);
		this.hole.GetComponent<BoxCollider2D>().offset = new Vector2(0f, -0.08f);
		this.hole.GetComponent<BoxCollider2D>().size = new Vector2(0.32f, 0.16f);
		this.hole.gameObject.SetActive(false);
	}

	private IEnumerator WaitForLoadCompleteEarly()
	{
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
		}
		this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 3;
		this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
		yield break;
	}

	public new void ChangePathing()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			if (this.gc.agentList[i].pathing == 1)
			{
				this.gc.agentList[i].pathfindingAI.rePath = true;
			}
		}
	}

	public void HoleAppear()
	{
		if (this.gc.serverPlayer)
		{
			this.hole.gameObject.SetActive(true);
			this.gc.spawnerMain.SpawnDanger(this.hole, "Hole", "HoleSize");
			this.hole.danger.playfieldObject = this.hole;
			this.hole.danger.dangerType = "Hole";
			this.hole.danger.dangerTypeCode = dangerStatus.Hole;
			this.hole.danger.dangerSize = "HoleSize";
			this.hole.danger.dangerSizeCode = dangerSizeType.HoleSize;
			this.hole.noWalkZone.GetComponent<GraphUpdateScene>().setTag = 1;
			this.hole.noWalkZone.GetComponent<GraphUpdateScene>().Apply();
			this.hole.StartCoroutine(this.hole.HoleJustOpened());
			this.graphUpdateScene.Apply();
			this.ChangePathing();
			if (this.gc.serverPlayer)
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "OpenTrapDoor", "DoOnClients");
			}
		}
	}

	private void UNetVersion()
	{
	}

	public bool Networkopened
	{
		get
		{
			return this.opened;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.opened, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.opened);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 1048576U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.opened);
		}
		if (!flag2)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
		if (initialState)
		{
			this.opened = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.opened = reader.ReadBoolean();
		}
	}
}
