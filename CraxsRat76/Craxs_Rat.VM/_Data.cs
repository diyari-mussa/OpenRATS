using System;
using System.IO;
using System.Reflection;

internal static class _Data
{
	internal static uint[] load(string suffix)
	{
		Assembly self = typeof(_Data).Assembly;
		foreach (string n in self.GetManifestResourceNames())
		{
			if (!n.EndsWith(suffix))
			{
				continue;
			}
			using (Stream s = self.GetManifestResourceStream(n))
			{
				byte[] b = new byte[s.Length];
				int read = 0;
				while (read < b.Length)
				{
					int chunk = s.Read(b, read, b.Length - read);
					if (chunk <= 0)
					{
						break;
					}
					read += chunk;
				}
				uint[] r = new uint[(read + 3) / 4];
				Buffer.BlockCopy(b, 0, r, 0, read);
				return r;
			}
		}
		return new uint[0];
	}
}
