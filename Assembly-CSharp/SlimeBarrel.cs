using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class SlimeBarrel : ObjectReal
{
	public SlimePuddle slimePuddle;

	[SyncVar]
	public bool showingSlimePuddle;

	private PlayfieldObject savedDamagerObject;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		base.NetworkdamageThreshold = 5;
		base.Networkinteractable = false;
		this.pickUppable = true;
		this.customShadow = true;
		this.aimAtObject = true;
		this.attractAutoAim = true;
		this.dontAttractMelee = true;
		this.breakForAthleteQuest = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.NetworkshowingSlimePuddle = false;
		this.savedDamagerObject = null;
	}

	protected override void Awake()
	{
		base.Awake();
		this.slimePuddle = base.transform.Find("SlimePuddle").GetComponent<SlimePuddle>();
		this.SetVars();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.slimePuddle.gameObject.SetActive(false);
		this.SetVars();
	}

	protected override void Start()
	{
		base.Start();
		if (this.gc.levelTheme != 1 && this.gc.levelTheme != 2 && !this.gc.challenges.Contains("MixedUpLevels") && this.gc.serverPlayer)
		{
			base.NetworkobjectName = "SlimeBarrel";
			base.RemoveMe();
		}
		else if (this.wasSwitch)
		{
		}
		base.StartCoroutine(this.WaitToStart());
	}

	private IEnumerator WaitToStart()
	{
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
		}
		if (!this.gc.serverPlayer && !this.gc.clientControlling && this.showingSlimePuddle)
		{
			this.slimePuddle.NetworkobjectName = "SlimePuddle";
			this.slimePuddle.gameObject.SetActive(true);
			this.slimePuddle.RecycleAwake();
			this.slimePuddle.RecycleStart();
		}
		yield break;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		this.savedDamagerObject = damagerObject;
		if (this.gc.serverPlayer)
		{
			this.gc.spawnerMain.SpawnExplosion(damagerObject, this.tr.position, "Slime", false, -1, false, base.FindMustSpawnExplosionOnClients(damagerObject));
			this.gc.StartCoroutine(this.SpawnSlimePuddle());
		}
		base.DestroyMe(damagerObject);
	}

	private IEnumerator SpawnSlimePuddle()
	{
		yield return new WaitForSeconds(0.2f);
		this.SpawnSlimePuddle2();
		yield break;
	}

	public void SpawnSlimePuddle2()
	{
		if (this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "SpawnSlimePuddle");
		}
		this.slimePuddle.NetworkobjectName = "SlimePuddle";
		this.slimePuddle.gameObject.SetActive(true);
		this.slimePuddle.RecycleAwake();
		this.slimePuddle.RecycleStart();
		this.NetworkshowingSlimePuddle = true;
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (myAction == "SpawnSlimePuddle")
			{
				this.SpawnSlimePuddle2();
			}
		}
		this.noMoreObjectActions = false;
	}

	private void UNetVersion()
	{
	}

	public bool NetworkshowingSlimePuddle
	{
		get
		{
			return this.showingSlimePuddle;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.showingSlimePuddle, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.showingSlimePuddle);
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
			writer.Write(this.showingSlimePuddle);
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
			this.showingSlimePuddle = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.showingSlimePuddle = reader.ReadBoolean();
		}
	}
}
