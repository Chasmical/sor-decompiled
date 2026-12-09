using System;
using UnityEngine;

public class ParticleEffect : MonoBehaviour
{
	public GameObject go;

	public Transform tr;

	private ParticleSystem ps;

	public bool hasAttachedToObject;

	public Transform attachedToObject;

	private void Awake()
	{
		this.go = base.gameObject;
		this.tr = base.transform;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Start()
	{
		this.ps = base.GetComponent<ParticleSystem>();
	}

	private void Update()
	{
		if (!this.ps.IsAlive())
		{
			if (this.hasAttachedToObject)
			{
				try
				{
					this.tr.SetParent(this.attachedToObject);
					this.tr.localPosition = Vector3.zero;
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
