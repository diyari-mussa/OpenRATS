namespace WinMM;

public class WaveOutDeviceCaps
{
	private int deviceId;

	private string manufacturer;

	private int productId;

	private int driverVersion;

	private string name;

	private int channels;

	private NativeMethods.WAVECAPS capabilities;

	public int DeviceId
	{
		get
		{
			return deviceId;
		}
		set
		{
			deviceId = value;
		}
	}

	public string Manufacturer
	{
		get
		{
			return manufacturer;
		}
		set
		{
			manufacturer = value;
		}
	}

	public int ProductId
	{
		get
		{
			return productId;
		}
		set
		{
			productId = value;
		}
	}

	public int DriverVersion
	{
		get
		{
			return driverVersion;
		}
		set
		{
			driverVersion = value;
		}
	}

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public int Channels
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

	public bool SupportsPitch => (Capabilities & NativeMethods.WAVECAPS.WAVECAPS_PITCH) != 0;

	public bool SupportsPlaybackRate => (Capabilities & NativeMethods.WAVECAPS.WAVECAPS_PLAYBACKRATE) != 0;

	public bool SupportsVolume => (Capabilities & NativeMethods.WAVECAPS.WAVECAPS_VOLUME) != 0;

	public bool SupportsStereoVolume => (Capabilities & NativeMethods.WAVECAPS.WAVECAPS_LRVOLUME) != 0;

	internal NativeMethods.WAVECAPS Capabilities
	{
		get
		{
			return capabilities;
		}
		set
		{
			capabilities = value;
		}
	}
}
