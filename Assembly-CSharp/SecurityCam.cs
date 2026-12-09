using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class SecurityCam : ObjectReal
{
	public Agent opponent;

	public int stage;

	public float timeToNextStage;

	[SyncVar]
	public string targets;

	public LayerMask myLayerMaskEfficient;

	public List<Agent> agentsInView = new List<Agent>();

	public List<Turret> turrets = new List<Turret>();

	public List<GameObject> particles = new List<GameObject>();

	public List<Transform> particlesTr = new List<Transform>();

	public List<ParticleSystem> particleSystems = new List<ParticleSystem>();

	public List<Transform> beam = new List<Transform>();

	public List<Transform> beamDirHelper = new List<Transform>();

	public List<Movement> beamMovement = new List<Movement>();

	public List<int> beamDirection = new List<int>();

	private RaycastHit2D[] hitsAlloc;

	public int numBeams;

	[SyncVar]
	public float initialRotation;

	public bool rotatingCamera;

	[SyncVar]
	public string securityType;

	private bool agentsPreviouslyInView;

	public float countdownToNoise;

	public float blindSpotDistance;

	public bool spottedSomeone;

	[SyncVar]
	public int cameraTurningState;

	public float zRot;

	public float pauseTime;

	public bool rogueVisionOn;

	public LayerMask myLayerMask;

	public float stoppingPointDistance;

	private int particleShapeTimer;

	public void SetVars()
	{
		this.numBeams = 4;
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		this.noShadow = true;
		base.Networkhackable = true;
		this.attachedToWall = true;
		this.hazardType = "NoFlee";
		this.timeToNextStage = 3f;
		this.Networktargets = "NonOwners";
		this.hitsAlloc = new RaycastHit2D[20];
		base.NetworkdamageThreshold = 15;
		this.blindSpotDistance = 0.96f;
		if (this.gc.levelType == "Tutorial")
		{
			this.spawnChanceSpecial = false;
		}
		else
		{
			this.spawnChanceSpecial = true;
		}
		for (int i = 0; i < this.numBeams; i++)
		{
			this.beam.Add(this.tr.Find("Beam" + i).transform);
			this.beamDirHelper.Add(this.beam[i].Find("BeamDirHelper").transform);
			this.beamMovement.Add(this.beam[i].GetComponent<Movement>());
			this.beamDirection.Add(0);
		}
		this.rotatingCamera = true;
		this.electronic = true;
		this.aimAtObject = true;
		this.attractAutoAim = true;
		this.hasUpdate = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.RemoveParticles(false, false);
		this.opponent = null;
		this.stage = 0;
		this.agentsInView = new List<Agent>();
		this.turrets = new List<Turret>();
		this.particles = new List<GameObject>();
		this.particlesTr = new List<Transform>();
		this.particleSystems = new List<ParticleSystem>();
		this.beam = new List<Transform>();
		this.beamDirHelper = new List<Transform>();
		this.beamMovement = new List<Movement>();
		this.beamDirection = new List<int>();
		this.NetworkinitialRotation = 0f;
		this.NetworksecurityType = string.Empty;
		this.agentsPreviouslyInView = false;
		this.countdownToNoise = 0f;
		this.spottedSomeone = false;
		this.NetworkcameraTurningState = 0;
		this.zRot = 0f;
		this.pauseTime = 0f;
		this.rogueVisionOn = false;
		this.stoppingPointDistance = 0f;
		base.StopAllCoroutines();
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
	}

	protected override void Start()
	{
		base.Start();
		TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
		if ((tileData.conveyorBelt || tileData.hole) && this.gc.serverPlayer)
		{
			base.RemoveMe();
			return;
		}
		base.StartCoroutine(this.StartLate());
	}

	private IEnumerator StartLate()
	{
		while (!this.gc.loadLevel.startedSetupMore)
		{
			yield return null;
		}
		this.objectHitbox.offset = new Vector2(0.16f, 0f);
		this.objectHitbox.size = new Vector2(0.8f, 0.8f);
		this.SetupBeams();
		if (this.gc.serverPlayer)
		{
			this.NetworksecurityType = "Noise";
			foreach (ObjectReal objectReal in this.gc.objectRealList)
			{
				if (objectReal.objectName == "Turret" && (objectReal.startingChunk == this.startingChunk || (objectReal.startingSector == this.startingSector && this.startingSector != 0)) && objectReal.extraVar == this.extraVar)
				{
					this.NetworksecurityType = "Turret";
					break;
				}
			}
			if (this.gc.serverPlayer)
			{
				this.MakeFunctional();
			}
			base.StartCoroutine(base.SpawnObjectAgentAtStart());
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				if (this.gc.objectRealList[i].objectName == "Turret" && (this.gc.objectRealList[i].startingChunk == this.startingChunk || (this.gc.objectRealList[i].startingSector == this.startingSector && this.startingSector != 0)) && this.gc.objectRealList[i].extraVar == this.extraVar)
				{
					this.turrets.Add((Turret)this.gc.objectRealList[i]);
				}
			}
			base.StartCoroutine(this.MyUpdate());
			int num = 0;
			int num2 = 0;
			this.gc.tileInfo.tilemapWalls.GetTileAtPosition(new Vector2(this.tr.position.x, this.tr.position.y - 0.16f), out num, out num2);
			string direction = this.direction;
			if (direction != null)
			{
				if (!(direction == "N"))
				{
					if (!(direction == "S"))
					{
						if (!(direction == "E"))
						{
							if (direction == "W")
							{
								this.tr.rotation = Quaternion.Euler(0f, 0f, 180f);
								this.tr.position = new Vector3(this.tr.position.x + 0.16f, this.tr.position.y, this.tr.position.z);
							}
						}
						else
						{
							this.tr.rotation = Quaternion.Euler(0f, 0f, 0f);
							this.tr.position = new Vector3(this.tr.position.x - 0.16f, this.tr.position.y, this.tr.position.z);
						}
					}
					else
					{
						this.tr.rotation = Quaternion.Euler(0f, 0f, 270f);
						if (this.gc.tileInfo.tileArray[num - 1, num2].wallMaterial != wallMaterialType.None)
						{
							this.tr.rotation = Quaternion.Euler(0f, 0f, 315f);
							this.tr.position = new Vector3(this.tr.position.x - 0.16f, this.tr.position.y + 0.14f, this.tr.position.z);
						}
						else if (this.gc.tileInfo.tileArray[num + 1, num2].wallMaterial != wallMaterialType.None)
						{
							this.tr.rotation = Quaternion.Euler(0f, 0f, 225f);
							this.tr.position = new Vector3(this.tr.position.x + 0.16f, this.tr.position.y + 0.14f, this.tr.position.z);
						}
						else
						{
							this.tr.position = new Vector3(this.tr.position.x, this.tr.position.y + 0.14f, this.tr.position.z);
						}
					}
				}
				else
				{
					this.tr.rotation = Quaternion.Euler(0f, 0f, 90f);
					if (this.gc.tileInfo.tileArray[num - 1, num2].wallMaterial != wallMaterialType.None)
					{
						this.tr.rotation = Quaternion.Euler(0f, 0f, 45f);
						this.tr.position = new Vector3(this.tr.position.x - 0.16f, this.tr.position.y - 0.16f, this.tr.position.z);
					}
					else if (this.gc.tileInfo.tileArray[num + 1, num2].wallMaterial != wallMaterialType.None)
					{
						this.tr.rotation = Quaternion.Euler(0f, 0f, 135f);
						this.tr.position = new Vector3(this.tr.position.x + 0.16f, this.tr.position.y - 0.16f, this.tr.position.z);
					}
					else
					{
						this.tr.position = new Vector3(this.tr.position.x, this.tr.position.y - 0.16f, this.tr.position.z);
					}
				}
			}
			if (this.gc.serverPlayer)
			{
				this.NetworkinitialRotation = this.tr.eulerAngles.z;
			}
			this.zRot = this.tr.eulerAngles.z;
			if (this.rotatingCamera)
			{
				this.tr.rotation = Quaternion.Euler(0f, 0f, this.initialRotation + 45f);
			}
			else
			{
				this.spr.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
			}
		}
		else
		{
			if (this.cameraTurningState == 0 || this.cameraTurningState == 1)
			{
				this.tr.eulerAngles = new Vector3(0f, 0f, this.initialRotation - 45f);
			}
			else
			{
				this.tr.eulerAngles = new Vector3(0f, 0f, this.initialRotation + 45f);
			}
			this.zRot = this.tr.eulerAngles.z;
		}
		this.curPosition = this.tr.position;
		if (this.gc.challenges.Contains("RogueVision"))
		{
			this.rogueVisionOn = true;
		}
		base.SetTileOwner();
		yield break;
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (!base.isBroken())
		{
			if (this.interactingAgent.statusEffects.hasTrait("NoTechSkill"))
			{
				this.interactingAgent.SayDialogue("CantUseTech");
				base.StopInteraction();
			}
			else
			{
				base.ShowObjectButtons();
			}
		}
	}

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		base.HackObject(agent);
	}

	public override void FinishedOperating()
	{
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			base.ShowObjectButtons();
		}
		else if (this.operatingBarType == "TurningOffSecurityCam")
		{
			if (this.gc.percentChance(this.FindDisarmPercentage(true)))
			{
				if (this.gc.serverPlayer)
				{
					this.MakeNonFunctional(null);
				}
				else
				{
					this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "TurnCameraOff");
				}
				base.StopInteraction();
			}
			else
			{
				this.FailToDisable();
				base.StopInteraction();
			}
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			if (this.functional)
			{
				this.buttons.Add("TurnCameraOff");
			}
			else
			{
				this.buttons.Add("TurnCameraOn");
			}
			this.buttonsExtra.Add(string.Empty);
			this.buttons.Add("CamerasCaptureOwners");
			if (this.targets == "Owners")
			{
				this.buttonsExtra.Add(" *");
			}
			else
			{
				this.buttonsExtra.Add(string.Empty);
			}
			this.buttons.Add("CamerasCaptureNonOwners");
			if (this.targets == "NonOwners")
			{
				this.buttonsExtra.Add(" *");
			}
			else
			{
				this.buttonsExtra.Add(string.Empty);
			}
			this.buttons.Add("CamerasCaptureEveryone");
			if (this.targets == "Everyone")
			{
				this.buttonsExtra.Add(" *");
			}
			else
			{
				this.buttonsExtra.Add(string.Empty);
			}
			if ((this.interactingAgent.objectMultExtraVars.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				this.buttons.Add("HackExplode");
				this.buttonsExtra.Add(string.Empty);
			}
		}
		else
		{
			this.buttons.Add("AttemptTurnOffSecurityCam");
			this.buttonsExtra.Add(" (" + this.FindDisarmPercentage(false) + "%)");
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		switch (buttonText)
		{
		case "TurnCameraOff":
			if (this.gc.serverPlayer)
			{
				this.MakeNonFunctional(null);
			}
			else
			{
				this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "TurnCameraOff");
			}
			base.RefreshButtons();
			return;
		case "TurnCameraOn":
			this.MakeFunctional();
			if (!this.gc.serverPlayer)
			{
				this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "TurnCameraOn");
			}
			base.RefreshButtons();
			return;
		case "CamerasCaptureEveryone":
			this.Networktargets = "Everyone";
			if (!this.gc.serverPlayer)
			{
				this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "CamerasCaptureEveryone");
			}
			base.RefreshButtons();
			return;
		case "CamerasCaptureAllies":
			this.Networktargets = "Allies";
			if (!this.gc.serverPlayer)
			{
				this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "CamerasCaptureAllies");
			}
			base.RefreshButtons();
			return;
		case "CamerasCaptureEnemies":
			this.Networktargets = "Enemies";
			if (!this.gc.serverPlayer)
			{
				this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "CamerasCaptureEnemies");
			}
			base.RefreshButtons();
			return;
		case "CamerasCaptureOwners":
			this.Networktargets = "Owners";
			if (!this.gc.serverPlayer)
			{
				this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "CamerasCaptureOwners");
			}
			base.RefreshButtons();
			return;
		case "CamerasCaptureNonOwners":
			this.Networktargets = "NonOwners";
			if (!this.gc.serverPlayer)
			{
				this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "CamerasCaptureNonOwners");
			}
			base.RefreshButtons();
			return;
		case "AttemptTurnOffSecurityCam":
			base.StartCoroutine(base.Operating(this.interactingAgent, null, 2f, true, "TurningOffSecurityCam"));
			return;
		}
		base.StopInteraction();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (SecurityCam.<>f__switch$map60 == null)
			{
				SecurityCam.<>f__switch$map60 = new Dictionary<string, int>(11)
				{
					{ "TurnCameraOff", 0 },
					{ "TurnCameraOn", 1 },
					{ "CamerasCaptureEveryone", 2 },
					{ "CamerasCaptureAllies", 3 },
					{ "CamerasCaptureEnemies", 4 },
					{ "CamerasCaptureOwners", 5 },
					{ "CamerasCaptureNonOwners", 6 },
					{ "FailToDisable", 7 },
					{ "SpawnParticles", 8 },
					{ "RemoveParticles", 9 },
					{ "RemoveThenSpawnParticles", 10 }
				};
			}
			int num;
			if (SecurityCam.<>f__switch$map60.TryGetValue(myAction, out num))
			{
				switch (num)
				{
				case 0:
					this.MakeNonFunctional(null);
					break;
				case 1:
					this.MakeFunctional();
					break;
				case 2:
					this.Networktargets = "Everyone";
					break;
				case 3:
					this.Networktargets = "Allies";
					break;
				case 4:
					this.Networktargets = "Enemies";
					break;
				case 5:
					this.Networktargets = "Owners";
					break;
				case 6:
					this.Networktargets = "NonOwners";
					break;
				case 7:
					this.FailToDisable();
					break;
				case 8:
					base.Networkfunctional = true;
					this.SpawnParticles(false);
					break;
				case 9:
					base.Networkfunctional = false;
					this.RemoveParticles(true, false);
					break;
				case 10:
					base.Networkfunctional = true;
					this.RemoveThenSpawnParticles(extraString);
					break;
				}
			}
		}
		this.noMoreObjectActions = false;
	}

	public void FailToDisable()
	{
		if (this.gc.serverPlayer)
		{
			this.ChangeDoorTags();
			if (!this.gc.cinematic)
			{
				this.gc.audioHandler.Play(this, "SecurityCamSpot");
			}
			this.gc.spawnerMain.SpawnStateIndicator(this, "HighVolume");
			this.gc.spawnerMain.SpawnNoise(this.interactingAgent.tr.position, 4f, this, "Alarm", this.interactingAgent);
			this.gc.OwnCheck(this.interactingAgent, base.gameObject, "Security", 0);
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "FailToDisable");
		}
	}

	public void ToggleFunctional()
	{
		if (this.functional)
		{
			this.MakeNonFunctional(null);
		}
		else
		{
			this.MakeFunctional();
		}
	}

	public void SwitchOn()
	{
		this.SpawnParticles(false);
	}

	public void SwitchOff()
	{
		this.RemoveParticles(true, false);
		this.gc.audioHandler.Stop(this, "SecurityCamTurn");
		for (int i = 0; i < this.turrets.Count; i++)
		{
			this.turrets[i].opponent = null;
			this.turrets[i].camerasViewing.Remove(this.UID);
		}
	}

	public override void MakeFunctional()
	{
		base.MakeFunctional();
		if (!this.functional)
		{
			base.Networkfunctional = true;
			this.SwitchOn();
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (this.functional)
		{
			base.Networkfunctional = false;
			this.SwitchOff();
		}
	}

	public int FindDisarmPercentage(bool doingCalculation)
	{
		if (this.interactingAgent.statusEffects.hasTrait("TechExpert"))
		{
			return this.interactingAgent.DetermineLuck(100, "SecurityCam", doingCalculation);
		}
		return this.interactingAgent.DetermineLuck(50, "SecurityCam", doingCalculation);
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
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
		int num = Physics2D.RaycastNonAlloc(this.curPosition, vector.normalized, this.hitsAlloc, 9f, this.myLayerMask);
		float num2 = 9f;
		Vector2 vector2 = Vector2.zero;
		for (int i = 0; i < num; i++)
		{
			RaycastHit2D raycastHit2D = this.hitsAlloc[i];
			if (raycastHit2D.collider.CompareTag("Wall"))
			{
				Vector3 position = raycastHit2D.collider.transform.position;
				if (Vector2.Distance(this.curPosition, position) < num2)
				{
					num2 = raycastHit2D.distance;
					vector2 = position;
				}
			}
			else if (raycastHit2D.collider.CompareTag("ObjectRealSprite"))
			{
				bool flag = false;
				ObjectReal objectReal = raycastHit2D.collider.transform.parent.GetComponent<ObjectReal>();
				if (objectReal == null)
				{
					objectReal = raycastHit2D.collider.transform.parent.transform.parent.GetComponent<ObjectReal>();
				}
				if ((objectReal.objectName == "Door" && objectReal.objectSprite.meshRenderer.enabled) || objectReal.objectName == "Window" || objectReal.blocksView)
				{
					flag = true;
				}
				Vector3 position2 = raycastHit2D.collider.transform.position;
				if (flag && Vector2.Distance(this.curPosition, position2) < num2)
				{
					num2 = raycastHit2D.distance;
					vector2 = position2;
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
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "SpawnParticles");
			}
			for (int i = 0; i < this.numBeams; i++)
			{
				GameObject gameObject = null;
				if ((this.gc.serverPlayer && this.agentsInView.Count == 0) || (!this.gc.serverPlayer && !this.spottedSomeone))
				{
					if (this.securityType == "Turret")
					{
						gameObject = this.gc.spawnerMain.SpawnParticleEffect("SecurityCamBeam2", this.tr.position, this.tr.eulerAngles.z);
					}
					else if (this.securityType == "Noise")
					{
						gameObject = this.gc.spawnerMain.SpawnParticleEffect("SecurityCamBeam2", this.tr.position, this.tr.eulerAngles.z);
					}
				}
				else
				{
					gameObject = this.gc.spawnerMain.SpawnParticleEffect("SecurityCamBeam", this.tr.position, this.tr.eulerAngles.z);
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
			if (this.gc.serverPlayer && !spawningDirectlyAfter && !this.gc.levelTransitioning)
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "RemoveParticles");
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
			if (this.agentsInView.Count > 0)
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "RemoveThenSpawnParticles", "Yes");
			}
			else
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "RemoveThenSpawnParticles", "No");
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

	public void RemoveAllParticles()
	{
		base.Networkfunctional = false;
		this.RemoveParticles(false, false);
		for (int i = 0; i < this.beam.Count; i++)
		{
			try
			{
				Transform child = this.beam[i].GetChild(1);
				if (child != null)
				{
					ParticleSystem component = child.GetComponent<ParticleSystem>();
					component.Stop();
					component.gameObject.Recycle();
				}
			}
			catch
			{
			}
		}
	}

	public void RotateCamera()
	{
		Vector3 localEulerAngles = this.tr.localEulerAngles;
		bool flag = false;
		if (flag)
		{
			float num = 0.5f;
			float num2 = this.initialRotation - Mathf.Sin(num * Time.realtimeSinceStartup) * 45f;
			localEulerAngles = new Vector3(0f, 0f, num2);
		}
		else
		{
			if (this.cameraTurningState == 0)
			{
				this.zRot -= 20f * Time.deltaTime;
				if (this.zRot <= this.initialRotation - 45f)
				{
					this.zRot = this.initialRotation - 45f;
					this.gc.audioHandler.Stop(this, "SecurityCamTurn");
					if (this.gc.serverPlayer)
					{
						this.NetworkcameraTurningState = 1;
					}
				}
			}
			else if (this.cameraTurningState == 1)
			{
				if (this.gc.serverPlayer)
				{
					this.pauseTime += Time.deltaTime;
					if (this.pauseTime >= 2f)
					{
						this.pauseTime = 0f;
						if (!this.gc.cinematic)
						{
							this.gc.audioHandler.Play(this, "SecurityCamTurn");
						}
						this.NetworkcameraTurningState = 2;
					}
				}
			}
			else if (this.cameraTurningState == 2)
			{
				this.zRot += 20f * Time.deltaTime;
				if (this.zRot >= this.initialRotation + 45f)
				{
					this.zRot = this.initialRotation + 45f;
					this.gc.audioHandler.Stop(this, "SecurityCamTurn");
					if (this.gc.serverPlayer)
					{
						this.NetworkcameraTurningState = 3;
					}
				}
			}
			else if (this.cameraTurningState == 3 && this.gc.serverPlayer)
			{
				this.pauseTime += Time.deltaTime;
				if (this.pauseTime >= 2f)
				{
					this.pauseTime = 0f;
					if (!this.gc.cinematic)
					{
						this.gc.audioHandler.Play(this, "SecurityCamTurn");
					}
					this.NetworkcameraTurningState = 0;
				}
			}
			localEulerAngles = new Vector3(localEulerAngles.x, localEulerAngles.y, this.zRot);
		}
		this.tr.localEulerAngles = localEulerAngles;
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
		transform.position = this.curPosition;
		Vector2 vector = this.FindStoppingPoint(i);
		if (vector != Vector2.zero)
		{
			transform.localScale = new Vector3(transform.localScale.x, this.stoppingPointDistance / 2f, transform.localScale.z);
			particleSystem.emission.rateOverTime = this.stoppingPointDistance * 50f;
			particleSystem.shape.length = this.stoppingPointDistance - this.blindSpotDistance;
		}
		else
		{
			transform.localScale = new Vector3(transform.localScale.x, 4.5f, transform.localScale.z);
			particleSystem.emission.rateOverTime = 450f;
			particleSystem.shape.length = 9f - this.blindSpotDistance;
		}
		transform2.position = transform.position;
		transform2.Translate(Vector3.forward * this.blindSpotDistance, Space.Self);
	}

	public void ChangeDoorTags()
	{
		bool flag = false;
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			if (this.gc.objectRealList[i].startingChunk == this.startingChunk && this.gc.objectRealList[i].prisonObject > 0 && this.gc.objectRealList[i].prisonObject == this.prisonObject && this.gc.objectRealList[i].objectName == "Door")
			{
				Door door = (Door)this.gc.objectRealList[i];
				if (door.locked)
				{
					if (door.graphUpdateScene.setTag != 4)
					{
						door.graphUpdateScene.setTag = 4;
						door.graphUpdateScene.Apply();
					}
					flag = true;
				}
			}
		}
		if (flag)
		{
			for (int j = 0; j < this.gc.loadLevel.levelSizeAxis * 16; j++)
			{
				for (int k = 0; k < this.gc.loadLevel.levelSizeAxis * 16; k++)
				{
					if (this.gc.tileInfo.tileArray[j, k].prison == this.prisonObject && this.gc.tileInfo.tileArray[j, k].chunkID == this.startingChunk)
					{
						this.gc.tileInfo.tileArray[j, k].prisonOpened = true;
					}
				}
			}
		}
	}

	public override void SimulateRb(bool isSimulated, bool changeStatus)
	{
		if (changeStatus)
		{
			this.simulatedRb = isSimulated;
		}
		if (this.activeObject && !this.destroying && !this.destroyed)
		{
			this.rb.simulated = true;
			this.objectSprite.rb.simulated = true;
		}
		else
		{
			this.rb.simulated = false;
			this.objectSprite.rb.simulated = false;
			this.rb.Sleep();
			this.objectSprite.rb.Sleep();
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		this.MakeNonFunctional(null);
		for (int i = 0; i < this.turrets.Count; i++)
		{
			this.turrets[i].opponent = null;
			this.turrets[i].camerasViewing.Remove(this.UID);
		}
		this.RemoveParticles(true, false);
		if (!this.gc.cinematic)
		{
			this.gc.audioHandler.Play(this, "SecurityCamSpot");
		}
		if (this.gc.serverPlayer)
		{
			if (this.lastHitByAgent != null)
			{
				this.gc.spawnerMain.SpawnNoise(this.lastHitByAgent.tr.position, 4f, this, "Alarm", this.lastHitByAgent);
			}
			else
			{
				this.gc.spawnerMain.SpawnNoise(this.tr.position, 4f, this, "Alarm");
			}
		}
		this.agentsInView.Clear();
		base.DestroyMe(damagerObject);
	}

	public override void ObjectUpdate()
	{
		if (this.functional && !this.destroyed)
		{
			if (this.activeObject)
			{
				if (this.rogueVisionOn && !this.rogueVisionSeen)
				{
					this.RemoveParticles(true, false);
				}
				else
				{
					this.SpawnParticles(false);
					if (this.rotatingCamera)
					{
						this.RotateCamera();
					}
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
	}

	private IEnumerator MyUpdate()
	{
		for (;;)
		{
			if (this.functional && !this.destroyed && this.activeObject)
			{
				this.agentsInView.Clear();
				for (int i = 0; i < this.gc.activeBrainAgentList.Count; i++)
				{
					bool flag = false;
					Agent agent = this.gc.activeBrainAgentList[i];
					if (agent.brain.active && !agent.invisible && !agent.ghost && !agent.objectAgent && !agent.dead && (agent.prisoner <= 0 || agent.ownerID != 0) && !agent.underBox)
					{
						if (this.targets == "NonOwners")
						{
							if ((agent.ownerID != this.owner && agent.ownerID != 99) || (agent.startingChunk != this.startingChunk && (this.startingSector == 0 || agent.startingSector != this.startingSector)))
							{
								flag = true;
							}
						}
						else if (this.targets == "Owners")
						{
							if ((agent.ownerID == this.owner || agent.ownerID == 99) && (agent.startingChunk == this.startingChunk || (this.startingSector != 0 && agent.startingSector == this.startingSector)))
							{
								flag = true;
							}
						}
						else if (this.targets == "Everyone")
						{
							flag = true;
						}
					}
					if (flag && agent.curTileData.chunkID == this.startingChunk && agent.curTileData.floorMaterial != floorMaterialType.None)
					{
						float num = Vector2.Distance(agent.tr.position, this.tr.position);
						if (num > this.blindSpotDistance && num < 9f && this.HasLOSObjectNormal(agent, num) && agent.curOwnerTile == this.owner && !agent.statusEffects.hasTrait("InvisibleToCameras"))
						{
							this.agentsInView.Add(agent);
						}
					}
				}
				if (this.securityType == "Turret")
				{
					for (int j = 0; j < this.turrets.Count; j++)
					{
						if (this.agentsInView.Count > 0)
						{
							if (!this.turrets[j].camerasViewing.Contains(this.UID))
							{
								this.turrets[j].camerasViewing.Add(this.UID);
							}
						}
						else
						{
							this.turrets[j].camerasViewing.Remove(this.UID);
						}
					}
					if (this.agentsInView.Count > 0 && this.countdownToNoise <= 0f)
					{
						for (int k = 0; k < this.agentsInView.Count; k++)
						{
							this.ChangeDoorTags();
							if (!this.gc.cinematic)
							{
								this.gc.audioHandler.Play(this, "SecurityCamSpot");
							}
							this.gc.spawnerMain.SpawnStateIndicator(this, "HighVolume");
							this.gc.spawnerMain.SpawnNoise(this.agentsInView[k].tr.position, 4f, this, "Alarm", this.agentsInView[k]);
							if ((this.targets == "Everyone" || this.targets == "Owners") && (this.agentsInView[k].ownerID == this.owner || this.agentsInView[k].ownerID == 99) && this.agentsInView[k].startingChunk == this.startingChunk)
							{
								this.agentsInView[k].relationships.SetRel(this.objectAgent, "Hateful");
								this.agentsInView[k].relationships.SetRelHate(this.objectAgent, 5);
							}
							this.countdownToNoise = 1f;
						}
					}
					else if (this.agentsInView.Count == 0)
					{
						this.countdownToNoise = 0f;
					}
				}
				else if (this.securityType == "Noise")
				{
					if (this.agentsInView.Count > 0 && this.countdownToNoise <= 0f)
					{
						for (int l = 0; l < this.agentsInView.Count; l++)
						{
							this.ChangeDoorTags();
							if (!this.gc.cinematic)
							{
								this.gc.audioHandler.Play(this, "SecurityCamSpot");
							}
							this.gc.spawnerMain.SpawnStateIndicator(this, "HighVolume");
							this.gc.spawnerMain.SpawnNoise(this.agentsInView[l].tr.position, 4f, this, "Alarm", this.agentsInView[l]);
							if ((this.targets == "Everyone" || this.targets == "Owners") && (this.agentsInView[l].ownerID == this.owner || this.agentsInView[l].ownerID == 99) && this.agentsInView[l].startingChunk == this.startingChunk)
							{
								this.agentsInView[l].relationships.SetRel(this.objectAgent, "Hateful");
								this.agentsInView[l].relationships.SetRelHate(this.objectAgent, 5);
							}
							this.countdownToNoise = 1f;
						}
					}
					else if (this.agentsInView.Count == 0)
					{
						this.countdownToNoise = 0f;
					}
				}
				if (!this.agentsPreviouslyInView && this.agentsInView.Count > 0)
				{
					this.agentsPreviouslyInView = true;
					this.RemoveThenSpawnParticles(string.Empty);
				}
				else if (this.agentsPreviouslyInView && this.agentsInView.Count == 0)
				{
					this.agentsPreviouslyInView = false;
					this.RemoveThenSpawnParticles(string.Empty);
				}
			}
			yield return new WaitForSeconds(0.1f);
		}
		yield break;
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
			base.SetSyncVar<string>(value, ref this.targets, 1048576U);
		}
	}

	public float NetworkinitialRotation
	{
		get
		{
			return this.initialRotation;
		}
		[param: In]
		set
		{
			base.SetSyncVar<float>(value, ref this.initialRotation, 2097152U);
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
			base.SetSyncVar<string>(value, ref this.securityType, 4194304U);
		}
	}

	public int NetworkcameraTurningState
	{
		get
		{
			return this.cameraTurningState;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.cameraTurningState, 8388608U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.targets);
			writer.Write(this.initialRotation);
			writer.Write(this.securityType);
			writer.WritePackedUInt32((uint)this.cameraTurningState);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 1048576U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.targets);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.initialRotation);
		}
		if ((base.syncVarDirtyBits & 4194304U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.securityType);
		}
		if ((base.syncVarDirtyBits & 8388608U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.cameraTurningState);
		}
		if (!flag2)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
		if (initialState)
		{
			this.targets = reader.ReadString();
			this.initialRotation = reader.ReadSingle();
			this.securityType = reader.ReadString();
			this.cameraTurningState = (int)reader.ReadPackedUInt32();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.targets = reader.ReadString();
		}
		if ((num & 2097152) != 0)
		{
			this.initialRotation = reader.ReadSingle();
		}
		if ((num & 4194304) != 0)
		{
			this.securityType = reader.ReadString();
		}
		if ((num & 8388608) != 0)
		{
			this.cameraTurningState = (int)reader.ReadPackedUInt32();
		}
	}
}
