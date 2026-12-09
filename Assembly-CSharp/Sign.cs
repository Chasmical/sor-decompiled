using System;

public class Sign : ObjectReal
{
	public bool isUserCreated;

	public int signLocation
	{
		get
		{
			return this.ora.objectInt1;
		}
		set
		{
			this.ora.objectInt1 = value;
		}
	}

	public string signTextOnline
	{
		get
		{
			return this.ora.objectString1;
		}
		set
		{
			this.ora.NetworkobjectString1 = value;
		}
	}

	public void SetVars()
	{
		base.damageThreshold = 15;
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
		this.isUserCreated = false;
		if (this.startingChunkReal != null && this.startingChunkReal.userCreated)
		{
			this.dontSpawn = false;
			this.isUserCreated = true;
		}
		this.pickUppable = true;
		this.customShadow = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.signLocation = 0;
		this.signTextOnline = string.Empty;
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
		if (this.startingChunkReal != null && this.startingChunkReal.userCreated)
		{
			this.isUserCreated = true;
		}
		if (this.gc.serverPlayer)
		{
			if (base.startingChunkRealDescription == "OfficeBuilding" && !this.isUserCreated)
			{
				this.signLocation = 2;
			}
			else if (this.startingChunkReal.shape == 10)
			{
				this.signLocation = 0;
			}
			else if (this.startingChunkReal.shape == 11)
			{
				this.signLocation = 1;
			}
			if (this.isUserCreated && this.extraVarString != string.Empty)
			{
				this.signTextOnline = this.extraVarString;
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
		if (this.isUserCreated && this.extraVarString != string.Empty)
		{
			text = this.extraVarString;
		}
		else if (!this.gc.serverPlayer && this.signTextOnline != string.Empty)
		{
			text = this.signTextOnline;
		}
		else if (this.signLocation == 0)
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
				text = this.gc.nameDB.GetName("Sign_StartGame", "Dialogue") + "\n\n" + this.gc.nameDB.GetName("Sign_StartGame2", "Dialogue");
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
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}
}
