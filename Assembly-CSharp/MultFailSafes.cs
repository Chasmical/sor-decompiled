using System;
using System.Collections;
using UnityEngine;

public class MultFailSafes : MonoBehaviour
{
	private GameController gc;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	public IEnumerator RetryVerifyCheck(Agent myAgent)
	{
		Debug.Log("RetryVerifyCheck " + ((this != null) ? this.ToString() : null));
		int checkNum = 1;
		while (!this.gc.networkManagerB.clientVerified)
		{
			yield return new WaitForSeconds(5f);
			if (myAgent == null)
			{
				Debug.LogError("Disconnected during RetryVerifyCheck A");
				Debug.Log("Disconnected during RetryVerifyCheck A");
				this.gc.loadLevel.QuitToMainMenu("Disconnected");
				break;
			}
			if (!this.gc.networkManagerB.clientVerified)
			{
				int num = checkNum;
				checkNum = num + 1;
				if (checkNum >= 3)
				{
					Debug.LogError("Disconnected during RetryVerifyCheck");
					Debug.Log("Disconnected during RetryVerifyCheck");
					this.gc.loadLevel.QuitToMainMenu("Disconnected");
				}
				else
				{
					Debug.LogError("Doing Client RetryVerifyCheck Again: " + checkNum.ToString());
					Debug.Log("Doing Client RetryVerifyCheck Again: " + checkNum.ToString());
					if (this.gc.sessionDataBig.usingSteam || this.gc.usingGDK)
					{
						try
						{
							myAgent.steamID = this.gc.steamGog.GetID();
							myAgent.gdkPlayer = this.gc.usingGDK;
							myAgent.objectMultAgent.CallCmdTellServerMyIdentity(myAgent.playerUniqueID, myAgent.playerUniqueNum, this.gc.xID, myAgent.steamID, this.gc.usingGDK);
							continue;
						}
						catch
						{
							myAgent.objectMultAgent.CallCmdTellServerMyIdentity(myAgent.playerUniqueID, myAgent.playerUniqueNum, this.gc.xID, 0UL, this.gc.usingGDK);
							continue;
						}
					}
					myAgent.objectMultAgent.CallCmdTellServerMyIdentity(myAgent.playerUniqueID, myAgent.playerUniqueNum, this.gc.xID, 0UL, false);
				}
			}
		}
		yield break;
	}

	public IEnumerator RetryRetrieveUsedChunks(Agent myAgent)
	{
		Debug.Log("RetryRetrieveUsedChunks " + ((this != null) ? this.ToString() : null));
		int checkNum = 1;
		while (!this.gc.loadLevel.startedLoadStuff2)
		{
			yield return new WaitForSeconds(5f);
			if (myAgent == null)
			{
				Debug.LogError("Disconnected during RetryRetrieveUsedChunks Check A");
				Debug.Log("Disconnected during RetryRetrieveUsedChunks Check A");
				this.gc.loadLevel.QuitToMainMenu("Disconnected");
				break;
			}
			if (!this.gc.loadLevel.startedLoadStuff2)
			{
				int num = checkNum;
				checkNum = num + 1;
				if (checkNum >= 3)
				{
					Debug.LogError("Disconnected during RetryRetrieveUsedChunks Check");
					Debug.Log("Disconnected during RetryRetrieveUsedChunks Check");
					this.gc.loadLevel.QuitToMainMenu("Disconnected");
				}
				else
				{
					Debug.LogError("Doing Client RetryRetrieveUsedChunks Again: " + checkNum.ToString());
					Debug.Log("Doing Client RetryRetrieveUsedChunks Again: " + checkNum.ToString());
					this.gc.playerAgent.objectMult.CallCmdRetrieveUsedChunks();
				}
			}
		}
		yield break;
	}

	public IEnumerator RetryReadyForObjects(Agent myAgent)
	{
		Debug.Log("RetryReadyForObjects " + ((this != null) ? this.ToString() : null));
		int checkNum = 1;
		while (!myAgent.objectMult.gotReadyForObjects)
		{
			yield return new WaitForSeconds(5f);
			if (myAgent == null)
			{
				Debug.LogError("Disconnected during RetryReadyForObjects Check A");
				Debug.Log("Disconnected during RetryReadyForObjects Check A");
				this.gc.loadLevel.QuitToMainMenu("Disconnected");
				break;
			}
			if (!myAgent.objectMult.gotReadyForObjects)
			{
				int num = checkNum;
				checkNum = num + 1;
				if (checkNum >= 3)
				{
					Debug.LogError("Disconnected during RetryReadyForObjects Check");
					Debug.Log("Disconnected during RetryReadyForObjects Check");
					this.gc.loadLevel.QuitToMainMenu("Disconnected");
				}
				else
				{
					Debug.LogError("Doing Client RetryReadyForObjects Again: " + checkNum.ToString());
					Debug.Log("Doing Client RetryReadyForObjects Again: " + checkNum.ToString());
					this.gc.playerAgent.objectMult.CallCmdReadyForObjects();
				}
			}
		}
		yield break;
	}

