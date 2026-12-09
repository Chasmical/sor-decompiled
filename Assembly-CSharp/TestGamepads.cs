using System;
using System.Collections;
using UnityEngine;

public class TestGamepads : MonoBehaviour
{
	private void Start()
	{
		cInput.Clear();
		cInput.SetKey("SelectLeft", Keys.Xbox1TriggerRight);
		base.StartCoroutine(this.testy());
	}

	private IEnumerator testy()
	{
		yield return new WaitForSeconds(5f);
		cInput.Clear();
		cInput.SetKey("SelectLeft", Keys.Xbox1TriggerRight);
		yield break;
	}

	private void Update()
	{
		if (cInput.GetButtonDown("SelectLeft"))
		{
			Debug.Log("HERE");
		}
	}
}
