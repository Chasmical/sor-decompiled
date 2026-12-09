using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class Danger : MonoBehaviour
{
	public PlayfieldObject playfieldObject;

	public string dangerType;

	public dangerStatus dangerTypeCode;

	public string dangerSize;

	public dangerSizeType dangerSizeCode;

	public bool noFlee;

	public bool avoidInCombat;

	public int dangerHate;

	public int prison;

	public int startingChunk;

	public float timer = -1f;

	public bool fakeActive;

	public bool destroying;

	public bool destroyingLate;

	public bool usingBox;

	public bool usingCircle;

	public List<GameObject> objectList = new List<GameObject>();

	public GameController gc;

	public Transform tr;

	public GameObject go;

	public ObjectReal objectReal;

	public Agent agent;

	public Item item;

	public Vector2 curPosition;

	public List<Agent> dangerTargets = new List<Agent>();

	public List<GameObject> colliderList = new List<GameObject>();

	public Collider2D dangerCollider;

	private GraphUpdateScene graphUpdateScene;

	public float dangerRadius;

	public float dangerHalfWidth;

	public float dangerHalfHeight;

	private bool awoken;

	private bool doTempAwake;

	private void Awake()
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
		this.awoken = true;
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.go = base.gameObject;
		this.dangerCollider = base.GetComponent<Collider2D>();
		this.graphUpdateScene = base.GetComponent<GraphUpdateScene>();
		if (this.gc.activePooling)
		{
			this.dangerCollider.enabled = false;
		}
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
		if (this.dangerSize != "HoleSize")
		{
			this.go.SetActive(false);
			this.doTempAwake = false;
		}
		yield break;
	}

	public void DoEnable()
	{
		if (this.doTempAwake)
		{
			return;
		}
		if (!this.gc.activePooling)
		{
			this.gc.dangerList.Add(this);
		}
		if (this.dangerCollider != null)
		{
			this.dangerCollider.enabled = true;
		}
		this.dangerType = "";
		this.dangerTypeCode = dangerStatus.None;
		this.dangerSize = "";
		this.dangerSizeCode = dangerSizeType.None;
		this.noFlee = false;
		this.avoidInCombat = true;
		this.dangerHate = 0;
		this.prison = 0;
		this.startingChunk = 0;
		this.timer = -1f;
		this.objectList.Clear();
		this.playfieldObject = null;
		this.objectReal = null;
		this.agent = null;
		this.item = null;
		this.dangerTargets.Clear();
		this.colliderList.Clear();
		this.destroying = false;
		this.destroyingLate = false;
		this.dangerRadius = 0f;
	}

	private void OnDisable()
	{
	}

	public void FakeSetActive()
	{
		this.fakeActive = true;
		this.gc.dangerList.Add(this);
		if (this.dangerCollider != null)
		{
			this.dangerCollider.enabled = true;
		}
		this.DoEnable();
	}

	public void FakeSetInactive()
	{
		this.fakeActive = false;
		this.destroying = true;
		this.OnDisable();
	}

	private void Start()
	{
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		this.EnterRange(other);
	}

	public void EnterRange(Collider2D objectCollider)
	{
		if (objectCollider.CompareTag("AgentSprite"))
		{
			GameObject gameObject = objectCollider.GetComponent<AgentColliderBox>().objectSprite.go;
			Agent agent = gameObject.GetComponent<ObjectSprite>().agent;
			if (this.gc.multiplayerMode && !this.gc.serverPlayer)
			{
				return;
			}
			if (!agent.dangers.Contains(this))
			{
				agent.dangers.Add(this);
				this.colliderList.Add(gameObject);
				DangerRel dangerRel = new DangerRel();
				dangerRel.myDanger = this;
				agent.dangerRels.Add(dangerRel);
				if ((this.dangerType == "Major" || this.dangerType == "Hole") && !agent.dangersAvoid.Contains(this))
				{
					agent.dangersAvoid.Add(this);
				}
				if ((this.dangerType == "Major" || this.dangerType == "Hole") && !this.objectList.Contains(gameObject))
				{
					this.objectList.Add(gameObject);
				}
				if (this.dangerType == "FireSpewer")
				{
					agent.SetTempRun(true, 0f);
				}
				if (this.dangerType == "SawBlade")
				{
					agent.SetTempRun(true, 1.2f);
					return;
				}
			}
		}
		else if (objectCollider.CompareTag("ObjectReal"))
		{
			GameObject gameObject2 = objectCollider.gameObject;
			if (this.gc.multiplayerMode && !this.gc.serverPlayer)
			{
				return;
			}
			if (this.playfieldObject != null && this.playfieldObject.rb != null && !this.objectList.Contains(gameObject2) && this.playfieldObject.rb.velocity.magnitude <= 10f)
			{
				this.objectList.Add(gameObject2);
				this.colliderList.Add(objectCollider.gameObject);
				if (this.agent != null && this.dangerType == "Major")
				{
					this.gc.OwnCheck(this.agent, gameObject2, "Normal", 0);
				}
			}
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (other.CompareTag("AgentSprite"))
		{
			GameObject gameObject = other.GetComponent<AgentColliderBox>().objectSprite.go;
			Agent agent = gameObject.GetComponent<ObjectSprite>().agent;
			if (agent.dangers.Contains(this))
			{
				agent.dangers.Remove(this);
			}
			if (agent.dangersAvoid.Contains(this))
			{
				agent.dangersAvoid.Remove(this);
			}
			this.colliderList.Remove(gameObject);
			if (this.dangerType == "FireSpewer")
			{
				agent.SetTempDontMove(false);
				agent.SetTempRun(false, 0f);
			}
			if (this.dangerType == "SawBlade")
			{
				agent.SetTempDontMove(false);
				return;
			}
		}
		else if (other.CompareTag("ObjectReal"))
		{
			this.colliderList.Remove(other.gameObject);
		}
	}

	public void EnterRangeAgent(Agent otherAgent)
	{
		if (!otherAgent.dangers.Contains(this))
		{
			otherAgent.dangers.Add(this);
			DangerRel dangerRel = new DangerRel();
			dangerRel.myDanger = this;
			otherAgent.dangerRels.Add(dangerRel);
		}
	}

	public void ExitRangeAgent(Agent otherAgent)
	{
		if (otherAgent.dangers.Contains(this))
		{
			otherAgent.dangers.Remove(this);
		}
	}

	public void DestroyLate()
	{
		this.tr.SetParent(this.gc.dangersNest.transform);
		if (this.go.activeSelf)
		{
			base.StartCoroutine(this.DestroyLate2());
		}
	}

	private IEnumerator DestroyLate2()
	{
		if (!this.destroyingLate)
		{
			this.destroyingLate = true;
			yield return new WaitForSeconds(0.1f);
			if (this.dangerCollider != null)
			{
				this.graphUpdateScene.penaltyDelta = 0;
				this.graphUpdateScene.Apply();
			}
			this.gc.tileInfo.RefreshPenalties(this.tr.position);
			this.DestroyMe(false);
		}
		yield break;
	}

	public void DestroyMe(bool noRecycle)
	{
		this.gc.dangerList.Remove(this);
		this.gc.dangerListNoCollider.Remove(this);
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.dangers.Contains(this))
			{
				agent.dangers.Remove(this);
			}
			if (agent.dangersAvoid.Contains(this))
			{
				agent.dangersAvoid.Remove(this);
			}
			foreach (DangerRel dangerRel in agent.dangerRels)
			{
				if (dangerRel.myDanger == this)
				{
					agent.dangerRels.Remove(dangerRel);
					break;
				}
			}
		}
		for (int j = 0; j < this.colliderList.Count; j++)
		{
			try
			{
				Agent agent2 = this.colliderList[j].GetComponent<ObjectSprite>().agent;
				if (agent2 != null)
				{
					agent2.SetTempDontMove(false);
				}
			}
			catch
			{
			}
		}
		if (this.playfieldObject != null && this.playfieldObject.danger == this)
		{
			this.playfieldObject.danger = null;
			this.playfieldObject.hasDanger = false;
		}
		if (this.gc.activePooling)
		{
			this.dangerCollider.enabled = false;
		}
		if ((!noRecycle && !this.destroying) || this.gc.levelTransitioning)
		{
			this.go.Recycle();
		}
	}

	public void UpdateDanger()
	{
		if (this.timer > 0f)
		{
			this.timer -= Time.deltaTime;
			if (this.timer <= 0f)
			{
				this.DestroyMe(false);
			}
		}
	}
}
