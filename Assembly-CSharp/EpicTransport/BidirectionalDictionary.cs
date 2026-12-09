using System;
using System.Collections;
using System.Collections.Generic;

namespace EpicTransport
{
	public class BidirectionalDictionary<T1, T2> : IEnumerable
	{
		private Dictionary<T1, T2> t1ToT2Dict = new Dictionary<T1, T2>();

		private Dictionary<T2, T1> t2ToT1Dict = new Dictionary<T2, T1>();

		public IEnumerable<T1> FirstTypes
		{
			get
			{
				return this.t1ToT2Dict.Keys;
			}
		}

		public IEnumerable<T2> SecondTypes
		{
			get
			{
				return this.t2ToT1Dict.Keys;
			}
		}

		public IEnumerator GetEnumerator()
		{
			return this.t1ToT2Dict.GetEnumerator();
		}

		public int Count
		{
			get
			{
				return this.t1ToT2Dict.Count;
			}
		}

		public void Add(T1 key, T2 value)
		{
			this.t1ToT2Dict[key] = value;
			this.t2ToT1Dict[value] = key;
		}

		public void Add(T2 key, T1 value)
		{
			this.t2ToT1Dict[key] = value;
			this.t1ToT2Dict[value] = key;
		}

		public T2 Get(T1 key)
		{
			return this.t1ToT2Dict[key];
		}

		public T1 Get(T2 key)
		{
			return this.t2ToT1Dict[key];
		}

		public bool TryGetValue(T1 key, out T2 value)
		{
			return this.t1ToT2Dict.TryGetValue(key, out value);
		}

		public bool TryGetValue(T2 key, out T1 value)
		{
			return this.t2ToT1Dict.TryGetValue(key, out value);
		}

		public bool Contains(T1 key)
		{
			return this.t1ToT2Dict.ContainsKey(key);
		}

		public bool Contains(T2 key)
		{
			return this.t2ToT1Dict.ContainsKey(key);
		}

		public void Remove(T1 key)
		{
			if (this.Contains(key))
			{
				T2 t = this.t1ToT2Dict[key];
				this.t1ToT2Dict.Remove(key);
				this.t2ToT1Dict.Remove(t);
			}
		}

		public void Remove(T2 key)
		{
			if (this.Contains(key))
			{
				T1 t = this.t2ToT1Dict[key];
				this.t1ToT2Dict.Remove(t);
				this.t2ToT1Dict.Remove(key);
			}
		}

		public T1 this[T2 key]
		{
			get
			{
				return this.t2ToT1Dict[key];
			}
			set
			{
				this.t2ToT1Dict[key] = value;
				this.t1ToT2Dict[value] = key;
			}
		}

		public T2 this[T1 key]
		{
			get
			{
				return this.t1ToT2Dict[key];
			}
			set
			{
				this.t1ToT2Dict[key] = value;
				this.t2ToT1Dict[value] = key;
			}
		}
	}
}
