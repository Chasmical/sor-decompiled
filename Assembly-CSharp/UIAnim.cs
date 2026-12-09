using System;
using UnityEngine;
using UnityEngine.UI;

public class UIAnim : MonoBehaviour
{
	public GameController gc;

	public Transform tr;

	public GameObject go;

	public PlayfieldObject playfieldObject;

	public int textOffset;

	public Animator animator;

	public Image image;

	public bool hasSetParent;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.go = base.gameObject;
		this.animator = base.GetComponent<Animator>();
		this.image = base.GetComponent<Image>();
	}

	private void OnEnable()
	{
		base.Invoke("DestroyMe", 0.9f);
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
