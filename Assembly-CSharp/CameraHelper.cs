using System;
using UnityEngine;

public class CameraHelper : MonoBehaviour
{
	private GameController gc;

	public Agent agent;

	public MainGUI mainGUI;

	public Movement movement;

	public GameObject otherObject;

	public tk2dCamera myCamera;

	public float zoomLevel = 0.25f;

	public float cameraOffset;

	public int cameraMaxDist = 200;

	private void Awake()
	{
		this.movement = base.GetComponent<Movement>();
	}

	private void Start()
	{
	}
}
