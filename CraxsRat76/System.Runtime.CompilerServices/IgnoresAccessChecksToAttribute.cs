namespace System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
internal class IgnoresAccessChecksToAttribute : Attribute
{
	public string AssemblyName
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			throw new Exception("禁");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public IgnoresAccessChecksToAttribute(string assemblyName)
	{
		throw new Exception("禁");
	}

	static IgnoresAccessChecksToAttribute()
	{
		NETShieldRT.Execute();
	}
}
