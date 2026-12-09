using System;
using System.Collections.Generic;

namespace Microsoft.Xbox.Services.ConnectedStorage
{
	public class StorageContainerQueryResult
	{
		public GameSaveStatus Status { get; set; }

		public List<StorageContainerInfo> Value { get; set; }
	}
}
