using System;
using System.IO;

namespace libCiso;

internal class iso
{
	private const int blockSize = 2048;

	private string _isoFileName;

	private long _isoFileSize;

	private long _totalBlocks;

	public string IsoFileName => _isoFileName;

	public long IsoFileSize => _isoFileSize;

	public long TotalBlocks => _totalBlocks;

	public iso(string sFileIn)
	{
		_isoFileName = sFileIn;
		try
		{
			_isoFileSize = new FileInfo(_isoFileName).Length;
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException)
		{
			_isoFileSize = 0L;
		}
		_totalBlocks = (_isoFileSize + 2047L) / 2048L;
	}

	public bool GetParamSfo(out MemoryStream msParamSfo)
	{
		return ReadFiles(wantIcon: false, wantPic1: false, wantParam: true, 4096, out _, out _, out msParamSfo);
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
		if (_totalBlocks < 17)
		{
			return false;
		}
		try
		{
			using FileStream fs = new FileStream(_isoFileName, FileMode.Open, FileAccess.Read, FileShare.Read);
			return ImageDirectory.ReadFiles(delegate(int blockNum, out byte[] block)
			{
				return ReadSingleBlock(fs, blockNum, out block);
			}, _totalBlocks, wantIcon, wantPic1, wantParam, maxPathTableSize, out msIcon, out msPic1, out msParamSfo, _isoFileName);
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

	public bool ReadSingleBlock(FileStream fs, int blockNum, out byte[] retBA)
	{
		retBA = Array.Empty<byte>();
		if (fs == null || blockNum < 0 || blockNum >= _totalBlocks)
		{
			return false;
		}
		long offset = (long)blockNum * 2048L;
		if (offset + 2048L > fs.Length)
		{
			return false;
		}
		byte[] array = new byte[2048];
		try
		{
			fs.Seek(offset, SeekOrigin.Begin);
			if (!cso.ReadExact(fs, array, 0, 2048))
			{
				return false;
			}
		}
		catch (IOException)
		{
			return false;
		}
		retBA = array;
		return true;
	}

	public bool UpdateParamSfo(MemoryStream msParamSfo)
	{
		if (msParamSfo == null || _totalBlocks < 17)
		{
			return false;
		}
		try
		{
			using FileStream fs = new FileStream(_isoFileName, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
			byte[] pvd = null;
			bool found = false;
			for (int i = 16; i < _totalBlocks; i++)
			{
				if (!ReadSingleBlock(fs, i, out pvd) || pvd == null || pvd.Length == 0)
				{
					return false;
				}
				if (pvd[0] == 1)
				{
					found = true;
					break;
				}
				if (pvd[0] == byte.MaxValue)
				{
					return false;
				}
			}
			if (!found || pvd.Length < 144)
			{
				return false;
			}
			int pathTableSize = BitConverter.ToInt32(pvd, 132);
			int pathTableBlock = BitConverter.ToInt32(pvd, 140);
			if (pathTableSize <= 0 || pathTableSize > 4096 || pathTableBlock < 0 || pathTableBlock >= _totalBlocks)
			{
				return false;
			}
			if (!ReadSingleBlock(fs, pathTableBlock, out byte[] pathTable) || pathTable == null)
			{
				return false;
			}
			int limit = Math.Min(pathTableSize, pathTable.Length);
			int dirBlock = -1;
			for (int j = 0; j < limit; )
			{
				int len = pathTable[j];
				if (len == 0)
				{
					break;
				}
				if (j + 8 + len > pathTable.Length)
				{
					break;
				}
				string name = System.Text.Encoding.ASCII.GetString(pathTable, j + 8, len);
				if (string.Equals(name, "PSP_GAME", StringComparison.OrdinalIgnoreCase))
				{
					dirBlock = BitConverter.ToInt32(pathTable, j + 2);
					break;
				}
				int step = 9 + len;
				if (step <= 0)
				{
					break;
				}
				j += step;
			}
			if (dirBlock < 0 || dirBlock >= _totalBlocks || !ReadSingleBlock(fs, dirBlock, out byte[] dir) || dir == null)
			{
				return false;
			}
			for (int k = 0; k < dir.Length; )
			{
				int recLen = dir[k];
				if (recLen == 0)
				{
					break;
				}
				if (recLen < 33 || k + 33 > dir.Length)
				{
					break;
				}
				int nameLen = dir[k + 32];
				if (k + 33 + nameLen > dir.Length)
				{
					break;
				}
				string name = System.Text.Encoding.ASCII.GetString(dir, k + 33, nameLen);
				if (string.Equals(name, "PARAM.SFO", StringComparison.OrdinalIgnoreCase))
				{
					int lba = BitConverter.ToInt32(dir, k + 2);
					int size = BitConverter.ToInt32(dir, k + 10);
					if (lba < 0 || size <= 0 || msParamSfo.Length != size)
					{
						return false;
					}
					byte[] data = msParamSfo.ToArray();
					int written = 0;
					int blockNum = lba;
					while (written < data.Length)
					{
						int take = Math.Min(2048, data.Length - written);
						byte[] block = new byte[take];
						Buffer.BlockCopy(data, written, block, 0, take);
						if (!WriteSingleBlock(fs, blockNum, block))
						{
							return false;
						}
						written += take;
						blockNum++;
					}
					ImageDirectory.InvalidateCache(_isoFileName);
					return true;
				}
				k += recLen;
			}
			return false;
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException)
		{
			return false;
		}
	}

	public bool WriteSingleBlock(FileStream fs, int blockNum, byte[] retBA)
	{
		if (fs == null || blockNum < 0 || blockNum >= _totalBlocks || retBA == null || retBA.Length == 0 || retBA.Length > 2048)
		{
			return false;
		}
		long offset = (long)blockNum * 2048L;
		if (offset + retBA.Length > _isoFileSize)
		{
			return false;
		}
		try
		{
			fs.Seek(offset, SeekOrigin.Begin);
			fs.Write(retBA, 0, retBA.Length);
			return true;
		}
		catch (IOException)
		{
			return false;
		}
	}
}
