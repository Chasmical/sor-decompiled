using System;
using UnityEngine;
using UnityEngine.Networking;

namespace Smooth
{
	public class SmoothSync : NetworkBehaviour
	{
		public float interpolationBackTime = 0.1f;

		public SmoothSync.ExtrapolationMode extrapolationMode = SmoothSync.ExtrapolationMode.Limited;

		public bool useExtrapolationTimeLimit = true;

		public float extrapolationTimeLimit = 5f;

		public bool useExtrapolationDistanceLimit;

		public float extrapolationDistanceLimit = 20f;

		public float sendPositionThreshold;

		public float sendRotationThreshold;

		public float sendScaleThreshold;

		public float sendVelocityThreshold;

		public float sendAngularVelocityThreshold;

		public float receivedPositionThreshold;

		public float receivedRotationThreshold;

		public float snapPositionThreshold;

		public float snapRotationThreshold;

		public float snapScaleThreshold;

		[Range(0f, 1f)]
		public float positionLerpSpeed = 0.85f;

		[Range(0f, 1f)]
		public float rotationLerpSpeed = 0.85f;

		[Range(0f, 1f)]
		public float scaleLerpSpeed = 0.85f;

		[Range(0f, 5f)]
		public float timeCorrectionSpeed = 0.01f;

		public float snapTimeThreshold = 5f;

		public SyncMode syncPosition;

		public SyncMode syncRotation;

		public SyncMode syncScale;

		public SyncMode syncVelocity;

		public SyncMode syncAngularVelocity;

		public bool isPositionCompressed;

		public bool isRotationCompressed;

		public bool isScaleCompressed;

		public bool isVelocityCompressed;

		public bool isAngularVelocityCompressed;

		public SmoothSync.WhenToUpdateTransform whenToUpdateTransform;

		public float sendRate = 30f;

		public int networkChannel = 1;

		public GameObject childObjectToSync;

		[NonSerialized]
		public bool hasChildObject;

		[NonSerialized]
		public SmoothSync.validateStateDelegate validateStateMethod = new SmoothSync.validateStateDelegate(SmoothSync.validateState);

		private State latestValidatedState;

		[NonSerialized]
		public State[] stateBuffer;

		[NonSerialized]
		public int stateCount;

		[NonSerialized]
		public Rigidbody rb;

		[NonSerialized]
		public bool hasRigidbody;

		[NonSerialized]
		public Rigidbody2D rb2D;

		[NonSerialized]
		public bool hasRigidbody2D;

		private bool skipLerp;

		private bool dontLerp;

		private float firstReceivedMessageZeroTime;

		[NonSerialized]
		public float lastTimeStateWasSent;

		[NonSerialized]
		public Vector3 lastPositionWhenStateWasSent;

		[NonSerialized]
		public Quaternion lastRotationWhenStateWasSent = Quaternion.identity;

		[NonSerialized]
		public Vector3 lastScaleWhenStateWasSent;

		[NonSerialized]
		public Vector3 lastVelocityWhenStateWasSent;

		[NonSerialized]
		public Vector3 lastAngularVelocityWhenStateWasSent;

		[NonSerialized]
		public NetworkIdentity netID;

		[NonSerialized]
		public GameObject realObjectToSync;

		[NonSerialized]
		public int syncIndex;

		[NonSerialized]
		public SmoothSync[] childObjectSmoothSyncs = new SmoothSync[0];

		[NonSerialized]
		public bool forceStateSend;

		[NonSerialized]
		public bool sendTeleportMessage;

		[NonSerialized]
		public bool sendAtPositionalRestMessage;

		[NonSerialized]
		public bool sendAtRotationalRestMessage;

		[NonSerialized]
		public bool sendPosition;

		[NonSerialized]
		public bool sendRotation;

		[NonSerialized]
		public bool sendScale;

		[NonSerialized]
		public bool sendVelocity;

		[NonSerialized]
		public bool sendAngularVelocity;

		private State targetTempState;

		private NetworkState sendingTempState;

		[NonSerialized]
		public Vector3 latestReceivedVelocity;

		[NonSerialized]
		public Vector3 latestReceivedAngularVelocity;

		private float timeSpentExtrapolating;

		private bool extrapolatedLastFrame;

		private Vector3 positionLastFrame;

		private bool changedPositionLastFrame;

		private Quaternion rotationLastFrame;

		private bool changedRotationLastFrame;

		private int atRestThresholdCount = 3;

		private int samePositionCount;

		private int sameRotationCount;

		private SmoothSync.RestState restStatePosition = SmoothSync.RestState.MOVING;

		private SmoothSync.RestState restStateRotation = SmoothSync.RestState.MOVING;

		private bool triedToExtrapolateTooFar;

		private float _ownerTime;

		private float lastTimeOwnerTimeWasSet;

		public static bool validateState(State latestReceivedState, State latestValidatedState)
		{
			return true;
		}

