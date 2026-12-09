using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemHitbox : MonoBehaviour
{
	public Item item;

	public List<GameObject> objectList = new List<GameObject>();

	public Animator animator;

	private void Awake()
	{
		this.item = base.transform.parent.GetComponent<Item>();
		this.animator = base.GetComponent<Animator>();
	}

	public void StopAnim()
	{
		this.animator.enabled = false;
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		if (this.item.isRealItem && !this.item.isFactoryItem && other.CompareTag("AgentSprite") && (this.item.rb.velocity.magnitude < 4f || !this.item.airborne))
		{
			Agent component = other.transform.parent.transform.parent.GetComponent<Agent>();
			if (this.item.gc.serverPlayer && component.isPlayer > 0 && !component.localPlayer)
			{
				return;
			}
			if (!this.item.gc.serverPlayer && !component.localPlayer)
			{
				return;
			}
			if ((!(this.item.owner == component) || this.item.rb.velocity.magnitude <= 1f) && !component.dead && !component.ghost && Vector2.Distance(component.tr.position, base.transform.position) < 0.4f && !this.objectList.Contains(other.gameObject) && !component.statusEffects.hasTrait("DontTriggerFloorHazards") && !component.jumped)
			{
				this.objectList.Add(other.gameObject);
				this.item.TouchMe(component);
			}
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (this.item.isRealItem)
		{
			if (other.CompareTag("ItemImage"))
			{
				if (!this.objectList.Contains(other.gameObject) && this.item.invItem.itemType != "NonItem")
				{
					this.objectList.Add(other.gameObject);
					if (this.item.rb.velocity.magnitude > 0.001f)
					{
						Item component = other.transform.parent.GetComponent<Item>();
						if (!this.item.gc.serverPlayer)
						{
							return;
						}
						if (!component.itemHitbox.objectList.Contains(other.gameObject) && (!(this.item.source == component.source) || !(this.item.source != null) || !(component.source != null)) && component.CompareTag("Item"))
						{
							this.item.TouchMe(component);
							component.TouchMe(this.item);
							if (this.item.go.layer == 19 || component.go.layer == 19)
							{
								component.Damage(this.item);
								this.item.Damage(component);
								this.item.gc.spawnerMain.SpawnNoise(component.FindDamageNoisePos(base.transform.position), 1f, null, null, this.item.thrower);
								if (this.item.thrower != null && this.item.go.layer == 19)
								{
									if (this.item.startingOwner != 0)
									{
										this.item.gc.OwnCheck(this.item.thrower, component.gameObject, "Normal", 1);
									}
									component.thrower = this.item.thrower;
								}
								else if (component.thrower != null && component.go.layer == 19)
								{
									if (component.startingOwner != 0)
									{
										component.gc.OwnCheck(component.thrower, this.item.gameObject, "Normal", 1);
									}
									this.item.thrower = component.thrower;
								}
							}
							else
							{
								this.item.gc.spawnerMain.SpawnNoise(component.FindDamageNoisePos(base.transform.position), 0f, null, null, this.item.thrower);
							}
							if (component.go.layer == 19)
							{
								this.item.itemHitbox.objectList.Add(component.itemHitbox.gameObject);
								component.itemHitbox.objectList.Add(this.item.itemHitbox.gameObject);
								this.item.movement.KnockBack(component.gameObject, component.rb.velocity.magnitude / 4f * 100f, component);
							}
							else
							{
								component.itemHitbox.objectList.Add(this.item.itemHitbox.gameObject);
								this.item.itemHitbox.objectList.Add(component.itemHitbox.gameObject);
							}
						}
					}
				}
			}
			else if (other.CompareTag("ObjectRealSprite"))
			{
				ObjectReal objectReal;
				if (other.name.Contains("ExtraSprite"))
				{
					objectReal = other.transform.parent.transform.parent.GetComponent<ObjectReal>();
				}
				else
				{
					objectReal = other.transform.parent.GetComponent<ObjectReal>();
				}
				if (!this.item.gc.serverPlayer)
				{
					return;
				}
				if (objectReal.spr.GetComponent<MeshRenderer>().enabled && objectReal.gameObject.layer == 30 && !objectReal.notRealObject && (!objectReal.bulletsCanPass || !(objectReal.objectName != "Window")))
				{
					this.item.TouchMe(objectReal);
					if (this.item.go.layer == 19)
					{
						objectReal.Damage(this.item);
						if (this.item.rb.velocity.magnitude > 4f)
						{
							this.item.gc.audioHandler.Play(this.item, "ItemHitItem");
						}
						if (!objectReal.noDamageNoise)
						{
							this.item.gc.spawnerMain.SpawnNoise(objectReal.FindDamageNoisePos(base.transform.position), (float)objectReal.noiseHitVol, null, null, this.item.thrower);
						}
						if (objectReal.destroying || objectReal.justDamaged)
						{
							this.item.gc.spawnerMain.SpawnParticleEffect("ObjectDestroyed", objectReal.tr.position, this.item.tr.eulerAngles.z);
							if (this.item.thrower != null && this.item.thrower.isPlayer > 0 && this.item.thrower.localPlayer)
							{
								this.item.gc.ScreenShake(0.2f, 80f, Vector2.zero, this.item.thrower);
								this.item.gc.FreezeFrames(1);
							}
						}
						if (!objectReal.bulletsCanPass)
						{
							this.item.Damage(null);
						}
						if (this.item.thrower != null && objectReal.destroying)
						{
							this.item.gc.OwnCheck(this.item.thrower, other.gameObject, "Normal", 1);
						}
					}
				}
			}
		}
	}

	public void SetRandomWreckageFinal()
	{
		this.SetRandomWreckage();
		this.animator.enabled = false;
	}

	public void SetRandomWreckage()
	{
		string text = string.Empty;
		if (this.item.wallType == "WallCave" || this.item.wallType == "WallGlass" || this.item.wallType == "WallHedge")
		{
			text = string.Empty;
		}
		else if (this.item.gc.levelTheme == 0)
		{
			text = string.Empty;
		}
		else if (this.item.gc.levelTheme == 1)
		{
			text = "Industrial";
		}
		else if (this.item.gc.levelTheme == 2)
		{
			text = "Park";
		}
		else if (this.item.gc.levelTheme == 3)
		{
			text = "Downtown";
		}
		else if (this.item.gc.levelTheme == 4)
		{
			text = "Uptown";
		}
		this.item.itemImageReal.SetSprite(this.item.itemImageReal.GetSpriteIdByName(string.Concat(new object[]
		{
			this.item.wallType,
			text,
			"Wreckage",
			global::UnityEngine.Random.Range(0, 5) + 1
		})));
		Transform transform = base.transform;
		if (this.item.gc.tileInfo.IsOverlapping(transform.position, "Hole") || this.item.gc.tileInfo.IsOverlapping(transform.position, "Water"))
		{
			this.DestroyMe();
		}
		else if (this.item.gc.tileInfo.IsOverlapping(new Vector2(transform.position.x + 0.32f, transform.position.y), "Hole") || this.item.gc.tileInfo.IsOverlapping(new Vector2(transform.position.x + 0.32f, transform.position.y), "Water"))
		{
			this.DestroyMe();
		}
		else if (this.item.gc.tileInfo.IsOverlapping(new Vector2(transform.position.x - 0.32f, transform.position.y), "Hole") || this.item.gc.tileInfo.IsOverlapping(new Vector2(transform.position.x - 0.32f, transform.position.y), "Water"))
		{
			this.DestroyMe();
		}
		else if (this.item.gc.tileInfo.IsOverlapping(new Vector2(transform.position.x, transform.position.y + 0.32f), "Hole") || this.item.gc.tileInfo.IsOverlapping(new Vector2(transform.position.x, transform.position.y + 0.32f), "Water"))
		{
			this.DestroyMe();
		}
		else if (this.item.gc.tileInfo.IsOverlapping(new Vector2(transform.position.x, transform.position.y - 0.32f), "Hole") || this.item.gc.tileInfo.IsOverlapping(new Vector2(transform.position.x, transform.position.y - 0.32f), "Water"))
		{
			this.DestroyMe();
		}
	}

	public void TurnOffAnimator()
	{
		this.item.animator.enabled = false;
	}

	public void DestroyMe()
	{
		this.item.DestroyMe();
	}
}
