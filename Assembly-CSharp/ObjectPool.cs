using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public sealed class ObjectPool : MonoBehaviour
{
	private static ObjectPool _instance;

	private static List<GameObject> tempList = new List<GameObject>();

	private Dictionary<GameObject, List<GameObject>> pooledObjects = new Dictionary<GameObject, List<GameObject>>();

	private Dictionary<GameObject, GameObject> spawnedObjects = new Dictionary<GameObject, GameObject>();

	public ObjectPool.StartupPoolMode startupPoolMode;

	public ObjectPool.StartupPool[] startupPools;

	private bool startupPoolsCreated;

	public static ObjectPool objectPool;

	public static GameController gc;

	private void Awake()
	{
		ObjectPool.gc = GameController.gameController;
		ObjectPool._instance = this;
		if (this.startupPoolMode == ObjectPool.StartupPoolMode.Awake)
		{
			ObjectPool.CreateStartupPools();
		}
	}

	private void Start()
	{
		if (this.startupPoolMode == ObjectPool.StartupPoolMode.Start)
		{
			ObjectPool.CreateStartupPools();
		}
	}

	public static void CreateStartupPools()
	{
		if (!ObjectPool.instance.startupPoolsCreated)
		{
			ObjectPool.instance.startupPoolsCreated = true;
			ObjectPool.StartupPool[] array = ObjectPool.instance.startupPools;
			if (array != null && array.Length != 0)
			{
				for (int i = 0; i < array.Length; i++)
				{
					ObjectPool.CreatePool(array[i].prefab, array[i].size);
				}
			}
		}
	}

	public static void CreatePool<T>(T prefab, int initialPoolSize) where T : Component
	{
		ObjectPool.CreatePool(prefab.gameObject, initialPoolSize);
	}

	public static void CreatePool(GameObject prefab, int initialPoolSize)
	{
		if (prefab != null && !ObjectPool.instance.pooledObjects.ContainsKey(prefab))
		{
			List<GameObject> list = new List<GameObject>();
			ObjectPool.instance.pooledObjects.Add(prefab, list);
			if (initialPoolSize > 0)
			{
				if (ObjectPool.gc.activePooling)
				{
					if (prefab.GetComponent<Bullet>() || prefab.GetComponent<Noise>() || prefab.GetComponent<Item>())
					{
						Transform transform = ObjectPool.instance.transform;
						while (list.Count < initialPoolSize)
						{
							GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(prefab);
							gameObject.transform.position = new Vector2(-100f, -100f);
							list.Add(gameObject);
						}
						return;
					}
					if (prefab.GetComponent<StatusText>())
					{
						Transform transform2 = GameObject.Find("StatusEffectTextNest").transform;
						while (list.Count < initialPoolSize)
						{
							GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(prefab);
							gameObject2.transform.position = new Vector2(-100f, -100f);
							gameObject2.transform.SetParent(transform2);
							list.Add(gameObject2);
						}
						return;
					}
					if (prefab.GetComponent<StateIndicator>())
					{
						Transform transform3 = GameObject.Find("StateIndicatorNest").transform;
						while (list.Count < initialPoolSize)
						{
							GameObject gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(prefab);
							gameObject3.transform.position = new Vector2(-100f, -100f);
							gameObject3.transform.SetParent(transform3);
							list.Add(gameObject3);
						}
						return;
					}
					if (prefab.GetComponent<Danger>())
					{
						Transform transform4 = ObjectPool.instance.transform;
						while (list.Count < initialPoolSize)
						{
							GameObject gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(prefab);
							gameObject4.transform.position = new Vector2(-100f, -100f);
							list.Add(gameObject4);
						}
						return;
					}
					if (prefab.GetComponent<SoundHelper>())
					{
						Transform transform5 = ObjectPool.instance.transform;
						while (list.Count < initialPoolSize)
						{
							GameObject gameObject5 = global::UnityEngine.Object.Instantiate<GameObject>(prefab);
							gameObject5.transform.position = new Vector2(-100f, -100f);
							list.Add(gameObject5);
						}
						return;
					}
					bool activeSelf = prefab.activeSelf;
					prefab.SetActive(false);
					Transform transform6 = ObjectPool.instance.transform;
					while (list.Count < initialPoolSize)
					{
						GameObject gameObject6 = global::UnityEngine.Object.Instantiate<GameObject>(prefab);
						list.Add(gameObject6);
					}
					prefab.SetActive(activeSelf);
					return;
				}
				else
				{
					if (prefab.GetComponent<StatusText>())
					{
						Transform transform7 = GameObject.Find("StatusEffectTextNest").transform;
						while (list.Count < initialPoolSize)
						{
							GameObject gameObject7 = global::UnityEngine.Object.Instantiate<GameObject>(prefab);
							gameObject7.transform.position = new Vector2(-100f, -100f);
							gameObject7.transform.SetParent(transform7);
							list.Add(gameObject7);
							gameObject7.GetComponent<StatusText>().hasSetParent = true;
						}
						return;
					}
					if (prefab.GetComponent<ObjectInfo>())
					{
						Transform transform8 = ObjectPool.gc.objectInfoNestP1.transform;
						while (list.Count < initialPoolSize)
						{
							GameObject gameObject8 = global::UnityEngine.Object.Instantiate<GameObject>(prefab);
							gameObject8.transform.position = new Vector2(-100f, -100f);
							gameObject8.transform.SetParent(transform8);
							list.Add(gameObject8);
							ObjectInfo component = gameObject8.GetComponent<ObjectInfo>();
							component.canvas.enabled = false;
							component.isActive = false;
							component.fakeActive = false;
							component.hasSetParent = true;
						}
						return;
					}
					if (prefab.GetComponent<TalkText>())
					{
						Transform transform9 = GameObject.Find("TalkTextNest").transform;
						while (list.Count < initialPoolSize)
						{
							GameObject gameObject9 = global::UnityEngine.Object.Instantiate<GameObject>(prefab);
							gameObject9.transform.position = new Vector2(-100f, -100f);
							gameObject9.transform.SetParent(transform9);
							list.Add(gameObject9);
							TalkText component2 = gameObject9.GetComponent<TalkText>();
							component2.canvas.enabled = false;
							component2.isActive = false;
							component2.fakeActive = false;
							component2.setTalkTextTime = false;
							component2.textTimer = 3f;
							component2.hasSetParent = true;
						}
						return;
					}
					if (prefab.GetComponent<LightTemp>())
					{
						Transform transform10 = ObjectPool.instance.transform;
						while (list.Count < initialPoolSize)
						{
							GameObject gameObject10 = global::UnityEngine.Object.Instantiate<GameObject>(prefab);
							gameObject10.transform.position = new Vector2(-100f, -100f);
							gameObject10.transform.SetParent(transform10);
							list.Add(gameObject10);
						}
						return;
					}
					bool activeSelf2 = prefab.activeSelf;
					prefab.SetActive(false);
					Transform transform11 = ObjectPool.instance.transform;
					while (list.Count < initialPoolSize)
					{
						GameObject gameObject11 = global::UnityEngine.Object.Instantiate<GameObject>(prefab);
						list.Add(gameObject11);
						if (gameObject11.GetComponent<Bullet>())
						{
							gameObject11.GetComponent<Bullet>().RealAwake();
						}
						else if (gameObject11.GetComponent<Noise>())
						{
							gameObject11.GetComponent<Noise>().RealAwake();
						}
						else if (gameObject11.GetComponent<Item>())
						{
							gameObject11.GetComponent<Item>().RealAwake();
						}
						else if (gameObject11.GetComponent<StateIndicator>())
						{
							StateIndicator component3 = gameObject11.GetComponent<StateIndicator>();
							component3.RealAwake();
							gameObject11.transform.SetParent(GameObject.Find("StateIndicatorNest").transform);
							component3.hasSetParent = true;
						}
						else if (gameObject11.GetComponent<AgentHealthBar>())
						{
							AgentHealthBar component4 = gameObject11.GetComponent<AgentHealthBar>();
							gameObject11.transform.SetParent(GameObject.Find("AgentHealthBarNest").transform);
							component4.hasSetParent = true;
						}
						else if (gameObject11.GetComponent<LightTemp>())
						{
							gameObject11.GetComponent<LightTemp>().RealAwake();
						}
						else if (gameObject11.GetComponent<Danger>())
						{
							gameObject11.GetComponent<Danger>().RealAwake();
						}
						else if (gameObject11.GetComponent<SoundHelper>())
						{
							gameObject11.GetComponent<SoundHelper>().RealAwake();
						}
						else if (gameObject11.GetComponent<UIAnim>())
						{
							gameObject11.transform.SetParent(GameObject.Find("UIAnimNest").transform);
							gameObject11.transform.localScale = new Vector3(1f, 1f, 1f);
							gameObject11.GetComponent<UIAnim>().hasSetParent = true;
						}
					}
					prefab.SetActive(activeSelf2);
				}
			}
		}
	}

	public static T Spawn<T>(T prefab, Transform parent, Vector3 position, Quaternion rotation) where T : Component
	{
		return ObjectPool.Spawn(prefab.gameObject, parent, position, rotation).GetComponent<T>();
	}

	public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
	{
		return ObjectPool.Spawn(prefab.gameObject, null, position, rotation).GetComponent<T>();
	}

	public static T Spawn<T>(T prefab, Transform parent, Vector3 position) where T : Component
	{
		return ObjectPool.Spawn(prefab.gameObject, parent, position, Quaternion.identity).GetComponent<T>();
	}

	public static T Spawn<T>(T prefab, Vector3 position) where T : Component
	{
		return ObjectPool.Spawn(prefab.gameObject, null, position, Quaternion.identity).GetComponent<T>();
	}

	public static T Spawn<T>(T prefab, Transform parent) where T : Component
	{
		return ObjectPool.Spawn(prefab.gameObject, parent, Vector3.zero, Quaternion.identity).GetComponent<T>();
	}

	public static T Spawn<T>(T prefab) where T : Component
	{
		return ObjectPool.Spawn(prefab.gameObject, null, Vector3.zero, Quaternion.identity).GetComponent<T>();
	}

	public static GameObject Spawn(GameObject prefab, Transform parent, Vector3 position, Quaternion rotation)
	{
		List<GameObject> list;
		GameObject gameObject;
		if (ObjectPool.instance.pooledObjects.TryGetValue(prefab, out list))
		{
			gameObject = null;
			if (list.Count > 0)
			{
				if (ObjectPool.gc.activePooling)
				{
					if (!prefab.GetComponent<Bullet>() && !prefab.GetComponent<Noise>())
					{
						if (!prefab.GetComponent<Item>())
						{
							if (prefab.GetComponent<StatusText>())
							{
								while (gameObject == null && list.Count > 0)
								{
									gameObject = list[0];
									list.RemoveAt(0);
								}
								if (gameObject != null)
								{
									Transform transform = gameObject.transform;
									transform.localPosition = position;
									transform.localRotation = rotation;
									gameObject.GetComponent<StatusText>().FakeSetActive();
									ObjectPool.instance.spawnedObjects.Add(gameObject, prefab);
									return gameObject;
								}
								goto IL_0699;
							}
							else if (prefab.GetComponent<StateIndicator>())
							{
								while (gameObject == null && list.Count > 0)
								{
									gameObject = list[0];
									list.RemoveAt(0);
								}
								if (gameObject != null)
								{
									Transform transform2 = gameObject.transform;
									transform2.localPosition = position;
									transform2.localRotation = rotation;
									gameObject.GetComponent<StateIndicator>().FakeSetActive();
									ObjectPool.instance.spawnedObjects.Add(gameObject, prefab);
									return gameObject;
								}
								goto IL_0699;
							}
							else if (prefab.GetComponent<LightTemp>())
							{
								while (gameObject == null && list.Count > 0)
								{
									gameObject = list[0];
									list.RemoveAt(0);
								}
								if (gameObject != null)
								{
									Transform transform3 = gameObject.transform;
									transform3.localPosition = position;
									transform3.localRotation = rotation;
									gameObject.GetComponent<LightTemp>().FakeSetActive();
									ObjectPool.instance.spawnedObjects.Add(gameObject, prefab);
									return gameObject;
								}
								goto IL_0699;
							}
							else if (prefab.GetComponent<Danger>())
							{
								while (gameObject == null && list.Count > 0)
								{
									gameObject = list[0];
									list.RemoveAt(0);
								}
								if (gameObject != null)
								{
									Transform transform4 = gameObject.transform;
									transform4.localPosition = position;
									transform4.localRotation = rotation;
									gameObject.GetComponent<Danger>().FakeSetActive();
									ObjectPool.instance.spawnedObjects.Add(gameObject, prefab);
									return gameObject;
								}
								goto IL_0699;
							}
							else if (prefab.GetComponent<SoundHelper>())
							{
								while (gameObject == null && list.Count > 0)
								{
									gameObject = list[0];
									list.RemoveAt(0);
								}
								if (gameObject != null)
								{
									Transform transform5 = gameObject.transform;
									transform5.localPosition = position;
									transform5.localRotation = rotation;
									gameObject.GetComponent<SoundHelper>().FakeSetActive();
									ObjectPool.instance.spawnedObjects.Add(gameObject, prefab);
									return gameObject;
								}
								goto IL_0699;
							}
							else
							{
								while (gameObject == null && list.Count > 0)
								{
									gameObject = list[0];
									list.RemoveAt(0);
								}
								if (gameObject != null)
								{
									Transform transform6 = gameObject.transform;
									transform6.localPosition = position;
									transform6.localRotation = rotation;
									gameObject.SetActive(true);
									ObjectPool.instance.spawnedObjects.Add(gameObject, prefab);
									return gameObject;
								}
								goto IL_0699;
							}
						}
					}
					while (gameObject == null && list.Count > 0)
					{
						gameObject = list[0];
						list.RemoveAt(0);
					}
					if (gameObject != null)
					{
						Transform transform7 = gameObject.transform;
						transform7.localPosition = position;
						transform7.localRotation = rotation;
						gameObject.GetComponent<PlayfieldObject>().FakeSetActive();
						ObjectPool.instance.spawnedObjects.Add(gameObject, prefab);
						return gameObject;
					}
				}
				else if (prefab.CompareTag("StatusText"))
				{
					while (gameObject == null && list.Count > 0)
					{
						gameObject = list[0];
						list.RemoveAt(0);
					}
					if (gameObject != null)
					{
						Transform transform8 = gameObject.transform;
						transform8.localPosition = position;
						transform8.localRotation = rotation;
						ObjectPool.instance.spawnedObjects.Add(gameObject, prefab);
						return gameObject;
					}
				}
				else if (prefab.CompareTag("ObjectInfo"))
				{
					while (gameObject == null && list.Count > 0)
					{
						gameObject = list[0];
						list.RemoveAt(0);
					}
					if (gameObject != null)
					{
						Transform transform9 = gameObject.transform;
						transform9.localPosition = position;
						transform9.localRotation = rotation;
						ObjectPool.instance.spawnedObjects.Add(gameObject, prefab);
						ObjectInfo component = gameObject.GetComponent<ObjectInfo>();
						component.canvas.enabled = true;
						component.isActive = true;
						component.fakeActive = true;
						return gameObject;
					}
				}
				else if (prefab.CompareTag("TalkText"))
				{
					while (gameObject == null && list.Count > 0)
					{
						gameObject = list[0];
						list.RemoveAt(0);
					}
					if (gameObject != null)
					{
						Transform transform10 = gameObject.transform;
						transform10.localPosition = position;
						transform10.localRotation = rotation;
						ObjectPool.instance.spawnedObjects.Add(gameObject, prefab);
						TalkText component2 = gameObject.GetComponent<TalkText>();
						component2.canvas.enabled = true;
						component2.isActive = true;
						component2.fakeActive = true;
						component2.setTalkTextTime = false;
						component2.textTimer = 3f;
						return gameObject;
					}
				}
				else if (prefab.CompareTag("StateIndicator"))
				{
					while (gameObject == null && list.Count > 0)
					{
						gameObject = list[0];
						list.RemoveAt(0);
					}
					if (gameObject != null)
					{
						Transform transform11 = gameObject.transform;
						transform11.localPosition = position;
						transform11.localRotation = rotation;
						gameObject.SetActive(true);
						ObjectPool.instance.spawnedObjects.Add(gameObject, prefab);
						return gameObject;
					}
				}
				else if (prefab.CompareTag("AgentHealthBar"))
				{
					while (gameObject == null && list.Count > 0)
					{
						gameObject = list[0];
						list.RemoveAt(0);
					}
					if (gameObject != null)
					{
						Transform transform12 = gameObject.transform;
						transform12.localPosition = position;
						transform12.localRotation = rotation;
						gameObject.SetActive(true);
						ObjectPool.instance.spawnedObjects.Add(gameObject, prefab);
						return gameObject;
					}
				}
				else if (prefab.CompareTag("UIAnim"))
				{
					while (gameObject == null && list.Count > 0)
					{
						gameObject = list[0];
						list.RemoveAt(0);
					}
					if (gameObject != null)
					{
						gameObject.transform.position = position;
						gameObject.SetActive(true);
						ObjectPool.instance.spawnedObjects.Add(gameObject, prefab);
						return gameObject;
					}
				}
				else if (prefab.CompareTag("LightTemp"))
				{
					while (gameObject == null && list.Count > 0)
					{
						gameObject = list[0];
						list.RemoveAt(0);
					}
					if (gameObject != null)
					{
						Transform transform13 = gameObject.transform;
						transform13.position = position;
						transform13.rotation = rotation;
						ObjectPool.instance.spawnedObjects.Add(gameObject, prefab);
						return gameObject;
					}
				}
				else
				{
					while (gameObject == null && list.Count > 0)
					{
						gameObject = list[0];
						list.RemoveAt(0);
					}
					if (gameObject != null)
					{
						Transform transform14 = gameObject.transform;
						transform14.localPosition = position;
						transform14.localRotation = rotation;
						gameObject.SetActive(true);
						ObjectPool.instance.spawnedObjects.Add(gameObject, prefab);
						return gameObject;
					}
				}
			}
			IL_0699:
			gameObject = global::UnityEngine.Object.Instantiate<GameObject>(prefab);
			Transform transform15 = gameObject.transform;
			transform15.localPosition = position;
			transform15.localRotation = rotation;
			ObjectPool.instance.spawnedObjects.Add(gameObject, prefab);
			if (prefab.CompareTag("Item"))
			{
				gameObject.SetActive(true);
			}
			if (ObjectPool.gc.debugMode && ObjectPool.gc.serverPlayer)
			{
				string text = "Spawn Object: ";
				GameObject gameObject2 = gameObject;
				Debug.LogError(text + ((gameObject2 != null) ? gameObject2.ToString() : null));
			}
			return gameObject;
		}
		gameObject = global::UnityEngine.Object.Instantiate<GameObject>(prefab);
		Transform component3 = gameObject.GetComponent<Transform>();
		component3.localPosition = position;
		component3.localRotation = rotation;
		return gameObject;
	}

	public static GameObject Spawn(GameObject prefab, Transform parent, Vector3 position)
	{
		return ObjectPool.Spawn(prefab, parent, position, Quaternion.identity);
	}

	public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
	{
		return ObjectPool.Spawn(prefab, null, position, rotation);
	}

	public static GameObject Spawn(GameObject prefab, Transform parent)
	{
		return ObjectPool.Spawn(prefab, parent, Vector3.zero, Quaternion.identity);
	}

	public static GameObject Spawn(GameObject prefab, Vector3 position)
	{
		return ObjectPool.Spawn(prefab, null, position, Quaternion.identity);
	}

	public static GameObject Spawn(GameObject prefab)
	{
		return ObjectPool.Spawn(prefab, null, Vector3.zero, Quaternion.identity);
	}

	public static void Recycle<T>(T obj) where T : Component
	{
		ObjectPool.Recycle(obj.gameObject);
	}

	public static void Recycle(GameObject obj)
	{
		GameObject gameObject;
		if (ObjectPool.instance.spawnedObjects.TryGetValue(obj, out gameObject))
		{
			ObjectPool.Recycle(obj, gameObject);
			return;
		}
		if (ObjectPool.gc.debugMode && ObjectPool.gc.serverPlayer)
		{
			Debug.LogError("Destroy Object: " + ((obj != null) ? obj.ToString() : null));
		}
		global::UnityEngine.Object.Destroy(obj);
	}

	private static void Recycle(GameObject obj, GameObject prefab)
	{
		if (ObjectPool.gc.activePooling)
		{
			if (prefab.GetComponent<Bullet>() || prefab.GetComponent<Noise>() || prefab.GetComponent<Item>())
			{
				obj.GetComponent<PlayfieldObject>().FakeSetInactive();
				ObjectPool.instance.pooledObjects[prefab].Add(obj);
				ObjectPool.instance.spawnedObjects.Remove(obj);
				return;
			}
			if (prefab.GetComponent<StatusText>())
			{
				obj.GetComponent<StatusText>().FakeSetInactive();
				ObjectPool.instance.pooledObjects[prefab].Add(obj);
				ObjectPool.instance.spawnedObjects.Remove(obj);
				return;
			}
			if (prefab.GetComponent<StateIndicator>())
			{
				obj.GetComponent<StateIndicator>().FakeSetInactive();
				ObjectPool.instance.pooledObjects[prefab].Add(obj);
				ObjectPool.instance.spawnedObjects.Remove(obj);
				return;
			}
			if (prefab.GetComponent<LightTemp>())
			{
				obj.GetComponent<LightTemp>().FakeSetInactive();
				ObjectPool.instance.pooledObjects[prefab].Add(obj);
				ObjectPool.instance.spawnedObjects.Remove(obj);
				obj.transform.SetParent(ObjectPool.instance.transform);
				return;
			}
			if (prefab.GetComponent<Danger>())
			{
				obj.GetComponent<Danger>().FakeSetInactive();
				ObjectPool.instance.pooledObjects[prefab].Add(obj);
				ObjectPool.instance.spawnedObjects.Remove(obj);
				return;
			}
			if (prefab.GetComponent<SoundHelper>())
			{
				obj.GetComponent<SoundHelper>().FakeSetInactive();
				ObjectPool.instance.pooledObjects[prefab].Add(obj);
				ObjectPool.instance.spawnedObjects.Remove(obj);
				return;
			}
			ObjectPool.instance.pooledObjects[prefab].Add(obj);
			ObjectPool.instance.spawnedObjects.Remove(obj);
			obj.SetActive(false);
			return;
		}
		else
		{
			if (prefab.CompareTag("StatusText"))
			{
				ObjectPool.instance.pooledObjects[prefab].Add(obj);
				ObjectPool.instance.spawnedObjects.Remove(obj);
				return;
			}
			if (prefab.CompareTag("ObjectInfo"))
			{
				ObjectPool.instance.pooledObjects[prefab].Add(obj);
				ObjectPool.instance.spawnedObjects.Remove(obj);
				ObjectInfo component = obj.GetComponent<ObjectInfo>();
				component.canvas.enabled = false;
				component.isActive = false;
				component.fakeActive = false;
				return;
			}
			if (prefab.CompareTag("TalkText"))
			{
				ObjectPool.instance.pooledObjects[prefab].Add(obj);
				ObjectPool.instance.spawnedObjects.Remove(obj);
				TalkText component2 = obj.GetComponent<TalkText>();
				component2.canvas.enabled = false;
				component2.isActive = false;
				component2.fakeActive = false;
				component2.setTalkTextTime = false;
				component2.textTimer = 3f;
				return;
			}
			if (prefab.CompareTag("StateIndicator"))
			{
				ObjectPool.instance.pooledObjects[prefab].Add(obj);
				ObjectPool.instance.spawnedObjects.Remove(obj);
				obj.SetActive(false);
				return;
			}
			if (prefab.CompareTag("AgentHealthBar"))
			{
				ObjectPool.instance.pooledObjects[prefab].Add(obj);
				ObjectPool.instance.spawnedObjects.Remove(obj);
				obj.transform.SetParent(ObjectPool.gc.agentHealthBarNest.transform);
				obj.SetActive(false);
				return;
			}
			if (prefab.CompareTag("UIAnim"))
			{
				ObjectPool.instance.pooledObjects[prefab].Add(obj);
				ObjectPool.instance.spawnedObjects.Remove(obj);
				obj.SetActive(false);
				return;
			}
			if (prefab.CompareTag("LightTemp"))
			{
				obj.GetComponent<LightTemp>().FakeSetInactive();
				ObjectPool.instance.pooledObjects[prefab].Add(obj);
				ObjectPool.instance.spawnedObjects.Remove(obj);
				obj.transform.SetParent(ObjectPool.instance.transform);
				return;
			}
			if (prefab.CompareTag("Item") || prefab.CompareTag("Fire") || prefab.CompareTag("Gas"))
			{
				if (ObjectPool.gc.multiplayerMode && !ObjectPool.gc.levelTransitioning)
				{
					ObjectPool.gc.poolsScene.RemovePlayfieldObject(obj, true);
					return;
				}
				ObjectPool.instance.pooledObjects[prefab].Add(obj);
				ObjectPool.instance.spawnedObjects.Remove(obj);
				obj.SetActive(false);
				if (ObjectPool.gc.multiplayerMode && ObjectPool.gc.serverPlayer)
				{
					NetworkServer.UnSpawn(obj);
					return;
				}
			}
			else
			{
				ObjectPool.instance.pooledObjects[prefab].Add(obj);
				ObjectPool.instance.spawnedObjects.Remove(obj);
				obj.SetActive(false);
			}
			return;
		}
	}

	public static void RecycleLate(GameObject obj)
	{
		GameObject gameObject;
		if (ObjectPool.instance.spawnedObjects.TryGetValue(obj, out gameObject))
		{
			ObjectPool.instance.pooledObjects[gameObject].Add(obj);
			ObjectPool.instance.spawnedObjects.Remove(obj);
			obj.SetActive(false);
			if (ObjectPool.gc.multiplayerMode && ObjectPool.gc.serverPlayer)
			{
				NetworkServer.UnSpawn(obj);
				return;
			}
		}
		else
		{
			if (ObjectPool.gc.debugMode && ObjectPool.gc.serverPlayer)
			{
				Debug.LogError("Destroy Object: " + ((obj != null) ? obj.ToString() : null));
			}
			global::UnityEngine.Object.Destroy(obj);
		}
	}

	public static void RecycleAll<T>(T prefab) where T : Component
	{
		ObjectPool.RecycleAll(prefab.gameObject);
	}

	public static void RecycleAll(GameObject prefab)
	{
		foreach (KeyValuePair<GameObject, GameObject> keyValuePair in ObjectPool.instance.spawnedObjects)
		{
			if (keyValuePair.Value == prefab)
			{
				ObjectPool.tempList.Add(keyValuePair.Key);
			}
		}
		for (int i = 0; i < ObjectPool.tempList.Count; i++)
		{
			ObjectPool.Recycle(ObjectPool.tempList[i]);
		}
		ObjectPool.tempList.Clear();
	}

	public static void RecycleAll()
	{
		ObjectPool.tempList.AddRange(ObjectPool.instance.spawnedObjects.Keys);
		for (int i = 0; i < ObjectPool.tempList.Count; i++)
		{
			ObjectPool.Recycle(ObjectPool.tempList[i]);
		}
		ObjectPool.tempList.Clear();
	}

	public static bool IsSpawned(GameObject obj)
	{
		return ObjectPool.instance.spawnedObjects.ContainsKey(obj);
	}

	public static int CountPooled<T>(T prefab) where T : Component
	{
		return ObjectPool.CountPooled(prefab.gameObject);
	}

	public static int CountPooled(GameObject prefab)
	{
		List<GameObject> list;
		if (ObjectPool.instance.pooledObjects.TryGetValue(prefab, out list))
		{
			return list.Count;
		}
		return 0;
	}

	public static int CountSpawned<T>(T prefab) where T : Component
	{
		return ObjectPool.CountSpawned(prefab.gameObject);
	}

	public static int CountSpawned(GameObject prefab)
	{
		int num = 0;
		foreach (GameObject gameObject in ObjectPool.instance.spawnedObjects.Values)
		{
			if (prefab == gameObject)
			{
				num++;
			}
		}
		return num;
	}

	public static int CountAllPooled()
	{
		int num = 0;
		foreach (List<GameObject> list in ObjectPool.instance.pooledObjects.Values)
		{
			num += list.Count;
		}
		return num;
	}

	public static List<GameObject> GetPooled(GameObject prefab, List<GameObject> list, bool appendList)
	{
		if (list == null)
		{
			list = new List<GameObject>();
		}
		if (!appendList)
		{
			list.Clear();
		}
		List<GameObject> list2;
		if (ObjectPool.instance.pooledObjects.TryGetValue(prefab, out list2))
		{
			list.AddRange(list2);
		}
		return list;
	}

	public static List<T> GetPooled<T>(T prefab, List<T> list, bool appendList) where T : Component
	{
		if (list == null)
		{
			list = new List<T>();
		}
		if (!appendList)
		{
			list.Clear();
		}
		List<GameObject> list2;
		if (ObjectPool.instance.pooledObjects.TryGetValue(prefab.gameObject, out list2))
		{
			for (int i = 0; i < list2.Count; i++)
			{
				list.Add(list2[i].GetComponent<T>());
			}
		}
		return list;
	}

	public static List<GameObject> GetSpawned(GameObject prefab, List<GameObject> list, bool appendList)
	{
		if (list == null)
		{
			list = new List<GameObject>();
		}
		if (!appendList)
		{
			list.Clear();
		}
		foreach (KeyValuePair<GameObject, GameObject> keyValuePair in ObjectPool.instance.spawnedObjects)
		{
			if (keyValuePair.Value == prefab)
			{
				list.Add(keyValuePair.Key);
			}
		}
		return list;
	}

	public static List<T> GetSpawned<T>(T prefab, List<T> list, bool appendList) where T : Component
	{
		if (list == null)
		{
			list = new List<T>();
		}
		if (!appendList)
		{
			list.Clear();
		}
		GameObject gameObject = prefab.gameObject;
		foreach (KeyValuePair<GameObject, GameObject> keyValuePair in ObjectPool.instance.spawnedObjects)
		{
			if (keyValuePair.Value == gameObject)
			{
				list.Add(keyValuePair.Key.GetComponent<T>());
			}
		}
		return list;
	}

	public static ObjectPool instance
	{
		get
		{
			if (ObjectPool._instance != null)
			{
				return ObjectPool._instance;
			}
			ObjectPool._instance = global::UnityEngine.Object.FindObjectOfType<ObjectPool>();
			if (ObjectPool._instance != null)
			{
				return ObjectPool._instance;
			}
			ObjectPool._instance = new GameObject("ObjectPool")
			{
				transform = 
				{
					localPosition = Vector3.zero,
					localRotation = Quaternion.identity,
					localScale = Vector3.one
				}
			}.AddComponent<ObjectPool>();
			return ObjectPool._instance;
		}
	}

	public enum StartupPoolMode
	{
		Awake,
		Start,
		CallManually
	}

	[Serializable]
	public class StartupPool
	{
		public int size;

		public GameObject prefab;
	}
}