		public void Awake()
		{
			int num = ((int)(this.sendRate * this.interpolationBackTime) + 1) * 2;
			this.stateBuffer = new State[Mathf.Max(num, 30)];
			this.netID = base.GetComponent<NetworkIdentity>();
			this.rb = base.GetComponent<Rigidbody>();
			this.rb2D = base.GetComponent<Rigidbody2D>();
			if (this.rb && this.childObjectToSync == null)
			{
				this.hasRigidbody = true;
			}
			if (this.rb2D && this.childObjectToSync == null)
			{
				this.hasRigidbody2D = true;
				if (this.syncVelocity != SyncMode.NONE)
				{
					this.syncVelocity = SyncMode.XY;
				}
				if (this.syncAngularVelocity != SyncMode.NONE)
				{
					this.syncAngularVelocity = SyncMode.Z;
				}
			}
			if ((!this.rb && !this.rb2D) || this.childObjectToSync)
			{
				this.syncVelocity = SyncMode.NONE;
				this.syncAngularVelocity = SyncMode.NONE;
			}
			if (this.childObjectToSync)
			{
				this.realObjectToSync = this.childObjectToSync;
				this.hasChildObject = true;
				bool flag = false;
				this.childObjectSmoothSyncs = base.GetComponents<SmoothSync>();
				for (int i = 0; i < this.childObjectSmoothSyncs.Length; i++)
				{
					if (!this.childObjectSmoothSyncs[i].childObjectToSync)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					Debug.LogError("You must have one SmoothSync script with unassigned childObjectToSync in order to sync the parent object");
				}
			}
			else
			{
				this.realObjectToSync = base.gameObject;
				int num2 = 0;
				this.childObjectSmoothSyncs = base.GetComponents<SmoothSync>();
				for (int j = 0; j < this.childObjectSmoothSyncs.Length; j++)
				{
					this.childObjectSmoothSyncs[j].syncIndex = num2;
					num2++;
				}
			}
			if (this.extrapolationMode == SmoothSync.ExtrapolationMode.Unlimited)
			{
				this.useExtrapolationDistanceLimit = false;
				this.useExtrapolationTimeLimit = false;
			}
			this.targetTempState = new State();
			this.sendingTempState = new NetworkState();
		}

		private void Update()
		{
			if (!base.hasAuthority && this.whenToUpdateTransform == SmoothSync.WhenToUpdateTransform.Update)
			{
				this.applyInterpolationOrExtrapolation();
			}
		}

		private void FixedUpdate()
		{
			if (!base.hasAuthority && this.whenToUpdateTransform == SmoothSync.WhenToUpdateTransform.FixedUpdate)
			{
				this.applyInterpolationOrExtrapolation();
			}
			this.sendState();
			this.positionLastFrame = this.getPosition();
			this.rotationLastFrame = this.getRotation();
			this.resetFlags();
		}

		public void OnEnable()
		{
			if (base.hasAuthority)
			{
				this.teleport();
			}
		}

		private void sendState()
		{
			if (!base.hasAuthority || (!NetworkServer.active && !ClientScene.ready))
			{
				return;
			}
			if (this.extrapolationMode != SmoothSync.ExtrapolationMode.None)
			{
				if (this.syncPosition != SyncMode.NONE)
				{
					if (this.positionLastFrame == this.getPosition())
					{
						if (this.restStatePosition != SmoothSync.RestState.AT_REST)
						{
							this.samePositionCount++;
						}
						if (this.samePositionCount == this.atRestThresholdCount)
						{
							this.samePositionCount = 0;
							this.restStatePosition = SmoothSync.RestState.AT_REST;
							this.forceStateSendNextFixedUpdate();
						}
					}
					else if (this.restStatePosition == SmoothSync.RestState.AT_REST)
					{
						this.restStatePosition = SmoothSync.RestState.JUST_STARTED_MOVING;
						this.forceStateSendNextFixedUpdate();
					}
					else if (this.restStatePosition == SmoothSync.RestState.JUST_STARTED_MOVING)
					{
						this.restStatePosition = SmoothSync.RestState.MOVING;
					}
					else
					{
						this.samePositionCount = 0;
					}
				}
				if (this.syncRotation != SyncMode.NONE)
				{
					if (this.rotationLastFrame == this.getRotation())
					{
						if (this.restStateRotation != SmoothSync.RestState.AT_REST)
						{
							this.sameRotationCount++;
						}
						if (this.sameRotationCount == this.atRestThresholdCount)
						{
							this.sameRotationCount = 0;
							this.restStateRotation = SmoothSync.RestState.AT_REST;
							this.forceStateSendNextFixedUpdate();
						}
					}
					else if (this.restStateRotation == SmoothSync.RestState.AT_REST)
					{
						this.restStateRotation = SmoothSync.RestState.JUST_STARTED_MOVING;
						this.forceStateSendNextFixedUpdate();
					}
					else if (this.restStateRotation == SmoothSync.RestState.JUST_STARTED_MOVING)
					{
						this.restStateRotation = SmoothSync.RestState.MOVING;
					}
					else
					{
						this.sameRotationCount = 0;
					}
				}
			}
			if (Time.realtimeSinceStartup - this.lastTimeStateWasSent < this.GetNetworkSendInterval() && !this.forceStateSend)
			{
				return;
			}
			this.sendPosition = this.shouldSendPosition();
			this.sendRotation = this.shouldSendRotation();
			this.sendScale = this.shouldSendScale();
			this.sendVelocity = this.shouldSendVelocity();
			this.sendAngularVelocity = this.shouldSendAngularVelocity();
			if (!this.sendPosition && !this.sendRotation && !this.sendScale && !this.sendVelocity && !this.sendAngularVelocity)
			{
				return;
			}
			this.sendingTempState.copyFromSmoothSync(this);
			if (this.extrapolationMode != SmoothSync.ExtrapolationMode.None)
			{
				if (this.restStatePosition == SmoothSync.RestState.AT_REST)
				{
					this.sendAtPositionalRestMessage = true;
				}
				if (this.restStateRotation == SmoothSync.RestState.AT_REST)
				{
					this.sendAtRotationalRestMessage = true;
				}
				if (!this.sendTeleportMessage && (this.restStatePosition == SmoothSync.RestState.JUST_STARTED_MOVING || this.restStateRotation == SmoothSync.RestState.JUST_STARTED_MOVING))
				{
					this.sendingTempState.state.position = this.lastPositionWhenStateWasSent;
					this.sendingTempState.state.rotation = this.lastRotationWhenStateWasSent;
				}
			}
			this.lastTimeStateWasSent = Time.realtimeSinceStartup;
			if (NetworkServer.active)
			{
				this.SendStateToNonOwners(this.sendingTempState);
				if (this.sendPosition)
				{
					this.lastPositionWhenStateWasSent = this.sendingTempState.state.position;
				}
				if (this.sendRotation)
				{
					this.lastRotationWhenStateWasSent = this.sendingTempState.state.rotation;
				}
				if (this.sendScale)
				{
					this.lastScaleWhenStateWasSent = this.sendingTempState.state.scale;
				}
				if (this.sendVelocity)
				{
					this.lastVelocityWhenStateWasSent = this.sendingTempState.state.velocity;
				}
				if (this.sendAngularVelocity)
				{
					this.lastAngularVelocityWhenStateWasSent = this.sendingTempState.state.angularVelocity;
				}
			}
			else if (NetworkManager.singleton)
			{
				NetworkManager.singleton.client.connection.SendByChannel(Smooth.MsgType.SmoothSyncFromOwnerToServer, this.sendingTempState, this.networkChannel);
			}
			else
			{
				NetworkClient.allClients[0].connection.SendByChannel(Smooth.MsgType.SmoothSyncFromOwnerToServer, this.sendingTempState, this.networkChannel);
			}
		}

