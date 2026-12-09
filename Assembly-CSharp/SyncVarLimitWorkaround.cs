using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Unity;
using UnityEngine;
using UnityEngine.Networking;

public class SyncVarLimitWorkaround : NetworkBehaviour
{
	private List<FieldInfoAndObject> stringFields = new List<FieldInfoAndObject>();

	private SyncListString strings = new SyncListString();

	private List<FieldInfoAndObject> floatFields = new List<FieldInfoAndObject>();

	private SyncListFloat floats = new SyncListFloat();

	private List<FieldInfoAndObject> intFields = new List<FieldInfoAndObject>();

	private SyncListInt ints = new SyncListInt();

	private List<FieldInfoAndObject> uintFields = new List<FieldInfoAndObject>();

	private SyncListUInt uints = new SyncListUInt();

	private List<FieldInfoAndObject> longFields = new List<FieldInfoAndObject>();

	private SyncListLongWrapper longs = new SyncListLongWrapper();

	private List<FieldInfoAndObject> boolFields = new List<FieldInfoAndObject>();

	private SyncListBool bools = new SyncListBool();

	private Agent agent;

	private static int kListstrings = -1734101005;

	private static int kListfloats;

	private static int kListints;

	private static int kListuints;

	private static int kListlongs;

	private static int kListbools;

	public static List<FieldInfo> GetFieldsWithAttribute(Type objectType, Type attributeType)
	{
		List<FieldInfo> list = new List<FieldInfo>();
		Func<FieldInfo, bool> <>9__0;
		do
		{
			IEnumerable<FieldInfo> fields = objectType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			Func<FieldInfo, bool> func;
			if ((func = <>9__0) == null)
			{
				func = (<>9__0 = (FieldInfo field) => field.IsDefined(attributeType, true));
			}
			IEnumerable<FieldInfo> enumerable = fields.Where<FieldInfo>(func);
			list.AddRange(enumerable);
			objectType = objectType.BaseType;
		}
		while (!(objectType == null));
		return list;
	}

	private void Awake()
	{
		foreach (NetworkBehaviour networkBehaviour in base.GetComponents<NetworkBehaviour>())
		{
			foreach (FieldInfo fieldInfo in SyncVarLimitWorkaround.GetFieldsWithAttribute(networkBehaviour.GetType(), typeof(SyncVar_Attribute)))
			{
				if (fieldInfo.FieldType == typeof(string))
				{
					this.stringFields.Add(new FieldInfoAndObject(fieldInfo, networkBehaviour));
				}
				else if (fieldInfo.FieldType == typeof(float))
				{
					this.floatFields.Add(new FieldInfoAndObject(fieldInfo, networkBehaviour));
				}
				else if (fieldInfo.FieldType == typeof(int))
				{
					this.intFields.Add(new FieldInfoAndObject(fieldInfo, networkBehaviour));
				}
				else if (fieldInfo.FieldType == typeof(uint))
				{
					this.uintFields.Add(new FieldInfoAndObject(fieldInfo, networkBehaviour));
				}
				else if (fieldInfo.FieldType == typeof(long))
				{
					this.longFields.Add(new FieldInfoAndObject(fieldInfo, networkBehaviour));
				}
				else if (fieldInfo.FieldType == typeof(bool))
				{
					this.boolFields.Add(new FieldInfoAndObject(fieldInfo, networkBehaviour));
				}
				else
				{
					string text = "Unsupported [SyncVar_] type: ";
					FieldInfo fieldInfo2 = fieldInfo;
					Debug.LogError(text + ((fieldInfo2 != null) ? fieldInfo2.ToString() : null));
				}
			}
		}
		this.agent = base.GetComponent<Agent>();
		this.strings.InitializeBehaviour(this, SyncVarLimitWorkaround.kListstrings);
		this.floats.InitializeBehaviour(this, SyncVarLimitWorkaround.kListfloats);
		this.ints.InitializeBehaviour(this, SyncVarLimitWorkaround.kListints);
		this.uints.InitializeBehaviour(this, SyncVarLimitWorkaround.kListuints);
		this.longs.InitializeBehaviour(this, SyncVarLimitWorkaround.kListlongs);
		this.bools.InitializeBehaviour(this, SyncVarLimitWorkaround.kListbools);
	}

