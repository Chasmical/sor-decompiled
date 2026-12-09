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

	[SyncVar]
	public bool normalHole;

	public Hole hole;

	public void SetVars()
	{
		this.OnFloor = true;
		base.Networkinteractable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		base.NetworkdamageAccumulates = false;
		this.noInterest = true;
		base.NetworkfireProof = true;
		base.NetworkdamageAccumulates = false;
		this.noShadow = true;
		base.SetSDangerousToWalk(true);
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.Networkopened = false;
		this.hole = null;
		this.objectSprite.meshRenderer.enabled = true;
		this.NetworknormalHole = false;
		base.StopAllCoroutines();
		this.pathingHelper.RevertAllVars();
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
		this.pathingHelper = this.tr.Find("PathingHelper").GetComponent<PlayfieldObject>();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
		this.pathingHelper.RecycleAwake();
	}

	protected override void Start()
	{
		base.Start();
		if (this.gc.levelTheme != 3 && !this.gc.challenges.Contains("MixedUpLevels") && this.gc.levelFeeling != "WarZone" && this.gc.serverPlayer)
		{
			base.NetworkobjectName = "Manhole";
			base.RemoveMe();
			return;
		}
		if (this.opened)
		{
			this.objectSprite.meshRenderer.enabled = false;
		}
		if (this.gc.lightingType != "None")
		{
			base.StartCoroutine(this.SetLightingLater());
		}
		TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
		tileData.futureHole = true;
		if (this.gc.serverPlayer && this.gc.levelFeeling == "WarZone")
		{
			base.StartCoroutine(this.HoleAppearAfterLoad());
		}
		else if (!this.gc.serverPlayer && this.normalHole)
		{
			this.objectRealRealName = this.gc.nameDB.GetName("Hole", "Object");
		}
	}

	private IEnumerator SetLightingLater()
	{
		yield return null;
		yield return null;
		if (!this.gc.serverPlayer)
		{
			while (this.tr.Find("LightReal(Clone)") == null)
			{
				yield return null;
			}
			this.lightReal = this.tr.Find("LightReal(Clone)").GetComponent<LightReal>();
		}
		this.lightReal.tr.localPosition = new Vector3(0f, -0.12f);
		yield break;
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

	private IEnumerator HoleAppearAfterLoad()
	{
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
		}
		this.HoleAppear();
		yield break;
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (myAction == "HoleAppear")
			{
				this.HoleAppear();
			}
		}
		this.noMoreObjectActions = false;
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
		if (this.objectSprite.meshRenderer.enabled)
		{
			if (this.gc.serverPlayer)
			{
				Vector3 position = this.tr.position;
				position = new Vector3(this.tr.position.x, this.tr.position.y - 0.24f, this.tr.position.z);
				this.hole = this.gc.spawnerMain.SpawnHole(this, position, new Vector3(1.5f, 1.5f, 1f), Quaternion.identity, false, true);
				this.hole.ObjectHoleAppear("Manhole");
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "HoleAppear");
			}
			this.objectSprite.meshRenderer.enabled = false;
			this.Networkopened = true;
			base.SetSDangerousToWalk(true);
			this.gc.audioHandler.Play(this, "ManholeOpen");
			if (this.gc.levelFeeling == "WarZone")
			{
				this.objectRealRealName = this.gc.nameDB.GetName("Hole", "Object");
				this.NetworknormalHole = true;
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

	public bool NetworknormalHole
	{
		get
		{
			return this.normalHole;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.normalHole, 2097152U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.opened);
			writer.Write(this.normalHole);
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
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.normalHole);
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
			this.normalHole = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.opened = reader.ReadBoolean();
		}
		if ((num & 2097152) != 0)
		{
			this.normalHole = reader.ReadBoolean();
		}
	}
}