		private void applyInterpolationOrExtrapolation()
		{
			if (this.stateCount == 0)
			{
				return;
			}
			if (!this.extrapolatedLastFrame)
			{
				this.targetTempState.resetTheVariables();
			}
			this.triedToExtrapolateTooFar = false;
			if (this.dontLerp)
			{
				this.targetTempState.copyFromSmoothSync(this);
				this.extrapolatedLastFrame = false;
			}
			else
			{
				float num = this.approximateNetworkTimeOnOwner - this.interpolationBackTime;
				if (this.stateCount > 1 && this.stateBuffer[0].ownerTimestamp > num)
				{
					this.interpolate(num);
					this.extrapolatedLastFrame = false;
				}
				else if (this.stateBuffer[0].atPositionalRest && this.stateBuffer[0].atRotationalRest)
				{
					this.targetTempState.copyFromState(this.stateBuffer[0]);
					this.extrapolatedLastFrame = false;
				}
				else
				{
					bool flag = this.extrapolate(num);
					this.extrapolatedLastFrame = true;
					this.triedToExtrapolateTooFar = !flag;
				}
			}
			float num2 = this.positionLerpSpeed;
			float num3 = this.rotationLerpSpeed;
			float num4 = this.scaleLerpSpeed;
			if (this.skipLerp)
			{
				num2 = 1f;
				num3 = 1f;
				num4 = 1f;
				this.skipLerp = false;
				this.dontLerp = false;
			}
			else if (this.dontLerp)
			{
				num2 = 1f;
				num3 = 1f;
				num4 = 1f;
				this.dontLerp = false;
			}
			if (!this.triedToExtrapolateTooFar)
			{
				bool flag2 = false;
				float num5 = 0f;
				if (this.getPosition() != this.targetTempState.position && (this.snapPositionThreshold != 0f || this.receivedPositionThreshold != 0f))
				{
					num5 = Vector3.Distance(this.getPosition(), this.targetTempState.position);
				}
				if (this.receivedPositionThreshold != 0f)
				{
					if (num5 > this.receivedPositionThreshold)
					{
						flag2 = true;
					}
				}
				else
				{
					flag2 = true;
				}
				bool flag3 = false;
				float num6 = 0f;
				if (this.getRotation() != this.targetTempState.rotation && (this.snapRotationThreshold != 0f || this.receivedRotationThreshold != 0f))
				{
					num6 = Quaternion.Angle(this.getRotation(), this.targetTempState.rotation);
				}
				if (this.receivedRotationThreshold != 0f)
				{
					if (num6 > this.receivedRotationThreshold)
					{
						flag3 = true;
					}
				}
				else
				{
					flag3 = true;
				}
				bool flag4 = false;
				float num7 = 0f;
				if (this.getScale() != this.targetTempState.scale)
				{
					flag4 = true;
					if (this.snapScaleThreshold != 0f)
					{
						num7 = Vector3.Distance(this.getScale(), this.targetTempState.scale);
					}
				}
				if (this.hasRigidbody && !this.rb.isKinematic)
				{
					this.rb.velocity = Vector3.zero;
					this.rb.angularVelocity = Vector3.zero;
				}
				else if (this.hasRigidbody2D && !this.rb2D.isKinematic)
				{
					this.rb2D.velocity = Vector2.zero;
					this.rb2D.angularVelocity = 0f;
				}
				if (this.syncPosition != SyncMode.NONE && flag2)
				{
					bool flag5 = false;
					if (num5 > this.snapPositionThreshold)
					{
						num2 = 1f;
						flag5 = true;
					}
					Vector3 position = this.getPosition();
					if (this.isSyncingXPosition)
					{
						position.x = this.targetTempState.position.x;
					}
					if (this.isSyncingYPosition)
					{
						position.y = this.targetTempState.position.y;
					}
					if (this.isSyncingZPosition)
					{
						position.z = this.targetTempState.position.z;
					}
					this.setPosition(Vector3.Lerp(this.getPosition(), position, num2), flag5);
				}
				if (this.syncRotation != SyncMode.NONE && flag3)
				{
					bool flag6 = false;
					if (num6 > this.snapRotationThreshold)
					{
						num3 = 1f;
						flag6 = true;
					}
					Vector3 eulerAngles = this.getRotation().eulerAngles;
					if (this.isSyncingXRotation)
					{
						eulerAngles.x = this.targetTempState.rotation.eulerAngles.x;
					}
					if (this.isSyncingYRotation)
					{
						eulerAngles.y = this.targetTempState.rotation.eulerAngles.y;
					}
					if (this.isSyncingZRotation)
					{
						eulerAngles.z = this.targetTempState.rotation.eulerAngles.z;
					}
					Quaternion quaternion = Quaternion.Euler(eulerAngles);
					this.setRotation(Quaternion.Lerp(this.getRotation(), quaternion, num3), flag6);
				}
				if (this.syncScale != SyncMode.NONE && flag4)
				{
					bool flag7 = false;
					if (num7 > this.snapScaleThreshold)
					{
						num4 = 1f;
						flag7 = true;
					}
					Vector3 scale = this.getScale();
					if (this.isSyncingXScale)
					{
						scale.x = this.targetTempState.scale.x;
					}
					if (this.isSyncingYScale)
					{
						scale.y = this.targetTempState.scale.y;
					}
					if (this.isSyncingZScale)
					{
						scale.z = this.targetTempState.scale.z;
					}
					this.setScale(Vector3.Lerp(this.getScale(), scale, num4), flag7);
				}
			}
			else if (this.triedToExtrapolateTooFar)
			{
				if (this.hasRigidbody)
				{
					this.rb.velocity = Vector3.zero;
					this.rb.angularVelocity = Vector3.zero;
				}
				if (this.hasRigidbody2D)
				{
					this.rb2D.velocity = Vector2.zero;
					this.rb2D.angularVelocity = 0f;
				}
			}
		}

