using System;
using UnityEngine.Networking;

[NetworkSettings(channel = 2, sendInterval = 0.1f)]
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
		this.playfieldObject = base.GetComponent<PlayfieldObject>();
		this.agent = base.GetComponent<Agent>();
		this.objectReal = base.GetComponent<ObjectReal>();
		this.item = base.GetComponent<Item>();
	}

	private void UNetVersion()
	{
	}

	public override int GetNetworkChannel()
	{
		return 2;
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag;
		return flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
	}

	public override void PreStartClient()
	{
	}
}