	public IEnumerator RetryPlayerReady(Agent myAgent)
	{
		Debug.Log("RetryPlayerReady " + ((this != null) ? this.ToString() : null));
		int checkNum = 1;
		while (!myAgent.objectMult.gotPlayerReady)
		{
			yield return new WaitForSeconds(5f);
			if (myAgent == null)
			{
				Debug.LogError("Disconnected during RetryPlayerReady Check A");
				Debug.Log("Disconnected during RetryPlayerReady Check A");
				this.gc.loadLevel.QuitToMainMenu("Disconnected");
				break;
			}
			if (!myAgent.objectMult.gotPlayerReady)
			{
				int num = checkNum;
				checkNum = num + 1;
				if (checkNum >= 3)
				{
					Debug.LogError("Disconnected during RetryPlayerReady Check");
					Debug.Log("Disconnected during RetryPlayerReady Check");
					this.gc.loadLevel.QuitToMainMenu("Disconnected");
				}
				else
				{
					Debug.LogError("Doing Client RetryPlayerReady Again: " + checkNum.ToString());
					Debug.Log("Doing Client RetryPlayerReady Again: " + checkNum.ToString());
					this.gc.playerAgent.objectMult.CallCmdPlayerReady(this.gc.playerAgent.health, this.gc.playerAgent.ghost);
				}
			}
		}
		yield break;
	}

	public IEnumerator RetryRetrieveLoadLevelStuffCheck(Agent myAgent)
	{
		Debug.Log("RetrieveLoadLevelStuffCheck " + ((this != null) ? this.ToString() : null));
		int checkNum = 1;
		while (!myAgent.objectMult.gotLoadLevelStuff3)
		{
			yield return new WaitForSeconds(5f);
			if (myAgent == null)
			{
				Debug.LogError("Disconnected during RetrieveLoadLevelStuff Check A");
				Debug.Log("Disconnected during RetrieveLoadLevelStuff Check A");
				this.gc.loadLevel.QuitToMainMenu("Disconnected");
				break;
			}
			if (!myAgent.objectMult.gotLoadLevelStuff3)
			{
				int num = checkNum;
				checkNum = num + 1;
				if (checkNum >= 3)
				{
					Debug.LogError("Disconnected during RetrieveLoadLevelStuff Check");
					Debug.Log("Disconnected during RetrieveLoadLevelStuff Check");
					this.gc.loadLevel.QuitToMainMenu("Disconnected");
				}
				else
				{
					Debug.LogError("Doing Client RetrieveLoadLevelStuff Again: " + checkNum.ToString());
					Debug.Log("Doing Client RetrieveLoadLevelStuff Again: " + checkNum.ToString());
					myAgent.objectMult.CallCmdRetrieveLoadLevelStuff3();
				}
			}
		}
		yield break;
	}

	public IEnumerator RetryLoadLevelStuff4(Agent myAgent)
	{
		Debug.Log("RetryLoadLevelStuff4 " + ((this != null) ? this.ToString() : null));
		int checkNum = 1;
		while (!myAgent.objectMult.gotLoadLevelStuff4)
		{
			yield return new WaitForSeconds(5f);
			if (myAgent == null)
			{
				Debug.LogError("Disconnected during RetryLoadLevelStuff4 Check A");
				Debug.Log("Disconnected during RetryLoadLevelStuff4 Check A");
				this.gc.loadLevel.QuitToMainMenu("Disconnected");
				break;
			}
			if (!myAgent.objectMult.gotLoadLevelStuff4)
			{
				int num = checkNum;
				checkNum = num + 1;
				if (checkNum >= 3)
				{
					Debug.LogError("Disconnected during RetryLoadLevelStuff4 Check");
					Debug.Log("Disconnected during RetryLoadLevelStuff4 Check");
					this.gc.loadLevel.QuitToMainMenu("Disconnected");
				}
				else
				{
					Debug.LogError("Doing Client RetryLoadLevelStuff4 Again: " + checkNum.ToString());
					Debug.Log("Doing Client RetryLoadLevelStuff4 Again: " + checkNum.ToString());
					myAgent.objectMult.CallCmdRetrieveLoadLevelStuff4();
				}
			}
		}
		yield break;
	}

	public IEnumerator RetryLoadLevelStuff5(Agent myAgent)
	{
		Debug.Log("RetryLoadLevelStuff5 " + ((this != null) ? this.ToString() : null));
		int checkNum = 1;
		while (!myAgent.objectMult.gotLoadLevelStuff5)
		{
			yield return new WaitForSeconds(5f);
			if (myAgent == null)
			{
				Debug.LogError("Disconnected during RetryLoadLevelStuff5 Check");
				Debug.Log("Disconnected during RetryLoadLevelStuff5 Check");
				this.gc.loadLevel.QuitToMainMenu("Disconnected");
				break;
			}
			if (!myAgent.objectMult.gotLoadLevelStuff5)
			{
				int num = checkNum;
				checkNum = num + 1;
				if (checkNum >= 3)
				{
					Debug.LogError("Disconnected during RetryLoadLevelStuff5 Check");
					Debug.Log("Disconnected during RetryLoadLevelStuff5 Check");
					this.gc.loadLevel.QuitToMainMenu("Disconnected");
				}
				else
				{
					Debug.LogError("Doing Client RetryLoadLevelStuff5 Again: " + checkNum.ToString());
					Debug.Log("Doing Client RetryLoadLevelStuff5 Again: " + checkNum.ToString());
					myAgent.objectMult.CallCmdRetrieveLoadLevelStuff5();
				}
			}
		}
		yield break;
	}
}