		private void interpolate(float interpolationTime)
		{
			int i;
			for (i = 0; i < this.stateCount; i++)
			{
				if (this.stateBuffer[i].ownerTimestamp <= interpolationTime)
				{
					break;
				}
			}
			if (i == this.stateCount)
			{
				i--;
			}
			State state = this.stateBuffer[Mathf.Max(i - 1, 0)];
			State state2 = this.stateBuffer[i];
			if (state2.ownerTimestamp > interpolationTime && state2.teleport && this.stateCount == 2)
			{
				this.targetTempState.copyFromState(this.stateBuffer[1]);
				this.stopLerping();
				return;
			}
			float num = (interpolationTime - state2.ownerTimestamp) / (state.ownerTimestamp - state2.ownerTimestamp);
			if (state.teleport)
			{
				num = 1f;
				this.stopLerping();
			}
			this.targetTempState = State.Lerp(this.targetTempState, state2, state, num);
		}

		private bool extrapolate(float interpolationTime)
		{
			if (!this.extrapolatedLastFrame || this.targetTempState.ownerTimestamp < this.stateBuffer[0].ownerTimestamp)
			{
				this.targetTempState.copyFromState(this.stateBuffer[0]);
				this.timeSpentExtrapolating = 0f;
			}
			if (this.extrapolationMode != SmoothSync.ExtrapolationMode.None && this.stateCount >= 2)
			{
				if (this.syncVelocity == SyncMode.NONE && !this.stateBuffer[0].atPositionalRest)
				{
					this.targetTempState.velocity = (this.stateBuffer[0].position - this.stateBuffer[1].position) / (this.stateBuffer[0].ownerTimestamp - this.stateBuffer[1].ownerTimestamp);
				}
				if (this.syncAngularVelocity == SyncMode.NONE && !this.stateBuffer[0].atRotationalRest)
				{
					Quaternion quaternion = this.stateBuffer[0].rotation * Quaternion.Inverse(this.stateBuffer[1].rotation);
					Vector3 vector = new Vector3(Mathf.DeltaAngle(0f, quaternion.eulerAngles.x), Mathf.DeltaAngle(0f, quaternion.eulerAngles.y), Mathf.DeltaAngle(0f, quaternion.eulerAngles.z));
					Vector3 vector2 = vector / (this.stateBuffer[0].ownerTimestamp - this.stateBuffer[1].ownerTimestamp);
					this.targetTempState.angularVelocity = vector2;
				}
			}
			if (this.extrapolationMode == SmoothSync.ExtrapolationMode.None)
			{
				return false;
			}
			if (this.useExtrapolationTimeLimit && this.timeSpentExtrapolating > this.extrapolationTimeLimit)
			{
				return false;
			}
			bool flag = Mathf.Abs(this.targetTempState.velocity.x) >= 0.01f || Mathf.Abs(this.targetTempState.velocity.y) >= 0.01f || Mathf.Abs(this.targetTempState.velocity.z) >= 0.01f;
			bool flag2 = Mathf.Abs(this.targetTempState.angularVelocity.x) >= 0.01f || Mathf.Abs(this.targetTempState.angularVelocity.y) >= 0.01f || Mathf.Abs(this.targetTempState.angularVelocity.z) >= 0.01f;
			if (!flag && !flag2)
			{
				return false;
			}
			float num;
			if (this.timeSpentExtrapolating == 0f)
			{
				num = interpolationTime - this.targetTempState.ownerTimestamp;
			}
			else
			{
				num = Time.deltaTime;
			}
			this.timeSpentExtrapolating += num;
			if (flag)
			{
				this.targetTempState.position += this.targetTempState.velocity * num;
				if (Mathf.Abs(this.targetTempState.velocity.y) >= 0.01f)
				{
					if (this.hasRigidbody && this.rb.useGravity)
					{
						this.targetTempState.velocity += Physics.gravity * num;
					}
					else if (this.hasRigidbody2D)
					{
						this.targetTempState.velocity += Physics.gravity * this.rb2D.gravityScale * num;
					}
				}
				if (this.hasRigidbody)
				{
					this.targetTempState.velocity -= this.targetTempState.velocity * num * this.rb.drag;
				}
				else if (this.hasRigidbody2D)
				{
					this.targetTempState.velocity -= this.targetTempState.velocity * num * this.rb2D.drag;
				}
			}
			if (flag2)
			{
				float num2 = num * this.targetTempState.angularVelocity.magnitude;
				Quaternion quaternion2 = Quaternion.AngleAxis(num2, this.targetTempState.angularVelocity);
				this.targetTempState.rotation = quaternion2 * this.targetTempState.rotation;
				float num3 = 0f;
				if (this.hasRigidbody)
				{
					num3 = this.rb.angularDrag;
				}
				if (this.hasRigidbody2D)
				{
					num3 = this.rb2D.angularDrag;
				}
				if ((this.hasRigidbody || this.hasRigidbody2D) && num3 > 0f)
				{
					this.targetTempState.angularVelocity -= this.targetTempState.angularVelocity * num * num3;
				}
			}
			return !this.useExtrapolationDistanceLimit || Vector3.Distance(this.stateBuffer[0].position, this.targetTempState.position) < this.extrapolationDistanceLimit;
		}

