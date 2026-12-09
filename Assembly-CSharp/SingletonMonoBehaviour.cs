using System;
using UnityEngine;

public class SingletonMonoBehaviour<T> : MonoBehaviour where T : MonoBehaviour
{
	public SingletonMonoBehaviour<T>.DeletionMode deletionMode = SingletonMonoBehaviour<T>.DeletionMode.DeleteNew;

	public bool dontDestroyOnLoad = true;

	public bool createInstanceOnAwake = true;

	protected static T _instance;

	public static T instance
	{
		get
		{
			if (SingletonMonoBehaviour<T>._instance == null)
			{
				SingletonMonoBehaviour<T>.CreateInstance();
			}
			return SingletonMonoBehaviour<T>._instance;
		}
	}

	private void Awake()
	{
		if (this.createInstanceOnAwake)
		{
			SingletonMonoBehaviour<T>.CreateInstance();
		}
	}

	protected static void CreateInstance()
	{
		SingletonMonoBehaviour<T> singletonMonoBehaviour;
		if (SingletonMonoBehaviour<T>._instance != null)
		{
			singletonMonoBehaviour = SingletonMonoBehaviour<T>._instance as SingletonMonoBehaviour<T>;
			SingletonMonoBehaviour<T>.DeletionMode deletionMode = singletonMonoBehaviour.deletionMode;
			if (deletionMode != SingletonMonoBehaviour<T>.DeletionMode.DeleteCurrent)
			{
				if (deletionMode == SingletonMonoBehaviour<T>.DeletionMode.DeleteNew)
				{
					foreach (T t in global::UnityEngine.Object.FindObjectsOfType<T>())
					{
						if (t != SingletonMonoBehaviour<T>._instance)
						{
							global::UnityEngine.Object.Destroy(t.gameObject);
						}
					}
					return;
				}
			}
			else
			{
				global::UnityEngine.Object.Destroy(SingletonMonoBehaviour<T>._instance.gameObject);
				SingletonMonoBehaviour<T>._instance = default(T);
			}
		}
		SingletonMonoBehaviour<T>._instance = global::UnityEngine.Object.FindObjectOfType<T>();
		singletonMonoBehaviour = SingletonMonoBehaviour<T>._instance as SingletonMonoBehaviour<T>;
		if (singletonMonoBehaviour != null && singletonMonoBehaviour.dontDestroyOnLoad)
		{
			global::UnityEngine.Object.DontDestroyOnLoad(SingletonMonoBehaviour<T>._instance.gameObject);
		}
	}

	public enum DeletionMode
	{
		DeleteCurrent,
		DeleteNew
	}
}
