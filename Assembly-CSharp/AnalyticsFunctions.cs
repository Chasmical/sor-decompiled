using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;

public class AnalyticsFunctions : MonoBehaviour
{
	private GameController gc;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	public void SendData(string dataType)
	{
		if (!this.gc.debugMode && this.gc.playerAgent != null && !this.gc.coopMode && !this.gc.fourPlayerMode)
		{
			for (int i = 1; i < 3; i++)
			{
				if (this.gc.coopMode || this.gc.fourPlayerMode || i != 2)
				{
					Agent agent = null;
					if (i == 1)
					{
						agent = this.gc.playerAgent;
					}
					else
					{
						agent = this.gc.playerAgent2;
					}
					int num = 0;
					foreach (InvItem invItem in agent.inventory.InvItemList)
					{
						if (invItem.invItemName != null && invItem.invItemName != "")
						{
							num++;
						}
					}
					if (dataType == "EndGame")
					{
						string deathMethod = agent.deathMethod;
						Analytics.CustomEvent("A_FinalStats_1", new Dictionary<string, object>
						{
							{
								"agentName",
								this.gc.sessionData.agentName[i]
							},
							{
								"finalFloor",
								this.gc.floorName
							},
							{
								"timeTaken",
								this.gc.stats.timeTaken[i] + this.gc.sessionData.endStats[i].timeTaken
							},
							{ "deathMethod", deathMethod },
							{
								"skillLevel",
								"L_" + this.gc.sessionData.skillLevel[i].ToString()
							},
							{
								"killed",
								this.gc.stats.killed[i] + this.gc.sessionData.endStats[i].killed
							},
							{
								"knockedOut",
								this.gc.stats.knockedOut[i] + this.gc.sessionData.endStats[i].knockedOut
							},
							{
								"indirectlyKilled",
								this.gc.stats.indirectlyKilled[i] + this.gc.stats.indirectlyKilled[i]
							},
							{
								"innocentsKilled",
								this.gc.stats.innocentsKilled[i] + this.gc.sessionData.endStats[i].innocentsKilled
							}
						});
						Analytics.CustomEvent("A_FinalStats_2", new Dictionary<string, object>
						{
							{
								"angered",
								this.gc.stats.angered[i] + this.gc.sessionData.endStats[i].angered
							},
							{
								"damageTaken",
								this.gc.stats.damageTaken[i] + this.gc.sessionData.endStats[i].damageTaken
							},
							{
								"stoleItems",
								this.gc.stats.stoleItems[i] + this.gc.sessionData.endStats[i].stoleItems
							},
							{
								"treasuresFound",
								this.gc.stats.treasuresFound[i] + this.gc.sessionData.endStats[i].treasuresFound
							},
							{
								"destruction",
								this.gc.stats.destruction[i] + this.gc.sessionData.endStats[i].destruction
							},
							{
								"itemsUsed",
								this.gc.stats.itemsUsed[i] + this.gc.sessionData.endStats[i].itemsUsed
							},
							{
								"money",
								agent.inventory.money.invItemCount
							},
							{
								"moneyFound",
								this.gc.stats.moneyFound[i] + this.gc.sessionData.endStats[i].moneyFound
							},
							{
								"moneySpent",
								this.gc.stats.moneySpent[i] + this.gc.sessionData.endStats[i].moneySpent
							}
						});
						Analytics.CustomEvent(agent.agentName + "_FinalStats_1", new Dictionary<string, object>
						{
							{
								"finalFloor",
								this.gc.floorName
							},
							{
								"timeTaken",
								this.gc.stats.timeTaken[i] + this.gc.sessionData.endStats[i].timeTaken
							},
							{ "deathMethod", deathMethod },
							{
								"skillLevel",
								"L_" + this.gc.sessionData.skillLevel[i].ToString()
							},
							{
								"killed",
								this.gc.stats.killed[i] + this.gc.sessionData.endStats[i].killed
							},
							{
								"knockedOut",
								this.gc.stats.knockedOut[i] + this.gc.sessionData.endStats[i].knockedOut
							},
							{
								"indirectlyKilled",
								this.gc.stats.indirectlyKilled[i] + this.gc.stats.indirectlyKilled[i]
							},
							{
								"innocentsKilled",
								this.gc.stats.innocentsKilled[i] + this.gc.sessionData.endStats[i].innocentsKilled
							}
						});
						Analytics.CustomEvent(agent.agentName + "_FinalStats_2", new Dictionary<string, object>
						{
							{
								"angered",
								this.gc.stats.angered[i] + this.gc.sessionData.endStats[i].angered
							},
							{
								"damageTaken",
								this.gc.stats.damageTaken[i] + this.gc.sessionData.endStats[i].damageTaken
							},
							{
								"stoleItems",
								this.gc.stats.stoleItems[i] + this.gc.sessionData.endStats[i].stoleItems
							},
							{
								"treasuresFound",
								this.gc.stats.treasuresFound[i] + this.gc.sessionData.endStats[i].treasuresFound
							},
							{
								"destruction",
								this.gc.stats.destruction[i] + this.gc.sessionData.endStats[i].destruction
							},
							{
								"itemsUsed",
								this.gc.stats.itemsUsed[i] + this.gc.sessionData.endStats[i].itemsUsed
							},
							{
								"money",
								agent.inventory.money.invItemCount
							},
							{
								"moneyFound",
								this.gc.stats.moneyFound[i] + this.gc.sessionData.endStats[i].moneyFound
							},
							{
								"moneySpent",
								this.gc.stats.moneySpent[i] + this.gc.sessionData.endStats[i].moneySpent
							}
						});
					}
					else if (dataType == "EndLevel")
					{
						string text = "";
						if (agent.addedEndLevelTrait)
						{
							text = agent.statusEffects.TraitList[agent.statusEffects.TraitList.Count - 1].traitName;
						}
						Analytics.CustomEvent("A_Level_" + this.gc.sessionDataBig.curLevel.ToString(), new Dictionary<string, object>
						{
							{
								"skillLevel",
								"L_" + this.gc.sessionData.skillLevel[i].ToString()
							},
							{
								"timeTaken",
								this.gc.stats.timeTaken[i] + this.gc.sessionData.endStats[i].timeTaken
							},
							{ "inventorySize", num },
							{ "traitChosen", text },
							{
								"money",
								agent.inventory.money.invItemCount
							},
							{
								"moneyFound",
								this.gc.stats.moneyFound[i] + this.gc.sessionData.endStats[i].moneyFound
							},
							{
								"moneySpent",
								this.gc.stats.moneySpent[i] + this.gc.sessionData.endStats[i].moneySpent
							}
						});
						Analytics.CustomEvent(agent.agentName + "_Level_" + this.gc.sessionDataBig.curLevel.ToString(), new Dictionary<string, object>
						{
							{
								"skillLevel",
								"L_" + this.gc.sessionData.skillLevel[i].ToString()
							},
							{
								"timeTaken",
								this.gc.stats.timeTaken[i] + this.gc.sessionData.endStats[i].timeTaken
							},
							{ "inventorySize", num },
							{ "traitChosen", text },
							{
								"money",
								agent.inventory.money.invItemCount
							},
							{
								"moneyFound",
								this.gc.stats.moneyFound[i] + this.gc.sessionData.endStats[i].moneyFound
							},
							{
								"moneySpent",
								this.gc.stats.moneySpent[i] + this.gc.sessionData.endStats[i].moneySpent
							}
						});
					}
					Debug.Log("Sent Analytics!");
				}
			}
		}
	}
}
