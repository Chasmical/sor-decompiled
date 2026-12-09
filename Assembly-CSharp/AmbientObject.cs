using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine.Networking;

public class AmbientObject : ObjectReal
{
	[SyncVar]
	public string ambientAudioForObject;

	public void SetVars()
	{
		this.notRealObject = true;
		base.Networkinteractable = false;
		this.mouseable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		this.noInterest = true;
		this.noShadow = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.NetworkambientAudioForObject = string.Empty;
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
		this.ambientAudio = this.ambientAudioForObject;
		if (!this.gc.serverPlayer)
		{
			base.StartCoroutine(this.WaitForAmbientAudio());
		}
		else
		{
			base.StartCoroutine(base.WaitToStartAmbientAudio());
		}
	}

	private IEnumerator WaitForAmbientAudio()
	{
		while (this.ambientAudioForObject == string.Empty || this.ambientAudioForObject == null)
		{
			yield return null;
		}
		this.ambientAudio = this.ambientAudioForObject;
		base.StartCoroutine(base.WaitToStartAmbientAudio());
		yield break;
	}

	private void UNetVersion()
	{
	}

	public string NetworkambientAudioForObject
	{
		get
		{
			return this.ambientAudioForObject;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.ambientAudioForObject, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.ambientAudioForObject);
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
			writer.Write(this.ambientAudioForObject);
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
			this.ambientAudioForObject = reader.ReadString();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.ambientAudioForObject = reader.ReadString();
		}
	}
}
