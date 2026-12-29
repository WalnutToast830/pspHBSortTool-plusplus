using System;

namespace libCiso;

internal class csoHeader
{
	private byte[] _magic;

	private uint _header_size;

	private ulong _total_bytes;

	private uint _block_size;

	private byte _ver;

	private byte _align;

	private byte[] _rsv_06;

	public byte[] Magic
	{
		get
		{
			return _magic;
		}
		set
		{
			_magic = value;
		}
	}

	public uint HeaderSize
	{
		get
		{
			return _header_size;
		}
		set
		{
			_header_size = value;
		}
	}

	public ulong TotalBytes
	{
		get
		{
			return _total_bytes;
		}
		set
		{
			_total_bytes = value;
		}
	}

	public uint BlockSize
	{
		get
		{
			return _block_size;
		}
		set
		{
			_block_size = value;
		}
	}

	public byte Ver
	{
		get
		{
			return _ver;
		}
		set
		{
			_ver = value;
		}
	}

	public byte Align
	{
		get
		{
			return _align;
		}
		set
		{
			_align = value;
		}
	}

	public byte[] Rsv06
	{
		get
		{
			return _rsv_06;
		}
		set
		{
			_rsv_06 = value;
		}
	}

	public csoHeader()
	{
		byte[] magic = new byte[4];
		_magic = magic;
		_header_size = 0u;
		_total_bytes = 0uL;
		_block_size = 0u;
		_ver = 0;
		_align = 0;
		byte[] rsv_ = new byte[2];
		_rsv_06 = rsv_;
	}

	public csoHeader(byte[] buffer)
	{
		_magic = new byte[4];
		for (int i = 0; i < 4; i++)
		{
			_magic[i] = buffer[i];
		}
		_header_size = BitConverter.ToUInt32(buffer, 4);
		_total_bytes = BitConverter.ToUInt64(buffer, 8);
		_block_size = BitConverter.ToUInt32(buffer, 16);
		_ver = buffer[20];
		_align = buffer[21];
		_rsv_06 = new byte[2];
		for (int j = 0; j < 2; j++)
		{
			_rsv_06[j] = buffer[j + 22];
		}
	}
}
