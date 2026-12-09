using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Epic.OnlineServices
{
	public sealed class Helper
	{
		private static Dictionary<ulong, Helper.Allocation> s_Allocations = new Dictionary<ulong, Helper.Allocation>();

		private static Dictionary<ulong, Helper.PinnedBuffer> s_PinnedBuffers = new Dictionary<ulong, Helper.PinnedBuffer>();

		private static Dictionary<IntPtr, Helper.DelegateHolder> s_Callbacks = new Dictionary<IntPtr, Helper.DelegateHolder>();

		private static Dictionary<string, Helper.DelegateHolder> s_StaticCallbacks = new Dictionary<string, Helper.DelegateHolder>();

		private static long s_LastClientDataId = 0L;

		private static Dictionary<IntPtr, object> s_ClientDatas = new Dictionary<IntPtr, object>();

		internal static void AddCallback(out IntPtr clientDataAddress, object clientData, Delegate publicDelegate, Delegate privateDelegate, params Delegate[] structDelegates)
		{
			Dictionary<IntPtr, Helper.DelegateHolder> dictionary = Helper.s_Callbacks;
			lock (dictionary)
			{
				clientDataAddress = Helper.AddClientData(clientData);
				Helper.s_Callbacks.Add(clientDataAddress, new Helper.DelegateHolder(publicDelegate, privateDelegate, structDelegates));
			}
		}

		private static void RemoveCallback(IntPtr clientDataAddress)
		{
			Dictionary<IntPtr, Helper.DelegateHolder> dictionary = Helper.s_Callbacks;
			lock (dictionary)
			{
				Helper.s_Callbacks.Remove(clientDataAddress);
				Helper.RemoveClientData(clientDataAddress);
			}
		}

		internal static bool TryGetCallback<TCallbackInfoInternal, TCallback, TCallbackInfo>(ref TCallbackInfoInternal callbackInfoInternal, out TCallback callback, out TCallbackInfo callbackInfo) where TCallbackInfoInternal : struct, ICallbackInfoInternal, IGettable<TCallbackInfo> where TCallback : class where TCallbackInfo : struct, ICallbackInfo
		{
			IntPtr intPtr;
			Helper.Get<TCallbackInfoInternal, TCallbackInfo>(ref callbackInfoInternal, out callbackInfo, out intPtr);
			callback = default(TCallback);
			Dictionary<IntPtr, Helper.DelegateHolder> dictionary = Helper.s_Callbacks;
			lock (dictionary)
			{
				Helper.DelegateHolder delegateHolder;
				if (Helper.s_Callbacks.TryGetValue(intPtr, out delegateHolder))
				{
					callback = delegateHolder.Public as TCallback;
					return callback != null;
				}
			}
			return false;
		}

		internal static bool TryGetAndRemoveCallback<TCallbackInfoInternal, TCallback, TCallbackInfo>(ref TCallbackInfoInternal callbackInfoInternal, out TCallback callback, out TCallbackInfo callbackInfo) where TCallbackInfoInternal : struct, ICallbackInfoInternal, IGettable<TCallbackInfo> where TCallback : class where TCallbackInfo : struct, ICallbackInfo
		{
			IntPtr intPtr;
			Helper.Get<TCallbackInfoInternal, TCallbackInfo>(ref callbackInfoInternal, out callbackInfo, out intPtr);
			callback = default(TCallback);
			Dictionary<IntPtr, Helper.DelegateHolder> dictionary = Helper.s_Callbacks;
			lock (dictionary)
			{
				Helper.DelegateHolder delegateHolder;
				if (Helper.s_Callbacks.TryGetValue(intPtr, out delegateHolder))
				{
					callback = delegateHolder.Public as TCallback;
					if (callback != null)
					{
						if (delegateHolder.NotificationId == null && callbackInfo.GetResultCode() != null && Common.IsOperationComplete(callbackInfo.GetResultCode().Value))
						{
							Helper.RemoveCallback(intPtr);
						}
						return true;
					}
				}
			}
			return false;
		}

		internal static bool TryGetStructCallback<TCallbackInfoInternal, TCallback, TCallbackInfo>(ref TCallbackInfoInternal callbackInfoInternal, out TCallback callback, out TCallbackInfo callbackInfo) where TCallbackInfoInternal : struct, ICallbackInfoInternal, IGettable<TCallbackInfo> where TCallback : class where TCallbackInfo : struct
		{
			IntPtr intPtr;
			Helper.Get<TCallbackInfoInternal, TCallbackInfo>(ref callbackInfoInternal, out callbackInfo, out intPtr);
			callback = default(TCallback);
			Dictionary<IntPtr, Helper.DelegateHolder> dictionary = Helper.s_Callbacks;
			lock (dictionary)
			{
				Helper.DelegateHolder delegateHolder;
				if (Helper.s_Callbacks.TryGetValue(intPtr, out delegateHolder))
				{
					callback = delegateHolder.StructDelegates.FirstOrDefault<Delegate>((Delegate structDelegate) => structDelegate.GetType() == typeof(TCallback)) as TCallback;
					if (callback != null)
					{
						return true;
					}
				}
			}
			return false;
		}

		internal static void RemoveCallbackByNotificationId(ulong notificationId)
		{
			Dictionary<IntPtr, Helper.DelegateHolder> dictionary = Helper.s_Callbacks;
			lock (dictionary)
			{
				Helper.RemoveCallback(Helper.s_Callbacks.SingleOrDefault<KeyValuePair<IntPtr, Helper.DelegateHolder>>(delegate(KeyValuePair<IntPtr, Helper.DelegateHolder> pair)
				{
					if (pair.Value.NotificationId != null)
					{
						ulong? notificationId2 = pair.Value.NotificationId;
						ulong notificationId3 = notificationId;
						return (notificationId2.GetValueOrDefault() == notificationId3) & (notificationId2 != null);
					}
					return false;
				}).Key);
			}
		}

		internal static void AddStaticCallback(string key, Delegate publicDelegate, Delegate privateDelegate)
		{
			Dictionary<string, Helper.DelegateHolder> dictionary = Helper.s_StaticCallbacks;
			lock (dictionary)
			{
				Helper.s_StaticCallbacks.Remove(key);
				Helper.s_StaticCallbacks.Add(key, new Helper.DelegateHolder(publicDelegate, privateDelegate, Array.Empty<Delegate>()));
			}
		}

		internal static bool TryGetStaticCallback<TCallback>(string key, out TCallback callback) where TCallback : class
		{
			callback = default(TCallback);
			Dictionary<string, Helper.DelegateHolder> dictionary = Helper.s_StaticCallbacks;
			lock (dictionary)
			{
				Helper.DelegateHolder delegateHolder;
				if (Helper.s_StaticCallbacks.TryGetValue(key, out delegateHolder))
				{
					callback = delegateHolder.Public as TCallback;
					if (callback != null)
					{
						return true;
					}
				}
			}
			return false;
		}

		internal static void AssignNotificationIdToCallback(IntPtr clientDataAddress, ulong notificationId)
		{
			if (notificationId == 0UL)
			{
				Helper.RemoveCallback(clientDataAddress);
				return;
			}
			Dictionary<IntPtr, Helper.DelegateHolder> dictionary = Helper.s_Callbacks;
			lock (dictionary)
			{
				Helper.DelegateHolder delegateHolder;
				if (Helper.s_Callbacks.TryGetValue(clientDataAddress, out delegateHolder))
				{
					delegateHolder.NotificationId = new ulong?(notificationId);
				}
			}
		}

		private static IntPtr AddClientData(object clientData)
		{
			Dictionary<IntPtr, object> dictionary = Helper.s_ClientDatas;
			IntPtr intPtr2;
			lock (dictionary)
			{
				long num = (Helper.s_LastClientDataId += 1L);
				IntPtr intPtr = new IntPtr(num);
				Helper.s_ClientDatas.Add(intPtr, clientData);
				intPtr2 = intPtr;
			}
			return intPtr2;
		}

		private static void RemoveClientData(IntPtr clientDataAddress)
		{
			Dictionary<IntPtr, object> dictionary = Helper.s_ClientDatas;
			lock (dictionary)
			{
				Helper.s_ClientDatas.Remove(clientDataAddress);
			}
		}

		private static object GetClientData(IntPtr clientDataAddress)
		{
			Dictionary<IntPtr, object> dictionary = Helper.s_ClientDatas;
			object obj2;
			lock (dictionary)
			{
				object obj;
				Helper.s_ClientDatas.TryGetValue(clientDataAddress, out obj);
				obj2 = obj;
			}
			return obj2;
		}

		private static void Convert<THandle>(IntPtr from, out THandle to) where THandle : Handle, new()
		{
			to = default(THandle);
			if (from != IntPtr.Zero)
			{
				to = new THandle();
				to.InnerHandle = from;
			}
		}

		private static void Convert(Handle from, out IntPtr to)
		{
			to = IntPtr.Zero;
			if (from != null)
			{
				to = from.InnerHandle;
			}
		}

		private static void Convert(byte[] from, out string to)
		{
			to = null;
			if (from == null)
			{
				return;
			}
			to = Encoding.ASCII.GetString(from, 0, Helper.GetAnsiStringLength(from));
		}

		private static void Convert(string from, out byte[] to, int fromLength)
		{
			if (from == null)
			{
				from = "";
			}
			to = new byte[fromLength];
			Encoding.ASCII.GetBytes(from, 0, from.Length, to, 0);
			to[from.Length] = 0;
		}

		private static void Convert<TArray>(TArray[] from, out int to)
		{
			to = 0;
			if (from != null)
			{
				to = from.Length;
			}
		}

		private static void Convert<TArray>(TArray[] from, out uint to)
		{
			to = 0U;
			if (from != null)
			{
				to = (uint)from.Length;
			}
		}

		private static void Convert<TArray>(ArraySegment<TArray> from, out int to)
		{
			to = from.Count;
		}

		private static void Convert<T>(ArraySegment<T> from, out uint to)
		{
			to = (uint)from.Count;
		}

		private static void Convert(int from, out bool to)
		{
			to = from != 0;
		}

		private static void Convert(bool from, out int to)
		{
			to = (from ? 1 : 0);
		}

		private static void Convert(DateTimeOffset? from, out long to)
		{
			to = -1L;
			if (from != null)
			{
				DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
				long num = (from.Value.UtcDateTime - dateTime).Ticks / 10000000L;
				to = num;
			}
		}

		private static void Convert(long from, out DateTimeOffset? to)
		{
			to = null;
			if (from >= 0L)
			{
				DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
				long num = from * 10000000L;
				to = new DateTimeOffset?(new DateTimeOffset(dateTime.Ticks + num, TimeSpan.Zero));
			}
		}

		internal static void Get<TArray>(TArray[] from, out int to)
		{
			Helper.Convert<TArray>(from, out to);
		}

		internal static void Get<TArray>(TArray[] from, out uint to)
		{
			Helper.Convert<TArray>(from, out to);
		}

		internal static void Get<TArray>(ArraySegment<TArray> from, out uint to)
		{
			Helper.Convert<TArray>(from, out to);
		}

		internal static void Get<TTo>(IntPtr from, out TTo to) where TTo : Handle, new()
		{
			Helper.Convert<TTo>(from, out to);
		}

		internal static void Get<TFrom, TTo>(ref TFrom from, out TTo to) where TFrom : struct, IGettable<TTo> where TTo : struct
		{
			from.Get(out to);
		}

		internal static void Get(int from, out bool to)
		{
			Helper.Convert(from, out to);
		}

		internal static void Get(bool from, out int to)
		{
			Helper.Convert(from, out to);
		}

		internal static void Get(long from, out DateTimeOffset? to)
		{
			Helper.Convert(from, out to);
		}

		internal static void Get<TTo>(IntPtr from, out TTo[] to, int arrayLength, bool isArrayItemAllocated)
		{
			Helper.GetAllocation<TTo>(from, out to, arrayLength, isArrayItemAllocated);
		}

		internal static void Get<TTo>(IntPtr from, out TTo[] to, uint arrayLength, bool isArrayItemAllocated)
		{
			Helper.GetAllocation<TTo>(from, out to, (int)arrayLength, isArrayItemAllocated);
		}

		internal static void Get<TTo>(IntPtr from, out TTo[] to, int arrayLength)
		{
			Helper.GetAllocation<TTo>(from, out to, arrayLength, !typeof(TTo).IsValueType);
		}

		internal static void Get<TTo>(IntPtr from, out TTo[] to, uint arrayLength)
		{
			Helper.GetAllocation<TTo>(from, out to, (int)arrayLength, !typeof(TTo).IsValueType);
		}

		internal static void Get(IntPtr from, out ArraySegment<byte> to, uint arrayLength)
		{
			to = default(ArraySegment<byte>);
			if (arrayLength != 0U)
			{
				byte[] array = new byte[arrayLength];
				Marshal.Copy(from, array, 0, (int)arrayLength);
				to = new ArraySegment<byte>(array);
			}
		}

		internal static void GetHandle<THandle>(IntPtr from, out THandle[] to, uint arrayLength) where THandle : Handle, new()
		{
			Helper.GetAllocation<THandle>(from, out to, (int)arrayLength);
		}

		internal static void Get<TFrom, TTo>(TFrom[] from, out TTo[] to) where TFrom : struct, IGettable<TTo> where TTo : struct
		{
			to = Helper.GetDefault<TTo[]>();
			if (from != null)
			{
				to = new TTo[from.Length];
				for (int i = 0; i < from.Length; i++)
				{
					from[i].Get(out to[i]);
				}
			}
		}

		internal static void Get<TFrom, TTo>(IntPtr from, out TTo[] to, int arrayLength) where TFrom : struct, IGettable<TTo> where TTo : struct
		{
			TFrom[] array;
			Helper.Get<TFrom>(from, out array, arrayLength);
			Helper.Get<TFrom, TTo>(array, out to);
		}

		internal static void Get<TFrom, TTo>(IntPtr from, out TTo[] to, uint arrayLength) where TFrom : struct, IGettable<TTo> where TTo : struct
		{
			Helper.Get<TFrom, TTo>(from, out to, (int)arrayLength);
		}

		internal static void Get<TTo>(IntPtr from, out TTo? to) where TTo : struct
		{
			Helper.GetAllocation<TTo>(from, out to);
		}

		internal static void Get(byte[] from, out string to)
		{
			Helper.Convert(from, out to);
		}

		internal static void Get(IntPtr from, out object to)
		{
			to = Helper.GetClientData(from);
		}

		internal static void Get(IntPtr from, out Utf8String to)
		{
			Helper.GetAllocation(from, out to);
		}

		internal static void Get<T, TEnum>(T from, out T to, TEnum currentEnum, TEnum expectedEnum)
		{
			to = Helper.GetDefault<T>();
			if ((int)((object)currentEnum) == (int)((object)expectedEnum))
			{
				to = from;
			}
		}

		internal static void Get<TFrom, TTo, TEnum>(ref TFrom from, out TTo to, TEnum currentEnum, TEnum expectedEnum) where TFrom : struct, IGettable<TTo> where TTo : struct
		{
			to = Helper.GetDefault<TTo>();
			if ((int)((object)currentEnum) == (int)((object)expectedEnum))
			{
				Helper.Get<TFrom, TTo>(ref from, out to);
			}
		}

		internal static void Get<TEnum>(int from, out bool? to, TEnum currentEnum, TEnum expectedEnum)
		{
			to = Helper.GetDefault<bool?>();
			if ((int)((object)currentEnum) == (int)((object)expectedEnum))
			{
				bool flag;
				Helper.Convert(from, out flag);
				to = new bool?(flag);
			}
		}

		internal static void Get<TFrom, TEnum>(TFrom from, out TFrom? to, TEnum currentEnum, TEnum expectedEnum) where TFrom : struct
		{
			to = Helper.GetDefault<TFrom?>();
			if ((int)((object)currentEnum) == (int)((object)expectedEnum))
			{
				to = new TFrom?(from);
			}
		}

		internal static void Get<TFrom, TEnum>(IntPtr from, out TFrom to, TEnum currentEnum, TEnum expectedEnum) where TFrom : Handle, new()
		{
			to = Helper.GetDefault<TFrom>();
			if ((int)((object)currentEnum) == (int)((object)expectedEnum))
			{
				Helper.Get<TFrom>(from, out to);
			}
		}

		internal static void Get<TEnum>(IntPtr from, out IntPtr? to, TEnum currentEnum, TEnum expectedEnum)
		{
			to = Helper.GetDefault<IntPtr?>();
			if ((int)((object)currentEnum) == (int)((object)expectedEnum))
			{
				Helper.Get<IntPtr>(from, out to);
			}
		}

		internal static void Get<TEnum>(IntPtr from, out Utf8String to, TEnum currentEnum, TEnum expectedEnum)
		{
			to = Helper.GetDefault<Utf8String>();
			if ((int)((object)currentEnum) == (int)((object)expectedEnum))
			{
				Helper.Get(from, out to);
			}
		}

		internal static void Get<TFrom, TTo>(IntPtr from, out TTo to) where TFrom : struct, IGettable<TTo> where TTo : struct
		{
			to = Helper.GetDefault<TTo>();
			TFrom? tfrom;
			Helper.Get<TFrom>(from, out tfrom);
			if (tfrom != null)
			{
				TFrom value = tfrom.Value;
				value.Get(out to);
			}
		}

		internal static void Get<TFrom, TTo>(IntPtr from, out TTo? to) where TFrom : struct, IGettable<TTo> where TTo : struct
		{
			to = Helper.GetDefault<TTo?>();
			TFrom? tfrom;
			Helper.Get<TFrom>(from, out tfrom);
			if (tfrom != null)
			{
				TFrom value = tfrom.Value;
				TTo tto;
				value.Get(out tto);
				to = new TTo?(tto);
			}
		}

		internal static void Get<TFrom, TTo>(ref TFrom from, out TTo to, out IntPtr clientDataAddress) where TFrom : struct, ICallbackInfoInternal, IGettable<TTo> where TTo : struct
		{
			from.Get(out to);
			clientDataAddress = from.ClientDataAddress;
		}

		public static int GetAllocationCount()
		{
			return Helper.s_Allocations.Count + Helper.s_PinnedBuffers.Aggregate(0, (int acc, KeyValuePair<ulong, Helper.PinnedBuffer> x) => acc + x.Value.RefCount) + Helper.s_Callbacks.Count + Helper.s_ClientDatas.Count;
		}

		internal static void Copy(byte[] from, IntPtr to)
		{
			if (from != null && to != IntPtr.Zero)
			{
				Marshal.Copy(from, 0, to, from.Length);
			}
		}

		internal static void Copy(ArraySegment<byte> from, IntPtr to)
		{
			if (from.Count != 0 && to != IntPtr.Zero)
			{
				Marshal.Copy(from.Array, from.Offset, to, from.Count);
			}
		}

		internal static void Dispose(ref IntPtr value)
		{
			Helper.RemoveAllocation(ref value);
			Helper.RemovePinnedBuffer(ref value);
		}

		internal static void Dispose<TDisposable>(ref TDisposable disposable) where TDisposable : IDisposable
		{
			if (typeof(TDisposable).IsValueType || disposable != null)
			{
				disposable.Dispose();
			}
		}

		internal static void Dispose<TEnum>(ref IntPtr value, TEnum currentEnum, TEnum expectedEnum)
		{
			if ((int)((object)currentEnum) == (int)((object)expectedEnum))
			{
				Helper.Dispose(ref value);
			}
		}

		private static int GetAnsiStringLength(byte[] bytes)
		{
			int num = 0;
			int num2 = 0;
			while (num2 < bytes.Length && bytes[num2] != 0)
			{
				num++;
				num2++;
			}
			return num;
		}

		private static int GetAnsiStringLength(IntPtr address)
		{
			int num = 0;
			while (Marshal.ReadByte(address, num) != 0)
			{
				num++;
			}
			return num;
		}

		internal static T GetDefault<T>()
		{
			return default(T);
		}

		private static void GetAllocation<T>(IntPtr source, out T target)
		{
			target = Helper.GetDefault<T>();
			if (source == IntPtr.Zero)
			{
				return;
			}
			object obj;
			if (!Helper.TryGetAllocationCache(source, out obj) || obj == null)
			{
				target = (T)((object)Marshal.PtrToStructure(source, typeof(T)));
				return;
			}
			if (obj.GetType() == typeof(T))
			{
				target = (T)((object)obj);
				return;
			}
			throw new CachedTypeAllocationException(source, obj.GetType(), typeof(T));
		}

		private static void GetAllocation<T>(IntPtr source, out T? target) where T : struct
		{
			target = Helper.GetDefault<T?>();
			if (source == IntPtr.Zero)
			{
				return;
			}
			object obj;
			if (!Helper.TryGetAllocationCache(source, out obj) || obj == null)
			{
				target = (T?)Marshal.PtrToStructure(source, typeof(T));
				return;
			}
			if (obj.GetType() == typeof(T))
			{
				target = (T?)obj;
				return;
			}
			throw new CachedTypeAllocationException(source, obj.GetType(), typeof(T));
		}

		private static void GetAllocation<THandle>(IntPtr source, out THandle[] target, int arrayLength) where THandle : Handle, new()
		{
			target = null;
			if (source == IntPtr.Zero)
			{
				return;
			}
			object obj;
			if (!Helper.TryGetAllocationCache(source, out obj) || obj == null)
			{
				int num = Marshal.SizeOf(typeof(IntPtr));
				List<THandle> list = new List<THandle>();
				for (int i = 0; i < arrayLength; i++)
				{
					THandle thandle;
					Helper.Convert<THandle>(Marshal.ReadIntPtr(new IntPtr(source.ToInt64() + (long)(i * num))), out thandle);
					list.Add(thandle);
				}
				target = list.ToArray();
				return;
			}
			if (!(obj.GetType() == typeof(THandle[])))
			{
				throw new CachedTypeAllocationException(source, obj.GetType(), typeof(THandle[]));
			}
			Array array = (Array)obj;
			if (array.Length == arrayLength)
			{
				target = array as THandle[];
				return;
			}
			throw new CachedArrayAllocationException(source, array.Length, arrayLength);
		}

		private static void GetAllocation<T>(IntPtr from, out T[] to, int arrayLength, bool isArrayItemAllocated)
		{
			to = null;
			if (from == IntPtr.Zero)
			{
				return;
			}
			object obj;
			if (!Helper.TryGetAllocationCache(from, out obj) || obj == null)
			{
				int num;
				if (isArrayItemAllocated)
				{
					num = Marshal.SizeOf(typeof(IntPtr));
				}
				else
				{
					num = Marshal.SizeOf(typeof(T));
				}
				List<T> list = new List<T>();
				for (int i = 0; i < arrayLength; i++)
				{
					IntPtr intPtr = new IntPtr(from.ToInt64() + (long)(i * num));
					if (isArrayItemAllocated)
					{
						intPtr = Marshal.ReadIntPtr(intPtr);
					}
					T t;
					if (typeof(T) == typeof(Utf8String))
					{
						Utf8String utf8String;
						Helper.GetAllocation(intPtr, out utf8String);
						t = (T)((object)utf8String);
					}
					else
					{
						Helper.GetAllocation<T>(intPtr, out t);
					}
					list.Add(t);
				}
				to = list.ToArray();
				return;
			}
			if (!(obj.GetType() == typeof(T[])))
			{
				throw new CachedTypeAllocationException(from, obj.GetType(), typeof(T[]));
			}
			Array array = (Array)obj;
			if (array.Length == arrayLength)
			{
				to = array as T[];
				return;
			}
			throw new CachedArrayAllocationException(from, array.Length, arrayLength);
		}

		private static void GetAllocation(IntPtr source, out Utf8String target)
		{
			target = null;
			if (source == IntPtr.Zero)
			{
				return;
			}
			int ansiStringLength = Helper.GetAnsiStringLength(source);
			byte[] array = new byte[ansiStringLength + 1];
			Marshal.Copy(source, array, 0, ansiStringLength + 1);
			target = new Utf8String(array);
		}

		internal static IntPtr AddAllocation(int size)
		{
			if (size == 0)
			{
				return IntPtr.Zero;
			}
			IntPtr intPtr = Marshal.AllocHGlobal(size);
			Marshal.WriteByte(intPtr, 0, 0);
			Dictionary<ulong, Helper.Allocation> dictionary = Helper.s_Allocations;
			lock (dictionary)
			{
				Helper.s_Allocations.Add((ulong)(long)intPtr, new Helper.Allocation(size, null, null));
			}
			return intPtr;
		}

		internal static IntPtr AddAllocation(uint size)
		{
			return Helper.AddAllocation((int)size);
		}

		private static IntPtr AddAllocation<T>(int size, T cache)
		{
			if (size == 0 || cache == null)
			{
				return IntPtr.Zero;
			}
			IntPtr intPtr = Marshal.AllocHGlobal(size);
			Marshal.StructureToPtr<T>(cache, intPtr, false);
			Dictionary<ulong, Helper.Allocation> dictionary = Helper.s_Allocations;
			lock (dictionary)
			{
				Helper.s_Allocations.Add((ulong)(long)intPtr, new Helper.Allocation(size, cache, null));
			}
			return intPtr;
		}

		private static IntPtr AddAllocation<T>(int size, T[] cache, bool? isArrayItemAllocated)
		{
			if (size == 0 || cache == null)
			{
				return IntPtr.Zero;
			}
			IntPtr intPtr = Marshal.AllocHGlobal(size);
			Marshal.WriteByte(intPtr, 0, 0);
			Dictionary<ulong, Helper.Allocation> dictionary = Helper.s_Allocations;
			lock (dictionary)
			{
				Helper.s_Allocations.Add((ulong)(long)intPtr, new Helper.Allocation(size, cache, isArrayItemAllocated));
			}
			return intPtr;
		}

		private static IntPtr AddAllocation<T>(T[] array, bool isArrayItemAllocated)
		{
			if (array == null)
			{
				return IntPtr.Zero;
			}
			int num;
			if (isArrayItemAllocated)
			{
				num = Marshal.SizeOf(typeof(IntPtr));
			}
			else
			{
				num = Marshal.SizeOf(typeof(T));
			}
			IntPtr intPtr = Helper.AddAllocation<T>(array.Length * num, array, new bool?(isArrayItemAllocated));
			for (int i = 0; i < array.Length; i++)
			{
				T t = (T)((object)array.GetValue(i));
				if (isArrayItemAllocated)
				{
					IntPtr intPtr2;
					if (typeof(T) == typeof(Utf8String))
					{
						intPtr2 = Helper.AddPinnedBuffer((Utf8String)((object)t));
					}
					else if (typeof(T).BaseType == typeof(Handle))
					{
						Helper.Convert((Handle)((object)t), out intPtr2);
					}
					else
					{
						intPtr2 = Helper.AddAllocation<T>(Marshal.SizeOf(typeof(T)), t);
					}
					IntPtr intPtr3 = new IntPtr(intPtr.ToInt64() + (long)(i * num));
					Marshal.StructureToPtr<IntPtr>(intPtr2, intPtr3, false);
				}
				else
				{
					IntPtr intPtr4 = new IntPtr(intPtr.ToInt64() + (long)(i * num));
					Marshal.StructureToPtr<T>(t, intPtr4, false);
				}
			}
			return intPtr;
		}

		private static void RemoveAllocation(ref IntPtr address)
		{
			if (address == IntPtr.Zero)
			{
				return;
			}
			Dictionary<ulong, Helper.Allocation> dictionary = Helper.s_Allocations;
			Helper.Allocation allocation;
			lock (dictionary)
			{
				if (!Helper.s_Allocations.TryGetValue((ulong)(long)address, out allocation))
				{
					return;
				}
				Helper.s_Allocations.Remove((ulong)(long)address);
			}
			if (allocation.IsArrayItemAllocated != null)
			{
				int num;
				if (allocation.IsArrayItemAllocated.Value)
				{
					num = Marshal.SizeOf(typeof(IntPtr));
				}
				else
				{
					num = Marshal.SizeOf(allocation.Cache.GetType().GetElementType());
				}
				Array array = allocation.Cache as Array;
				for (int i = 0; i < array.Length; i++)
				{
					if (allocation.IsArrayItemAllocated.Value)
					{
						IntPtr intPtr = new IntPtr(address.ToInt64() + (long)(i * num));
						intPtr = Marshal.ReadIntPtr(intPtr);
						Helper.Dispose(ref intPtr);
					}
					else
					{
						object value = array.GetValue(i);
						if (value is IDisposable)
						{
							IDisposable disposable = value as IDisposable;
							if (disposable != null)
							{
								disposable.Dispose();
							}
						}
					}
				}
			}
			if (allocation.Cache is IDisposable)
			{
				IDisposable disposable2 = allocation.Cache as IDisposable;
				if (disposable2 != null)
				{
					disposable2.Dispose();
				}
			}
			Marshal.FreeHGlobal(address);
			address = IntPtr.Zero;
		}

		private static bool TryGetAllocationCache(IntPtr address, out object cache)
		{
			cache = null;
			Dictionary<ulong, Helper.Allocation> dictionary = Helper.s_Allocations;
			lock (dictionary)
			{
				Helper.Allocation allocation;
				if (Helper.s_Allocations.TryGetValue((ulong)(long)address, out allocation))
				{
					cache = allocation.Cache;
					return true;
				}
			}
			return false;
		}

		private static IntPtr AddPinnedBuffer(byte[] buffer, int offset)
		{
			if (buffer == null)
			{
				return IntPtr.Zero;
			}
			GCHandle gchandle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
			ulong num = (ulong)(long)Marshal.UnsafeAddrOfPinnedArrayElement<byte>(buffer, offset);
			Dictionary<ulong, Helper.PinnedBuffer> dictionary = Helper.s_PinnedBuffers;
			IntPtr intPtr;
			lock (dictionary)
			{
				if (Helper.s_PinnedBuffers.ContainsKey(num))
				{
					Helper.PinnedBuffer pinnedBuffer = Helper.s_PinnedBuffers[num];
					int refCount = pinnedBuffer.RefCount;
					pinnedBuffer.RefCount = refCount + 1;
					Helper.s_PinnedBuffers[num] = pinnedBuffer;
				}
				else
				{
					Helper.s_PinnedBuffers.Add(num, new Helper.PinnedBuffer(gchandle));
				}
				intPtr = (IntPtr)((long)num);
			}
			return intPtr;
		}

		private static IntPtr AddPinnedBuffer(Utf8String str)
		{
			if (str == null || str.Bytes == null)
			{
				return IntPtr.Zero;
			}
			return Helper.AddPinnedBuffer(str.Bytes, 0);
		}

		internal static IntPtr AddPinnedBuffer(ArraySegment<byte> array)
		{
			if (array == null)
			{
				return IntPtr.Zero;
			}
			return Helper.AddPinnedBuffer(array.Array, array.Offset);
		}

		private static void RemovePinnedBuffer(ref IntPtr address)
		{
			if (address == IntPtr.Zero)
			{
				return;
			}
			Dictionary<ulong, Helper.PinnedBuffer> dictionary = Helper.s_PinnedBuffers;
			lock (dictionary)
			{
				ulong num = (ulong)(long)address;
				Helper.PinnedBuffer pinnedBuffer;
				if (Helper.s_PinnedBuffers.TryGetValue(num, out pinnedBuffer))
				{
					int refCount = pinnedBuffer.RefCount;
					pinnedBuffer.RefCount = refCount - 1;
					if (pinnedBuffer.RefCount == 0)
					{
						Helper.s_PinnedBuffers.Remove(num);
						pinnedBuffer.Handle.Free();
					}
					else
					{
						Helper.s_PinnedBuffers[num] = pinnedBuffer;
					}
				}
			}
			address = IntPtr.Zero;
		}

		internal static void Set<T>(ref T from, ref T to) where T : struct
		{
			to = from;
		}

		internal static void Set(object from, ref IntPtr to)
		{
			Helper.RemoveClientData(to);
			to = Helper.AddClientData(from);
		}

		internal static void Set(Utf8String from, ref IntPtr to)
		{
			Helper.Dispose(ref to);
			to = Helper.AddPinnedBuffer(from);
		}

		internal static void Set(Handle from, ref IntPtr to)
		{
			Helper.Convert(from, out to);
		}

		internal static void Set<T>(T? from, ref IntPtr to) where T : struct
		{
			Helper.Dispose(ref to);
			to = Helper.AddAllocation<T?>(Marshal.SizeOf(typeof(T)), from);
		}

		internal static void Set<T>(T[] from, ref IntPtr to, bool isArrayItemAllocated)
		{
			Helper.Dispose(ref to);
			to = Helper.AddAllocation<T>(from, isArrayItemAllocated);
		}

		internal static void Set(ArraySegment<byte> from, ref IntPtr to, out uint arrayLength)
		{
			to = Helper.AddPinnedBuffer(from);
			Helper.Get<byte>(from, out arrayLength);
		}

		internal static void Set<T>(T[] from, ref IntPtr to)
		{
			Helper.Set<T>(from, ref to, !typeof(T).IsValueType);
		}

		internal static void Set<T>(T[] from, ref IntPtr to, bool isArrayItemAllocated, out int arrayLength)
		{
			Helper.Set<T>(from, ref to, isArrayItemAllocated);
			Helper.Get<T>(from, out arrayLength);
		}

		internal static void Set<T>(T[] from, ref IntPtr to, bool isArrayItemAllocated, out uint arrayLength)
		{
			Helper.Set<T>(from, ref to, isArrayItemAllocated);
			Helper.Get<T>(from, out arrayLength);
		}

		internal static void Set<T>(T[] from, ref IntPtr to, out int arrayLength)
		{
			Helper.Set<T>(from, ref to, !typeof(T).IsValueType, out arrayLength);
		}

		internal static void Set<T>(T[] from, ref IntPtr to, out uint arrayLength)
		{
			Helper.Set<T>(from, ref to, !typeof(T).IsValueType, out arrayLength);
		}

		internal static void Set(DateTimeOffset? from, ref long to)
		{
			Helper.Convert(from, out to);
		}

		internal static void Set(bool from, ref int to)
		{
			Helper.Convert(from, out to);
		}

		internal static void Set(string from, ref byte[] to, int stringLength)
		{
			Helper.Convert(from, out to, stringLength);
		}

		internal static void Set<T, TEnum>(T from, ref T to, TEnum fromEnum, ref TEnum toEnum, IDisposable disposable = null)
		{
			if (from != null)
			{
				Helper.Dispose<IDisposable>(ref disposable);
				to = from;
				toEnum = fromEnum;
			}
		}

		internal static void Set<TFrom, TEnum, TTo>(ref TFrom from, ref TTo to, TEnum fromEnum, ref TEnum toEnum, IDisposable disposable = null) where TFrom : struct where TTo : struct, ISettable<TFrom>
		{
			Helper.Dispose<IDisposable>(ref disposable);
			Helper.Set<TFrom, TTo>(ref from, ref to);
			toEnum = fromEnum;
		}

		internal static void Set<T, TEnum>(T? from, ref T to, TEnum fromEnum, ref TEnum toEnum, IDisposable disposable = null) where T : struct
		{
			if (from != null)
			{
				Helper.Dispose<IDisposable>(ref disposable);
				T value = from.Value;
				Helper.Set<T>(ref value, ref to);
				toEnum = fromEnum;
			}
		}

		internal static void Set<TEnum>(Handle from, ref IntPtr to, TEnum fromEnum, ref TEnum toEnum, IDisposable disposable = null)
		{
			if (from != null)
			{
				Helper.Dispose(ref to);
				Helper.Dispose<IDisposable>(ref disposable);
				Helper.Set(from, ref to);
				toEnum = fromEnum;
			}
		}

		internal static void Set<TEnum>(Utf8String from, ref IntPtr to, TEnum fromEnum, ref TEnum toEnum, IDisposable disposable = null)
		{
			if (from != null)
			{
				Helper.Dispose(ref to);
				Helper.Dispose<IDisposable>(ref disposable);
				Helper.Set(from, ref to);
				toEnum = fromEnum;
			}
		}

		internal static void Set<TEnum>(bool? from, ref int to, TEnum fromEnum, ref TEnum toEnum, IDisposable disposable = null)
		{
			if (from != null)
			{
				Helper.Dispose<IDisposable>(ref disposable);
				Helper.Set(from.Value, ref to);
				toEnum = fromEnum;
			}
		}

		internal static void Set<TFrom, TIntermediate>(ref TFrom from, ref IntPtr to) where TFrom : struct where TIntermediate : struct, ISettable<TFrom>
		{
			TIntermediate tintermediate = new TIntermediate();
			tintermediate.Set(ref from);
			Helper.Dispose(ref to);
			to = Helper.AddAllocation<TIntermediate>(Marshal.SizeOf(typeof(TIntermediate)), tintermediate);
		}

		internal static void Set<TFrom, TIntermediate>(ref TFrom? from, ref IntPtr to) where TFrom : struct where TIntermediate : struct, ISettable<TFrom>
		{
			Helper.Dispose(ref to);
			if (from == null)
			{
				return;
			}
			TIntermediate tintermediate = default(TIntermediate);
			TFrom value = from.Value;
			tintermediate.Set(ref value);
			to = Helper.AddAllocation<TIntermediate>(Marshal.SizeOf(typeof(TIntermediate)), tintermediate);
		}

		internal static void Set<TFrom, TTo>(ref TFrom from, ref TTo to) where TFrom : struct where TTo : struct, ISettable<TFrom>
		{
			to.Set(ref from);
		}

		internal static void Set<TFrom, TIntermediate>(ref TFrom[] from, ref IntPtr to, out int arrayLength) where TFrom : struct where TIntermediate : struct, ISettable<TFrom>
		{
			arrayLength = 0;
			if (from != null)
			{
				TIntermediate[] array = new TIntermediate[from.Length];
				for (int i = 0; i < from.Length; i++)
				{
					array[i].Set(ref from[i]);
				}
				Helper.Set<TIntermediate>(array, ref to);
				Helper.Get<TFrom>(from, out arrayLength);
			}
		}

		internal static void Set<TFrom, TIntermediate>(ref TFrom[] from, ref IntPtr to, out uint arrayLength) where TFrom : struct where TIntermediate : struct, ISettable<TFrom>
		{
			int num;
			Helper.Set<TFrom, TIntermediate>(ref from, ref to, out num);
			arrayLength = (uint)num;
		}

		private struct Allocation
		{
			public int Size { readonly get; private set; }

			public object Cache { readonly get; private set; }

			public bool? IsArrayItemAllocated { readonly get; private set; }

			public Allocation(int size, object cache, bool? isArrayItemAllocated = null)
			{
				this.Size = size;
				this.Cache = cache;
				this.IsArrayItemAllocated = isArrayItemAllocated;
			}
		}

		private struct PinnedBuffer
		{
			public GCHandle Handle { readonly get; private set; }

			public int RefCount { readonly get; set; }

			public PinnedBuffer(GCHandle handle)
			{
				this.Handle = handle;
				this.RefCount = 1;
			}
		}

		private class DelegateHolder
		{
			public Delegate Public { get; private set; }

			public Delegate Private { get; private set; }

			public Delegate[] StructDelegates { get; private set; }

			public ulong? NotificationId { get; set; }

			public DelegateHolder(Delegate publicDelegate, Delegate privateDelegate, params Delegate[] structDelegates)
			{
				this.Public = publicDelegate;
				this.Private = privateDelegate;
				this.StructDelegates = structDelegates;
			}
		}
	}
}
