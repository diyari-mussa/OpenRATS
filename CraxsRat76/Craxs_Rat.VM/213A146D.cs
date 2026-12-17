using System.Collections.Generic;

public class _213A146D
{
	internal readonly _2E2B684F[] _53122A3C = new _2E2B684F[16];

	internal readonly _18221B25 _36623427 = new _18221B25();

	internal readonly _2A45355C _3F6D326E;

	internal readonly _07416746 _2D12373E;

	internal readonly List<_2D17056E> _26366075 = new List<_2D17056E>();

	internal readonly List<_36313579> _1E550C55 = new List<_36313579>();

	internal _213A146D(_2A45355C _69272D6B)
	{
		_3F6D326E = _69272D6B;
		_2D12373E = _69272D6B._532E0B78();
	}

	internal unsafe byte _5575230B()
	{
		uint num = _53122A3C[_2D12373E._44365A08()._16396F79]._334C2A32();
		ref _2E2B684F reference = ref _53122A3C[_2D12373E._44365A08()._2A345459];
		ulong num2 = reference._1F675637();
		reference._0A1B6275(num2 + 1);
		byte* ptr = (byte*)num2;
		byte b = (byte)(*ptr ^ num);
		num = num * 7 + b;
		_53122A3C[_2D12373E._44365A08()._16396F79]._6021120D(num);
		return b;
	}
}
