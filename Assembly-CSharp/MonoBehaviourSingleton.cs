using System;
using UnityEngine;

public class MonoBehaviourSingleton<T> : MonoBehaviour where T : MonoBehaviour
{
	private static T instance;

	public static T Instance
	{
		get
		{
			if (MonoBehaviourSingleton<T>.instance == null)
			{
				MonoBehaviourSingleton<T>.instance = new GameObject(typeof(T).Name).AddComponent<T>();
			}
			return MonoBehaviourSingleton<T>.instance;
		}
	}

	protected virtual void Awake()
	{
		if (MonoBehaviourSingleton<T>.instance == null)
		{
			MonoBehaviourSingleton<T>.instance = base.GetComponent<T>();
			return;
		}
		global::UnityEngine.Object.DestroyImmediate(this);
	}
}
