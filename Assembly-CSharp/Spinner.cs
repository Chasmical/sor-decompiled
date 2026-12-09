using System;
using UnityEngine;

public class Spinner : MonoBehaviour
{
	private void Update()
	{
		base.transform.rotation = Quaternion.AngleAxis(90f * Time.time, Vector3.forward);
	}
}
