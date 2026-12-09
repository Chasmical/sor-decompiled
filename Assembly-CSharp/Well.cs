using System;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class Well : ObjectReal
{
	public Hole hole;

	protected override void Awake()
	{
		base.Awake();
		base.Networkinteractable = false;
		base.NetworkdamageThreshold = 30;
		this.pickUppable = false;
		this.customShadow = true;
		base.NetworkfireProof = true;
	}

	protected override void Start()
	{
		base.Start();
		Vector3 position = this.tr.position;
		position = new Vector3(this.tr.position.x, this.tr.position.y - 0.24f, this.tr.position.z);
		this.hole = this.gc.spawnerMain.SpawnHole(this, position, new Vector3(1.5f, 1.5f, 1f), Quaternion.identity, false);
		this.hole.noWalkZone.size = new Vector2(1.12f, 1.12f);
		this.hole.noWalkZone.GetComponent<MeshRenderer>().enabled = true;
		this.hole.noWalkZone.transform.localPosition = new Vector3(0f, 0f, 1f);
		this.hole.gameObject.SetActive(false);
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe3()
	{
		this.HoleAppear();
	}

	public void ChangePathing()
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
			this.hole.danger.dangerSize = "HoleSize";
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
