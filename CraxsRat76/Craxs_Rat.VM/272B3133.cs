using System;
using System.IO;
using System.Runtime.CompilerServices;

internal class _272B3133
{
	[CompilerGenerated]
	private uint _38184E2A;

	[CompilerGenerated]
	private uint _4346261A;

	[CompilerGenerated]
	private IntPtr _0F30131D;

	[CompilerGenerated]
	private _6E503F61 _6E5F6621;

	public unsafe static _272B3133 _2D32675C(BinaryReader _624E3104, ref IntPtr _292E1A46)
	{
		uint num = _624E3104.ReadUInt32();
		uint _122A0A = ((num != 0) ? _624E3104.ReadUInt32() : 0u);
		_272B3133 obj = new _272B3133();
		obj._0E4B6C1C(num);
		obj._3B276C0F(_122A0A);
		obj._2002461D((IntPtr)((byte*)(void*)_292E1A46 + num));
		obj._0D15486D(new _6E503F61(_624E3104));
		return obj;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint _39404A41()
	{
		return _38184E2A;
	}

	[SpecialName]
	[CompilerGenerated]
	private void _0E4B6C1C(uint _122A0A53)
	{
		_38184E2A = _122A0A53;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint _58003714()
	{
		return _4346261A;
	}

	[SpecialName]
	[CompilerGenerated]
	private void _3B276C0F(uint _122A0A53)
	{
		_4346261A = _122A0A53;
	}

	[SpecialName]
	[CompilerGenerated]
	public IntPtr _696E5663()
	{
		return _0F30131D;
	}

	[SpecialName]
	[CompilerGenerated]
	private void _2002461D(IntPtr _122A0A53)
	{
		_0F30131D = _122A0A53;
	}

	[SpecialName]
	[CompilerGenerated]
	public _6E503F61 _14630203()
	{
		return _6E5F6621;
	}

	[SpecialName]
	[CompilerGenerated]
	private void _0D15486D(_6E503F61 _122A0A53)
	{
		_6E5F6621 = _122A0A53;
	}
}
