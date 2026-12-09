using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class Noise : PlayfieldObject
{
	public int noiseID;

	public float standardInitialPause;

	public float initialPause;

	public float timeTotal;

	public float timeLeft;

	public float volume;

	public int state;

	public float noiseDistance;

	public string type;

	public string type2;

	public bool distraction;

	public Window closestWindow;

	public List<NoiseCrime> noiseCrimes = new List<NoiseCrime>();

	public List<Agent> agentsHeard = new List<Agent>();

	public int numAgentsHeard;

	public int numPathsMade;

	public Movement movement;

	public PlayfieldObject playfieldObject;

	public Agent searchAgentSource;

	public Vector3 playfieldObjectPos;

	public bool dontAttract;

	public Agent targetAgent;

	public bool bulletMadeNoise;

	public Agent doorHelperAgent;

	public Agent windowHelperAgent;

	public Agent agent;

	public ObjectReal objectReal;

	public Item item;

	public Noise outsideWindowNoise;

	public Vector3 outsideWindowNoisePos;

	public bool stopInvoke;

	public TileData curTileData;

	public Seeker seeker;

	public Path path;

	private List<WindowHelper> windowHelpers = new List<WindowHelper>();

	private bool awoken;

	private bool doTempAwake;

	protected override void Awake()
	{
		this.isNoise = true;
		if (!this.awoken)
		{
			this.RealAwake();
		}
	}

	public void RealAwake()
	{
		if (this.awoken)
		{
			return;
		}
		base.Awake();
		this.awoken = true;
		this.seeker = base.GetComponent<Seeker>();
		this.movement = base.GetComponent<Movement>();
		this.standardInitialPause = 0.2f;
		this.playfieldObjectNoise = this;
		this.TempAwake();
	}

	public void TempAwake()
	{
		if (!this.gc.loadComplete)
		{
			this.doTempAwake = true;
			this.go.SetActive(true);
			base.StartCoroutine(this.TempAwake2());
		}
	}

	private IEnumerator TempAwake2()
	{
		yield return null;
		this.go.SetActive(false);
		this.doTempAwake = false;
		yield break;
	}

	public void DoEnable()
	{
		if (this.doTempAwake)
		{
			return;
		}
		this.gc = GameController.gameController;
		if (!this.gc.activePooling)
		{
			GameController gc = this.gc;
			int noiseCount = gc.noiseCount;
			gc.noiseCount = noiseCount + 1;
			this.noiseID = noiseCount;
			this.gc.noiseDic.Add(this.noiseID, this);
			this.gc.noiseList.Add(this);
		}
		this.timeTotal = 0f;
		this.timeLeft = 1.1f;
		this.initialPause = this.standardInitialPause;
		this.volume = 1f;
		this.type = "";
		this.type2 = "";
		this.distraction = false;
		this.state = 0;
		this.closestWindow = null;
		this.playfieldObject = null;
		this.searchAgentSource = null;
		this.playfieldObjectPos = Vector3.zero;
		this.dontAttract = false;
		this.targetAgent = null;
		this.bulletMadeNoise = false;
		this.doorHelperAgent = null;
		this.windowHelperAgent = null;
		this.agent = null;
		this.objectReal = null;
		this.item = null;
		this.outsideWindowNoise = null;
		this.outsideWindowNoisePos = Vector3.zero;
		this.stopInvoke = false;
		if (this.gc.showDebugInfo)
		{
			base.GetComponent<MeshRenderer>().enabled = true;
			base.GetComponent<tk2dSprite>().enabled = true;
		}
		this.path = null;
		this.numAgentsHeard = 0;
		this.numPathsMade = 0;
		this.noiseCrimes.Clear();
		this.agentsHeard.Clear();
	}

	private void OnDisable()
	{
	}

	public override void FakeSetActive()
	{
		base.FakeSetActive();
		GameController gc = this.gc;
		int noiseCount = gc.noiseCount;
		gc.noiseCount = noiseCount + 1;
		this.noiseID = noiseCount;
		this.gc.noiseDic.Add(this.noiseID, this);
		this.gc.noiseList.Add(this);
		this.DoEnable();
	}

	public override void FakeSetInactive()
	{
		base.FakeSetInactive();
		this.OnDisable();
	}

	private void Start()
	{
		this.tr = base.transform;
	}

	public void OnPathComplete(Path p)
	{
		if (!p.error)
		{
			this.path = p;
			Debug.Log("FOUND PATH");
			this.numPathsMade++;
		}
		else
		{
			Debug.Log("NO PATH");
			this.numPathsMade++;
		}
		if (this.numPathsMade == this.numAgentsHeard)
		{
			this.state = 0;
		}
	}

	public void SetupNoise()
	{
		this.curTileData = this.gc.tileInfo.GetTileData(this.curPosition);
		if (this.volume == 0f)
		{
			this.noiseDistance = 1.28f;
		}
		else if (this.volume == 0.2f)
		{
			this.noiseDistance = 1.92f;
		}
		else if (this.volume == 0.5f)
		{
			this.noiseDistance = 1.92f;
		}
		else if (this.volume == 0.7f)
		{
			this.noiseDistance = 1.92f;
		}
		else if (this.volume == 0.8f)
		{
			this.noiseDistance = 4.7f;
		}
		else if (this.volume == 1f)
		{
			this.noiseDistance = 7.4f;
		}
		else if (this.volume == 2f)
		{
			this.noiseDistance = 10.8f;
		}
		else if (this.volume == 3f)
		{
			this.noiseDistance = 10.8f;
		}
		else if (this.volume == 4f)
		{
			this.noiseDistance = 24f;
		}
		if (!this.gc.serverPlayer)
		{
			return;
		}
		if (this.type != "WindowHelper" && this.type != "DoorHelper")
		{
			bool flag = true;
			if (this.playfieldObject != null && this.playfieldObject.objectName == "Door")
			{
				flag = false;
			}
			if (flag)
			{
				float num = 100000f;
				this.closestWindow = null;
				this.windowHelpers.Clear();
				List<Window> windowList = this.gc.windowList;
				for (int i = 0; i < windowList.Count; i++)
				{
					Window window = windowList[i];
					if (window.activeObject)
					{
						float num2 = Vector2.Distance(this.tr.position, window.tr.position);
						if (num2 <= this.noiseDistance && window.windowHelper.go != null)
						{
							float num3 = Vector2.Distance(this.tr.position, window.windowHelper.tr.position);
							if (num2 < num3)
							{
								this.windowHelpers.Add(window.windowHelper);
								if (num2 < num)
								{
									num = num2;
									this.closestWindow = window;
								}
							}
						}
					}
				}
				if (this.type != "Joke")
				{
					if (this.closestWindow != null && this.closestWindow.prisonObject == 0 && this.gc.serverPlayer)
					{
						Noise noise = this.gc.spawnerMain.SpawnNoise(this.closestWindow.windowHelper.tr.position, this.volume, this.closestWindow.windowHelper, "WindowHelper");
						noise.outsideWindowNoise = this;
						noise.outsideWindowNoisePos = this.tr.position;
						noise.closestWindow = this.closestWindow;
					}
					for (int j = 0; j < this.windowHelpers.Count; j++)
					{
						WindowHelper windowHelper = this.windowHelpers[j];
						if (windowHelper.window != this.closestWindow && windowHelper.window.prisonObject == 0 && this.gc.serverPlayer)
						{
							Noise noise2 = this.gc.spawnerMain.SpawnNoise(windowHelper.tr.position, this.volume, windowHelper, "WindowHelper");
							noise2.outsideWindowNoise = this;
							noise2.outsideWindowNoisePos = this.tr.position;
						}
					}
				}
			}
		}
		if (this.type == "DoorHelper")
		{
			float num4 = 100000f;
			Door door = ((DoorHelper)this.playfieldObject).door;
			List<Agent> activeBrainAgentList = this.gc.activeBrainAgentList;
			for (int k = 0; k < activeBrainAgentList.Count; k++)
			{
				Agent agent = activeBrainAgentList[k];
				bool flag2 = true;
				if (agent.isMayor)
				{
					for (int l = 0; l < activeBrainAgentList.Count; l++)
					{
						if (activeBrainAgentList[l].guardingMayor)
						{
							flag2 = false;
							break;
						}
					}
				}
				if (agent.startingChunk == door.startingChunk && door.owner == agent.ownerID && !agent.dead && agent.prisoner == 0 && flag2 && agent.curTileData.floorMaterial != floorMaterialType.None)
				{
					float num5 = Vector2.Distance(agent.tr.position, door.tr.position);
					if (agent.questGiverQuest != null || agent.questEnderQuest != null)
					{
						this.doorHelperAgent = agent;
						break;
					}
					if (num5 < num4 && this.gc.levelFeeling != "Lockdown")
					{
						this.doorHelperAgent = agent;
						num4 = num5;
					}
				}
			}
			if (this.doorHelperAgent != null)
			{
				this.doorHelperAgent.brainUpdate.slowAIWait = 0;
			}
		}
		if (this.type == "WindowHelper")
		{
			float num6 = 100000f;
			WindowHelper windowHelper2 = (WindowHelper)this.playfieldObject;
			Window window2 = windowHelper2.window;
			bool flag3 = false;
			List<Agent> activeBrainAgentList2 = this.gc.activeBrainAgentList;
			for (int m = 0; m < activeBrainAgentList2.Count; m++)
			{
				Agent agent2 = activeBrainAgentList2[m];
				if (agent2.startingChunk == window2.startingChunk && window2.owner == agent2.ownerID && window2.prisonObject == agent2.prisoner && (!agent2.sleeping || this.volume >= 3f || !(this.type2 == "RapOnWindow")) && !agent2.dead && agent2.curTileData.floorMaterial != floorMaterialType.None)
				{
					float num7 = Vector2.Distance(agent2.tr.position, window2.tr.position);
					float num8 = Vector2.Distance(agent2.tr.position, windowHelper2.tr.position);
					if (num7 < num6 && num8 < num7 && !false && !agent2.hasWindow)
					{
						flag3 = true;
						this.windowHelperAgent = agent2;
						num6 = num7;
					}
				}
			}
			if (flag3)
			{
				this.windowHelperAgent.hasWindow = true;
				if (base.gameObject.activeSelf)
				{
					base.StartCoroutine(this.HasWindowFalse(this.windowHelperAgent));
				}
				this.windowHelperAgent.brainUpdate.slowAIWait = 0;
			}
		}
		if (base.gameObject.activeSelf)
		{
			base.StartCoroutine(this.OwnCheck());
		}
	}

	private IEnumerator HasWindowFalse(Agent myAgent)
	{
		yield return new WaitForSeconds(0.5f);
		myAgent.hasWindow = false;
		yield break;
	}

	public IEnumerator OwnCheck()
	{
		while (!this.stopInvoke)
		{
			for (int i = 0; i < this.noiseCrimes.Count; i++)
			{
				NoiseCrime noiseCrime = this.noiseCrimes[i];
				if (noiseCrime.hasCriminal)
				{
					if (noiseCrime.hasCriminal2)
					{
						if ((noiseCrime.victim.relationships.GetRelationship(noiseCrime.criminal).HasLOS("") && noiseCrime.victim.movement.InVisionBoundsAgent(noiseCrime.criminal) && !noiseCrime.criminal.invisible) || (noiseCrime.victim.relationships.GetRelationship(noiseCrime.criminal2).HasLOS("") && noiseCrime.victim.movement.InVisionBoundsAgent(noiseCrime.criminal2) && !noiseCrime.criminal2.invisible))
						{
							if (noiseCrime.strikes == 0)
							{
								if (!noiseCrime.criminal.statusEffects.hasTrait("NoOwnCheckOnBreak"))
								{
									noiseCrime.victim.relationships.SetRelHate(noiseCrime.criminal, 5);
								}
								if (!noiseCrime.criminal2.statusEffects.hasTrait("NoOwnCheckOnBreak"))
								{
									noiseCrime.victim.relationships.SetRelHate(noiseCrime.criminal2, 5);
								}
							}
							else if (noiseCrime.strikes > 0)
							{
								if (!noiseCrime.criminal.statusEffects.hasTrait("NoOwnCheckOnBreak"))
								{
									noiseCrime.victim.relationships.SetStrikes(noiseCrime.criminal, noiseCrime.strikes);
								}
								if (!noiseCrime.criminal2.statusEffects.hasTrait("NoOwnCheckOnBreak"))
								{
									noiseCrime.victim.relationships.SetStrikes(noiseCrime.criminal2, noiseCrime.strikes);
								}
							}
							this.noiseCrimes.Remove(noiseCrime);
							if (this.noiseCrimes.Count == 0)
							{
								this.stopInvoke = true;
								break;
							}
							break;
						}
					}
					else if (noiseCrime.victim.relationships.GetRelationship(noiseCrime.criminal).HasLOS("") && noiseCrime.victim.movement.InVisionBoundsAgent(noiseCrime.criminal) && !noiseCrime.criminal.invisible)
					{
						if (noiseCrime.strikes == 0)
						{
							noiseCrime.victim.relationships.SetRelHate(noiseCrime.criminal, 5);
						}
						else if (noiseCrime.strikes > 0)
						{
							noiseCrime.victim.relationships.AddStrikes(noiseCrime.criminal, noiseCrime.strikes);
						}
						this.noiseCrimes.Remove(noiseCrime);
						if (this.noiseCrimes.Count == 0)
						{
							this.stopInvoke = true;
							break;
						}
						break;
					}
					else if (noiseCrime.victim.dead || noiseCrime.victim.tr == null)
					{
						this.noiseCrimes.Remove(noiseCrime);
						if (this.noiseCrimes.Count == 0)
						{
							this.stopInvoke = true;
						}
					}
				}
				if (this.stopInvoke)
				{
					break;
				}
			}
			yield return new WaitForSeconds(0.1f);
		}
		yield break;
	}

	public override void DestroyMe()
	{
		this.stopInvoke = true;
		base.DestroyMe();
	}

	public void UpdateNoise()
	{
		this.timeTotal += Time.deltaTime;
		this.timeLeft -= Time.deltaTime;
		if (this.state == 1)
		{
			bool flag = false;
			for (int i = 0; i < this.noiseCrimes.Count; i++)
			{
				NoiseCrime noiseCrime = this.noiseCrimes[i];
				if (!noiseCrime.victim.dead && noiseCrime.victim.brain.Goals.Count > 0)
				{
					if (noiseCrime.victim.brain.Goals[0].goalCode == goalType.NoiseReact)
					{
						if (((GoalNoiseReact)noiseCrime.victim.brain.Goals[0]).noise == this)
						{
							this.timeLeft = 1f;
							flag = true;
						}
					}
					else if (noiseCrime.victim.brain.Goals[0].goalCode == goalType.DoJob)
					{
						if (noiseCrime.victim.hasFollowing)
						{
							this.timeLeft = 1f;
						}
						flag = true;
					}
					else if (!flag)
					{
						this.timeLeft = 0f;
					}
				}
			}
			if (this.timeLeft <= 0f)
			{
				this.DestroyMe();
			}
		}
		if (this.initialPause >= 0f && this.state == 0)
		{
			this.initialPause -= Time.deltaTime;
			if (this.initialPause <= 0f)
			{
				this.state = 1;
			}
		}
	}
}
