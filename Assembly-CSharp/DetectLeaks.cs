using System;
using System.Collections.Generic;
using UnityEngine;

public class DetectLeaks : MonoBehaviour
{
	private void OnGUI()
	{
		global::UnityEngine.Object[] array = global::UnityEngine.Object.FindObjectsOfType(typeof(global::UnityEngine.Object));
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (global::UnityEngine.Object @object in array)
		{
			string text = @object.GetType().ToString();
			if (dictionary.ContainsKey(text))
			{
				Dictionary<string, int> dictionary2;
				string text2;
				(dictionary2 = dictionary)[text2 = text] = dictionary2[text2] + 1;
			}
			else
			{
				dictionary[text] = 1;
			}
		}
		List<KeyValuePair<string, int>> list = new List<KeyValuePair<string, int>>(dictionary);
		list.Sort((KeyValuePair<string, int> firstPair, KeyValuePair<string, int> nextPair) => nextPair.Value.CompareTo(firstPair.Value));
		foreach (KeyValuePair<string, int> keyValuePair in list)
		{
			GUILayout.Label(keyValuePair.Key + ": " + keyValuePair.Value, new GUILayoutOption[0]);
		}
	}
}
