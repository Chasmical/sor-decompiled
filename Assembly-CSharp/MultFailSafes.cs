using System;
using System.Collections;
using Steamworks;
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
		Debug.Log("RetryVerifyCheck " + this);
		int checkNum = 1;
		while (!this.gc.networkManagerExtra.clientVerified)
		{
			yield return new WaitForSeconds(5f);
			if (myAgent == null)
			{
				Debug.LogError("Disconnected during RetryVerifyCheck A");
				Debug.Log("Disconnected during RetryVerifyCheck A");
				this.gc.loadLevel.QuitToMainMenu("Disconnected");
				break;
			}
			if (!this.gc.networkManagerExtra.clientVerified)
			{
				checkNum++;
				if (checkNum >= 3)
				{
					Debug.LogError("Disconnected during RetryVerifyCheck");
					Debug.Log("Disconnected during RetryVerifyCheck");
					this.gc.loadLevel.QuitToMainMenu("Disconnected");
				}
				else
				{
					Debug.LogError("Doing Client RetryVerifyCheck Again: " + checkNum);
					Debug.Log("Doing Client RetryVerifyCheck Again: " + checkNum);
					if (this.gc.sessionDataBig.usingSteam)
					{
						if (this.gc.multTesting)
						{
							try
							{
								myAgent.CallCmdTellServerMyIdentity(myAgent.playerUniqueID, myAgent.playerUniqueNum, this.gc.xID, SteamUser.GetSteamID().m_SteamID);
							}
							catch
							{
								myAgent.CallCmdTellServerMyIdentity(myAgent.playerUniqueID, myAgent.playerUniqueNum, this.gc.xID, 0UL);
							}
						}
						else
						{
							try
							{
								myAgent.objectMultAgent.CallCmdTellServerMyIdentity(myAgent.playerUniqueID, myAgent.playerUniqueNum, this.gc.xID, SteamUser.GetSteamID().m_SteamID);
							}
							catch
							{
								myAgent.objectMultAgent.CallCmdTellServerMyIdentity(myAgent.playerUniqueID, myAgent.playerUniqueNum, this.gc.xID, 0UL);
							}
						}
					}
					else if (this.gc.multTesting)
					{
						myAgent.CallCmdTellServerMyIdentity(myAgent.playerUniqueID, myAgent.playerUniqueNum, this.gc.xID, 0UL);
					}
					else
					{
						myAgent.objectMultAgent.CallCmdTellServerMyIdentity(myAgent.playerUniqueID, myAgent.playerUniqueNum, this.gc.xID, 0UL);
					}
				}
			}
		}
		yield break;
	}

	public IEnumerator RetryRetrieveUsedChunks(Agent myAgent)
	{
		Debug.Log("RetryRetrieveUsedChunks " + this);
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
				checkNum++;
				if (checkNum >= 3)
				{
					Debug.LogError("Disconnected during RetryRetrieveUsedChunks Check");
					Debug.Log("Disconnected during RetryRetrieveUsedChunks Check");
					this.gc.loadLevel.QuitToMainMenu("Disconnected");
				}
				else
				{
					Debug.LogError("Doing Client RetryRetrieveUsedChunks Again: " + checkNum);
					Debug.Log("Doing Client RetryRetrieveUsedChunks Again: " + checkNum);
					this.gc.playerAgent.objectMult.CallCmdRetrieveUsedChunks();
				}
			}
		}
		yield break;
	}

	public IEnumerator RetryReadyForObjects(Agent myAgent)
	{
		Debug.Log("RetryReadyForObjects " + this);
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
				checkNum++;
				if (checkNum >= 3)
				{
					Debug.LogError("Disconnected during RetryReadyForObjects Check");
					Debug.Log("Disconnected during RetryReadyForObjects Check");
					this.gc.loadLevel.QuitToMainMenu("Disconnected");
				}
				else
				{
					Debug.LogError("Doing Client RetryReadyForObjects Again: " + checkNum);
					Debug.Log("Doing Client RetryReadyForObjects Again: " + checkNum);
					this.gc.playerAgent.objectMult.CallCmdReadyForObjects();
				}
			}
		}
		yield break;
	}

	public IEnumerator RetryPlayerReady(Agent myAgent)
	{
		Debug.Log("RetryPlayerReady " + this);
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
				checkNum++;
				if (checkNum >= 3)
				{
					Debug.LogError("Disconnected during RetryPlayerReady Check");
					Debug.Log("Disconnected during RetryPlayerReady Check");
					this.gc.loadLevel.QuitToMainMenu("Disconnected");
				}
				else
				{
					Debug.LogError("Doing Client RetryPlayerReady Again: " + checkNum);
					Debug.Log("Doing Client RetryPlayerReady Again: " + checkNum);
					this.gc.playerAgent.objectMult.CallCmdPlayerReady();
				}
			}
		}
		yield break;
	}

	public IEnumerator RetryRetrieveLoadLevelStuffCheck(Agent myAgent)
	{
		Debug.Log("RetrieveLoadLevelStuffCheck " + this);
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
				checkNum++;
				if (checkNum >= 3)
				{
					Debug.LogError("Disconnected during RetrieveLoadLevelStuff Check");
					Debug.Log("Disconnected during RetrieveLoadLevelStuff Check");
					this.gc.loadLevel.QuitToMainMenu("Disconnected");
				}
				else
				{
					Debug.LogError("Doing Client RetrieveLoadLevelStuff Again: " + checkNum);
					Debug.Log("Doing Client RetrieveLoadLevelStuff Again: " + checkNum);
					myAgent.objectMult.CallCmdRetrieveLoadLevelStuff3();
				}
			}
		}
		yield break;
	}

	public IEnumerator RetryLoadLevelStuff4(Agent myAgent)
	{
		Debug.Log("RetryLoadLevelStuff4 " + this);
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
				checkNum++;
				if (checkNum >= 3)
				{
					Debug.LogError("Disconnected during RetryLoadLevelStuff4 Check");
					Debug.Log("Disconnected during RetryLoadLevelStuff4 Check");
					this.gc.loadLevel.QuitToMainMenu("Disconnected");
				}
				else
				{
					Debug.LogError("Doing Client RetryLoadLevelStuff4 Again: " + checkNum);
					Debug.Log("Doing Client RetryLoadLevelStuff4 Again: " + checkNum);
					myAgent.objectMult.CallCmdRetrieveLoadLevelStuff4();
				}
			}
		}
		yield break;
	}

	public IEnumerator RetryLoadLevelStuff5(Agent myAgent)
	{
		Debug.Log("RetryLoadLevelStuff5 " + this);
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
				checkNum++;
				if (checkNum >= 3)
				{
					Debug.LogError("Disconnected during RetryLoadLevelStuff5 Check");
					Debug.Log("Disconnected during RetryLoadLevelStuff5 Check");
					this.gc.loadLevel.QuitToMainMenu("Disconnected");
				}
				else
				{
					Debug.LogError("Doing Client RetryLoadLevelStuff5 Again: " + checkNum);
					Debug.Log("Doing Client RetryLoadLevelStuff5 Again: " + checkNum);
					myAgent.objectMult.CallCmdRetrieveLoadLevelStuff5();
				}
			}
		}
		yield break;
	}
}
