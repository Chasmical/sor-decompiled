using System;
using System.Collections;

public class BridgeObject : ObjectReal
{
	private tk2dSprite mySprite;

	public bool hasDir
	{
		get
		{
			return this.ora.bool1;
		}
		set
		{
			this.ora.bool1 = value;
		}
	}

	public bool facingNS
	{
		get
		{
			return this.ora.bool2;
		}
		set
		{
			this.ora.bool2 = value;
		}
	}

	public void SetVars()
	{
		this.notRealObject = true;
		this.mustDestroyNotRecycle = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.mySprite = null;
		if (this.hasDir)
		{
			this.hasDir = false;
		}
		if (this.facingNS)
		{
			this.facingNS = false;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
		this.mySprite = base.GetComponent<tk2dSprite>();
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
			if (this.startingChunkReal.name.Contains("NS"))
			{
				if (this.gc.canalHoles)
				{
					this.mySprite.SetSprite("B_BridgeHoleNS");
				}
				else
				{
					this.mySprite.SetSprite("B_BridgeNS");
				}
				this.facingNS = true;
			}
			else
			{
				this.mySprite.SetSprite("B_Bridge");
			}
			this.hasDir = true;
		}
		else
		{
			base.StartCoroutine(this.StartInASec());
		}
	}

	private IEnumerator StartInASec()
	{
		while (!this.hasDir || !this.gc.loadComplete)
		{
			yield return null;
		}
		if (this.facingNS)
		{
			if (this.gc.canalHoles)
			{
				this.mySprite.SetSprite("B_BridgeHoleNS");
			}
			else
			{
				this.mySprite.SetSprite("B_BridgeNS");
			}
		}
		else
		{
			this.mySprite.SetSprite("B_Bridge");
		}
		yield break;
	}
}
