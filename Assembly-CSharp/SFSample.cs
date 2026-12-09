using System;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class SFSample : MonoBehaviour
{
	private Material _material;

	public Vector2 _samplePosition = Vector2.zero;

	public bool _lineSample;

	public Vector2 samplePosition
	{
		get
		{
			return this._samplePosition;
		}
		set
		{
			this._samplePosition = value;
			if (this._material)
			{
				this._material.SetVector("_SamplePosition", this._samplePosition);
			}
		}
	}

	public bool lineSample
	{
		get
		{
			return this._lineSample;
		}
		set
		{
			this._lineSample = value;
			if (this._material)
			{
				if (value)
				{
					this._material.EnableKeyword("LINESAMPLE_ON");
					this._material.DisableKeyword("FIXEDSAMPLEPOINT_ON");
				}
				else
				{
					this._material.DisableKeyword("LINESAMPLE_ON");
					this._material.EnableKeyword("FIXEDSAMPLEPOINT_ON");
				}
			}
		}
	}

	private void Start()
	{
		Renderer component = base.GetComponent<Renderer>();
		Material sharedMaterial = component.sharedMaterial;
		if (sharedMaterial == null || sharedMaterial.shader.name != "Sprites/SFSoftShadow")
		{
			Debug.LogError("SFSample requires the attached renderer to be using the Sprites/SFSoftShadow shader.");
			return;
		}
		this._material = new Material(sharedMaterial);
		component.material = this._material;
		this._material.SetFloat("_SoftHardMix", sharedMaterial.GetFloat("_SoftHardMix"));
		this.samplePosition = this._samplePosition;
		this.lineSample = this._lineSample;
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.DrawIcon(base.transform.TransformPoint(this._samplePosition), "SFDotGizmo.psd");
	}
}
