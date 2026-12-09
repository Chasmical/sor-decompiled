using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Rewired.Utils.Libraries.CLZF2;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine;

namespace Rewired.Data
{
	public class UserDataStore_File : UserDataStore_KeyValue
	{
		private static readonly string thisScriptName = typeof(UserDataStore_File).Name;

		private const string logPrefix = "Rewired: ";

		private const string defaultExtensionText = ".json";

		private const string defaultExtensionBinary = ".bin";

		private const string defaultFileName = "RewiredSaveData.json";

		[SerializeField]
		[Tooltip("The data file name. Changing this will make saved data already stored with the old file name no longer accessible.")]
		private string _fileName = "RewiredSaveData.json";

		[SerializeField]
		[Tooltip("Determines if the file should be stored as binary or text. Changing this will make saved data already stored no longer accessible.")]
		private UserDataStore_File.DataFormat _dataFormat;

		[NonSerialized]
		private string __directory;

		[NonSerialized]
		private UserDataStore_File.DataStore _dataStore;

		[NonSerialized]
		private UserDataStore_File.IDataHandler __dataHandler;

		[NonSerialized]
		private bool _initialized;

		public string directory
		{
			get
			{
				if (string.IsNullOrEmpty(this.__directory))
				{
					return this.__directory = Application.persistentDataPath;
				}
				return this.__directory;
			}
			set
			{
				this.__directory = value;
				if (this._initialized)
				{
					this.OnDataSourceChanged();
				}
			}
		}

		public string fileName
		{
			get
			{
				return this._fileName;
			}
			set
			{
				this._fileName = value;
				if (this._initialized)
				{
					this.OnDataSourceChanged();
				}
			}
		}

		public UserDataStore_File.DataFormat dataFormat
		{
			get
			{
				return this._dataFormat;
			}
			set
			{
				this._dataFormat = value;
				if (this._initialized)
				{
					this.OnDataSourceChanged();
				}
			}
		}

		protected UserDataStore_File.IDataHandler dataHandler
		{
			get
			{
				if (this.__dataHandler == null)
				{
					return this.__dataHandler = new UserDataStore_File.LocalFileDataHandler(() => this._dataFormat, new UserDataStore_File.CLZF2());
				}
				return this.__dataHandler;
			}
			set
			{
				this.__dataHandler = value;
				if (this._initialized)
				{
					this.OnDataSourceChanged();
				}
			}
		}

		protected override UserDataStore_KeyValue.IDataStore dataStore
		{
			get
			{
				return this._dataStore;
			}
		}

		protected virtual void SetInitialValues()
		{
		}

		protected override void OnInitialize()
		{
			this.SetInitialValues();
			this._initialized = true;
			this.OnDataSourceChanged();
			base.OnInitialize();
		}

		private void OnDataSourceChanged()
		{
			this._dataStore = new UserDataStore_File.DataStore((!string.IsNullOrEmpty(this._fileName)) ? this._fileName : "RewiredSaveData.json", this.directory, this.dataHandler);
		}

		private sealed class DataStore : UserDataStore_KeyValue.IDataStore
		{
			private Dictionary<string, object> _data;

			private readonly string _absFilePath;

			private UserDataStore_File.IDataHandler _dataHandler;

			public DataStore(string fileName, string absDirectory, UserDataStore_File.IDataHandler dataHandler)
			{
				this._absFilePath = Path.Combine(absDirectory, fileName);
				if (dataHandler == null)
				{
					throw new ArgumentNullException("dataHandler");
				}
				this._dataHandler = dataHandler;
				this._data = new Dictionary<string, object>();
				this.Load();
			}

			public bool TryGetValue(string key, out object value)
			{
				if (string.IsNullOrEmpty(key))
				{
					value = null;
					return false;
				}
				return this._data.TryGetValue(key, out value);
			}

			public bool SetValue(string key, object value)
			{
				if (string.IsNullOrEmpty(key))
				{
					return false;
				}
				this._data[key] = value;
				return true;
			}

			public bool Save()
			{
				bool flag;
				try
				{
					flag = this._dataHandler.Save(this._absFilePath, JsonWriter.ToJson(this._data));
				}
				catch (Exception ex)
				{
					Debug.LogError(ex);
					flag = false;
				}
				return flag;
			}

			public bool Load()
			{
				bool flag2;
				try
				{
					string text;
					bool flag = this._dataHandler.Load(this._absFilePath, out text);
					if (flag)
					{
						Dictionary<string, object> dictionary = JsonParser.FromJson<Dictionary<string, object>>(text);
						if (dictionary == null)
						{
							dictionary = new Dictionary<string, object>();
						}
						this._data = dictionary;
					}
					flag2 = flag;
				}
				catch (Exception ex)
				{
					Debug.LogError(ex);
					flag2 = false;
				}
				return flag2;
			}

