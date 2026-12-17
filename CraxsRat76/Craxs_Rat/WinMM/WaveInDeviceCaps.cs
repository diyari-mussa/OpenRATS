namespace WinMM;

public class WaveInDeviceCaps
{
	private int deviceId;

	private string manufacturer;

	private int productId;

	private int driverVersion;

	private string name;

	private int channels;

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
}
