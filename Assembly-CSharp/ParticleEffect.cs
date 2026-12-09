using System;
using UnityEngine;

public class ParticleEffect : MonoBehaviour
{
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
		if (!this.ps.IsAlive())
		{
			if (this.hasAttachedToObject)
			{
				try
				{
					this.tr.SetParent(this.attachedToObjectTr);
					this.attachedToObject.particleEffectAttached = true;
				}
				catch
				{
					this.go.Recycle();
				}
			}
			else
			{
				this.go.Recycle();
			}
		}
	}
}
