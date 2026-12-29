using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace libCiso;

internal class cso
{
	private const int hdrSize = 24;

	private const int IndexChunkEntries = 512;

	private const int MaxCompressedBlockSize = 16 * 1024 * 1024;

	private string _csoFileName;

	private csoHeader _hdr;

	private uint _totalBlocks;

	private uint _indexSize;

	private readonly Dictionary<int, uint[]> _indexChunks = new Dictionary<int, uint[]>();

	private bool _validHeader;

	private bool _validIndex;

	public string CsoFileName => _csoFileName;

	public csoHeader CsoHdr => _hdr;

	public uint TotalBlocks => _totalBlocks;

	public uint IndexSize => _indexSize;

	public bool ValidHeader => _validHeader;

	public bool ValidIndex => _validIndex;

	public cso(string sFileIn)
	{
		_csoFileName = sFileIn;
		_hdr = new csoHeader();
		try
		{
			using FileStream fileStream = new FileStream(sFileIn, FileMode.Open, FileAccess.Read, FileShare.Read);
			byte[] array = new byte[24];
			if (!ReadExact(fileStream, array, 0, array.Length))
			{
				_validHeader = false;
				return;
			}
			_hdr = new csoHeader(array);
			_validHeader = ValidateHeader();
			_validIndex = false;
			if (!_validHeader)
			{
				return;
			}
			ulong blocks = (_hdr.TotalBytes + _hdr.BlockSize - 1uL) / _hdr.BlockSize;
			if (blocks == 0 || blocks > int.MaxValue - 2)
			{
				_validHeader = false;
				return;
			}
			_totalBlocks = (uint)blocks;
			ulong indexSize = ((ulong)_totalBlocks + 1uL) * 4uL;
			if (indexSize > uint.MaxValue)
			{
				_validHeader = false;
				return;
			}
			_indexSize = (uint)indexSize;
			_validIndex = fileStream.Length >= 24L + (long)_indexSize;
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException)
		{
			_validHeader = false;
			_validIndex = false;
		}
	}

	private bool ValidateHeader()
	{
		if (_hdr == null || _hdr.Magic == null || _hdr.Magic.Length < 4)
		{
			return false;
		}
		if (_hdr.Magic[0] != 67 || _hdr.Magic[1] != 73 || _hdr.Magic[2] != 83 || _hdr.Magic[3] != 79)
		{
			return false;
		}
		if (_hdr.BlockSize < 512 || _hdr.BlockSize > 16u * 1024u * 1024u)
		{
			return false;
		}
		if (_hdr.TotalBytes == 0)
		{
			return false;
		}
		if (_hdr.Align > 31)
		{
			return false;
		}
		return true;
	}

	public bool GetParamSfo(out MemoryStream msParamSfo)
	{
		return GetParamSfo(out msParamSfo, 4096);
	}

	public bool GetParamSfo(out MemoryStream msParamSfo, int maxPathTableSize)
	{
		return ReadFiles(wantIcon: false, wantPic1: false, wantParam: true, maxPathTableSize, out _, out _, out msParamSfo);
	}

	public bool GetIconAndParamSfo(out MemoryStream msIcon, out MemoryStream msParamSfo)
	{
		return GetIconAndParamSfo(out msIcon, out msParamSfo, 4096);
	}

	public bool GetIconAndParamSfo(out MemoryStream msIcon, out MemoryStream msParamSfo, int maxPathTableSize)
	{
		return ReadFiles(wantIcon: true, wantPic1: false, wantParam: true, maxPathTableSize, out msIcon, out _, out msParamSfo);
	}

	public bool GetIconPic1AndParamSfo(out MemoryStream msIcon, out MemoryStream msPic1, out MemoryStream msParamSfo)
	{
		return ReadFiles(wantIcon: true, wantPic1: true, wantParam: true, 4096, out msIcon, out msPic1, out msParamSfo);
	}

	public bool GetPic1(out MemoryStream msPic1)
	{
		return ReadFiles(wantIcon: false, wantPic1: true, wantParam: false, 4096, out _, out msPic1, out _);
	}

	private bool ReadFiles(bool wantIcon, bool wantPic1, bool wantParam, int maxPathTableSize, out MemoryStream msIcon, out MemoryStream msPic1, out MemoryStream msParamSfo)
	{
		msIcon = null;
		msPic1 = null;
		msParamSfo = null;
		if (!_validHeader || !_validIndex)
		{
			return false;
		}
		try
		{
			using FileStream fs = new FileStream(_csoFileName, FileMode.Open, FileAccess.Read, FileShare.Read);
			long total = _totalBlocks;
			return ImageDirectory.ReadFiles(delegate(int blockNum, out byte[] block)
			{
				return DecryptSingleBlock(fs, blockNum, out block);
			}, total, wantIcon, wantPic1, wantParam, maxPathTableSize, out msIcon, out msPic1, out msParamSfo, _csoFileName);
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException)
		{
			msIcon?.Dispose();
			msPic1?.Dispose();
			msParamSfo?.Dispose();
			msIcon = null;
			msPic1 = null;
			msParamSfo = null;
			return false;
		}
	}