		public Vector3 getPosition()
		{
			if (this.hasChildObject)
			{
				return this.realObjectToSync.transform.localPosition;
			}
			return this.realObjectToSync.transform.position;
		}

		public Quaternion getRotation()
		{
			if (this.hasChildObject)
			{
				return this.realObjectToSync.transform.localRotation;
			}
			return this.realObjectToSync.transform.rotation;
		}

		public Vector3 getScale()
		{
			return this.realObjectToSync.transform.localScale;
		}

		public void setPosition(Vector3 position, bool isTeleporting)
		{
			if (this.hasChildObject)
			{
				this.realObjectToSync.transform.localPosition = position;
			}
			else
			{
				if (this.hasRigidbody && !isTeleporting && this.whenToUpdateTransform == SmoothSync.WhenToUpdateTransform.FixedUpdate)
				{
					this.rb.MovePosition(position);
				}
				if (this.hasRigidbody2D && !isTeleporting && this.whenToUpdateTransform == SmoothSync.WhenToUpdateTransform.FixedUpdate)
				{
					this.rb2D.MovePosition(position);
				}
				else
				{
					this.realObjectToSync.transform.position = position;
				}
			}
		}

		public void setRotation(Quaternion rotation, bool isTeleporting)
		{
			if (this.hasChildObject)
			{
				this.realObjectToSync.transform.localRotation = rotation;
			}
			else
			{
				if (this.hasRigidbody && !isTeleporting && this.whenToUpdateTransform == SmoothSync.WhenToUpdateTransform.FixedUpdate)
				{
					this.rb.MoveRotation(rotation);
				}
				if (this.hasRigidbody2D && !isTeleporting && this.whenToUpdateTransform == SmoothSync.WhenToUpdateTransform.FixedUpdate)
				{
					this.rb2D.MoveRotation(rotation.eulerAngles.z);
				}
				else
				{
					this.realObjectToSync.transform.rotation = rotation;
				}
			}
		}

