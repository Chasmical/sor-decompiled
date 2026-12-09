using System;
using System.Collections;
using Light2D;
using UnityEngine;

public class LightTemp : MonoBehaviour
{
	public GameController gc;

	public Transform tr;

	public GameObject go;

	public Agent playerAgent;

	public Agent playerAgent2;

	public Agent playerAgent3;

	public Agent playerAgent4;

	public Light myLight;

	public Light mySpriteLight;

	public int lightRange;

	public LightSprite fancyLight;

	public GameObject fancyLightGo;

	public Renderer fancyLightRenderer;

	public bool wallsBlock;

	public string lightType;

	public Animator animator;

	public static Material wallCollisionMaterial;

	public static Material noWallCollisionMaterial;

	public static bool setMaterials;

	public Sprite pointLight6;

	public Material light60Points;

	public Material light60PointsDupe;

	public bool fakeActive;

	public bool destroying;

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
		this.go = base.gameObject;
		this.tr = base.transform;
		this.playerAgent = this.gc.playerAgent;
		this.playerAgent2 = this.gc.playerAgent2;
		this.playerAgent3 = this.gc.playerAgent3;
		this.playerAgent4 = this.gc.playerAgent4;
		this.myLight = base.GetComponent<Light>();
		this.animator = base.GetComponent<Animator>();
		try
		{
			this.fancyLight = this.tr.GetComponentInChildren<LightSprite>();
			this.fancyLightGo = this.fancyLight.gameObject;
			this.fancyLightRenderer = this.fancyLight.GetComponent<Renderer>();
			this.fancyLightRenderer.enabled = false;
		}
		catch
		{
		}
		if (this.animator != null)
		{
			this.animator.enabled = false;
		}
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
		this.destroying = false;
		this.fancyLightRenderer.enabled = true;
	}

	private void OnDisable()
	{
		this.fancyLightRenderer.enabled = false;
	}

	public void FakeSetActive()
	{
		this.fakeActive = true;
		this.OnEnable();
	}

	public void FakeSetInactive()
	{
		this.fakeActive = false;
		this.destroying = true;
		this.animator.enabled = false;
		this.OnDisable();
	}

	public void RecycleMe()
	{
		try
		{
			if (!this.destroying)
			{
				base.gameObject.Recycle();
			}
		}
		catch
		{
		}
	}

	public void SetupLight()
	{
		this.wallsBlock = false;
		bool flag = false;
		if (this.animator != null)
		{
			this.animator.enabled = true;
		}
		if (this.fancyLight != null)
		{
			flag = true;
			this.fancyLight.transform.localPosition = Vector3.zero;
			this.fancyLight.mustForceUpdate = false;
			this.fancyLight.animatedLight = false;
			this.fancyLight.animatedSimple = false;
			this.fancyLight.alphaChanged = false;
			this.fancyLight.rogueLight = false;
			this.fancyLight.bulletChanges = false;
		}
		string text = this.lightType;
		if (text != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 1530377819U)
			{
				if (num <= 526680070U)
				{
					if (num <= 115521786U)
					{
						if (num != 102047014U)
						{
							if (num == 115521786U)
							{
								if (text == "BulletFreezeRay")
								{
									this.animator.Play("Bullet");
									if (flag)
									{
										this.fancyLight.animatedLight = true;
									}
								}
							}
						}
						else if (text == "BulletNormal")
						{
							this.animator.Play("Bullet");
						}
					}
					else if (num != 248996601U)
					{
						if (num == 526680070U)
						{
							if (!(text == "Item"))
							{
							}
						}
					}
					else if (text == "Fire")
					{
						this.animator.Play("FireStart");
						if (flag)
						{
							this.fancyLight.animatedLight = true;
						}
					}
				}
				else if (num <= 866795977U)
				{
					if (num != 688657976U)
					{
						if (num == 866795977U)
						{
							if (text == "GunFlash")
							{
								if (flag)
								{
									this.wallsBlock = true;
									this.fancyLight.animatedLight = true;
								}
								this.animator.Play("GunFlash");
							}
						}
					}
					else if (text == "BulletLaser")
					{
						this.animator.Play("Bullet");
						if (flag)
						{
							this.fancyLight.animatedLight = true;
						}
					}
				}
				else if (num != 1199502796U)
				{
					if (num != 1467830345U)
					{
						if (num == 1530377819U)
						{
							if (text == "BulletTranquilizer")
							{
								this.animator.Play("ShotgunBullet");
								if (flag)
								{
									this.fancyLight.animatedLight = true;
								}
							}
						}
					}
					else if (text == "BulletShotgun")
					{
						this.animator.Play("ShotgunBullet");
					}
				}
				else if (text == "BulletShrink")
				{
					this.animator.Play("Bullet");
					if (flag)
					{
						this.fancyLight.animatedLight = true;
					}
				}
			}
			else if (num <= 2703190414U)
			{
				if (num <= 2218699917U)
				{
					if (num != 2128663264U)
					{
						if (num == 2218699917U)
						{
							if (text == "BulletFire")
							{
								this.animator.Play("FlamethrowerLight");
							}
						}
					}
					else if (text == "BulletTaser")
					{
						this.animator.Play("ShotgunBullet");
						if (flag)
						{
							this.fancyLight.animatedLight = true;
						}
					}
				}
				else if (num != 2292684416U)
				{
					if (num == 2703190414U)
					{
						if (text == "PowerSap")
						{
							this.myLight.intensity = 2f;
							this.tr.GetChild(0).GetComponent<Light>().intensity = this.myLight.intensity;
							if (flag)
							{
								this.wallsBlock = true;
								this.fancyLight.animatedLight = true;
							}
							this.animator.Play("PowerSap");
						}
					}
				}
				else if (text == "Explosion")
				{
					if (flag)
					{
						this.wallsBlock = true;
						this.fancyLight.animatedLight = true;
					}
					this.animator.Play("Explosion");
				}
			}
			else if (num <= 3509439265U)
			{
				if (num != 2763822620U)
				{
					if (num == 3509439265U)
					{
						if (text == "BulletRocket")
						{
							this.animator.Play("Bullet");
						}
					}
				}
				else if (text == "BulletDart")
				{
					this.animator.Play("ShotgunBullet");
					if (flag)
					{
						this.fancyLight.animatedLight = true;
					}
				}
			}
			else if (num != 3961338715U)
			{
				if (num != 4195570451U)
				{
					if (num == 4283937553U)
					{
						if (text == "BulletGhostBlaster")
						{
							this.animator.Play("GhostBlasterLight");
							if (flag)
							{
								this.fancyLight.animatedLight = true;
							}
						}
					}
				}
				else if (text == "BulletWaterPistol")
				{
					this.animator.Play("ShotgunBullet");
					if (flag)
					{
						this.fancyLight.animatedLight = true;
					}
				}
			}
			else if (text == "Lamp")
			{
				if (flag)
				{
					this.wallsBlock = true;
				}
				this.animator.Play("Lamp");
			}
		}
		this.tr.localScale = Vector3.one;
		if (flag)
		{
			base.StartCoroutine(this.LateLight());
		}
		if (!this.wallsBlock && flag)
		{
			base.StartCoroutine(this.SetNoWallCollisions());
			return;
		}
		base.StartCoroutine(this.SetWallCollisions());
	}

	public void StartFireAnim()
	{
		this.animator.Play("Fire");
	}

	private IEnumerator LateLight()
	{
		this.fancyLight.mustForceUpdate = true;
		this.fancyLight.Material = this.light60PointsDupe;
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		yield return new WaitForEndOfFrame();
		this.fancyLight.Material = this.light60Points;
		this.fancyLight.mustForceUpdate = true;
		yield return null;
		this.fancyLightGo.SetActive(false);
		this.fancyLightGo.SetActive(true);
		yield break;
	}

	public void LightFade()
	{
		this.tr.SetParent(this.gc.lightsNest.transform);
		this.animator.enabled = false;
		if (this.go.activeSelf)
		{
			base.StartCoroutine(this.LightFade2());
			return;
		}
		if (!this.destroying)
		{
			this.RecycleMe();
		}
	}

	private IEnumerator LightFade2()
	{
		while (this.fancyLight.Color.a > 0f)
		{
			yield return new WaitForFixedUpdate();
			this.fancyLight.Color = new Color(this.fancyLight.Color.r, this.fancyLight.Color.g, this.fancyLight.Color.b, this.fancyLight.Color.a - 0.05f);
		}
		if (!this.destroying)
		{
			this.RecycleMe();
		}
		yield break;
	}

	public IEnumerator SetNoWallCollisions()
	{
		yield return null;
		this.SetupMaterials();
		this.fancyLightRenderer.sharedMaterial = LightTemp.noWallCollisionMaterial;
		yield break;
	}

	public IEnumerator SetWallCollisions()
	{
		yield return null;
		this.SetupMaterials();
		this.fancyLightRenderer.sharedMaterial = LightTemp.wallCollisionMaterial;
		yield break;
	}

	public void SetupMaterials()
	{
		if (!LightTemp.setMaterials)
		{
			LightTemp.wallCollisionMaterial = this.fancyLight.GetComponent<Renderer>().material;
			LightTemp.wallCollisionMaterial.SetFloat("_ObstacleMul", 500f);
			LightTemp.noWallCollisionMaterial = global::UnityEngine.Object.Instantiate<Material>(LightTemp.wallCollisionMaterial);
			LightTemp.noWallCollisionMaterial.SetFloat("_ObstacleMul", 0f);
			LightTemp.setMaterials = true;
		}
	}
}
