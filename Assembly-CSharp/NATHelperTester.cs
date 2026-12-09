using System;
using NATTraversal;
using Open.Nat;
using UnityEngine;
using UnityEngine.Networking;

public class NATHelperTester : MonoBehaviour
{
	public ushort directConnectPort = 7777;

	private ulong hostGUID;

	private string hostGUIDString = string.Empty;

	private NATHelper natHelper;

	private void Awake()
	{
		LogFilter.currentLogLevel = 1;
		this.natHelper = base.GetComponent<NATHelper>();
		this.natHelper.findNatDevice(null);
		this.natHelper.StartCoroutine(this.natHelper.connectToNATFacilitator());
		NetworkTransport.Init();
	}

	private void OnGUI()
	{
		if (!this.natHelper.isConnectedToFacilitator)
		{
			GUI.enabled = false;
		}
		if (!this.natHelper.isPunchingThrough && !this.natHelper.isListeningForPunchthrough)
		{
			if (GUI.Button(new Rect(10f, 10f, 150f, 40f), "Listen for Punchthrough"))
			{
				Debug.Log("Listening for punchthrough");
				this.natHelper.StartCoroutine(this.natHelper.startListeningForPunchthrough(new Action<int, ulong>(this.onHolePunchedServer)));
			}
		}
		else if (this.natHelper.isListeningForPunchthrough && GUI.Button(new Rect(10f, 10f, 150f, 40f), "Stop Listening"))
		{
			this.natHelper.StopListeningForPunchthrough();
		}
		if (this.natHelper.isListeningForPunchthrough)
		{
			GUI.Label(new Rect(170f, 10f, 170f, 20f), "Host GUID");
			GUI.TextField(new Rect(170f, 30f, 200f, 20f), this.natHelper.guid.ToString());
		}
		else if (!this.natHelper.isPunchingThrough)
		{
			if (GUI.Button(new Rect(10f, 60f, 150f, 40f), "Punchthrough"))
			{
				Debug.Log("Trying to punch through");
				this.natHelper.StartCoroutine(this.natHelper.punchThroughToServer(this.hostGUID, new Action<int, int, bool>(this.onHolePunchedClient)));
			}
			GUI.Label(new Rect(170f, 60f, 170f, 20f), "Host GUID");
			this.hostGUIDString = GUI.TextField(new Rect(170f, 80f, 200f, 20f), this.hostGUIDString);
			ulong.TryParse(this.hostGUIDString, out this.hostGUID);
		}
		if (GUI.Button(new Rect(10f, 110f, 150f, 40f), "Forward port"))
		{
			Debug.Log("Forward port: " + this.directConnectPort);
			this.natHelper.mapPort((int)this.directConnectPort, (int)this.directConnectPort, 0, global::NATTraversal.Protocol.Both, "NAT Test", new Action<Mapping, bool, Exception>(this.onPortMappingDone));
		}
		if ((this.natHelper.isForwardingPort || !this.natHelper.isDoneFindingNATDevice) && GUI.Button(new Rect(10f, 160f, 150f, 40f), "Stop port forwarding"))
		{
			this.natHelper.stopPortForwarding();
		}
	}

	private void onHolePunchedServer(int portToListenOn, ulong clientGUID)
	{
		Debug.Log(string.Concat(new object[] { "Start a server listening on this port: ", portToListenOn, " for client ", clientGUID }));
	}

	private void onHolePunchedClient(int clientPort, int serverPort, bool success)
	{
		if (success)
		{
			Debug.Log(string.Concat(new object[] { "Start a socket on ", clientPort, " and connect to the server on ", serverPort }));
		}
		else
		{
			Debug.Log("Punchthrough failed.");
		}
	}

	private void onPortMappingDone(Mapping mapping, bool isError, Exception e)
	{
		if (isError)
		{
			Debug.Log("Port mapping failed: " + e.Message);
		}
		else
		{
			Debug.Log(string.Concat(new object[] { "Port ", mapping.PublicPort, " mapped (", mapping.Protocol, ")" }));
		}
	}
}