		public void setScale(Vector3 scale, bool isTeleporting)
		{
			this.realObjectToSync.transform.localScale = scale;
		}

		private void resetFlags()
		{
			this.forceStateSend = false;
			this.sendTeleportMessage = false;
			this.sendAtPositionalRestMessage = false;
			this.sendAtRotationalRestMessage = false;
		}

		public void addState(State state)
		{
			if (this.stateCount > 1 && state.ownerTimestamp < this.stateBuffer[0].ownerTimestamp)
			{
				Debug.LogWarning("Received state out of order for: " + this.realObjectToSync.name);
				return;
			}
			for (int i = this.stateBuffer.Length - 1; i >= 1; i--)
			{
				this.stateBuffer[i] = this.stateBuffer[i - 1];
			}
			this.stateBuffer[0] = state;
			this.stateCount = Mathf.Min(this.stateCount + 1, this.stateBuffer.Length);
		}

		public void stopLerping()
		{
			this.dontLerp = true;
		}

		public void restartLerping()
		{
			if (!this.dontLerp)
			{
				return;
			}
			this.skipLerp = true;
		}

		public void clearBuffer()
		{
			this.stateCount = 0;
			this.firstReceivedMessageZeroTime = 0f;
			this.restStatePosition = SmoothSync.RestState.MOVING;
			this.restStateRotation = SmoothSync.RestState.MOVING;
		}

		public void teleport()
		{
			if (!base.hasAuthority)
			{
				Debug.LogWarning("Trying to teleport from an unowned object. You can only teleport from an owned object. Look up Unity networking object ownership.");
				return;
			}
			this.sendTeleportMessage = true;
			this.forceStateSendNextFixedUpdate();
		}

		public void forceStateSendNextFixedUpdate()
		{
			this.forceStateSend = true;
		}

		public override void OnStartServer()
		{
			if (base.GetComponent<NetworkIdentity>().localPlayerAuthority)
			{
				if (!NetworkServer.handlers.ContainsKey(Smooth.MsgType.SmoothSyncFromOwnerToServer))
				{
					NetworkServer.RegisterHandler(Smooth.MsgType.SmoothSyncFromOwnerToServer, new NetworkMessageDelegate(SmoothSync.HandleSyncFromOwnerToServer));
				}
				if (NetworkClient.allClients.Count != 0)
				{
					if (NetworkManager.singleton)
					{
						if (!NetworkManager.singleton.client.handlers.ContainsKey(Smooth.MsgType.SmoothSyncFromServerToNonOwners))
						{
							NetworkManager.singleton.client.RegisterHandler(Smooth.MsgType.SmoothSyncFromServerToNonOwners, new NetworkMessageDelegate(SmoothSync.HandleSyncFromServerToNonOwners));
						}
					}
					else if (!NetworkClient.allClients[0].handlers.ContainsKey(Smooth.MsgType.SmoothSyncFromServerToNonOwners))
					{
						NetworkClient.allClients[0].RegisterHandler(Smooth.MsgType.SmoothSyncFromServerToNonOwners, new NetworkMessageDelegate(SmoothSync.HandleSyncFromServerToNonOwners));
					}
				}
			}
		}

		public override void OnStartClient()
		{
			if (!NetworkServer.active)
			{
				if (NetworkManager.singleton)
				{
					if (!NetworkManager.singleton.client.handlers.ContainsKey(Smooth.MsgType.SmoothSyncFromServerToNonOwners))
					{
						NetworkManager.singleton.client.RegisterHandler(Smooth.MsgType.SmoothSyncFromServerToNonOwners, new NetworkMessageDelegate(SmoothSync.HandleSyncFromServerToNonOwners));
					}
				}
				else if (!NetworkClient.allClients[0].handlers.ContainsKey(Smooth.MsgType.SmoothSyncFromServerToNonOwners))
				{
					NetworkClient.allClients[0].RegisterHandler(Smooth.MsgType.SmoothSyncFromServerToNonOwners, new NetworkMessageDelegate(SmoothSync.HandleSyncFromServerToNonOwners));
				}
			}
		}

		public bool shouldSendPosition()
		{
			return this.syncPosition != SyncMode.NONE && (this.forceStateSend || (this.getPosition() != this.lastPositionWhenStateWasSent && (this.sendPositionThreshold == 0f || Vector3.Distance(this.lastPositionWhenStateWasSent, this.getPosition()) > this.sendPositionThreshold)));
		}

		public bool shouldSendRotation()
		{
			return this.syncRotation != SyncMode.NONE && (this.forceStateSend || (this.getRotation() != this.lastRotationWhenStateWasSent && (this.sendRotationThreshold == 0f || Quaternion.Angle(this.lastRotationWhenStateWasSent, this.getRotation()) > this.sendRotationThreshold)));
		}

		public bool shouldSendScale()
		{
			return this.syncScale != SyncMode.NONE && (this.forceStateSend || (this.getScale() != this.lastScaleWhenStateWasSent && (this.sendScaleThreshold == 0f || Vector3.Distance(this.lastScaleWhenStateWasSent, this.getScale()) > this.sendScaleThreshold)));
		}

