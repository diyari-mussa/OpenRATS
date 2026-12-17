using System.Reflection;
using System.Runtime.CompilerServices;

internal class _44054A6D
{
	private readonly double _1E6C4E57;

	[CompilerGenerated]
	private int _1012592C;

	[CompilerGenerated]
	private MemberInfo _6F133B67;

	[SpecialName]
	[CompilerGenerated]
	public int _1F39740E()
	{
		return _1012592C;
	}

	[SpecialName]
	[CompilerGenerated]
	private void _78045D64(int _122A0A53)
	{
		_1012592C = _122A0A53;
	}

	[SpecialName]
	[CompilerGenerated]
	public MemberInfo _6328741D()
	{
		return _6F133B67;
	}

	[SpecialName]
	[CompilerGenerated]
	private void _2259450F(MemberInfo _122A0A53)
	{
		_6F133B67 = _122A0A53;
	}

	public _44054A6D(int _594C0D0A, double _1E6C4E57)
	{
		_78045D64(_594C0D0A);
		this._1E6C4E57 = _1E6C4E57;
	}

	public MemberInfo _3848142E()
	{
		MemberInfo result;
		if ((object)(result = _6328741D()) == null)
		{
			MemberInfo memberInfo;
			_2259450F(memberInfo = _2A45355C._6D437619.ResolveMember(_7563060A._06576F31(_1F39740E(), _1E6C4E57)));
			result = memberInfo;
		}
		return result;
	}
}
