using System;
using UnityEngine;

public class ExtendShadows : MonoBehaviour
{
	private void Start()
	{
		base.GetComponent<SFRenderer>().extents = Rect.MinMaxRect(-1f, -1.5f, 1f, 1f);
	}
}