		public bool shouldSendVelocity()
		{
			if (this.hasRigidbody)
			{
				return this.syncVelocity != SyncMode.NONE && (this.forceStateSend || (this.rb.velocity != this.lastVelocityWhenStateWasSent && (this.sendVelocityThreshold == 0f || Vector3.Distance(this.lastVelocityWhenStateWasSent, this.rb.velocity) > this.sendVelocityThreshold)));
			}
			return this.hasRigidbody2D && (this.syncVelocity != SyncMode.NONE && (this.forceStateSend || ((this.rb2D.velocity.x != this.lastVelocityWhenStateWasSent.x || this.rb2D.velocity.y != this.lastVelocityWhenStateWasSent.y) && (this.sendVelocityThreshold == 0f || Vector2.Distance(this.lastVelocityWhenStateWasSent, this.rb2D.velocity) > this.sendVelocityThreshold))));
		}

		public bool shouldSendAngularVelocity()
		{
			if (this.hasRigidbody)
			{
				return this.syncAngularVelocity != SyncMode.NONE && (this.forceStateSend || (this.rb.angularVelocity != this.lastAngularVelocityWhenStateWasSent && (this.sendAngularVelocityThreshold == 0f || Vector3.Distance(this.lastAngularVelocityWhenStateWasSent, this.rb.angularVelocity * 57.29578f) > this.sendAngularVelocityThreshold)));
			}
			return this.hasRigidbody2D && (this.syncAngularVelocity != SyncMode.NONE && (this.forceStateSend || (this.rb2D.angularVelocity != this.lastAngularVelocityWhenStateWasSent.z && (this.sendAngularVelocityThreshold == 0f || Mathf.Abs(this.lastAngularVelocityWhenStateWasSent.z - this.rb2D.angularVelocity) > this.sendAngularVelocityThreshold))));
		}

		public bool isSyncingXPosition
		{
			get
			{
				return this.syncPosition == SyncMode.XYZ || this.syncPosition == SyncMode.XY || this.syncPosition == SyncMode.XZ || this.syncPosition == SyncMode.X;
			}
		}

		public bool isSyncingYPosition
		{
			get
			{
				return this.syncPosition == SyncMode.XYZ || this.syncPosition == SyncMode.XY || this.syncPosition == SyncMode.YZ || this.syncPosition == SyncMode.Y;
			}
		}

		public bool isSyncingZPosition
		{
			get
			{
				return this.syncPosition == SyncMode.XYZ || this.syncPosition == SyncMode.XZ || this.syncPosition == SyncMode.YZ || this.syncPosition == SyncMode.Z;
			}
		}

		public bool isSyncingXRotation
		{
			get
			{
				return this.syncRotation == SyncMode.XYZ || this.syncRotation == SyncMode.XY || this.syncRotation == SyncMode.XZ || this.syncRotation == SyncMode.X;
			}
		}

		public bool isSyncingYRotation
		{
			get
			{
				return this.syncRotation == SyncMode.XYZ || this.syncRotation == SyncMode.XY || this.syncRotation == SyncMode.YZ || this.syncRotation == SyncMode.Y;
			}
		}

		public bool isSyncingZRotation
		{
			get
			{
				return this.syncRotation == SyncMode.XYZ || this.syncRotation == SyncMode.XZ || this.syncRotation == SyncMode.YZ || this.syncRotation == SyncMode.Z;
			}
		}

		public bool isSyncingXScale
		{
			get
			{
				return this.syncScale == SyncMode.XYZ || this.syncScale == SyncMode.XY || this.syncScale == SyncMode.XZ || this.syncScale == SyncMode.X;
			}
		}

		public bool isSyncingYScale
		{
			get
			{
				return this.syncScale == SyncMode.XYZ || this.syncScale == SyncMode.XY || this.syncScale == SyncMode.YZ || this.syncScale == SyncMode.Y;
			}
		}

		public bool isSyncingZScale
		{
			get
			{
				return this.syncScale == SyncMode.XYZ || this.syncScale == SyncMode.XZ || this.syncScale == SyncMode.YZ || this.syncScale == SyncMode.Z;
			}
		}

		public bool isSyncingXVelocity
		{
			get
			{
				return this.syncVelocity == SyncMode.XYZ || this.syncVelocity == SyncMode.XY || this.syncVelocity == SyncMode.XZ || this.syncVelocity == SyncMode.X;
			}
		}

		public bool isSyncingYVelocity
		{
			get
			{
				return this.syncVelocity == SyncMode.XYZ || this.syncVelocity == SyncMode.XY || this.syncVelocity == SyncMode.YZ || this.syncVelocity == SyncMode.Y;
			}
		}

		public bool isSyncingZVelocity
		{
			get
			{
				return this.syncVelocity == SyncMode.XYZ || this.syncVelocity == SyncMode.XZ || this.syncVelocity == SyncMode.YZ || this.syncVelocity == SyncMode.Z;
			}
		}

		public bool isSyncingXAngularVelocity
		{
			get
			{
				return this.syncAngularVelocity == SyncMode.XYZ || this.syncAngularVelocity == SyncMode.XY || this.syncAngularVelocity == SyncMode.XZ || this.syncAngularVelocity == SyncMode.X;
			}
		}