	public override void OnStartServer()
	{
		foreach (FieldInfoAndObject fieldInfoAndObject in this.stringFields)
		{
			this.strings.Add((string)fieldInfoAndObject.field.GetValue(fieldInfoAndObject.obj));
		}
		foreach (FieldInfoAndObject fieldInfoAndObject2 in this.floatFields)
		{
			this.floats.Add((float)fieldInfoAndObject2.field.GetValue(fieldInfoAndObject2.obj));
		}
		foreach (FieldInfoAndObject fieldInfoAndObject3 in this.intFields)
		{
			this.ints.Add((int)fieldInfoAndObject3.field.GetValue(fieldInfoAndObject3.obj));
		}
		foreach (FieldInfoAndObject fieldInfoAndObject4 in this.uintFields)
		{
			this.uints.Add((uint)fieldInfoAndObject4.field.GetValue(fieldInfoAndObject4.obj));
		}
		foreach (FieldInfoAndObject fieldInfoAndObject5 in this.longFields)
		{
			this.longs.Add(new LongWrapper((long)fieldInfoAndObject5.field.GetValue(fieldInfoAndObject5.obj)));
		}
		foreach (FieldInfoAndObject fieldInfoAndObject6 in this.boolFields)
		{
			this.bools.Add((bool)fieldInfoAndObject6.field.GetValue(fieldInfoAndObject6.obj));
		}
	}

	[ServerCallback]
	private void Update()
	{
		if (!NetworkServer.active)
		{
			return;
		}
		if (!this.agent.isDummy && !this.agent.objectAgent)
		{
			for (int i = 0; i < this.stringFields.Count; i++)
			{
				FieldInfoAndObject fieldInfoAndObject = this.stringFields[i];
				string text = (string)fieldInfoAndObject.field.GetValue(fieldInfoAndObject.obj);
				if (this.strings[i] != text)
				{
					this.strings[i] = text;
				}
			}
			for (int j = 0; j < this.floatFields.Count; j++)
			{
				FieldInfoAndObject fieldInfoAndObject2 = this.floatFields[j];
				float num = (float)fieldInfoAndObject2.field.GetValue(fieldInfoAndObject2.obj);
				if (this.floats[j] != num)
				{
					this.floats[j] = num;
				}
			}
			for (int k = 0; k < this.intFields.Count; k++)
			{
				FieldInfoAndObject fieldInfoAndObject3 = this.intFields[k];
				int num2 = (int)fieldInfoAndObject3.field.GetValue(fieldInfoAndObject3.obj);
				if (this.ints[k] != num2)
				{
					this.ints[k] = num2;
				}
			}
			for (int l = 0; l < this.uintFields.Count; l++)
			{
				FieldInfoAndObject fieldInfoAndObject4 = this.uintFields[l];
				uint num3 = (uint)fieldInfoAndObject4.field.GetValue(fieldInfoAndObject4.obj);
				if (this.uints[l] != num3)
				{
					this.uints[l] = num3;
				}
			}
			for (int m = 0; m < this.longFields.Count; m++)
			{
				FieldInfoAndObject fieldInfoAndObject5 = this.longFields[m];
				long num4 = (long)fieldInfoAndObject5.field.GetValue(fieldInfoAndObject5.obj);
				if (this.longs[m].value != num4)
				{
					this.longs[m] = new LongWrapper(num4);
				}
			}
			for (int n = 0; n < this.boolFields.Count; n++)
			{
				FieldInfoAndObject fieldInfoAndObject6 = this.boolFields[n];
				bool flag = (bool)fieldInfoAndObject6.field.GetValue(fieldInfoAndObject6.obj);
				if (this.bools[n] != flag)
				{
					this.bools[n] = flag;
				}
			}
		}
	}

