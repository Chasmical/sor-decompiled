using System;
using UnityEngine;

public class Stats : MonoBehaviour
{
	private GameController gc;

	public int[] killed;

	public int[] knockedOut;

	public int[] indirectlyKilled;

	public int[] innocentsKilled;

	public int[] angered;

	public int[] hostiled;

	public int[] damageTaken;

	public float[] timeTaken;

	public bool[] gunsUsed;

	public bool[] meleeUsed;

	public int[] destruction;

	public int[] stoleItems;

	public int[] treasuresFound;

	public int[] moneyFound;

	public int[] moneySpent;

	public int[] itemsUsed;

	public float timeTakenTotal;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	private void Start()
	{
		this.RealStart();
	}

	public void RealStart()
	{
		this.killed = new int[10];
		this.knockedOut = new int[10];
		this.indirectlyKilled = new int[10];
		this.innocentsKilled = new int[10];
		this.angered = new int[10];
		this.hostiled = new int[10];
		this.damageTaken = new int[10];
		this.timeTaken = new float[10];
		this.destruction = new int[10];
		this.stoleItems = new int[10];
		this.treasuresFound = new int[10];
		this.moneyFound = new int[10];
		this.moneySpent = new int[10];
		this.itemsUsed = new int[10];
		this.gunsUsed = new bool[10];
		this.meleeUsed = new bool[10];
		this.timeTakenTotal = 0f;
	}

	public void AddToStat(Agent myAgent, string statName, int numPoints)
	{
		this.AddToStat(myAgent, statName, numPoints, false, 0);
	}

	public void AddToStat(Agent myAgent, string statName, bool trueFalse)
	{
		this.AddToStat(myAgent, statName, 0, trueFalse, 1);
	}

	public void AddDestructionQuestPoints()
	{
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			if (this.gc.playerAgentList[i].bigQuest == "Demolitionist")
			{
				if (!this.gc.serverPlayer)
				{
					this.gc.playerAgent.objectMult.CallCmdAddBigQuestPoints("Destruction");
					break;
				}
				this.gc.quests.AddBigQuestPoints(this.gc.playerAgentList[i], "Destruction");
			}
		}
	}

	public void AddToStat(Agent myAgent, string statName, int numPoints, bool trueFalse, int valueType)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer && !myAgent.localPlayer)
			{
				if (valueType == 0)
				{
					myAgent.objectMult.CallRpcAddToStatInt(statName, numPoints);
				}
				else
				{
					myAgent.objectMult.CallRpcAddToStatBool(statName, trueFalse);
				}
			}
			if (!this.gc.serverPlayer && !myAgent.localPlayer)
			{
				return;
			}
		}
		switch (statName)
		{
		case "Killed":
			this.killed[myAgent.isPlayer] += numPoints;
			break;
		case "KnockedOut":
			this.knockedOut[myAgent.isPlayer] += numPoints;
			break;
		case "IndirectlyKilled":
			this.indirectlyKilled[myAgent.isPlayer] += numPoints;
			break;
		case "InnocentsKilled":
			this.innocentsKilled[myAgent.isPlayer] += numPoints;
			break;
		case "Angered":
			this.angered[myAgent.isPlayer] += numPoints;
			break;
		case "Hostiled":
			this.hostiled[myAgent.isPlayer] += numPoints;
			break;
		case "DamageTaken":
			this.damageTaken[myAgent.isPlayer] += numPoints;
			break;
		case "Destruction":
			this.destruction[myAgent.isPlayer] += numPoints;
			if (myAgent.statusEffects.hasTrait("DestructionXP"))
			{
				myAgent.skillPoints.AddPoints("DestructionPoints");
			}
			break;
		case "Destruction2":
			this.destruction[myAgent.isPlayer] += numPoints;
			if (myAgent.statusEffects.hasTrait("DestructionXP"))
			{
				myAgent.skillPoints.AddPoints("DestructionPoints2");
			}
			break;
		case "StoleItems":
			this.stoleItems[myAgent.isPlayer] += numPoints;
			break;
		case "TreasuresFound":
			this.treasuresFound[myAgent.isPlayer] += numPoints;
			break;
		case "MoneyFound":
			this.moneyFound[myAgent.isPlayer] += numPoints;
			break;
		case "MoneySpent":
			this.moneySpent[myAgent.isPlayer] += numPoints;
			break;
		case "ItemsUsed":
			this.itemsUsed[myAgent.isPlayer] += numPoints;
			break;
		case "GunsUsed":
			this.gunsUsed[myAgent.isPlayer] = trueFalse;
			break;
		case "MeleeUsed":
			this.meleeUsed[myAgent.isPlayer] = trueFalse;
			break;
		}
	}

	public void UpdateStats()
	{
		bool flag = false;
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			if (!this.gc.playerAgentList[i].stopTime && this.gc.playerAgentList[i].localPlayer && this.gc.loadCompleteReally)
			{
				this.timeTaken[this.gc.playerAgentList[i].isPlayer] += Time.deltaTime;
				flag = true;
			}
		}
		if (flag)
		{
			this.timeTakenTotal += Time.deltaTime;
			this.gc.timer.timeTakenLevel += Time.deltaTime;
		}
	}
}
