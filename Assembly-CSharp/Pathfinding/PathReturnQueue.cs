using System;
using Pathfinding.Util;

namespace Pathfinding
{
	internal class PathReturnQueue
	{
		private LockFreeStack pathReturnStack = new LockFreeStack();

		private Path pathReturnPop;

		private object pathsClaimedSilentlyBy;

		public PathReturnQueue(object pathsClaimedSilentlyBy)
		{
			this.pathsClaimedSilentlyBy = pathsClaimedSilentlyBy;
		}

		public void Enqueue(Path path)
		{
			this.pathReturnStack.Push(path);
		}

		public void ReturnPaths(bool timeSlice)
		{
			Path path = this.pathReturnStack.PopAll();
			if (this.pathReturnPop == null)
			{
				this.pathReturnPop = path;
			}
			else
			{
				Path next = this.pathReturnPop;
				while (next.next != null)
				{
					next = next.next;
				}
				next.next = path;
			}
			long num = ((!timeSlice) ? 0L : (DateTime.UtcNow.Ticks + 10000L));
			int num2 = 0;
			while (this.pathReturnPop != null)
			{
				Path path2 = this.pathReturnPop;
				this.pathReturnPop = this.pathReturnPop.next;
				path2.next = null;
				((IPathInternals)path2).ReturnPath();
				((IPathInternals)path2).AdvanceState(PathState.Returned);
				path2.Release(this.pathsClaimedSilentlyBy, true);
				num2++;
				if (num2 > 5 && timeSlice)
				{
					num2 = 0;
					if (DateTime.UtcNow.Ticks >= num)
					{
						return;
					}
				}
			}
		}
	}
}
