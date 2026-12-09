using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class Noise : PlayfieldObject
{
	public int noiseID;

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

	private void OnEnable()
	{
		if (this.doTempAwake)
		{
			return;
		}
		if (!this.gc.activePooling)
		{
			this.noiseID = this.gc.noiseCount++;
			this.gc.noiseDic.Add(this.noiseID, this);
			this.gc.noiseList.Add(this);
		}
		this.timeTotal = 0f;
		this.timeLeft = 1.1f;
		this.initialPause = 0.1f;
		this.volume = 1f;
		this.type = string.Empty;
		this.type2 = string.Empty;
		this.distraction = false;
		this.state = 0;
		this.movement = base.GetComponent<Movement>();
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
		}
		this.seeker = base.GetComponent<Seeker>();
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
		this.noiseID = this.gc.noiseCount++;
		this.gc.noiseDic.Add(this.noiseID, this);
		this.gc.noiseList.Add(this);
		this.OnEnable();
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

	public IEnumerator FindPaths()
	{
		this.numAgentsHeard = 0;
		this.numPathsMade = 0;
		this.state = -1;
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent myAgent = this.gc.agentList[i];
			float dist = this.movement.GetDistance(myAgent.go, this.go);
			if (dist < this.noiseDistance && !myAgent.dead && myAgent.isPlayer == 0)
			{
				myAgent.noiseSeekerScript.Seek(this);
				yield return null;
				this.numAgentsHeard++;
			}
		}
		yield return null;
		yield break;
	}

	public void SetupNoise()
	{
		this.curPosition = this.tr.position;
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
				for (int i = 0; i < this.gc.objectRealList.Count; i++)
				{
					ObjectReal objectReal = this.gc.objectRealList[i];
					if (objectReal.objectName == "Window")
					{
						Window window = (Window)objectReal;
						float distance = this.movement.GetDistance(this.go, window.go);
						if (distance <= this.noiseDistance && window.windowHelper.go != null)
						{
							float distance2 = this.movement.GetDistance(this.go, window.windowHelper.go);
							if (distance < distance2)
							{
								this.windowHelpers.Add(window.windowHelper);
								if (distance < num)
								{
									num = distance;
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
					foreach (WindowHelper windowHelper in this.windowHelpers)
					{
						if (windowHelper.window != this.closestWindow && windowHelper.window.prisonObject == 0 && this.gc.serverPlayer)
						{
							Noise noise = this.gc.spawnerMain.SpawnNoise(windowHelper.tr.position, this.volume, windowHelper, "WindowHelper");
							noise.outsideWindowNoise = this;
							noise.outsideWindowNoisePos = this.tr.position;
						}
					}
				}
			}
		}
		if (this.type == "DoorHelper")
		{
			float num2 = 100000f;
			DoorHelper doorHelper = (DoorHelper)this.playfieldObject;
			Door door = doorHelper.door;
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				Agent agent = this.gc.agentList[j];
				if (agent.startingChunk == door.startingChunk && this.gc.tileInfo.IsIndoors(agent.tr.position) && door.owner == agent.ownerID && !agent.dead)
				{
					float distance3 = this.movement.GetDistance(agent.go, door.go);
					if (agent.questGiverQuest != null || agent.questEnderQuest != null)
					{
						this.doorHelperAgent = agent;
						break;
					}
					if (distance3 < num2 && this.gc.levelFeeling != "Lockdown")
					{
						this.doorHelperAgent = agent;
						num2 = distance3;
					}
				}
			}
		}
		if (this.type == "WindowHelper")
		{
			float num3 = 100000f;
			WindowHelper windowHelper2 = (WindowHelper)this.playfieldObject;
			Window window2 = windowHelper2.window;
			bool flag2 = false;
			for (int k = 0; k < this.gc.agentList.Count; k++)
			{
				Agent agent2 = this.gc.agentList[k];
				if (agent2.startingChunk == window2.startingChunk && window2.owner == agent2.ownerID && window2.prisonObject == agent2.prisoner && this.gc.tileInfo.IsIndoors(agent2.tr.position) && (!agent2.sleeping || this.volume >= 3f || !(this.type2 == "RapOnWindow")) && !agent2.dead)
				{
					float distance4 = this.movement.GetDistance(agent2.go, window2.go);
					float distance5 = this.movement.GetDistance(agent2.go, windowHelper2.go);
					if (distance4 < num3 && distance5 < distance4 && !false && !agent2.hasWindow)
					{
						flag2 = true;
						this.windowHelperAgent = agent2;
						num3 = distance4;
					}
				}
			}
			if (flag2)
			{
				this.windowHelperAgent.hasWindow = true;
				base.StartCoroutine(this.HasWindowFalse(this.windowHelperAgent));
			}
		}
		base.StartCoroutine(this.OwnCheck());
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
				if (noiseCrime.criminal != null && noiseCrime.criminal != this.gc.dummyAgent)
				{
					if (noiseCrime.criminal2 != null && noiseCrime.criminal2 != this.gc.dummyAgent)
					{
						if ((noiseCrime.victim.relationships.RelDic[noiseCrime.criminal.UID].HasLOS(string.Empty) && noiseCrime.victim.movement.InVisionBoundsAgent(noiseCrime.criminal)) || (noiseCrime.victim.relationships.RelDic[noiseCrime.criminal2.UID].HasLOS(string.Empty) && noiseCrime.victim.movement.InVisionBoundsAgent(noiseCrime.criminal2)))
						{
							if (noiseCrime.strikes == 0)
							{
								noiseCrime.victim.relationships.SetRelHate(noiseCrime.criminal, 5);
								noiseCrime.victim.relationships.SetRelHate(noiseCrime.criminal2, 5);
							}
							else if (noiseCrime.strikes > 0)
							{
								noiseCrime.victim.relationships.SetStrikes(noiseCrime.criminal, noiseCrime.strikes);
								noiseCrime.victim.relationships.SetStrikes(noiseCrime.criminal2, noiseCrime.strikes);
							}
							this.noiseCrimes.Remove(noiseCrime);
							if (this.noiseCrimes.Count == 0)
							{
								this.stopInvoke = true;
							}
							break;
						}
					}
					else
					{
						if (noiseCrime.victim.relationships.RelDic[noiseCrime.criminal.UID].HasLOS(string.Empty) && noiseCrime.victim.movement.InVisionBoundsAgent(noiseCrime.criminal))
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
							}
							break;
						}
						if (noiseCrime.victim.dead || noiseCrime.victim.tr == null)
						{
							this.noiseCrimes.Remove(noiseCrime);
							if (this.noiseCrimes.Count == 0)
							{
								this.stopInvoke = true;
							}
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
						GoalNoiseReact goalNoiseReact = (GoalNoiseReact)noiseCrime.victim.brain.Goals[0];
						if (goalNoiseReact.noise == this)
						{
							this.timeLeft = 1f;
							flag = true;
						}
					}
					else if (noiseCrime.victim.brain.Goals[0].goalCode == goalType.DoJob)
					{
						if (noiseCrime.victim.following != null)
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

	private void UNetVersion()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		bool flag2;
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
	}
}
