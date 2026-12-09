using System;
using UnityEngine;

public class NetworkMatch : MonoBehaviour
{
	public delegate void BasicResponseDelegate(bool success, string extendedInfo);

	public delegate void DataResponseDelegate<T>(bool success, string extendedInfo, T responseData);
}
