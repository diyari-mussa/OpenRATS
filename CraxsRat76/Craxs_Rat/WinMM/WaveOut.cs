using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using System.Xml;
using WinMM.Properties;

namespace WinMM;

public sealed class WaveOut : IDisposable
{
	public const int WaveOutMapperDeviceId = -1;

	private static XmlDocument manufacturers;

	private int deviceId;

	private WaveOutDeviceCaps capabilities;

	private object startStopLock = new object();

	private object bufferingLock = new object();

	private bool buffering;

	private int bufferQueueCount;

	private Queue<IntPtr> bufferReleaseQueue = new Queue<IntPtr>();

	private Thread bufferMaintainerThread;

	private WaveOutSafeHandle handle;

	private NativeMethods.waveOutProc callback;

	public static ReadOnlyCollection<WaveOutDeviceCaps> Devices => GetAllDeviceCaps().AsReadOnly();

	public WaveOutDeviceCaps Capabilities
	{
		get
		{
			if (capabilities == null)
			{
				capabilities = GetDeviceCaps(deviceId);
			}
			return capabilities;
		}
	}

	public Volume Volume
	{
		get
		{
			uint pdwVolume = 0u;
			if (handle != null && !handle.IsInvalid && !handle.IsClosed)
			{
				NativeMethods.Throw(NativeMethods.waveOutGetVolume(handle, ref pdwVolume), NativeMethods.ErrorSource.WaveOut);
			}
			else
			{
				NativeMethods.Throw(NativeMethods.waveOutGetVolume((UIntPtr)(uint)deviceId, ref pdwVolume), NativeMethods.ErrorSource.WaveOut);
			}
			uint num = pdwVolume & 0xFFFF;
			uint num2 = pdwVolume >> 16;
			return new Volume
			{
				Left = (float)num / 65535f,
				Right = (float)num2 / 65535f
			};
		}
		set
		{
			float num = Math.Min(Math.Max(value.Left, 0f), 1f);
			float num2 = Math.Min(Math.Max(value.Right, 0f), 1f);
			uint num3 = (uint)(65535f * num);
			uint num4 = (uint)(65535f * num2);
			uint dwVolume = num3 | (num4 << 16);
			if (handle != null && !handle.IsInvalid && !handle.IsClosed)
			{
				NativeMethods.Throw(NativeMethods.waveOutSetVolume(handle, dwVolume), NativeMethods.ErrorSource.WaveOut);
			}
			else
			{
				NativeMethods.Throw(NativeMethods.waveOutSetVolume((UIntPtr)(uint)deviceId, dwVolume), NativeMethods.ErrorSource.WaveOut);
			}
		}
	}

	public float Pitch
	{
		get
		{
			uint pdwPitch = 0u;
			NativeMethods.Throw(NativeMethods.waveOutGetPitch(handle, ref pdwPitch), NativeMethods.ErrorSource.WaveOut);
			return FixedToFloat(pdwPitch);
		}
		set
		{
			NativeMethods.Throw(NativeMethods.waveOutSetPitch(handle, FloatToFixed(value)), NativeMethods.ErrorSource.WaveOut);
		}
	}

	public float PlaybackRate
	{
		get
		{
			uint pdwRate = 0u;
			NativeMethods.Throw(NativeMethods.waveOutGetPlaybackRate(handle, ref pdwRate), NativeMethods.ErrorSource.WaveOut);
			return FixedToFloat(pdwRate);
		}
		set
		{
			NativeMethods.Throw(NativeMethods.waveOutSetPlaybackRate(handle, FloatToFixed(value)), NativeMethods.ErrorSource.WaveOut);
		}
	}

	private static int DeviceCount => (int)NativeMethods.waveOutGetNumDevs();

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

	public event EventHandler<WaveOutMessageReceivedEventArgs> MessageReceived;

