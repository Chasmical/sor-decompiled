using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class SwitchBasic : ObjectReal
{
	[SyncVar]
	public bool switchOn;

	public void SetVars()
	{
		base.NetworkdamageThreshold = 30;
		this.usable = true;
		this.customShadow = true;
		this.animates = true;
		this.pickUppable = false;
		base.NetworkfireProof = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.NetworkswitchOn = false;
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
	}

	protected override void Start()
	{
		base.Start();
		if (this.gc.levelType != "Tutorial" && this.gc.levelType != "HomeBase")
		{
			base.StartCoroutine(base.RemoveUseObjectIfNoQuest());
		}
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		this.lastHitByAgent = this.interactingAgent;
		this.ToggleSwitch();
		base.StopInteraction();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (myAction == "ToggleSwitch")
			{
				this.ToggleSwitch();
			}
		}
		this.noMoreObjectActions = false;
	}

	public override void ObjectCollide(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
		if (collidingObject.CompareTag("Item"))
		{
			this.lastHitByAgent = collidingObject.GetComponent<Item>().owner;
			this.ToggleSwitch();
		}
	}

	public void determineCloserAgent()
	{
		if (this.lastHitByAgent == null)
		{
			float num = 100000f;
			this.lastHitByAgent = this.gc.playerAgent;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				float num2 = Vector2.Distance(this.gc.playerAgentList[i].tr.position, this.tr.position);
				if (num2 < num && !this.gc.playerAgentList[i].ghost && !this.gc.playerAgentList[i].dead)
				{
					num = num2;
					this.lastHitByAgent = this.gc.playerAgentList[i];
				}
			}
		}
	}

	public void ToggleSwitch()
	{
		if (!this.switchOn)
		{
			if (this.gc.serverPlayer)
			{
				this.NetworkswitchOn = true;
				this.determineCloserAgent();
				base.UseObjectForQuest(this.lastHitByAgent);
				base.Networkinteractable = false;
				this.objectSprite.SetHighlight("Off");
				base.DestroyLightReal();
				this.gc.OwnCheck(this.lastHitByAgent, this.go, "Normal", 0);
				if (!this.destroyed || this.destroying)
				{
					base.SetObjectSprite("SwitchBasicOff");
					this.gc.audioHandler.Play(this, "ClickButton");
				}
			}
			else
			{
				this.objectSprite.SetHighlight("Off");
				base.Networkinteractable = false;
				this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "ToggleSwitch");
			}
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		this.ToggleSwitch();
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	private void UNetVersion()
	{
	}

	public bool NetworkswitchOn
	{
		get
		{
			return this.switchOn;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.switchOn, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.switchOn);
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
			writer.Write(this.switchOn);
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
			this.switchOn = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.switchOn = reader.ReadBoolean();
		}
	}
}
