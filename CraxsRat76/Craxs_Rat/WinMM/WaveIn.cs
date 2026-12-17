using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using System.Xml;
using WinMM.Properties;

namespace WinMM;

public sealed class WaveIn : IDisposable
{
	public const int WaveInMapperDeviceId = -1;

	private static XmlDocument manufacturers;

	private object startStopLock = new object();

	private object bufferingLock = new object();

	private WaveFormat recordingFormat;

	private bool buffering;

	private int bufferSize = 200;

	private int bufferQueueSize = 30;

	private int bufferQueueCount;

	private Queue<IntPtr> bufferReleaseQueue = new Queue<IntPtr>();

	private Thread bufferMaintainerThread;

	private int deviceId;

	private WaveInSafeHandle handle;

	private NativeMethods.waveInProc callback;

	public static ReadOnlyCollection<WaveInDeviceCaps> Devices => GetAllDeviceCaps().AsReadOnly();

	public int BufferSize
	{
		get
		{
			return bufferSize;
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentOutOfRangeException("value", "The value you specified is too small");
			}
			bufferSize = value;
		}
	}

	public int BufferQueueSize
	{
		get
		{
			return bufferQueueSize;
		}
		set
		{
			if (bufferQueueSize <= 0)
			{
				throw new ArgumentOutOfRangeException("value", "The value you specified is too small");
			}
			bufferQueueSize = value;
		}
	}

	private static int DeviceCount => (int)NativeMethods.waveInGetNumDevs();

	private static XmlDocument Manufacturers
	{
		get
		{
			if (manufacturers == null)
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(Resources.Devices);
				manufacturers = xmlDocument;
			}
			return manufacturers;
		}
	}

	public event EventHandler<DataReadyEventArgs> DataReady;

	public WaveIn(int deviceId)
	{
		if (deviceId >= DeviceCount && deviceId != -1)
		{
			throw new ArgumentOutOfRangeException("deviceId", "The Device ID specified was not within the valid range.");
		}
		callback = InternalCallback;
		this.deviceId = deviceId;
	}

	~WaveIn()
	{
		Dispose(disposing: false);
	}

	public void Open(WaveFormat waveFormat)
	{
		lock (startStopLock)
		{
			if (handle != null)
			{
				throw new InvalidOperationException("The device is already open.");
			}
			NativeMethods.WAVEFORMATEX pwfx = new NativeMethods.WAVEFORMATEX
			{
				nAvgBytesPerSec = waveFormat.AverageBytesPerSecond,
				wBitsPerSample = waveFormat.BitsPerSample,
				nBlockAlign = waveFormat.BlockAlign,
				nChannels = waveFormat.Channels,
				wFormatTag = (short)waveFormat.FormatTag,
				nSamplesPerSec = waveFormat.SamplesPerSecond,
				cbSize = 0
			};
			recordingFormat = waveFormat.Clone();
			IntPtr phwi = default(IntPtr);
			NativeMethods.Throw(NativeMethods.waveInOpen(ref phwi, (uint)deviceId, ref pwfx, callback, (IntPtr)0, NativeMethods.WAVEOPENFLAGS.CALLBACK_FUNCTION | NativeMethods.WAVEOPENFLAGS.WAVE_FORMAT_DIRECT), NativeMethods.ErrorSource.WaveOut);
			handle = new WaveInSafeHandle(phwi);
		}
	}

	public void Close()
	{
		lock (startStopLock)
		{
			if (handle != null)
			{
				if (!handle.IsClosed && !handle.IsInvalid)
				{
					Stop();
					handle.Close();
				}
				handle = null;
			}
		}
	}

	public void Start()
	{
		lock (startStopLock)
		{
			if (bufferMaintainerThread != null)
			{
				throw new InvalidOperationException("The device has already been started.");
			}
			lock (bufferingLock)
			{
				buffering = true;
				Monitor.Pulse(bufferingLock);
			}
			bufferMaintainerThread = new Thread(MaintainBuffers);
			bufferMaintainerThread.IsBackground = true;
			bufferMaintainerThread.Name = "WaveIn MaintainBuffers thread. (DeviceID = " + deviceId + ")";
			bufferMaintainerThread.Start();
			NativeMethods.Throw(NativeMethods.waveInStart(handle), NativeMethods.ErrorSource.WaveIn);
		}
	}

	public void Stop()
	{
		lock (startStopLock)
		{
			if (bufferMaintainerThread != null)
			{
				lock (bufferingLock)
				{
					buffering = false;
					Monitor.Pulse(bufferingLock);
				}
				NativeMethods.Throw(NativeMethods.waveInReset(handle), NativeMethods.ErrorSource.WaveIn);
				bufferMaintainerThread.Join();
				bufferMaintainerThread = null;
			}
		}
	}

	public bool SupportsFormat(WaveFormat waveFormat)
	{
		NativeMethods.WAVEFORMATEX pwfx = new NativeMethods.WAVEFORMATEX
		{
			nAvgBytesPerSec = waveFormat.AverageBytesPerSecond,
			wBitsPerSample = waveFormat.BitsPerSample,
			nBlockAlign = waveFormat.BlockAlign,
			nChannels = waveFormat.Channels,
			wFormatTag = (short)waveFormat.FormatTag,
			nSamplesPerSec = waveFormat.SamplesPerSecond,
			cbSize = 0
		};
		IntPtr phwi = new IntPtr(0);
		NativeMethods.MMSYSERROR mMSYSERROR = NativeMethods.waveInOpen(ref phwi, (uint)deviceId, ref pwfx, null, (IntPtr)0, NativeMethods.WAVEOPENFLAGS.WAVE_FORMAT_QUERY);
		switch (mMSYSERROR)
		{
		case NativeMethods.MMSYSERROR.MMSYSERR_NOERROR:
			return true;
		case NativeMethods.MMSYSERROR.WAVERR_BADFORMAT:
			return false;
		default:
			NativeMethods.Throw(mMSYSERROR, NativeMethods.ErrorSource.WaveIn);
			return false;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private static WaveInDeviceCaps GetDeviceCaps(int deviceId)
	{
		NativeMethods.WAVEINCAPS pwic = default(NativeMethods.WAVEINCAPS);
		NativeMethods.waveInGetDevCaps(new UIntPtr((uint)deviceId), ref pwic, (uint)Marshal.SizeOf(pwic.GetType()));
		WaveInDeviceCaps waveInDeviceCaps = new WaveInDeviceCaps();
		waveInDeviceCaps.DeviceId = deviceId;
		waveInDeviceCaps.Channels = pwic.wChannels;
		waveInDeviceCaps.DriverVersion = (int)pwic.vDriverVersion;
		waveInDeviceCaps.Manufacturer = GetManufacturer(pwic.wMid);
		waveInDeviceCaps.Name = pwic.szPname;
		waveInDeviceCaps.ProductId = pwic.wPid;
		return waveInDeviceCaps;
	}

	private static string GetManufacturer(ushort manufacturerId)
	{
		XmlDocument xmlDocument = Manufacturers;
		XmlElement xmlElement = null;
		if (xmlDocument != null)
		{
			xmlElement = (XmlElement)xmlDocument.SelectSingleNode("/devices/manufacturer[@id='" + manufacturerId.ToString(CultureInfo.InvariantCulture) + "']");
		}
		if (xmlElement == null)
		{
			return "Unknown [" + manufacturerId + "]";
		}
		return xmlElement.GetAttribute("name");
	}

	private static List<WaveInDeviceCaps> GetAllDeviceCaps()
	{
		List<WaveInDeviceCaps> list = new List<WaveInDeviceCaps>();
		int deviceCount = DeviceCount;
		for (int i = 0; i < deviceCount; i++)
		{
			list.Add(GetDeviceCaps(i));
		}
		list.Add(GetDeviceCaps(-1));
		return list;
	}

	private void MaintainBuffers()
	{
		try
		{
			while (buffering)
			{
				lock (bufferingLock)
				{
					while (bufferQueueCount >= bufferQueueSize && bufferReleaseQueue.Count == 0 && buffering)
					{
						Monitor.Wait(bufferingLock);
					}
				}
				while (bufferQueueCount < bufferQueueSize && buffering)
				{
					AddBuffer();
				}
				while (bufferReleaseQueue.Count > 0)
				{
					ProcessDone();
				}
			}
			while (bufferReleaseQueue.Count > 0 || bufferQueueCount > 0)
			{
				lock (bufferingLock)
				{
					while (bufferReleaseQueue.Count == 0)
					{
						Monitor.Wait(bufferingLock, 1000);
					}
				}
				while (bufferReleaseQueue.Count > 0)
				{
					ProcessDone();
				}
			}
		}
		catch (ThreadAbortException)
		{
		}
	}

	private void AddBuffer()
	{
		int num = bufferSize * recordingFormat.BlockAlign;
		IntPtr lpData = Marshal.AllocHGlobal(num);
		NativeMethods.WAVEHDR wAVEHDR = new NativeMethods.WAVEHDR
		{
			dwBufferLength = (uint)num,
			dwFlags = (NativeMethods.WAVEHDRFLAGS)0,
			lpData = lpData,
			dwUser = new IntPtr(12345)
		};
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf((object)wAVEHDR));
		Marshal.StructureToPtr((object)wAVEHDR, intPtr, fDeleteOld: false);
		NativeMethods.Throw(NativeMethods.waveInPrepareHeader(handle, intPtr, (uint)Marshal.SizeOf(typeof(NativeMethods.WAVEHDR))), NativeMethods.ErrorSource.WaveOut);
		NativeMethods.Throw(NativeMethods.waveInAddBuffer(handle, intPtr, (uint)Marshal.SizeOf(typeof(NativeMethods.WAVEHDR))), NativeMethods.ErrorSource.WaveOut);
		lock (bufferingLock)
		{
			bufferQueueCount++;
			Monitor.Pulse(bufferingLock);
		}
	}

	private void ProcessDone()
	{
		IntPtr intPtr;
		lock (bufferingLock)
		{
			intPtr = bufferReleaseQueue.Dequeue();
			Monitor.Pulse(bufferingLock);
		}
		NativeMethods.WAVEHDR wAVEHDR = (NativeMethods.WAVEHDR)Marshal.PtrToStructure(intPtr, typeof(NativeMethods.WAVEHDR));
		IntPtr lpData = wAVEHDR.lpData;
		if (wAVEHDR.dwBytesRecorded != 0 && this.DataReady != null)
		{
			byte[] array = new byte[wAVEHDR.dwBytesRecorded];
			Marshal.Copy(lpData, array, 0, (int)wAVEHDR.dwBytesRecorded);
			this.DataReady(this, new DataReadyEventArgs(array));
		}
		NativeMethods.Throw(NativeMethods.waveInUnprepareHeader(handle, intPtr, (uint)Marshal.SizeOf(typeof(NativeMethods.WAVEHDR))), NativeMethods.ErrorSource.WaveIn);
		Marshal.FreeHGlobal(lpData);
		Marshal.FreeHGlobal(intPtr);
	}

	private void InternalCallback(IntPtr waveInHandle, NativeMethods.WAVEINMESSAGE message, IntPtr instance, IntPtr param1, IntPtr param2)
	{
		if (message == NativeMethods.WAVEINMESSAGE.MM_WIM_DATA)
		{
			lock (bufferingLock)
			{
				bufferReleaseQueue.Enqueue(param1);
				bufferQueueCount--;
				Monitor.Pulse(bufferingLock);
			}
		}
	}

	private void Dispose(bool disposing)
	{
		if (handle != null)
		{
			Close();
		}
	}
}