	public bool DecryptSingleBlock(FileStream fs, int blockNum, out byte[] retBA)
	{
		retBA = Array.Empty<byte>();
		if (fs == null || blockNum < 0 || blockNum >= (int)_totalBlocks)
		{
			return false;
		}
		if (!TryGetIndexEntry(fs, blockNum, out uint indexEntry) || !TryGetIndexEntry(fs, blockNum + 1, out uint nextEntry))
		{
			return false;
		}
		uint start = indexEntry & 0x7FFFFFFFu;
		bool plain = (indexEntry & 0x80000000u) != 0;
		uint end = nextEntry & 0x7FFFFFFFu;
		if (end <= start)
		{
			return false;
		}
		ulong offset = (ulong)start << (int)_hdr.Align;
		ulong size = plain ? (ulong)(end - start) : ((ulong)(end - start) << (int)_hdr.Align);
		if (size == 0 || size > MaxCompressedBlockSize || offset + size > (ulong)fs.Length)
		{
			return false;
		}
		if (plain)
		{
			if (size > _hdr.BlockSize)
			{
				return false;
			}
			byte[] plainData = new byte[(int)size];
			fs.Seek((long)offset, SeekOrigin.Begin);
			if (!ReadExact(fs, plainData, 0, plainData.Length))
			{
				return false;
			}
			retBA = plainData;
			return true;
		}
		if (size > _hdr.BlockSize * 2uL + 1024uL)
		{
			return false;
		}
		byte[] compressed = new byte[(int)size];
		fs.Seek((long)offset, SeekOrigin.Begin);
		if (!ReadExact(fs, compressed, 0, compressed.Length))
		{
			return false;
		}
		int maxOut = (int)_hdr.BlockSize;
		byte[] buffer = new byte[maxOut];
		try
		{
			using MemoryStream stream = new MemoryStream(compressed, 0, compressed.Length, writable: false);
			using DeflateStream stream2 = new DeflateStream(stream, CompressionMode.Decompress);
			int num = ReadAllBytesFromStream(stream2, buffer, out bool overflow);
			if (overflow || num <= 0 || num > maxOut)
			{
				return false;
			}
			retBA = new byte[num];
			Array.Copy(buffer, retBA, num);
			return true;
		}
		catch (InvalidDataException)
		{
			return false;
		}
	}

	private bool TryGetIndexEntry(FileStream fs, int entryNum, out uint entry)
	{
		entry = 0u;
		if (fs == null || entryNum < 0 || entryNum > (int)_totalBlocks)
		{
			return false;
		}
		int num = entryNum / 512;
		if (!_indexChunks.TryGetValue(num, out uint[] value))
		{
			long num2 = (long)num * 512L;
			int num3 = (int)Math.Min(512L, (long)_totalBlocks + 1L - num2);
			if (num3 <= 0)
			{
				return false;
			}
			byte[] array = new byte[num3 * 4];
			long offset = 24L + num2 * 4L;
			if (offset + array.Length > fs.Length)
			{
				return false;
			}
			try
			{
				fs.Seek(offset, SeekOrigin.Begin);
				if (!ReadExact(fs, array, 0, array.Length))
				{
					return false;
				}
			}
			catch (IOException)
			{
				return false;
			}
			value = new uint[num3];
			for (int j = 0; j < num3; j++)
			{
				value[j] = BitConverter.ToUInt32(array, j * 4);
			}
			_indexChunks[num] = value;
		}
		int num4 = entryNum - num * 512;
		if (num4 < 0 || num4 >= value.Length)
		{
			return false;
		}
		entry = value[num4];
		return true;
	}

	public static int ReadAllBytesFromStream(Stream stream, byte[] buffer)
	{
		return ReadAllBytesFromStream(stream, buffer, out _);
	}

	public static int ReadAllBytesFromStream(Stream stream, byte[] buffer, out bool overflow)
	{
		overflow = false;
		int i = 0;
		while (i < buffer.Length)
		{
			int num = stream.Read(buffer, i, buffer.Length - i);
			if (num == 0)
			{
				return i;
			}
			i += num;
		}
		if (stream.ReadByte() >= 0)
		{
			overflow = true;
		}
		return i;
	}

	internal static bool ReadExact(Stream stream, byte[] buffer, int offset, int count)
	{
		int num = 0;
		while (num < count)
		{
			int num2 = stream.Read(buffer, offset + num, count - num);
			if (num2 <= 0)
			{
				return false;
			}
			num += num2;
		}
		return true;
	}
}
