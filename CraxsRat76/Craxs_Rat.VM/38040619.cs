using System.Runtime.CompilerServices;

internal class _38040619 : _661D0257
{
	[SpecialName]
	public byte _73040C5C()
	{
		return _2A45355C._4256135E._532E0B78()._44365A08()._0A0B6C27;
	}

	public unsafe void _4C162417(_213A146D _2033602A, out _44070305 _22244079)
	{
		uint num = _2033602A._53122A3C[_2033602A._2D12373E._44365A08()._4C775433]._334C2A32();
		_2E2B684F _2E2B684F2 = _2033602A._36623427._64327137(num);
		_2E2B684F _2E2B684F3 = _2033602A._36623427._64327137(num - 1);
		num -= 2;
		_2033602A._36623427._2B3C1E53(num);
		_2033602A._53122A3C[_2033602A._2D12373E._44365A08()._4C775433]._6021120D(num);
		uint num2 = _2E2B684F3._334C2A32();
		ushort num3 = *(ushort*)(_2E2B684F2._1F675637() - 2);
		if (num2 < num3)
		{
			ref _2E2B684F reference = ref _2033602A._53122A3C[_2033602A._2D12373E._44365A08()._2A345459];
			reference._0A1B6275(reference._1F675637() + (ulong)(*(int*)((nint)_2E2B684F2._1F675637() + (nint)((long)num2 * 4L))));
		}
		_22244079 = (_44070305)0;
	}
}
