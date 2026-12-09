using System;
using System.Text;

public class RandomString
{
	public static string Generate(int size)
	{
		StringBuilder stringBuilder = new StringBuilder(size);
		Random random = new Random();
		char c = 'a';
		char c2 = 'A';
		for (int i = 0; i < size; i++)
		{
			char c3;
			if (random.Next(0, 2) == 0)
			{
				c3 = c;
			}
			else
			{
				c3 = c2;
			}
			char c4 = (char)random.Next((int)c3, (int)(c3 + '\u001a'));
			stringBuilder.Append(c4);
		}
		return stringBuilder.ToString();
	}
}
