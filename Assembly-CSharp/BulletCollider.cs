using System;
using UnityEngine;

public class BulletCollider : MonoBehaviour
{
	public GameController gc;

	public Bullet myBullet;

	private void Awake()
	{
		this.myBullet = base.transform.parent.GetComponent<Bullet>();
		this.gc = this.myBullet.gc;
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (!this.myBullet.destroying && this.gc.loadComplete)
		{
			this.CollideWithWall(other);
		}
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		if (!this.myBullet.destroying && this.myBullet.needsOnTriggerStay && this.gc.loadComplete)
		{
			this.CollideWithWall(other);
		}
	}

	public void CollideWithWall(Collider2D other)
	{
		if (this.myBullet == null)
		{
			this.myBullet = base.transform.parent.GetComponent<Bullet>();
		}
		if (!this.myBullet.fakeDestroyed && ((other.CompareTag("Wall") && this.myBullet.bulletType != bulletStatus.GhostBlaster) || (other.CompareTag("ObjectRealSprite") && this.myBullet.bulletType == bulletStatus.LeafBlower)))
		{
			bool flag = true;
			if (other.transform.position.y > this.myBullet.tr.position.y && other.name.Contains("Front") && this.myBullet.bulletType != bulletStatus.Fire)
			{
				flag = false;
			}
			if (this.myBullet.bulletType == bulletStatus.LeafBlower && other.CompareTag("ObjectRealSprite"))
			{
				ObjectReal objectReal = other.GetComponent<ObjectSprite>().objectReal;
				flag = objectReal.blocksView;
				if (objectReal.objectName == "Door")
				{
					Door door = (Door)objectReal;
					flag = !door.open;
				}
				else if (objectReal.objectName == "Window")
				{
					Window window = (Window)objectReal;
					flag = !window.broken;
				}
			}
			if (flag)
			{
				this.myBullet.BulletHitEffect(other.gameObject);
				if (this.myBullet.bulletType == bulletStatus.Fire)
				{
					TileData tileData = this.gc.tileInfo.GetTileData(other.transform.position);
					if (tileData.wallMaterial == wallMaterialType.Wood || this.myBullet.agent.statusEffects.hasTrait("BulletsCauseFire"))
					{
						this.gc.spawnerMain.SpawnFire(this.myBullet, other.gameObject);
					}
				}
				this.myBullet.DestroyMe();
			}
		}
	}
}