		public bool isSyncingYAngularVelocity
		{
			get
			{
				return this.syncAngularVelocity == SyncMode.XYZ || this.syncAngularVelocity == SyncMode.XY || this.syncAngularVelocity == SyncMode.YZ || this.syncAngularVelocity == SyncMode.Y;
			}
		}

		public bool isSyncingZAngularVelocity
		{
			get
			{
				return this.syncAngularVelocity == SyncMode.XYZ || this.syncAngularVelocity == SyncMode.XZ || this.syncAngularVelocity == SyncMode.YZ || this.syncAngularVelocity == SyncMode.Z;
			}
		}

		[Server]
		private void SendStateToNonOwners(MessageBase state)
		{
			if (!NetworkServer.active)
			{
				Debug.LogWarning("[Server] function 'System.Void Smooth.SmoothSync::SendStateToNonOwners(UnityEngine.Networking.MessageBase)' called on client");
				return;
			}
			for (int i = 0; i < NetworkServer.connections.Count; i++)
			{
				NetworkConnection networkConnection = NetworkServer.connections[i];
				if (networkConnection != null && networkConnection != this.netID.clientAuthorityOwner && networkConnection.hostId != -1 && networkConnection.isReady)
				{
					if (this.isObservedByConnection(networkConnection))
					{
						networkConnection.SendByChannel(Smooth.MsgType.SmoothSyncFromServerToNonOwners, state, this.networkChannel);
					}
				}
			}
		}

		private bool isObservedByConnection(NetworkConnection conn)
		{
			for (int i = 0; i < this.netID.observers.Count; i++)
			{
				if (this.netID.observers[i] == conn)
				{
					return true;
				}
			}
			return false;
		}

		private static void HandleSyncFromServerToNonOwners(NetworkMessage msg)
		{
			NetworkState networkState = msg.ReadMessage<NetworkState>();
			if (networkState != null && networkState.smoothSync != null && !networkState.smoothSync.hasAuthority)
			{
				networkState.smoothSync.adjustOwnerTime(networkState.state.ownerTimestamp);
				networkState.smoothSync.restartLerping();
				networkState.smoothSync.addState(networkState.state);
			}
		}

		private static void HandleSyncFromOwnerToServer(NetworkMessage msg)
		{
			NetworkState networkState = msg.ReadMessage<NetworkState>();
			if (networkState.smoothSync.netID.clientAuthorityOwner != msg.conn)
			{
				return;
			}
			if (networkState.smoothSync.latestValidatedState == null || networkState.smoothSync.validateStateMethod(networkState.state, networkState.smoothSync.latestValidatedState))
			{
				networkState.smoothSync.latestValidatedState = networkState.state;
				networkState.smoothSync.latestValidatedState.receivedOnServerTimestamp = Time.realtimeSinceStartup;
				networkState.smoothSync.adjustOwnerTime(networkState.state.ownerTimestamp);
				networkState.smoothSync.SendStateToNonOwners(networkState);
				networkState.smoothSync.restartLerping();
				networkState.smoothSync.addState(networkState.state);
			}
		}

		public override float GetNetworkSendInterval()
		{
			return 1f / this.sendRate;
		}

		public override int GetNetworkChannel()
		{
			return this.networkChannel;
		}

		public float approximateNetworkTimeOnOwner
		{
			get
			{
				return this._ownerTime + (Time.realtimeSinceStartup - this.lastTimeOwnerTimeWasSet);
			}
			set
			{
				this._ownerTime = value;
				this.lastTimeOwnerTimeWasSet = Time.realtimeSinceStartup;
			}
		}

		private void adjustOwnerTime(float ownerTimestamp)
		{
			if (this.firstReceivedMessageZeroTime == 0f)
			{
				this.firstReceivedMessageZeroTime = Time.realtimeSinceStartup;
			}
			float num = Mathf.Abs(this.approximateNetworkTimeOnOwner - ownerTimestamp);
			if (Time.realtimeSinceStartup - this.firstReceivedMessageZeroTime < 1f || num < this.timeCorrectionSpeed || num > this.snapTimeThreshold)
			{
				this.approximateNetworkTimeOnOwner = ownerTimestamp;
			}
			else if (this.approximateNetworkTimeOnOwner < ownerTimestamp)
			{
				this.approximateNetworkTimeOnOwner += this.timeCorrectionSpeed;
			}
			else
			{
				this.approximateNetworkTimeOnOwner -= this.timeCorrectionSpeed;
			}
		}

		private void UNetVersion()
		{
		}

		public override bool OnSerialize(NetworkWriter writer, bool forceAll)
		{
			bool flag;
			return flag;
		}

		public override void OnDeserialize(NetworkReader reader, bool initialState)
		{
		}

		public enum ExtrapolationMode
		{
			None,
			Limited,
			Unlimited
		}

		public enum WhenToUpdateTransform
		{
			Update,
			FixedUpdate
		}

		public delegate bool validateStateDelegate(State receivedState, State latestVerifiedState);

		private enum RestState
		{
			AT_REST,
			JUST_STARTED_MOVING,
			MOVING
		}
	}
}
