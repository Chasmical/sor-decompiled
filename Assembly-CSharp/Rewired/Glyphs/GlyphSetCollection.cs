using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rewired.Glyphs
{
	[Serializable]
	public class GlyphSetCollection : ScriptableObject
	{
		[SerializeField]
		[Tooltip("The list of glyph sets.")]
		private List<GlyphSet> _sets;

		[SerializeField]
		[Tooltip("The list of glyph set collections.")]
		private List<GlyphSetCollection> _collections;

		public List<GlyphSet> sets
		{
			get
			{
				return this._sets;
			}
			set
			{
				this._sets = value;
			}
		}

		public List<GlyphSetCollection> collections
		{
			get
			{
				return this._collections;
			}
			set
			{
				if (value != null && value.Contains(this))
				{
					GlyphSetCollection.LogCircularDependency();
					Debug.LogWarning("Rewired: Set collections aborted due to circular dependency.");
					return;
				}
				this._collections = value;
			}
		}

		public virtual IEnumerable<GlyphSet> IterateSetsRecursively()
		{
			return this.IterateSetsRecursively(new List<GlyphSetCollection> { this });
		}

		protected virtual IEnumerable<GlyphSet> IterateSetsRecursively(List<GlyphSetCollection> processedCollections)
		{
			if (processedCollections == null)
			{
				throw new ArgumentNullException("processedCollections");
			}
			if (this._sets != null)
			{
				int setCount = this._sets.Count;
				int num;
				for (int i = 0; i < setCount; i = num + 1)
				{
					if (!(this._sets[i] == null))
					{
						yield return this.sets[i];
					}
					num = i;
				}
			}
			if (this._collections != null)
			{
				int collectionCount = this._collections.Count;
				int num;
				for (int i = 0; i < collectionCount; i = num + 1)
				{
					if (!(this._collections[i] == null))
					{
						if (processedCollections.Contains(this._collections[i]))
						{
							GlyphSetCollection.LogCircularDependency();
						}
						else
						{
							processedCollections.Add(this._collections[i]);
							foreach (GlyphSet glyphSet in this._collections[i].IterateSetsRecursively(processedCollections))
							{
								yield return glyphSet;
							}
							IEnumerator<GlyphSet> enumerator = null;
						}
					}
					num = i;
				}
			}
			yield break;
			yield break;
		}

		private static void LogCircularDependency()
		{
			Debug.LogError("Rewired: Circular dependency detected. This collection is referenced in a child collection. This is not allowed.");
		}
	}
}
