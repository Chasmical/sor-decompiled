using System;
using System.Reflection;

public class FieldInfoAndObject
{
	public FieldInfo field;

	public object obj;

	public FieldInfoAndObject(FieldInfo field, object obj)
	{
		this.field = field;
		this.obj = obj;
	}
}
