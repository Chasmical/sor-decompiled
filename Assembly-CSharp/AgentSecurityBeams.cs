using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class AgentSecurityBeams : NetworkBehaviour
{
	private GameController gc;

	private Agent agent;

	private Transform tr;

	private Transform beamsObject;

	[SyncVar]
	public string targets;

	[SyncVar]
	public string securityType;

	[SyncVar]
	public bool beamsEnabled;

	public bool particlesOn;

	public bool particlesChanging;

	public List<Agent> agentsInView = new List<Agent>();

	public List<GameObject> particles = new List<GameObject>();

	public List<Transform> particlesTr = new List<Transform>();

	public List<ParticleSystem> particleSystems = new List<ParticleSystem>();

	public List<Transform> beam = new List<Transform>();

	public List<Transform> beamDirHelper = new List<Transform>();

	public List<Movement> beamMovement = new List<Movement>();

	public List<int> beamDirection = new List<int>();

	private RaycastHit2D[] hitsAlloc;

	public int numBeams;

	public float blindSpotDistance;

	private int particleShapeTimer;

	public float countdownToNoise;

	public bool spottedSomeone;

	public bool agentsPreviouslyInView;

	public bool rogueVisionOn;

	public LayerMask myLayerMask;

	public LayerMask myLayerMaskEfficient;

	public Vector3 curAgentPos;

	public float stoppingPointDistance;

	public void RevertAllVars()
	{
		this.Networktargets = string.Empty;
		this.NetworksecurityType = string.Empty;
		this.NetworkbeamsEnabled = false;
		this.particlesOn = false;
		this.particlesChanging = false;
		this.agentsInView = new List<Agent>();
		this.particles = new List<GameObject>();
		this.particlesTr = new List<Transform>();
		this.particleSystems = new List<ParticleSystem>();
		this.beam = new List<Transform>();
		this.beamDirHelper = new List<Transform>();
		this.beamMovement = new List<Movement>();
		this.beamDirection = new List<int>();
		this.hitsAlloc = new RaycastHit2D[20];
		this.numBeams = 0;
		this.blindSpotDistance = 0f;
		this.particleShapeTimer = 0;
		this.countdownToNoise = 0f;
		this.spottedSomeone = false;
		this.agentsPreviouslyInView = false;
		this.rogueVisionOn = false;
		this.curAgentPos = Vector3.zero;
		this.stoppingPointDistance = 0f;
		base.StopAllCoroutines();
	}

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.agent = base.GetComponent<Agent>();
		this.beamsObject = this.tr.Find("AgentSecurityBeams").transform;
	}

	public void SetupParticleStuff()
	{
		this.hitsAlloc = new RaycastHit2D[20];
		this.numBeams = 4;
		this.blindSpotDistance = 0.96f;
		if (this.gc.serverPlayer)
		{
			this.NetworkbeamsEnabled = true;
			this.Networktargets = "NonLocals";
			if (this.securityType == string.Empty || this.securityType == null)
			{
				this.NetworksecurityType = "Normal";
			}
		}
		this.particlesOn = true;
		for (int i = 0; i < this.numBeams; i++)
		{
			this.beam.Add(this.beamsObject.Find("Beam" + i).transform);
			this.beamDirHelper.Add(this.beam[i].Find("BeamDirHelper").transform);
			this.beamMovement.Add(this.beam[i].GetComponent<Movement>());
			this.beamDirection.Add(0);
		}
		this.SetupBeams();
		if (this.gc.challenges.Contains("RogueVision"))
		{
			this.rogueVisionOn = true;
		}
		this.agent.ambientAudio = "CopBotCam";
	}

	public void SwitchOn()
	{
		this.SpawnParticles(false);
	}

	public void SwitchOff()
	{
		this.spottedSomeone = false;
		this.RemoveParticles(true, false);
	}

	public void DisableBeams()
	{
		this.NetworkbeamsEnabled = false;
		this.SwitchOff();
	}

	public bool HasLOSObjectNormal(PlayfieldObject playfieldObject, float myDist)
	{
		Vector2 vector = playfieldObject.tr.position - this.tr.position;
		float num = Vector2.Angle(vector, this.tr.right);
		return num < 25f && !Physics2D.Linecast(this.tr.position, playfieldObject.tr.position, this.myLayerMaskEfficient);
	}

	public Vector2 FindStoppingPoint(int beamNum)
	{
		Vector2 vector = Vector2.zero;
		this.beamDirHelper[beamNum].localPosition = new Vector3(0f, this.blindSpotDistance, 0f);
		vector = this.beamDirHelper[beamNum].position - this.tr.position;
		int num = Physics2D.RaycastNonAlloc(this.curAgentPos, vector.normalized, this.hitsAlloc, 7f, this.myLayerMask);
		float num2 = 7f;
		Vector2 vector2 = Vector2.zero;
		for (int i = 0; i < num; i++)
		{
			RaycastHit2D raycastHit2D = this.hitsAlloc[i];
			if (raycastHit2D.collider.CompareTag("Wall"))
			{
				Vector3 position = raycastHit2D.collider.transform.position;
				if (Vector2.Distance(this.curAgentPos, position) < num2)
				{
					num2 = raycastHit2D.distance;
					vector2 = position;
				}
			}
			else if (raycastHit2D.collider.CompareTag("ObjectReal"))
			{
				bool flag = false;
				if (raycastHit2D.collider.tag == "Wall")
				{
					flag = true;
				}
				Vector3 position2 = raycastHit2D.collider.transform.position;
				if (flag && Vector2.Distance(this.curAgentPos, position2) < num2)
				{
					num2 = raycastHit2D.distance;
					vector2 = position2;
				}
			}
			else if (raycastHit2D.collider.CompareTag("ObjectRealSprite"))
			{
				bool flag2 = false;
				ObjectReal objectReal = raycastHit2D.collider.transform.parent.GetComponent<ObjectReal>();
				if (objectReal == null)
				{
					objectReal = raycastHit2D.collider.transform.parent.transform.parent.GetComponent<ObjectReal>();
				}
				if ((objectReal.objectName == "Door" && objectReal.objectSprite.meshRenderer.enabled) || objectReal.objectName == "Window" || objectReal.objectName == "Bars" || objectReal.objectName == "BarbedWire" || objectReal.blocksView)
				{
					flag2 = true;
				}
				Vector3 position3 = raycastHit2D.collider.transform.position;
				if (flag2 && Vector2.Distance(this.agent.curPosition, position3) < num2)
				{
					num2 = raycastHit2D.distance;
					vector2 = position3;
				}
			}
		}
		this.stoppingPointDistance = num2;
		return vector2;
	}

	public void SetupBeams()
	{
		this.beam[0].localRotation = Quaternion.Euler(0f, 0f, 245f);
		this.beam[1].localRotation = Quaternion.Euler(0f, 0f, 295f);
		if (this.numBeams == 4)
		{
			this.beam[2].localRotation = Quaternion.Euler(0f, 0f, 270f);
			this.beam[3].localRotation = Quaternion.Euler(0f, 0f, 270f);
		}
		if (this.numBeams == 8)
		{
			this.beam[4].localRotation = Quaternion.Euler(0f, 0f, 257.5f);
			this.beam[5].localRotation = Quaternion.Euler(0f, 0f, 282.5f);
			this.beam[6].localRotation = Quaternion.Euler(0f, 0f, 232.5f);
			this.beam[7].localRotation = Quaternion.Euler(0f, 0f, 307.5f);
		}
	}

	public void SpawnParticles(bool removingFirst)
	{
		if (this.particles.Count == 0)
		{
			if (this.gc.serverPlayer && !removingFirst)
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.agent.objectNetID, "SecurityBeamSpawnParticles");
			}
			if (!removingFirst)
			{
				this.agent.StartCoroutine(this.agent.WaitToStartAmbientAudio());
			}
			for (int i = 0; i < this.numBeams; i++)
			{
				GameObject gameObject = null;
				if ((this.gc.serverPlayer && this.agent.doingMugging == -1) || (!this.gc.serverPlayer && !this.spottedSomeone))
				{
					if (this.securityType == "Normal")
					{
						gameObject = this.gc.spawnerMain.SpawnParticleEffect("SecurityCamBeam4", this.tr.position, this.tr.eulerAngles.z);
					}
					else if (this.securityType == "ID")
					{
						gameObject = this.gc.spawnerMain.SpawnParticleEffect("SecurityCamBeam5", this.tr.position, this.tr.eulerAngles.z);
					}
					else if (this.securityType == "Weapons")
					{
						gameObject = this.gc.spawnerMain.SpawnParticleEffect("SecurityCamBeam3", this.tr.position, this.tr.eulerAngles.z);
					}
					else if (this.securityType == "Laptop")
					{
						gameObject = this.gc.spawnerMain.SpawnParticleEffect("SecurityCamBeam6", this.tr.position, this.tr.eulerAngles.z);
					}
					else if (this.securityType == "MayorTrigger")
					{
						gameObject = this.gc.spawnerMain.SpawnParticleEffect("SecurityCamBeam6", this.tr.position, this.tr.eulerAngles.z);
					}
				}
				else
				{
					gameObject = this.gc.spawnerMain.SpawnParticleEffect("SecurityCamBeam", this.tr.position, this.tr.eulerAngles.z);
					if (!this.particlesChanging)
					{
						base.StartCoroutine(this.RemoveParticlesSmallDelay());
					}
				}
				gameObject.transform.parent = this.beam[i];
				gameObject.transform.localPosition = new Vector3(0f, 0.16f, 0f);
				gameObject.transform.localRotation = Quaternion.Euler(270f, 90f, 0f);
				gameObject.transform.localScale = Vector3.one;
				gameObject.GetComponent<ParticleSystem>().emission.rateOverTime = 0f;
				gameObject.GetComponent<ParticleSystem>().shape.length = 0f;
				this.particles.Add(gameObject);
				this.particlesTr.Add(gameObject.transform);
				this.particleSystems.Add(gameObject.GetComponent<ParticleSystem>());
			}
		}
	}

	public void RemoveParticles(bool fadeParticles, bool spawningDirectlyAfter)
	{
		if (this.particles.Count > 0)
		{
			this.gc.audioHandler.StopSoundsOnDeath(this.agent);
			if (this.gc.serverPlayer && !spawningDirectlyAfter)
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.agent.objectNetID, "SecurityBeamRemoveParticles");
			}
			for (int i = 0; i < this.numBeams; i++)
			{
				this.particleSystems[i].Stop();
				if (this.gc.levelTransitioning)
				{
					this.particleSystems[i].gameObject.Recycle();
				}
				if (fadeParticles)
				{
					base.StartCoroutine(this.RemoveParticlesDelayed(this.particles[i]));
				}
			}
			this.particles.Clear();
			this.particlesTr.Clear();
			this.particleSystems.Clear();
		}
	}

	public void RemoveThenSpawnParticles(string attackOrNoClient)
	{
		if (this.gc.serverPlayer)
		{
			if (this.agent.doingMugging != -1)
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.agent.objectNetID, "SecurityBeamRemoveThenSpawnParticles", "Yes");
			}
			else
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.agent.objectNetID, "SecurityBeamRemoveThenSpawnParticles", "No");
			}
		}
		else if (attackOrNoClient == "Yes")
		{
			this.spottedSomeone = true;
		}
		else
		{
			this.spottedSomeone = false;
		}
		this.RemoveParticles(false, true);
		this.SpawnParticles(true);
	}

	private IEnumerator RemoveParticlesDelayed(GameObject myParticles)
	{
		yield return new WaitForSeconds(1f);
		yield break;
	}

	private IEnumerator RemoveParticlesSmallDelay()
	{
		this.particlesChanging = true;
		yield return new WaitForSeconds(0.2f);
		this.particlesOn = false;
		this.particlesChanging = false;
		this.SwitchOff();
		yield break;
	}

	public void RotateParticles(int i)
	{
		Transform transform = this.beam[i];
		Vector3 localEulerAngles = transform.localEulerAngles;
		float num = 0f;
		float num2 = 5f;
		switch (i)
		{
		case 0:
			num = 270f + Mathf.Sin(num2 * Time.realtimeSinceStartup) * 50f / 2f;
			break;
		case 1:
			num = 270f - Mathf.Sin(num2 * Time.realtimeSinceStartup) * 50f / 2f;
			break;
		case 2:
			num = 270f + Mathf.Sin(num2 * Time.realtimeSinceStartup + 1.5f) * 50f / 2f;
			break;
		case 3:
			num = 270f - Mathf.Sin(num2 * Time.realtimeSinceStartup + 1.5f) * 50f / 2f;
			break;
		case 4:
			num = 270f + Mathf.Sin(num2 * Time.realtimeSinceStartup + 0.75f) * 50f / 2f;
			break;
		case 5:
			num = 270f - Mathf.Sin(num2 * Time.realtimeSinceStartup + 0.75f) * 50f / 2f;
			break;
		case 6:
			num = 270f + Mathf.Sin(num2 * Time.realtimeSinceStartup + 2.25f) * 50f / 2f;
			break;
		case 7:
			num = 270f - Mathf.Sin(num2 * Time.realtimeSinceStartup + 2.25f) * 50f / 2f;
			break;
		}
		localEulerAngles = new Vector3(0f, 0f, num);
		transform.localEulerAngles = localEulerAngles;
	}

	public void FindParticleShape(int i)
	{
		Transform transform = this.beam[i];
		GameObject gameObject = this.particles[i];
		Transform transform2 = this.particlesTr[i];
		ParticleSystem particleSystem = this.particleSystems[i];
		this.curAgentPos = this.agent.tr.position;
		transform.position = this.curAgentPos;
		Vector2 vector = this.FindStoppingPoint(i);
		this.blindSpotDistance = 0.96f + this.agent.rb.velocity.magnitude / 4f;
		if (vector != Vector2.zero)
		{
			transform.localScale = new Vector3(transform.localScale.x, this.stoppingPointDistance / 2f, transform.localScale.z);
			particleSystem.emission.rateOverTime = this.stoppingPointDistance * 50f;
			particleSystem.shape.length = this.stoppingPointDistance - this.blindSpotDistance;
		}
		else
		{
			transform.localScale = new Vector3(transform.localScale.x, 3.5f, transform.localScale.z);
			particleSystem.emission.rateOverTime = 350f;
			particleSystem.shape.length = 7f - this.blindSpotDistance;
		}
		transform2.position = transform.position;
		transform2.Translate(Vector3.forward * this.blindSpotDistance, Space.Self);
	}

	public void ParticleUpdate()
	{
		if (!this.gc.serverPlayer && this.agent.mostRecentGoalCode != goalType.Follow)
		{
			this.agent.doingMugging = -1;
		}
		if (this.agent.mostRecentGoalCode == goalType.Wander || this.agent.mostRecentGoalCode == goalType.WanderFar || this.agent.mostRecentGoalCode == goalType.Investigate || this.agent.isPlayer != 0)
		{
			this.particlesOn = true;
		}
		else if (!this.beamsEnabled || (this.agent.mostRecentGoalCode != goalType.Wander && this.agent.mostRecentGoalCode != goalType.WanderFar && this.agent.mostRecentGoalCode != goalType.Investigate && this.agent.mostRecentGoalCode != goalType.Follow && this.agent.mostRecentGoalCode != goalType.NoiseReact))
		{
			if (!this.particlesChanging && this.particlesOn)
			{
				base.StartCoroutine(this.RemoveParticlesSmallDelay());
			}
			if (this.agent.doingMugging != -1)
			{
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					if (this.gc.agentList[i].copBotAccosting == this.agent.agentID)
					{
						this.gc.agentList[i].copBotAccosting = -1;
						Relationship relationship = this.agent.relationships.GetRelationship(this.gc.agentList[i]);
						relationship.annoyedCountdown = 10f;
						this.gc.agentList[i].objectMult.SetCopBotAccostingOff();
					}
				}
				this.agent.doingMugging = -1;
			}
		}
		bool flag = false;
		if (this.agent.mostRecentGoalCode == goalType.WanderFar || this.agent.mostRecentGoalCode == goalType.Investigate)
		{
			flag = true;
			for (int j = 0; j < this.gc.playerAgentList.Count; j++)
			{
				if (j == 0 || this.gc.splitScreen)
				{
					Agent agent = this.gc.playerAgentList[j];
					Vector3 position = agent.agentCamera.tr.position;
					if (agent.localPlayer && position.x > this.agent.curPosX - 20f && position.x < this.agent.curPosX + 20f && position.y > this.agent.curPosY - 16f && position.y < this.agent.curPosY + 16f)
					{
						flag = false;
						break;
					}
				}
			}
		}
		if (!this.agent.dead && this.agent.brain.active && this.particlesOn && !flag && this.agent.go.activeSelf)
		{
			if (this.rogueVisionOn && !this.agent.rogueVisionSeen)
			{
				this.RemoveParticles(true, false);
			}
			else
			{
				this.SpawnParticles(false);
				this.particleShapeTimer++;
				if (this.particleShapeTimer % 4 == 0)
				{
					int num = this.particleShapeTimer / 4;
					this.RotateParticles(num);
					this.FindParticleShape(num);
					if (this.particleShapeTimer == this.numBeams * 4 - 4)
					{
						this.particleShapeTimer = -1;
					}
				}
				if (this.countdownToNoise > 0f)
				{
					this.countdownToNoise -= Time.deltaTime;
				}
			}
		}
		else
		{
			this.RemoveParticles(true, false);
		}
	}

	public bool CheckAccost(Agent myAgent)
	{
		bool flag = false;
		if (myAgent.brain.active && !myAgent.invisible && !myAgent.ghost && !myAgent.objectAgent && !myAgent.dead && (myAgent.prisoner <= 0 || myAgent.ownerID != 0) && !myAgent.underBox)
		{
			if (this.targets == "NonLocals")
			{
				if (myAgent.isPlayer != 0 && (myAgent.copBotAccosting == -1 || myAgent.copBotAccosting == this.agent.agentID))
				{
					if (this.securityType == "Normal")
					{
						if (myAgent.inventory.HasDrugsAndAlcohol())
						{
							flag = true;
						}
					}
					else if (this.securityType == "ID")
					{
						if (!myAgent.upperCrusty && !myAgent.possessing)
						{
							flag = true;
						}
					}
					else if (this.securityType == "Weapons")
					{
						if (myAgent.inventory.HasNonStandardWeapons())
						{
							flag = true;
						}
					}
					else if (this.securityType == "Laptop")
					{
						if (myAgent.statusEffects.hasSpecialAbility("Laptop"))
						{
							flag = true;
						}
					}
					else if (this.securityType == "MayorTrigger")
					{
						flag = true;
					}
				}
			}
			else if (this.targets == "Locals")
			{
				if (myAgent.isPlayer == 0 && (myAgent.copBotAccosting == -1 || myAgent.copBotAccosting == this.agent.agentID))
				{
					flag = true;
				}
			}
			else if (this.targets == "Everyone" && (myAgent.copBotAccosting == -1 || myAgent.copBotAccosting == this.agent.agentID))
			{
				flag = true;
			}
		}
		if (this.gc.cinematic)
		{
			flag = false;
		}
		if (flag)
		{
			float num = Vector2.Distance(myAgent.tr.position, this.tr.position);
			if (num < 7f && this.HasLOSObjectNormal(myAgent, num) && !myAgent.statusEffects.hasTrait("InvisibleToCameras") && this.agent.curTileData.owner == myAgent.curTileData.owner)
			{
				if (this.securityType == "Normal" || this.securityType == "ID" || this.securityType == "Weapons")
				{
					if (this.countdownToNoise <= 0f)
					{
						return true;
					}
				}
				else
				{
					relStatus relCode = this.agent.relationships.GetRelCode(myAgent);
					if (relCode != relStatus.Hostile && relCode != relStatus.Aligned)
					{
						if (this.securityType == "Laptop")
						{
							this.agent.SayDialogue("LaptopDetected", true);
							this.agent.relationships.SetRel(myAgent, "Hateful");
							this.agent.relationships.SetRelHate(myAgent, 5);
						}
						else if (this.securityType == "MayorTrigger")
						{
							this.agent.SayDialogue("MayorTrigger", true);
							this.agent.relationships.SetRel(myAgent, "Hateful");
							this.agent.relationships.SetRelHate(myAgent, 5);
						}
					}
				}
			}
		}
		return false;
	}

	public void DoAccost(Agent myAgent)
	{
		if (myAgent.copBotAccosting != this.agent.agentID || this.agent.doingMugging == -1)
		{
			this.gc.spawnerMain.SpawnStateIndicator(this.agent, "HighVolume");
			if (!this.gc.cinematic)
			{
				this.gc.audioHandler.Play(myAgent, "CopBotDetect");
			}
			myAgent.copBotAccosting = this.agent.agentID;
			this.agent.doingMugging = myAgent.agentID;
			this.countdownToNoise = 1f;
			this.RemoveThenSpawnParticles(string.Empty);
		}
	}

	public void DroppedItem(InvItem item, Agent otherAgent)
	{
		if (this.securityType == "Normal" && (item.Categories.Contains("Drugs") || item.Categories.Contains("Alcohol")))
		{
			this.agent.relationships.SetRelHate(otherAgent, 5);
			otherAgent.copBotAccosting = -1;
			Relationship relationship = this.agent.relationships.GetRelationship(otherAgent);
			relationship.annoyedCountdown = 10f;
			this.agent.objectMult.SetCopBotAccostingOff();
			this.agent.doingMugging = -1;
			this.agent.SayDialogue("DroppedItemAccosting", true);
		}
		if (this.securityType == "Weapons" && item.Categories.Contains("NonStandardWeapons"))
		{
			this.agent.relationships.SetRelHate(otherAgent, 5);
			otherAgent.copBotAccosting = -1;
			Relationship relationship2 = this.agent.relationships.GetRelationship(otherAgent);
			relationship2.annoyedCountdown = 10f;
			this.agent.objectMult.SetCopBotAccostingOff();
			this.agent.doingMugging = -1;
			this.agent.SayDialogue("DroppedItemAccosting", true);
		}
	}

	private void Update()
	{
		this.ParticleUpdate();
	}

	private void UNetVersion()
	{
	}

	public string Networktargets
	{
		get
		{
			return this.targets;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.targets, 1U);
		}
	}

	public string NetworksecurityType
	{
		get
		{
			return this.securityType;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.securityType, 2U);
		}
	}

	public bool NetworkbeamsEnabled
	{
		get
		{
			return this.beamsEnabled;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.beamsEnabled, 4U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		if (forceAll)
		{
			writer.Write(this.targets);
			writer.Write(this.securityType);
			writer.Write(this.beamsEnabled);
			return true;
		}
		bool flag = false;
		if ((base.syncVarDirtyBits & 1U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.targets);
		}
		if ((base.syncVarDirtyBits & 2U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.securityType);
		}
		if ((base.syncVarDirtyBits & 4U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.beamsEnabled);
		}
		if (!flag)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		if (initialState)
		{
			this.targets = reader.ReadString();
			this.securityType = reader.ReadString();
			this.beamsEnabled = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1) != 0)
		{
			this.targets = reader.ReadString();
		}
		if ((num & 2) != 0)
		{
			this.securityType = reader.ReadString();
		}
		if ((num & 4) != 0)
		{
			this.beamsEnabled = reader.ReadBoolean();
		}
	}
}
