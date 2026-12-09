using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class PowerBox : ObjectReal
{
	private List<int> chunksAffected = new List<int>();

	private PlayfieldObject savedDamagerObject;

	protected override void Awake()
	{
		base.Awake();
		base.Networkinteractable = true;
		base.Networkhackable = true;
		base.NetworkdamageThreshold = 30;
		this.customShadow = true;
		this.electronic = true;
		this.animates = true;
		this.pickUppable = false;
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (!base.isBroken())
		{
			base.ShowObjectButtons();
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (this.functional)
		{
			base.Networkfunctional = false;
			base.DestroyLightReal();
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			this.buttons.Add("HackPowerBox");
		}
		else
		{
			this.buttons.Add("ShutDownPowerBox");
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "ShutDownPowerBox")
			{
				base.StartCoroutine(base.Operating(this.interactingAgent, null, 2f, true, "ShuttingDown"));
				return;
			}
			if (buttonText == "HackPowerBox")
			{
				return;
			}
		}
		base.StopInteraction();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (myAction == "ShutDown")
			{
				this.ShutDown();
			}
		}
		this.noMoreObjectActions = false;
	}

	public override void FinishedOperating()
	{
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			base.ShowObjectButtons();
		}
		else if (this.operatingBarType == "ShuttingDown")
		{
			if (this.gc.serverPlayer)
			{
				this.ShutDown();
			}
			else
			{
				this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "ShutDown");
			}
			base.StopInteraction();
		}
	}

	public void ShutDown()
	{
		this.gc.audioHandler.Play(this, "SecurityShutdown");
		this.MakeNonFunctional(null);
		float num = 10.24f;
		this.AddAffectedChunk(new Vector2(this.tr.position.x, this.tr.position.y));
		this.AddAffectedChunk(new Vector2(this.tr.position.x + num, this.tr.position.y + num));
		this.AddAffectedChunk(new Vector2(this.tr.position.x + num, this.tr.position.y - num));
		this.AddAffectedChunk(new Vector2(this.tr.position.x + num, this.tr.position.y));
		this.AddAffectedChunk(new Vector2(this.tr.position.x - num, this.tr.position.y + num));
		this.AddAffectedChunk(new Vector2(this.tr.position.x - num, this.tr.position.y - num));
		this.AddAffectedChunk(new Vector2(this.tr.position.x - num, this.tr.position.y));
		this.AddAffectedChunk(new Vector2(this.tr.position.x, this.tr.position.y + num));
		this.AddAffectedChunk(new Vector2(this.tr.position.x, this.tr.position.y - num));
		for (int i = 0; i < this.chunksAffected.Count; i++)
		{
			this.gc.tileInfo.TurnOffLights(this.chunksAffected[i]);
			for (int j = 0; j < this.gc.objectRealList.Count; j++)
			{
				if (this.gc.objectRealList[j].startingChunk == this.chunksAffected[i])
				{
					this.gc.objectRealList[j].MakeNonFunctional(null);
				}
			}
		}
	}

	public void AddAffectedChunk(Vector2 myPos)
	{
		int chunkID = this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y)).chunkID;
		if (!this.chunksAffected.Contains(chunkID) && chunkID != 0)
		{
			this.chunksAffected.Add(chunkID);
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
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