	public override void OnStartClient()
	{
		SyncListString syncListString = this.strings;
		syncListString.Callback = (SyncList<string>.SyncListChanged)Delegate.Combine(syncListString.Callback, new SyncList<string>.SyncListChanged(this.OnStringsChanged));
		for (int i = 0; i < this.strings.Count; i++)
		{
			this.OnStringsChanged(SyncList<string>.Operation.OP_ADD, i);
		}
		SyncListFloat syncListFloat = this.floats;
		syncListFloat.Callback = (SyncList<float>.SyncListChanged)Delegate.Combine(syncListFloat.Callback, new SyncList<float>.SyncListChanged(this.OnFloatsChanged));
		for (int j = 0; j < this.floats.Count; j++)
		{
			this.OnFloatsChanged(SyncList<float>.Operation.OP_ADD, j);
		}
		SyncListInt syncListInt = this.ints;
		syncListInt.Callback = (SyncList<int>.SyncListChanged)Delegate.Combine(syncListInt.Callback, new SyncList<int>.SyncListChanged(this.OnIntsChanged));
		for (int k = 0; k < this.ints.Count; k++)
		{
			this.OnIntsChanged(SyncList<int>.Operation.OP_ADD, k);
		}
		SyncListUInt syncListUInt = this.uints;
		syncListUInt.Callback = (SyncList<uint>.SyncListChanged)Delegate.Combine(syncListUInt.Callback, new SyncList<uint>.SyncListChanged(this.OnUIntsChanged));
		for (int l = 0; l < this.uints.Count; l++)
		{
			this.OnUIntsChanged(SyncList<uint>.Operation.OP_ADD, l);
		}
		SyncListLongWrapper syncListLongWrapper = this.longs;
		syncListLongWrapper.Callback = (SyncList<LongWrapper>.SyncListChanged)Delegate.Combine(syncListLongWrapper.Callback, new SyncList<LongWrapper>.SyncListChanged(this.OnLongsChanged));
		for (int m = 0; m < (int)this.longs.Count; m++)
		{
			this.OnLongsChanged(SyncList<LongWrapper>.Operation.OP_ADD, m);
		}
		SyncListBool syncListBool = this.bools;
		syncListBool.Callback = (SyncList<bool>.SyncListChanged)Delegate.Combine(syncListBool.Callback, new SyncList<bool>.SyncListChanged(this.OnBoolsChanged));
		for (int n = 0; n < this.bools.Count; n++)
		{
			this.OnBoolsChanged(SyncList<bool>.Operation.OP_ADD, n);
		}
	}

	private void OnStringsChanged(SyncList<string>.Operation op, int index)
	{
		FieldInfoAndObject fieldInfoAndObject = this.stringFields[index];
		string text = this.strings[index];
		fieldInfoAndObject.field.SetValue(fieldInfoAndObject.obj, text);
	}

	private void OnFloatsChanged(SyncList<float>.Operation op, int index)
	{
		FieldInfoAndObject fieldInfoAndObject = this.floatFields[index];
		float num = this.floats[index];
		fieldInfoAndObject.field.SetValue(fieldInfoAndObject.obj, num);
	}

	private void OnIntsChanged(SyncList<int>.Operation op, int index)
	{
		FieldInfoAndObject fieldInfoAndObject = this.intFields[index];
		int num = this.ints[index];
		fieldInfoAndObject.field.SetValue(fieldInfoAndObject.obj, num);
	}

	private void OnUIntsChanged(SyncList<uint>.Operation op, int index)
	{
		FieldInfoAndObject fieldInfoAndObject = this.uintFields[index];
		uint num = this.uints[index];
		fieldInfoAndObject.field.SetValue(fieldInfoAndObject.obj, num);
	}

	private void OnLongsChanged(SyncList<LongWrapper>.Operation op, int index)
	{
		FieldInfoAndObject fieldInfoAndObject = this.longFields[index];
		long value = this.longs[index].value;
		fieldInfoAndObject.field.SetValue(fieldInfoAndObject.obj, value);
	}

	private void OnBoolsChanged(SyncList<bool>.Operation op, int index)
	{
		FieldInfoAndObject fieldInfoAndObject = this.boolFields[index];
		bool flag = this.bools[index];
		fieldInfoAndObject.field.SetValue(fieldInfoAndObject.obj, flag);
	}

	private void UNetVersion()
	{
	}

