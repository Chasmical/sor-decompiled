using System;
using UnityEngine;
using UnityEngine.UI;

public class UIAnim : MonoBehaviour
{
	public Transform tr;

	public GameObject go;

	public PlayfieldObject playfieldObject;

	public int textOffset;

	public Animator animator;

	public Image image;

	private void OnEnable()
	{
		base.Invoke("DestroyMe", 0.9f);
		this.tr = base.transform;
		this.go = base.gameObject;
		this.animator = base.GetComponent<Animator>();
		this.image = base.GetComponent<Image>();
	}

	private void OnDisable()
	{
		this.tr.localScale = new Vector3(1f, 1f, 1f);
	}

	private void Start()
	{
	}

	public void DestroyMe()
	{
		base.gameObject.Recycle();
	}

	private void LateUpdate()
	{
	}
}