			public bool Clear()
			{
				bool flag;
				try
				{
					flag = this._dataHandler.Clear(this._absFilePath);
				}
				catch (Exception ex)
				{
					Debug.LogError(ex);
					flag = false;
				}
				this._data.Clear();
				return flag;
			}
		}

		private sealed class LocalFileDataHandler : UserDataStore_File.IDataHandler
		{
			private readonly Func<UserDataStore_File.DataFormat> _dataFormatDelegate;

			private readonly UserDataStore_File.Codec _codec;

			public LocalFileDataHandler(Func<UserDataStore_File.DataFormat> dataFormatDelegate, UserDataStore_File.Codec codec)
			{
				if (dataFormatDelegate == null)
				{
					throw new ArgumentNullException("dataFormatDelegate");
				}
				this._dataFormatDelegate = dataFormatDelegate;
				if (codec == null)
				{
					codec = new UserDataStore_File.UTF8Text();
				}
				this._codec = codec;
			}

			public bool Load(string absoluteFilePath, out string data)
			{
				data = null;
				if (string.IsNullOrEmpty(absoluteFilePath))
				{
					return false;
				}
				if (!File.Exists(absoluteFilePath))
				{
					return false;
				}
				bool flag;
				try
				{
					UserDataStore_File.DataFormat dataFormat = this._dataFormatDelegate();
					if (dataFormat != UserDataStore_File.DataFormat.Text)
					{
						if (dataFormat != UserDataStore_File.DataFormat.Binary)
						{
							throw new NotImplementedException();
						}
						byte[] array = File.ReadAllBytes(absoluteFilePath);
						data = this._codec.Decode(array);
						flag = array != null && array.Length != 0;
					}
					else
					{
						data = File.ReadAllText(absoluteFilePath);
						flag = !string.IsNullOrEmpty(data);
					}
				}
				catch (Exception ex)
				{
					Debug.LogError(ex);
					flag = false;
				}
				return flag;
			}

			public bool Save(string absoluteFilePath, string data)
			{
				if (string.IsNullOrEmpty(absoluteFilePath))
				{
					return false;
				}
				bool flag;
				try
				{
					string directoryName = Path.GetDirectoryName(absoluteFilePath);
					if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
					{
						Directory.CreateDirectory(directoryName);
					}
					UserDataStore_File.DataFormat dataFormat = this._dataFormatDelegate();
					if (dataFormat != UserDataStore_File.DataFormat.Text)
					{
						if (dataFormat != UserDataStore_File.DataFormat.Binary)
						{
							throw new NotImplementedException();
						}
						File.WriteAllBytes(absoluteFilePath, this._codec.Encode(data));
					}
					else
					{
						File.WriteAllText(absoluteFilePath, data);
					}
					flag = true;
				}
				catch (Exception ex)
				{
					Debug.LogError(ex);
					flag = false;
				}
				return flag;
			}

			public bool Clear(string absoluteFilePath)
			{
				if (string.IsNullOrEmpty(absoluteFilePath))
				{
					return false;
				}
				try
				{
					if (File.Exists(absoluteFilePath))
					{
						File.Delete(absoluteFilePath);
						return true;
					}
				}
				catch (Exception ex)
				{
					Debug.LogError(ex);
				}
				return false;
			}
		}

		private abstract class Codec
		{
			public abstract byte[] Encode(string @string);

			public abstract string Decode(byte[] data);
		}

		private sealed class UTF8Text : UserDataStore_File.Codec
		{
			public override byte[] Encode(string @string)
			{
				return Encoding.UTF8.GetBytes(@string);
			}

			public override string Decode(byte[] data)
			{
				return Encoding.UTF8.GetString(data);
			}
		}

		private sealed class CLZF2 : UserDataStore_File.Codec
		{
			private readonly Rewired.Utils.Libraries.CLZF2.CLZF2 _cLZF2;

			public CLZF2()
			{
				this._cLZF2 = new Rewired.Utils.Libraries.CLZF2.CLZF2();
			}

			public override byte[] Encode(string @string)
			{
				return this._cLZF2.Compress(Encoding.UTF8.GetBytes(@string));
			}

			public override string Decode(byte[] data)
			{
				return Encoding.UTF8.GetString(this._cLZF2.Decompress(data));
			}
		}

		public interface IDataHandler
		{
			bool Load(string absoluteFilePath, out string data);

			bool Save(string absoluteFilePath, string data);

			bool Clear(string absoluteFilePath);
		}

		public enum DataFormat
		{
			Text,
			Binary
		}
	}
}