	protected static void InvokeSyncListstrings(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("SyncList strings called on server.");
			return;
		}
		((SyncVarLimitWorkaround)obj).strings.HandleMsg(reader);
	}

	protected static void InvokeSyncListfloats(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("SyncList floats called on server.");
			return;
		}
		((SyncVarLimitWorkaround)obj).floats.HandleMsg(reader);
	}

	protected static void InvokeSyncListints(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("SyncList ints called on server.");
			return;
		}
		((SyncVarLimitWorkaround)obj).ints.HandleMsg(reader);
	}

	protected static void InvokeSyncListuints(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("SyncList uints called on server.");
			return;
		}
		((SyncVarLimitWorkaround)obj).uints.HandleMsg(reader);
	}

	protected static void InvokeSyncListlongs(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("SyncList longs called on server.");
			return;
		}
		((SyncVarLimitWorkaround)obj).longs.HandleMsg(reader);
	}

	protected static void InvokeSyncListbools(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("SyncList bools called on server.");
			return;
		}
		((SyncVarLimitWorkaround)obj).bools.HandleMsg(reader);
	}

	static SyncVarLimitWorkaround()
	{
		NetworkBehaviour.RegisterSyncListDelegate(typeof(SyncVarLimitWorkaround), SyncVarLimitWorkaround.kListstrings, new NetworkBehaviour.CmdDelegate(SyncVarLimitWorkaround.InvokeSyncListstrings));
		SyncVarLimitWorkaround.kListfloats = 1504059910;
		NetworkBehaviour.RegisterSyncListDelegate(typeof(SyncVarLimitWorkaround), SyncVarLimitWorkaround.kListfloats, new NetworkBehaviour.CmdDelegate(SyncVarLimitWorkaround.InvokeSyncListfloats));
		SyncVarLimitWorkaround.kListints = 1632939667;
		NetworkBehaviour.RegisterSyncListDelegate(typeof(SyncVarLimitWorkaround), SyncVarLimitWorkaround.kListints, new NetworkBehaviour.CmdDelegate(SyncVarLimitWorkaround.InvokeSyncListints));
		SyncVarLimitWorkaround.kListuints = -907550198;
		NetworkBehaviour.RegisterSyncListDelegate(typeof(SyncVarLimitWorkaround), SyncVarLimitWorkaround.kListuints, new NetworkBehaviour.CmdDelegate(SyncVarLimitWorkaround.InvokeSyncListuints));
		SyncVarLimitWorkaround.kListlongs = -915683544;
		NetworkBehaviour.RegisterSyncListDelegate(typeof(SyncVarLimitWorkaround), SyncVarLimitWorkaround.kListlongs, new NetworkBehaviour.CmdDelegate(SyncVarLimitWorkaround.InvokeSyncListlongs));
		SyncVarLimitWorkaround.kListbools = -924917638;
		NetworkBehaviour.RegisterSyncListDelegate(typeof(SyncVarLimitWorkaround), SyncVarLimitWorkaround.kListbools, new NetworkBehaviour.CmdDelegate(SyncVarLimitWorkaround.InvokeSyncListbools));
		NetworkCRC.RegisterBehaviour("SyncVarLimitWorkaround", 0);
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		if (forceAll)
		{
			SyncListString.WriteInstance(writer, this.strings);
			SyncListFloat.WriteInstance(writer, this.floats);
			SyncListInt.WriteInstance(writer, this.ints);
			SyncListUInt.WriteInstance(writer, this.uints);
			GeneratedNetworkCode._WriteStructSyncListLongWrapper_None(writer, this.longs);
			SyncListBool.WriteInstance(writer, this.bools);
			return true;
		}
		bool flag = false;
		if ((base.syncVarDirtyBits & 1U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			SyncListString.WriteInstance(writer, this.strings);
		}
		if ((base.syncVarDirtyBits & 2U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			SyncListFloat.WriteInstance(writer, this.floats);
		}
		if ((base.syncVarDirtyBits & 4U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			SyncListInt.WriteInstance(writer, this.ints);
		}
		if ((base.syncVarDirtyBits & 8U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			SyncListUInt.WriteInstance(writer, this.uints);
		}
		if ((base.syncVarDirtyBits & 16U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			GeneratedNetworkCode._WriteStructSyncListLongWrapper_None(writer, this.longs);
		}
		if ((base.syncVarDirtyBits & 32U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			SyncListBool.WriteInstance(writer, this.bools);
		}
		if (!flag)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		if (initialState)
		{
			SyncListString.ReadReference(reader, this.strings);
			SyncListFloat.ReadReference(reader, this.floats);
			SyncListInt.ReadReference(reader, this.ints);
			SyncListUInt.ReadReference(reader, this.uints);
			GeneratedNetworkCode._ReadStructSyncListLongWrapper_None(reader, this.longs);
			SyncListBool.ReadReference(reader, this.bools);
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1) != 0)
		{
			SyncListString.ReadReference(reader, this.strings);
		}
		if ((num & 2) != 0)
		{
			SyncListFloat.ReadReference(reader, this.floats);
		}
		if ((num & 4) != 0)
		{
			SyncListInt.ReadReference(reader, this.ints);
		}
		if ((num & 8) != 0)
		{
			SyncListUInt.ReadReference(reader, this.uints);
		}
		if ((num & 16) != 0)
		{
			GeneratedNetworkCode._ReadStructSyncListLongWrapper_None(reader, this.longs);
		}
		if ((num & 32) != 0)
		{
			SyncListBool.ReadReference(reader, this.bools);
		}
	}

	public override void PreStartClient()
	{
	}
}
