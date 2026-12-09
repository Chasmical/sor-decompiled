using System;
using UnityEngine.Networking;

public class SyncListLongWrapper : SyncListStruct<LongWrapper>
{
	public override void SerializeItem(NetworkWriter writer, LongWrapper item)
	{
		writer.WritePackedUInt64((ulong)item.value);
	}

	public override LongWrapper DeserializeItem(NetworkReader reader)
	{
		return new LongWrapper
		{
			value = (long)reader.ReadPackedUInt64()
		};
	}
}
