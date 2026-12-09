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

	public List<GameObject> objectList = new List<GameObject>();

	public GameController gc;

	public Transform tr;

	public GameObject go;

	public ObjectReal objectReal;

	public Agent agent;

	public Item item;

	public List<Agent> dangerTargets = new List<Agent>();

	public List<Collider2D> colliderList = new List<Collider2D>();

	public Collider2D myCollider;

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
		this.myCollider = base.GetComponent<Collider2D>();
		if (this.gc.activePooling)
		{
			this.myCollider.enabled = false;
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

	private void OnEnable()
	{
		if (this.doTempAwake)
		{
			return;
		}
		if (!this.gc.activePooling)
		{
			this.gc.dangerList.Add(this);
		}
		this.myCollider.enabled = true;
		this.dangerType = string.Empty;
		this.dangerTypeCode = dangerStatus.None;
		this.dangerSize = string.Empty;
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
	}

	private void OnDisable()
	{
	}

	public void FakeSetActive()
	{
		this.fakeActive = true;
		this.gc.dangerList.Add(this);
		this.myCollider.enabled = true;
		this.OnEnable();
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

	public void EnterRange(Collider2D myCollider)
	{
		if (myCollider.CompareTag("AgentSprite"))
		{
			Agent component = myCollider.transform.parent.transform.parent.GetComponent<Agent>();
			if (this.gc.multiplayerMode && !this.gc.serverPlayer)
			{
				return;
			}
			if (!component.dangers.Contains(this))
			{
				component.dangers.Add(this);
				this.colliderList.Add(myCollider);
				DangerRel dangerRel = new DangerRel();
				dangerRel.myDanger = this;
				component.dangerRels.Add(dangerRel);
				if ((this.dangerType == "Major" || this.dangerType == "Hole") && !component.dangersAvoid.Contains(this))
				{
					component.dangersAvoid.Add(this);
				}
				if ((this.dangerType == "Major" || this.dangerType == "Hole") && !this.objectList.Contains(myCollider.gameObject))
				{
					this.objectList.Add(myCollider.gameObject);
				}
				if (this.dangerType == "FireSpewer")
				{
					component.SetTempRun(true, 0f);
				}
			}
		}
		else if (myCollider.CompareTag("ObjectReal"))
		{
			GameObject gameObject = myCollider.gameObject;
			if (this.gc.multiplayerMode && !this.gc.serverPlayer)
			{
				return;
			}
			if (this.playfieldObject != null && this.playfieldObject.rb != null && !this.objectList.Contains(gameObject) && this.playfieldObject.rb.velocity.magnitude <= 10f)
			{
				this.objectList.Add(gameObject);
				this.colliderList.Add(myCollider);
				if (this.agent != null && this.dangerType == "Major")
				{
					this.gc.OwnCheck(this.agent, gameObject, "Normal", 0);
				}
			}
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (other.CompareTag("AgentSprite"))
		{
			Agent component = other.transform.parent.transform.parent.GetComponent<Agent>();
			if (component.dangers.Contains(this))
			{
				component.dangers.Remove(this);
			}
			if (component.dangersAvoid.Contains(this))
			{
				component.dangersAvoid.Remove(this);
			}
			this.colliderList.Remove(other);
			if (this.dangerType == "FireSpewer")
			{
				component.SetTempDontMove(false);
				component.SetTempRun(false, 0f);
			}
		}
		else if (other.CompareTag("ObjectReal"))
		{
			this.colliderList.Remove(other);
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
			base.GetComponent<GraphUpdateScene>().penaltyDelta = 0;
			base.GetComponent<GraphUpdateScene>().Apply();
			this.gc.tileInfo.RefreshPenalties(this.tr.position);
			this.DestroyMe(false);
		}
		yield break;
	}

	public void DestroyMe(bool noRecycle)
	{
		this.gc.dangerList.Remove(this);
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
		if (this.playfieldObject != null && this.playfieldObject.danger == this)
		{
			this.playfieldObject.danger = null;
			this.playfieldObject.hasDanger = false;
		}
		if (this.gc.activePooling)
		{
			this.myCollider.enabled = false;
		}
		if (!noRecycle && !this.destroying)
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
