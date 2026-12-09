using System;
using UnityEngine;

public class ParticleEffect : MonoBehaviour
{
	public GameController gc;

	public GameObject go;

	public Transform tr;

	public ParticleSystem ps;

	public bool hasAttachedToObject;

	public PlayfieldObject attachedToObject;

	public Transform attachedToObjectTr;

	public bool hasParent;

	public bool canRotate;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.go = base.gameObject;
		this.tr = base.transform;
		this.ps = base.GetComponent<ParticleSystem>();
		this.canRotate = false;
		this.hasParent = false;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
		this.gc.particleEffectsList.Remove(this);
	}

	private void OnDestroy()
	{
		this.gc.particleEffectsList.Remove(this);
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (this.hasParent && !this.canRotate)
		{
			this.tr.rotation = Quaternion.identity;
		}
		if (!this.ps.IsAlive() && base.name != "P_Fire" && base.name != "P_Gas")
		{
			if (this.hasAttachedToObject)
			{
				try
				{
					this.tr.SetParent(this.attachedToObjectTr);
					this.attachedToObject.particleEffectAttached = true;
					return;
				}
				catch
				{
					this.gc.particleEffectsList.Remove(this);
					this.go.Recycle();
					return;
				}
			}
			this.gc.particleEffectsList.Remove(this);
			this.go.Recycle();
		}
	}
}
