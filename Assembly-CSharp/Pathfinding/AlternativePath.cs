using System;
using UnityEngine;

namespace Pathfinding
{
	[Serializable]
	[AddComponentMenu("Pathfinding/Modifiers/Alternative Path")]
	public class AlternativePath : MonoModifier
	{
		public int penalty = 1000;

		public int randomStep = 10;

		private GraphNode[] prevNodes;

		private int prevSeed;

		private int prevPenalty;

		private bool waitingForApply;

		private object lockObject = new object();

		private global::System.Random rnd = new global::System.Random();

		private global::System.Random seedGenerator = new global::System.Random();

		private bool destroyed;

		private GraphNode[] toBeApplied;

		public override ModifierData input
		{
			get
			{
				return ModifierData.Original;
			}
		}

		public override ModifierData output
		{
			get
			{
				return ModifierData.All;
			}
		}

		public override void Apply(Path p, ModifierData source)
		{
			if (this == null)
			{
				return;
			}
			object obj = this.lockObject;
			lock (obj)
			{
				this.toBeApplied = p.path.ToArray();
				if (!this.waitingForApply)
				{
					this.waitingForApply = true;
					AstarPath.OnPathPreSearch = (OnPathDelegate)Delegate.Combine(AstarPath.OnPathPreSearch, new OnPathDelegate(this.ApplyNow));
				}
			}
		}

		public new void OnDestroy()
		{
			this.destroyed = true;
			object obj = this.lockObject;
			lock (obj)
			{
				if (!this.waitingForApply)
				{
					this.waitingForApply = true;
					AstarPath.OnPathPreSearch = (OnPathDelegate)Delegate.Combine(AstarPath.OnPathPreSearch, new OnPathDelegate(this.ClearOnDestroy));
				}
			}
			this.OnDestroy();
		}

		private void ClearOnDestroy(Path p)
		{
			object obj = this.lockObject;
			lock (obj)
			{
				AstarPath.OnPathPreSearch = (OnPathDelegate)Delegate.Remove(AstarPath.OnPathPreSearch, new OnPathDelegate(this.ClearOnDestroy));
				this.waitingForApply = false;
				this.InversePrevious();
			}
		}

		private void InversePrevious()
		{
			int num = this.prevSeed;
			this.rnd = new global::System.Random(num);
			if (this.prevNodes != null)
			{
				bool flag = false;
				int num2 = this.rnd.Next(this.randomStep);
				for (int i = num2; i < this.prevNodes.Length; i += this.rnd.Next(1, this.randomStep))
				{
					if ((ulong)this.prevNodes[i].Penalty < (ulong)((long)this.prevPenalty))
					{
						flag = true;
					}
					this.prevNodes[i].Penalty = (uint)((ulong)this.prevNodes[i].Penalty - (ulong)((long)this.prevPenalty));
				}
				if (flag)
				{
					Debug.LogWarning("Penalty for some nodes has been reset while this modifier was active. Penalties might not be correctly set.");
				}
			}
		}

		private void ApplyNow(Path somePath)
		{
			object obj = this.lockObject;
			lock (obj)
			{
				this.waitingForApply = false;
				AstarPath.OnPathPreSearch = (OnPathDelegate)Delegate.Remove(AstarPath.OnPathPreSearch, new OnPathDelegate(this.ApplyNow));
				this.InversePrevious();
				if (!this.destroyed)
				{
					int num = this.seedGenerator.Next();
					this.rnd = new global::System.Random(num);
					if (this.toBeApplied != null)
					{
						int num2 = this.rnd.Next(this.randomStep);
						for (int i = num2; i < this.toBeApplied.Length; i += this.rnd.Next(1, this.randomStep))
						{
							this.toBeApplied[i].Penalty = (uint)((ulong)this.toBeApplied[i].Penalty + (ulong)((long)this.penalty));
						}
					}
					this.prevPenalty = this.penalty;
					this.prevSeed = num;
					this.prevNodes = this.toBeApplied;
				}
			}
		}
	}
}