	public WaveOut(int deviceId)
	{
		if (deviceId >= DeviceCount && deviceId != -1)
		{
			throw new ArgumentOutOfRangeException("deviceId", "The Device ID specified was not within the valid range.");
		}
		callback = InternalCallback;
		this.deviceId = deviceId;
	}

	~WaveOut()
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
			IntPtr phwo = default(IntPtr);
			NativeMethods.Throw(NativeMethods.waveOutOpen(ref phwo, (uint)deviceId, ref pwfx, callback, (IntPtr)0, NativeMethods.WAVEOPENFLAGS.CALLBACK_FUNCTION | NativeMethods.WAVEOPENFLAGS.WAVE_FORMAT_DIRECT), NativeMethods.ErrorSource.WaveOut);
			handle = new WaveOutSafeHandle(phwo);
			lock (bufferingLock)
			{
				buffering = true;
				Monitor.Pulse(bufferingLock);
			}
			bufferMaintainerThread = new Thread(MaintainBuffers);
			bufferMaintainerThread.IsBackground = true;
			bufferMaintainerThread.Name = "WaveOut MaintainBuffers thread. (DeviceID = " + deviceId + ")";
			bufferMaintainerThread.Start();
		}
	}

	public void Close()
	{
		lock (startStopLock)
		{
			if (handle != null && !handle.IsClosed && !handle.IsInvalid)
			{
				Stop();
				lock (bufferingLock)
				{
					buffering = false;
					Monitor.Pulse(bufferingLock);
				}
				bufferMaintainerThread.Join();
				handle.Close();
				handle = null;
			}
		}
	}

	public void Write(byte[] bufferData)
	{
		lock (startStopLock)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(bufferData.Length);
			Marshal.Copy(bufferData, 0, intPtr, bufferData.Length);
			NativeMethods.WAVEHDR wAVEHDR = new NativeMethods.WAVEHDR
			{
				dwBufferLength = (uint)bufferData.Length,
				dwFlags = (NativeMethods.WAVEHDRFLAGS)0,
				lpData = intPtr,
				dwUser = new IntPtr(12345)
			};
			IntPtr intPtr2 = Marshal.AllocHGlobal(Marshal.SizeOf((object)wAVEHDR));
			Marshal.StructureToPtr((object)wAVEHDR, intPtr2, fDeleteOld: false);
			NativeMethods.Throw(NativeMethods.waveOutPrepareHeader(handle, intPtr2, (uint)Marshal.SizeOf(typeof(NativeMethods.WAVEHDR))), NativeMethods.ErrorSource.WaveOut);
			NativeMethods.Throw(NativeMethods.waveOutWrite(handle, intPtr2, (uint)Marshal.SizeOf(typeof(NativeMethods.WAVEHDR))), NativeMethods.ErrorSource.WaveOut);
			lock (bufferingLock)
			{
				bufferQueueCount++;
				Monitor.Pulse(bufferingLock);
			}
		}
	}

	public void Pause()
	{
		lock (startStopLock)
		{
			NativeMethods.Throw(NativeMethods.waveOutPause(handle), NativeMethods.ErrorSource.WaveOut);
		}
	}

	public void Resume()
	{
		lock (startStopLock)
		{
			NativeMethods.Throw(NativeMethods.waveOutRestart(handle), NativeMethods.ErrorSource.WaveOut);
		}
	}

	public void Stop()
	{
		lock (startStopLock)
		{
			NativeMethods.Throw(NativeMethods.waveOutReset(handle), NativeMethods.ErrorSource.WaveOut);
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
		IntPtr phwo = new IntPtr(0);
		NativeMethods.MMSYSERROR mMSYSERROR = NativeMethods.waveOutOpen(ref phwo, (uint)deviceId, ref pwfx, null, (IntPtr)0, NativeMethods.WAVEOPENFLAGS.WAVE_FORMAT_QUERY);
		switch (mMSYSERROR)
		{
		case NativeMethods.MMSYSERROR.MMSYSERR_NOERROR:
			return true;
		case NativeMethods.MMSYSERROR.WAVERR_BADFORMAT:
			return false;
		default:
			NativeMethods.Throw(mMSYSERROR, NativeMethods.ErrorSource.WaveOut);
			return false;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private static WaveOutDeviceCaps GetDeviceCaps(int deviceId)
	{
		NativeMethods.WAVEOUTCAPS pwoc = default(NativeMethods.WAVEOUTCAPS);
		NativeMethods.waveOutGetDevCaps(new UIntPtr((uint)deviceId), ref pwoc, (uint)Marshal.SizeOf(pwoc.GetType()));
		WaveOutDeviceCaps waveOutDeviceCaps = new WaveOutDeviceCaps();
		waveOutDeviceCaps.DeviceId = deviceId;
		waveOutDeviceCaps.Channels = pwoc.wChannels;
		waveOutDeviceCaps.DriverVersion = (int)pwoc.vDriverVersion;
		waveOutDeviceCaps.Manufacturer = GetManufacturer(pwoc.wMid);
		waveOutDeviceCaps.Name = pwoc.szPname;
		waveOutDeviceCaps.ProductId = pwoc.wPid;
		waveOutDeviceCaps.Capabilities = pwoc.dwSupport;
		return waveOutDeviceCaps;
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

	private static uint FloatToFixed(float value)
	{
		short num = (short)value;
		ushort num2 = (ushort)((value - (float)num) * 65535f);
		return (uint)((num << 8) | (num2 >>> 8));
	}

	private static float FixedToFloat(uint value)
	{
		short num = (short)(value >> 8);
		ushort num2 = (ushort)value;
		return (float)num + (float)(int)num2 / 65535f;
	}

	private static List<WaveOutDeviceCaps> GetAllDeviceCaps()
	{
		List<WaveOutDeviceCaps> list = new List<WaveOutDeviceCaps>();
		int deviceCount = DeviceCount;
		for (int i = 0; i < deviceCount; i++)
		{
			list.Add(GetDeviceCaps(i));
		}
		list.Add(GetDeviceCaps(-1));
		return list;
	}

	private void InternalCallback(IntPtr waveOutHandle, NativeMethods.WAVEOUTMESSAGE message, IntPtr instance, IntPtr param1, IntPtr param2)
	{
		if (message == NativeMethods.WAVEOUTMESSAGE.WOM_DONE)
		{
			lock (bufferingLock)
			{
				bufferReleaseQueue.Enqueue(param1);
				bufferQueueCount--;
				Monitor.Pulse(bufferingLock);
			}
		}
		if (this.MessageReceived != null)
		{
			this.MessageReceived(this, new WaveOutMessageReceivedEventArgs((WaveOutMessage)message));
		}
	}

	private void MaintainBuffers()
	{
		try
		{
			while (buffering || bufferQueueCount > 0 || bufferReleaseQueue.Count > 0)
			{
				lock (bufferingLock)
				{
					while (bufferReleaseQueue.Count == 0 && (bufferQueueCount > 0 || buffering))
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

	private void ProcessDone()
	{
		IntPtr intPtr;
		lock (bufferingLock)
		{
			intPtr = bufferReleaseQueue.Dequeue();
			Monitor.Pulse(bufferingLock);
		}
		IntPtr lpData = ((NativeMethods.WAVEHDR)Marshal.PtrToStructure(intPtr, typeof(NativeMethods.WAVEHDR))).lpData;
		NativeMethods.Throw(NativeMethods.waveOutUnprepareHeader(handle, intPtr, (uint)Marshal.SizeOf(typeof(NativeMethods.WAVEHDR))), NativeMethods.ErrorSource.WaveOut);
		Marshal.FreeHGlobal(lpData);
		Marshal.FreeHGlobal(intPtr);
	}

	private void Dispose(bool disposing)
	{
		if (handle != null)
		{
			Close();
		}
	}
}
