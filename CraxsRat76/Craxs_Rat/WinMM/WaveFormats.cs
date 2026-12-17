using System;

namespace WinMM;

[Flags]
public enum WaveFormats
{
	Mono8Bit11Khz = 1,
	Stereo8Bit11Khz = 2,
	Mono16Bit11Khz = 4,
	Stereo16Bit11Khz = 8,
	Mono8Bit22Khz = 0x10,
	Stereo8Bit22Khz = 0x20,
	Mono16Bit22Khz = 0x40,
	Stereo16Bit22Khz = 0x80,
	Mono8Bit44Khz = 0x100,
	Stereo8Bit44Khz = 0x200,
	Mono16Bit44Khz = 0x400,
	Stereo16Bit44Khz = 0x800,
	Mono8Bit48Khz = 0x1000,
	Stereo8Bit48Khz = 0x2000,
	Mono16Bit48Khz = 0x4000,
	Stereo16Bit48Khz = 0x8000,
	Mono8Bit96Khz = 0x10000,
	Stereo8Bit96Khz = 0x20000,
	Mono16Bit96Khz = 0x40000,
	Stereo16Bit96Khz = 0x80000
}
