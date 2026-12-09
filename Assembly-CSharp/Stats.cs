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

	public float[] timeTakenSeconds;

	public float[] timerIndividual;

	public bool[] gunsUsed;

	public bool[] meleeUsed;

	public int[] destruction;

	public int[] stoleItems;

	public int[] treasuresFound;

	public int[] moneyFound;

	public int[] moneySpent;

	public int[] itemsUsed;

	public float timeTakenTotal;

	public float timeTakenTotalSeconds;

	public float timer;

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
		this.timeTakenSeconds = new float[10];
		this.timerIndividual = new float[10];
		this.destruction = new int[10];
		this.stoleItems = new int[10];
		this.treasuresFound = new int[10];
		this.moneyFound = new int[10];
		this.moneySpent = new int[10];
		this.itemsUsed = new int[10];
		this.gunsUsed = new bool[10];
		this.meleeUsed = new bool[10];
		this.timeTakenTotal = 0f;
		this.timeTakenTotalSeconds = 0f;
		this.timer = 0f;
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
					return;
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
		if (statName != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(statName);
			if (num <= 2048713575U)
			{
				if (num <= 874799942U)
				{
					if (num <= 455917754U)
					{
						if (num != 401683856U)
						{
							if (num != 455917754U)
							{
								return;
							}
							if (!(statName == "MeleeUsed"))
							{
								return;
							}
							this.meleeUsed[myAgent.isPlayer] = trueFalse;
						}
						else
						{
							if (!(statName == "Killed"))
							{
								return;
							}
							this.killed[myAgent.isPlayer] += numPoints;
							return;
						}
					}
					else if (num != 740746233U)
					{
						if (num != 874799942U)
						{
							return;
						}
						if (!(statName == "ItemsUsed"))
						{
							return;
						}
						this.itemsUsed[myAgent.isPlayer] += numPoints;
						return;
					}
					else
					{
						if (!(statName == "IndirectlyKilled"))
						{
							return;
						}
						this.indirectlyKilled[myAgent.isPlayer] += numPoints;
						return;
					}
				}
				else if (num <= 1343964592U)
				{
					if (num != 919928931U)
					{
						if (num != 1343964592U)
						{
							return;
						}
						if (!(statName == "StoleItems"))
						{
							return;
						}
						this.stoleItems[myAgent.isPlayer] += numPoints;
						return;
					}
					else
					{
						if (!(statName == "Destruction"))
						{
							return;
						}
						this.destruction[myAgent.isPlayer] += numPoints;
						if (myAgent.statusEffects.hasTrait("DestructionXP"))
						{
							myAgent.skillPoints.AddPoints("DestructionPoints");
							return;
						}
					}
				}
				else if (num != 2009891665U)
				{
					if (num != 2048713575U)
					{
						return;
					}
					if (!(statName == "DamageTaken"))
					{
						return;
					}
					this.damageTaken[myAgent.isPlayer] += numPoints;
					return;
				}
				else
				{
					if (!(statName == "MoneyFound"))
					{
						return;
					}
					this.moneyFound[myAgent.isPlayer] += numPoints;
					return;
				}
			}
			else if (num <= 2723118979U)
			{
				if (num <= 2488895426U)
				{
					if (num != 2146962385U)
					{
						if (num != 2488895426U)
						{
							return;
						}
						if (!(statName == "KnockedOut"))
						{
							return;
						}
						this.knockedOut[myAgent.isPlayer] += numPoints;
						return;
					}
					else
					{
						if (!(statName == "MoneySpent"))
						{
							return;
						}
						this.moneySpent[myAgent.isPlayer] += numPoints;
						return;
					}
				}
				else if (num != 2616534735U)
				{
					if (num != 2723118979U)
					{
						return;
					}
					if (!(statName == "Destruction2"))
					{
						return;
					}
					this.destruction[myAgent.isPlayer] += numPoints;
					if (myAgent.statusEffects.hasTrait("DestructionXP"))
					{
						myAgent.skillPoints.AddPoints("DestructionPoints2");
						return;
					}
				}
				else
				{
					if (!(statName == "TreasuresFound"))
					{
						return;
					}
					this.treasuresFound[myAgent.isPlayer] += numPoints;
					return;
				}
			}
			else if (num <= 3623004029U)
			{
				if (num != 3195312771U)
				{
					if (num != 3623004029U)
					{
						return;
					}
					if (!(statName == "InnocentsKilled"))
					{
						return;
					}
					this.innocentsKilled[myAgent.isPlayer] += numPoints;
					return;
				}
				else
				{
					if (!(statName == "GunsUsed"))
					{
						return;
					}
					this.gunsUsed[myAgent.isPlayer] = trueFalse;
					return;
				}
			}
			else if (num != 3673854187U)
			{
				if (num != 3730595249U)
				{
					return;
				}
				if (!(statName == "Angered"))
				{
					return;
				}
				this.angered[myAgent.isPlayer] += numPoints;
				return;
			}
			else
			{
				if (!(statName == "Hostiled"))
				{
					return;
				}
				this.hostiled[myAgent.isPlayer] += numPoints;
				return;
			}
		}
	}

	public void UpdateStats()
	{
		bool flag = false;
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			if (!this.gc.playerAgentList[i].stopTime && this.gc.playerAgentList[i].localPlayer && this.gc.loadCompleteReally)
			{
				this.timerIndividual[i] += Time.deltaTime;
				if (this.timerIndividual[i] > 1f)
				{
					this.timerIndividual[i] -= 1f;
					this.timeTakenSeconds[this.gc.playerAgentList[i].isPlayer] += 1f;
				}
				this.timeTaken[this.gc.playerAgentList[i].isPlayer] = this.timeTakenSeconds[this.gc.playerAgentList[i].isPlayer] + this.timerIndividual[i];
				flag = true;
			}
		}
		if (flag)
		{
			this.timer += Time.deltaTime;
			if (this.timer > 1f)
			{
				this.timer -= 1f;
				this.timeTakenTotalSeconds += 1f;
				this.gc.timer.timeTakenLevelSeconds += 1f;
			}
			this.timeTakenTotal = this.timeTakenTotalSeconds + this.timer;
			this.gc.timer.timeTakenLevel = this.gc.timer.timeTakenLevelSeconds + this.timer;
		}
	}
}
