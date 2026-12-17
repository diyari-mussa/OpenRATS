namespace WinMM;

public class WaveFormat
{
	private WaveFormatTag formatTag;

	private short channels;

	private int samplesPerSecond;

	private short bitsPerSample;

	public static WaveFormat Pcm44Khz16BitStereo
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 44100;
			waveFormat.BitsPerSample = 16;
			waveFormat.Channels = 2;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm44Khz16BitMono
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 44100;
			waveFormat.BitsPerSample = 16;
			waveFormat.Channels = 1;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm44Khz8BitStereo
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 44100;
			waveFormat.BitsPerSample = 8;
			waveFormat.Channels = 2;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm44Khz8BitMono
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 44100;
			waveFormat.BitsPerSample = 8;
			waveFormat.Channels = 1;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm32Khz16BitStereo
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 32000;
			waveFormat.BitsPerSample = 16;
			waveFormat.Channels = 2;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm32Khz16BitMono
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 32000;
			waveFormat.BitsPerSample = 16;
			waveFormat.Channels = 1;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm32Khz8BitStereo
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 32000;
			waveFormat.BitsPerSample = 8;
			waveFormat.Channels = 2;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm32Khz8BitMono
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 32000;
			waveFormat.BitsPerSample = 8;
			waveFormat.Channels = 1;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm24Khz16BitStereo
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 24000;
			waveFormat.BitsPerSample = 16;
			waveFormat.Channels = 2;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm24Khz16BitMono
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 24000;
			waveFormat.BitsPerSample = 16;
			waveFormat.Channels = 1;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm24Khz8BitStereo
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 24000;
			waveFormat.BitsPerSample = 8;
			waveFormat.Channels = 2;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm24Khz8BitMono
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 24000;
			waveFormat.BitsPerSample = 8;
			waveFormat.Channels = 1;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm22Khz16BitStereo
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 22050;
			waveFormat.BitsPerSample = 16;
			waveFormat.Channels = 2;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm22Khz16BitMono
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 22050;
			waveFormat.BitsPerSample = 16;
			waveFormat.Channels = 1;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm22Khz8BitStereo
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 22050;
			waveFormat.BitsPerSample = 8;
			waveFormat.Channels = 2;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm22Khz8BitMono
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 22050;
			waveFormat.BitsPerSample = 8;
			waveFormat.Channels = 1;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm16Khz16BitStereo
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 16000;
			waveFormat.BitsPerSample = 16;
			waveFormat.Channels = 2;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm16Khz16BitMono
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 16000;
			waveFormat.BitsPerSample = 16;
			waveFormat.Channels = 1;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm16Khz8BitStereo
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 16000;
			waveFormat.BitsPerSample = 8;
			waveFormat.Channels = 2;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm16Khz8BitMono
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 16000;
			waveFormat.BitsPerSample = 8;
			waveFormat.Channels = 1;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm12Khz16BitStereo
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 12000;
			waveFormat.BitsPerSample = 16;
			waveFormat.Channels = 2;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm12Khz16BitMono
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 12000;
			waveFormat.BitsPerSample = 16;
			waveFormat.Channels = 1;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm12Khz8BitStereo
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 12000;
			waveFormat.BitsPerSample = 8;
			waveFormat.Channels = 2;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm12Khz8BitMono
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 12000;
			waveFormat.BitsPerSample = 8;
			waveFormat.Channels = 1;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm11Khz16BitStereo
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 11025;
			waveFormat.BitsPerSample = 16;
			waveFormat.Channels = 2;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm11Khz16BitMono
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 11025;
			waveFormat.BitsPerSample = 16;
			waveFormat.Channels = 1;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm11Khz8BitStereo
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 11025;
			waveFormat.BitsPerSample = 8;
			waveFormat.Channels = 2;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm11Khz8BitMono
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 11025;
			waveFormat.BitsPerSample = 8;
			waveFormat.Channels = 1;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm8Khz16BitStereo
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 8000;
			waveFormat.BitsPerSample = 16;
			waveFormat.Channels = 2;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm8Khz16BitMono
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 8000;
			waveFormat.BitsPerSample = 16;
			waveFormat.Channels = 1;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm8Khz8BitStereo
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 8000;
			waveFormat.BitsPerSample = 8;
			waveFormat.Channels = 2;
			return waveFormat;
		}
	}

	public static WaveFormat Pcm8Khz8BitMono
	{
		get
		{
			WaveFormat waveFormat = new WaveFormat();
			waveFormat.FormatTag = WaveFormatTag.Pcm;
			waveFormat.SamplesPerSecond = 8000;
			waveFormat.BitsPerSample = 8;
			waveFormat.Channels = 1;
			return waveFormat;
		}
	}

	public WaveFormatTag FormatTag
	{
		get
		{
			return formatTag;
		}
		set
		{
			formatTag = value;
		}
	}

	public short Channels
	{
		get
		{
			return channels;
		}
		set
		{
			channels = value;
		}
	}

	public int SamplesPerSecond
	{
		get
		{
			return samplesPerSecond;
		}
		set
		{
			samplesPerSecond = value;
		}
	}

	public short BitsPerSample
	{
		get
		{
			return bitsPerSample;
		}
		set
		{
			bitsPerSample = value;
		}
	}

	public short BlockAlign => (short)(Channels * BitsPerSample / 8);

	public int AverageBytesPerSecond => SamplesPerSecond * BlockAlign;

	internal WaveFormat Clone()
	{
		WaveFormat waveFormat = new WaveFormat();
		waveFormat.bitsPerSample = bitsPerSample;
		waveFormat.channels = channels;
		waveFormat.formatTag = formatTag;
		waveFormat.samplesPerSecond = samplesPerSecond;
		return waveFormat;
	}
}
