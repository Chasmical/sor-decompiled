using System;
using UnityEngine;

public class GoalDetails : MonoBehaviour
{
	private GameController gc;

	private Agent agent;

	public float goalTimer;

	public float goalTimer2;

	public bool gotDesire;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.agent = base.GetComponent<Agent>();
	}

	private void Start()
	{
	}

	public void RuckusReal()
	{
		if (this.goalTimer2 <= 0f)
		{
			this.agent.SayDialogue("Ruckus_1");
			Noise noise = this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 3f, null, null, this.agent);
			noise.distraction = true;
			this.goalTimer2 = 1f;
		}
		if (this.goalTimer <= 0f)
		{
			this.agent.Say(string.Empty);
			bool flag = true;
			if (this.agent.employer != null && (this.agent.relationships.GetRel(this.agent.employer) == "Aligned" || this.agent.relationships.GetRel(this.agent.employer) == "Submissive"))
			{
				flag = false;
			}
			if (flag)
			{
				this.agent.SetEmployer(null);
				this.agent.SetTraversable(string.Empty);
				this.agent.SetFollowing(null);
			}
		}
	}

	public void JokeReal()
	{
		if (this.goalTimer2 <= 0f)
		{
			this.gc.audioHandler.Play(this.agent, "AgentJoke");
			int num = this.gc.Choose<int>(1, 2, new int[] { 3, 4, 5 });
			this.agent.SayDialogue(true, "Joke_" + num);
			this.goalTimer = 2.5f;
			this.goalTimer2 = 9999f;
		}
		if (this.goalTimer <= 0f)
		{
			bool flag = false;
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent.defaultGoalCode == goalType.ListenToJokeNPC && agent.startingChunk == this.agent.startingChunk && agent.pathing == 0 && agent.isPlayer == 0 && !agent.dizzy && !agent.frozen && agent.brain.active && !agent.statusEffects.hasStatusEffect("HearingBlocked"))
				{
					int num2 = this.gc.Choose<int>(1, 2, new int[] { 3, 4 });
					agent.SayDialogue("Laugh_" + num2);
					if (!flag)
					{
						this.gc.audioHandler.Play(agent, "AgentLaugh");
						flag = true;
					}
				}
			}
			this.goalTimer = 9999f;
			this.goalTimer2 = 5f;
		}
	}

	public void LockpickDoorReal()
	{
		if (this.goalTimer2 <= 0f && Vector2.Distance(this.agent.curPosition, this.agent.assignedPos) <= 0.92f)
		{
			this.agent.gc.audioHandler.Play(this.agent, "Operating");
			this.agent.isOperating = true;
			this.goalTimer = 2f;
			this.goalTimer2 = 9999f;
		}
		if (this.agent.assignedObject != null)
		{
			this.gc.spawnerMain.SpawnNoise(this.agent.assignedObject.tr.position, 0.5f, null, null, this.agent);
			this.gc.OwnCheck(this.agent, this.agent.assignedObject.go, "Operating", 0);
		}
		if (this.goalTimer <= 0f)
		{
			if (Vector2.Distance(this.agent.curPosition, this.agent.assignedPos) <= 0.92f)
			{
				if (this.agent.assignedObject != null)
				{
					if (this.agent.assignedObject.objectName == "Door")
					{
						Door door = (Door)this.agent.assignedObject;
						if (door.locked && !door.open)
						{
							door.Unlock();
							door.OpenDoor(this.agent);
						}
					}
					else if (this.agent.assignedObject.objectName == "Window")
					{
						Window window = (Window)this.agent.assignedObject;
						window.FinishWindowCutter(this.agent);
					}
					this.agent.isOperating = false;
					this.gc.audioHandler.StopOnClients(this.agent, "Operating");
				}
				bool flag = true;
				if (this.agent.employer != null && (this.agent.relationships.GetRel(this.agent.employer) == "Aligned" || this.agent.relationships.GetRel(this.agent.employer) == "Submissive"))
				{
					flag = false;
				}
				if (flag)
				{
					this.agent.SetEmployer(null);
					this.agent.SetTraversable(string.Empty);
					this.agent.SetFollowing(null);
					this.agent.oma.cantDoMoreTasks = false;
				}
				else
				{
					this.agent.job = "Follow";
					this.agent.jobCode = jobType.Follow;
					this.agent.StartCoroutine(this.agent.ChangeJobBig(string.Empty));
					this.agent.oma.cantDoMoreTasks = true;
				}
				this.goalTimer = 9999f;
				this.goalTimer2 = 5f;
			}
			else
			{
				this.agent.job = "Follow";
				this.agent.jobCode = jobType.Follow;
				this.agent.StartCoroutine(this.agent.ChangeJobBig(string.Empty));
				this.goalTimer = 9999f;
				this.goalTimer2 = 5f;
				this.agent.SayDialogue("CantPath");
			}
		}
	}

	public void HackSomethingReal()
	{
		if (this.goalTimer2 <= 0f)
		{
			this.agent.gc.audioHandler.Play(this.agent, "Operating");
			this.agent.isOperating = true;
			this.goalTimer = 2f;
			this.goalTimer2 = 9999f;
		}
		if (this.agent.assignedObject != null)
		{
			this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 0.5f, null, null, this.agent);
			this.gc.OwnCheck(this.agent, this.agent.assignedObject.go, "Operating", 0);
		}
		else if (this.agent.assignedAgent != null)
		{
			this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 0.5f, null, null, this.agent);
			if (this.agent.assignedAgent.agentName == "Slave")
			{
				Agent assignedAgent = this.agent.assignedAgent;
				base.StartCoroutine(assignedAgent.agentInteractions.OwnCheckSlaveOwners(assignedAgent, this.agent));
			}
		}
		if (this.goalTimer <= 0f)
		{
			bool flag = true;
			if (this.agent.assignedObject != null || this.agent.assignedAgent != null)
			{
				if (this.agent.employer != null)
				{
					if (this.agent.employer.interactionHelper != null && this.agent.employer.interactionHelper.interactionObject != null)
					{
						flag = false;
					}
					if (flag && this.goalTimer != -9999f)
					{
						if (this.agent.employer.localPlayer)
						{
							if (this.agent.assignedObject != null)
							{
								if (!this.agent.assignedObject.destroyed && this.agent.assignedObject.functional)
								{
									this.agent.assignedObject.hiredHackerHacking = true;
									this.agent.assignedObject.operatingBarType = string.Empty;
									this.agent.assignedObject.TempNoOperating();
									this.agent.assignedObject.InteractFar(this.agent.employer);
									this.agent.assignedObject.FinishedOperating();
								}
							}
							else if (!this.agent.assignedAgent.dead)
							{
								this.agent.assignedAgent.hiredHackerHacking = true;
								this.agent.assignedAgent.operatingBarType = string.Empty;
								this.agent.assignedAgent.FinishedOperating();
								this.agent.assignedAgent.InteractFar(this.agent.employer);
								this.agent.assignedAgent.DetermineButtons();
								this.agent.assignedAgent.ShowObjectButtons();
							}
						}
						else if (this.agent.assignedObject != null)
						{
							this.agent.employer.objectMult.CallRpcInteractFar(this.agent.assignedObject.objectNetID, true);
						}
						else
						{
							this.agent.employer.objectMult.CallRpcInteractFar(this.agent.assignedAgent.objectNetID, false);
						}
						this.goalTimer = -9999f;
					}
				}
				this.agent.isOperating = false;
				this.gc.audioHandler.StopOnClients(this.agent, "Operating");
			}
		}
	}

	public void BodyguardedDesireReal()
	{
		if (this.goalTimer2 <= 0f)
		{
			this.gotDesire = false;
			PlayfieldObject playfieldObject;
			if (this.agent.job == "GetSupplies" || this.agent.job == "GetDrugs" || this.agent.job == "GetDrink")
			{
				ObjectReal objectReal = null;
				float num = 9999f;
				for (int i = 0; i < this.gc.objectRealList.Count; i++)
				{
					ObjectReal objectReal2 = this.gc.objectRealList[i];
					if (objectReal2.objectName == "Counter")
					{
						float num2 = Vector2.Distance(objectReal2.tr.position, this.agent.assignedAgent.tr.position);
						if (num2 < 0.84f && num2 < num)
						{
							objectReal = objectReal2;
							num = num2;
						}
					}
				}
				if (objectReal != null)
				{
					playfieldObject = objectReal;
				}
				else
				{
					playfieldObject = this.agent.assignedAgent;
				}
			}
			else
			{
				playfieldObject = this.agent.assignedObject;
			}
			string job = this.agent.job;
			if (job != null)
			{
				if (!(job == "UseToilet"))
				{
					if (!(job == "UseATM"))
					{
						if (!(job == "GetSupplies"))
						{
							if (!(job == "GetDrugs"))
							{
								if (job == "GetDrink")
								{
									if (Vector2.Distance(this.agent.curPosition, playfieldObject.tr.position) <= 1.28f || Vector2.Distance(this.agent.curPosition, this.agent.assignedAgent.tr.position) <= 1.28f || (this.agent.assignedAgent.walking && Vector2.Distance(this.agent.curPosition, this.agent.assignedAgent.tr.position) <= 1.92f))
									{
										this.agent.SayDialogue("BodyguardedCompleteGetDrink");
										this.gc.audioHandler.Play(this.agent, "UseDrink");
										this.goalTimer = 2f;
										this.goalTimer2 = 9999f;
										this.agent.ResetBodyguarded();
										this.gotDesire = true;
									}
								}
							}
							else if (Vector2.Distance(this.agent.curPosition, playfieldObject.tr.position) <= 1.28f || Vector2.Distance(this.agent.curPosition, this.agent.assignedAgent.tr.position) <= 1.28f || (this.agent.assignedAgent.walking && Vector2.Distance(this.agent.curPosition, this.agent.assignedAgent.tr.position) <= 1.92f))
							{
								this.agent.SayDialogue("BodyguardedCompleteGetDrugs");
								this.gc.audioHandler.Play(this.agent, "UseSyringe");
								this.goalTimer = 2f;
								this.goalTimer2 = 9999f;
								this.agent.ResetBodyguarded();
								this.gotDesire = true;
							}
						}
						else if (Vector2.Distance(this.agent.curPosition, playfieldObject.tr.position) <= 1.28f || Vector2.Distance(this.agent.curPosition, this.agent.assignedAgent.tr.position) <= 1.28f || (this.agent.assignedAgent.walking && Vector2.Distance(this.agent.curPosition, this.agent.assignedAgent.tr.position) <= 1.92f))
						{
							this.agent.SayDialogue("BodyguardedCompleteGetSupplies");
							this.gc.audioHandler.Play(this.agent, "SelectItem");
							this.goalTimer = 2f;
							this.goalTimer2 = 9999f;
							this.agent.ResetBodyguarded();
							this.gotDesire = true;
						}
					}
					else if (Vector2.Distance(this.agent.curPosition, playfieldObject.tr.position) <= 0.92f)
					{
						this.agent.gc.audioHandler.Play(this.agent, "Operating");
						this.agent.isOperating = true;
						this.goalTimer = 2f;
						this.goalTimer2 = 9999f;
						this.agent.ResetBodyguarded();
						this.gotDesire = true;
					}
				}
				else if (Vector2.Distance(this.agent.curPosition, playfieldObject.tr.position) <= 0.92f)
				{
					this.agent.SayDialogue("BodyguardedCompleteUseToilet");
					this.gc.audioHandler.Play(this.agent, "PourOil");
					this.goalTimer = 2f;
					this.goalTimer2 = 9999f;
					this.agent.ResetBodyguarded();
					this.gotDesire = true;
				}
			}
		}
		if (this.goalTimer <= 0f)
		{
			this.agent.isOperating = false;
			this.gc.audioHandler.StopOnClients(this.agent, "Operating");
			if (this.agent.job == "UseATM")
			{
				this.agent.SayDialogue("BodyguardedCompleteUseATM");
				this.gc.audioHandler.Play(this.agent, "BuyItem");
			}
			if (this.agent.bodyguardedDisobey != 2 && this.gotDesire)
			{
				string job2 = this.agent.job;
				if (job2 != null)
				{
					if (!(job2 == "UseATM"))
					{
						if (!(job2 == "GetSupplies"))
						{
							if (!(job2 == "GetDrugs"))
							{
								if (job2 == "GetDrink")
								{
									this.agent.bodyguardedReward = 4;
								}
							}
							else
							{
								this.agent.bodyguardedReward = 3;
							}
						}
						else
						{
							this.agent.bodyguardedReward = 2;
						}
					}
					else
					{
						this.agent.bodyguardedReward = 1;
					}
				}
			}
			this.agent.bodyguardedDisobey = 0;
			this.agent.job = "Follow";
			this.agent.jobCode = jobType.Follow;
			this.agent.StartCoroutine(this.agent.ChangeJobBig(string.Empty));
			this.goalTimer = 9999f;
			this.goalTimer2 = 5f;
			this.gotDesire = false;
		}
	}

	public void UpdateGoalDetails()
	{
		if (this.goalTimer > 0f)
		{
			this.goalTimer -= Time.deltaTime;
		}
		if (this.goalTimer2 > 0f)
		{
			this.goalTimer2 -= Time.deltaTime;
		}
	}
}
