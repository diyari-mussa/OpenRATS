namespace WinMM;

public struct Volume
{
	private float left;

	private float right;

	public float Left
	{
		get
		{
			return left;
		}
		set
		{
			left = value;
		}
	}

	public float Right
	{
		get
		{
			return right;
		}
		set
		{
			right = value;
		}
	}

	public Volume(float leftVolume, float rightVolume)
	{
		left = leftVolume;
		right = rightVolume;
	}

	public Volume(float volume)
	{
		left = volume;
		right = volume;
	}

	public static bool operator ==(Volume volume1, Volume volume2)
	{
		return volume1.Equals(volume2);
	}

	public static bool operator !=(Volume volume1, Volume volume2)
	{
		return !volume1.Equals(volume2);
	}

	public override bool Equals(object obj)
	{
		if (obj == null || (object)GetType() != obj.GetType())
		{
			return false;
		}
		Volume volume = (Volume)obj;
		if (Left == volume.Left)
		{
			return Right == volume.Right;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
