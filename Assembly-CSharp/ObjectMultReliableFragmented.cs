using System;
using Mirror;

public class ObjectMultReliableFragmented : NetworkBehaviour
{
	private GameController gc;

	private PlayfieldObject playfieldObject;

	private Agent agent;

	private ObjectReal objectReal;

	private Item item;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.syncInterval = 0f;
		this.playfieldObject = base.GetComponent<PlayfieldObject>();
		this.agent = base.GetComponent<Agent>();
		this.objectReal = base.GetComponent<ObjectReal>();
		this.item = base.GetComponent<Item>();
	}

	public override bool Weaved()
	{
		return true;
	}
}
