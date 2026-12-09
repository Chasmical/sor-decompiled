using System;
using System.Runtime.InteropServices;
using UnityEngine.Networking;

public class Sign : ObjectReal
{
	[SyncVar]
	public int signLocation;

	public void SetVars()
	{
		base.NetworkdamageThreshold = 15;
		this.dontSpawn = true;
		if (this.gc.challenges.Contains("QuickGame"))
		{
			if ((this.gc.sessionDataBig.curLevelEndless == 1 && this.gc.levelTheme == 0) || (this.gc.sessionDataBig.curLevelEndless == 2 && this.gc.levelTheme == 0) || (this.gc.sessionDataBig.curLevelEndless == 3 && this.gc.levelTheme == 1) || (this.gc.sessionDataBig.curLevelEndless == 5 && this.gc.levelTheme == 2) || (this.gc.sessionDataBig.curLevelEndless == 7 && this.gc.levelTheme == 3) || (this.gc.sessionDataBig.curLevelEndless == 9 && this.gc.levelTheme == 4) || this.gc.levelTheme == 5)
			{
				this.dontSpawn = false;
			}
		}
		else if ((this.gc.sessionDataBig.curLevelEndless == 1 && this.gc.levelTheme == 0) || (this.gc.sessionDataBig.curLevelEndless == 2 && this.gc.levelTheme == 0) || (this.gc.sessionDataBig.curLevelEndless == 4 && this.gc.levelTheme == 1) || (this.gc.sessionDataBig.curLevelEndless == 7 && this.gc.levelTheme == 2) || (this.gc.sessionDataBig.curLevelEndless == 10 && this.gc.levelTheme == 3) || (this.gc.sessionDataBig.curLevelEndless == 13 && this.gc.levelTheme == 4) || this.gc.levelTheme == 5)
		{
			this.dontSpawn = false;
		}
		this.pickUppable = true;
		this.customShadow = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.NetworksignLocation = 0;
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
		if (this.gc.serverPlayer)
		{
			if (this.startingChunkRealDescription == "OfficeBuilding")
			{
				this.NetworksignLocation = 2;
			}
			else if (this.startingChunkReal.shape == 10)
			{
				this.NetworksignLocation = 0;
			}
			else if (this.startingChunkReal.shape == 11)
			{
				this.NetworksignLocation = 1;
			}
			if (this.gc.sessionDataBig.curLevelEndless != 1 && this.startingChunkReal.shape == 11)
			{
				base.StartCoroutine(base.RemoveAtStartOfLevel());
			}
		}
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		string text = string.Empty;
		bool flag = this.gc.challenges.Contains("QuickGame");
		if (this.signLocation == 0)
		{
			if (this.gc.levelTheme == 5)
			{
				text = string.Concat(new string[]
				{
					this.gc.nameDB.GetName("Sign_MayorOffice1", "Dialogue"),
					"\n\n",
					this.gc.nameDB.GetName("Sign_MayorOffice2", "Dialogue"),
					"\n\n",
					this.gc.nameDB.GetName("Sign_MayorOffice3", "Dialogue"),
					"\n\n",
					this.gc.nameDB.GetName("Sign_MayorOffice4", "Dialogue")
				});
			}
			else if (this.gc.sessionDataBig.curLevelEndless == 1)
			{
				if (!this.gc.coopMode && !this.gc.fourPlayerMode && this.gc.sessionDataBig.minimapSetting == "AlwaysOn")
				{
					text = this.gc.nameDB.GetName("Sign_StartGame", "Dialogue") + "\n\n" + this.gc.nameDB.GetName("Sign_StartGame2", "Dialogue");
				}
				else
				{
					text = this.gc.nameDB.GetName("Sign_StartGame", "Dialogue") + "\n\n" + this.gc.nameDB.GetName("Sign_StartGame3", "Dialogue");
				}
			}
			else if (this.gc.sessionDataBig.curLevelEndless == 2)
			{
				text = string.Concat(new string[]
				{
					this.gc.nameDB.GetName("Sign_CopRules", "Dialogue"),
					"\n",
					this.gc.nameDB.GetName("Sign_CopRules2", "Dialogue"),
					"\n",
					this.gc.nameDB.GetName("Sign_CopRules3", "Dialogue"),
					"\n",
					this.gc.nameDB.GetName("Sign_CopRules4", "Dialogue"),
					"\n",
					this.gc.nameDB.GetName("Sign_CopRules5", "Dialogue"),
					"\n",
					this.gc.nameDB.GetName("Sign_CopRules6", "Dialogue"),
					"\n",
					this.gc.nameDB.GetName("Sign_CopRules7", "Dialogue"),
					"\n",
					this.gc.nameDB.GetName("Sign_CopRules9", "Dialogue")
				});
			}
			else if ((!flag && this.gc.sessionDataBig.curLevelEndless == 4) || (flag && this.gc.sessionDataBig.curLevelEndless == 3))
			{
				text = this.gc.nameDB.GetName("Sign_Industrial", "Dialogue") + "\n\n" + this.gc.nameDB.GetName("Sign_Industrial2", "Dialogue");
			}
			else if ((!flag && this.gc.sessionDataBig.curLevelEndless == 7) || (flag && this.gc.sessionDataBig.curLevelEndless == 5))
			{
				text = string.Concat(new string[]
				{
					this.gc.nameDB.GetName("Sign_Park", "Dialogue"),
					"\n\n",
					this.gc.nameDB.GetName("Sign_Park2", "Dialogue"),
					"\n\n",
					this.gc.nameDB.GetName("Sign_Park3", "Dialogue")
				});
			}
			else if ((!flag && this.gc.sessionDataBig.curLevelEndless == 10) || (flag && this.gc.sessionDataBig.curLevelEndless == 7))
			{
				text = string.Concat(new string[]
				{
					this.gc.nameDB.GetName("Sign_Downtown", "Dialogue"),
					"\n\n",
					this.gc.nameDB.GetName("Sign_Downtown2", "Dialogue"),
					"\n\n",
					this.gc.nameDB.GetName("Sign_Downtown3", "Dialogue")
				});
			}
			else if ((!flag && this.gc.sessionDataBig.curLevelEndless == 13) || (flag && this.gc.sessionDataBig.curLevelEndless == 9))
			{
				text = string.Concat(new string[]
				{
					this.gc.nameDB.GetName("Sign_Uptown", "Dialogue"),
					"\n\n",
					this.gc.nameDB.GetName("Sign_Uptown2", "Dialogue"),
					"\n\n",
					this.gc.nameDB.GetName("Sign_Uptown3", "Dialogue"),
					"\n\n",
					this.gc.nameDB.GetName("Sign_Uptown4", "Dialogue")
				});
			}
		}
		else if (this.signLocation == 1)
		{
			text = this.gc.nameDB.GetName("Sign_FirstElevator", "Dialogue");
		}
		else if (this.signLocation == 2)
		{
			text = string.Concat(new string[]
			{
				this.gc.nameDB.GetName("Sign_InvestMoney", "Dialogue"),
				"\n\n",
				this.gc.nameDB.GetName("Sign_InvestMoney2", "Dialogue"),
				"\n\n",
				this.gc.nameDB.GetName("Sign_InvestMoney3", "Dialogue")
			});
		}
		base.ShowBigImage(text, string.Empty, null);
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

	public int NetworksignLocation
	{
		get
		{
			return this.signLocation;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.signLocation, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.WritePackedUInt32((uint)this.signLocation);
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
			writer.WritePackedUInt32((uint)this.signLocation);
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
			this.signLocation = (int)reader.ReadPackedUInt32();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.signLocation = (int)reader.ReadPackedUInt32();
		}
	}
}
