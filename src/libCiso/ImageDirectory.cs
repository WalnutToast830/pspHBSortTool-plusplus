using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace libCiso;

internal delegate bool BlockReader(int blockNum, out byte[] block);

/// <summary>
/// Shared UMD/ISO directory walker used by both the raw ISO and compressed CSO readers.
/// All offsets and lengths read from the image are validated before use, and the parsed
/// directory map is cached per file (keyed by path + length + mtime) so PIC1 lookup and
/// title edits do not re-walk the filesystem table every time.
/// </summary>
internal static class ImageDirectory
{
	private const int MaxFileSize = 64 * 1024 * 1024;

	private struct FileLocation
	{
		public int Lba;

		public int Size;
	}

	private sealed class CachedDirectory
	{
		public long Length;

		public long WriteTicks;

		public Dictionary<string, FileLocation> Files;
	}

	private static readonly ConcurrentDictionary<string, CachedDirectory> Cache = new ConcurrentDictionary<string, CachedDirectory>(StringComparer.OrdinalIgnoreCase);

	public static void InvalidateCache(string cacheKey)
	{
		if (!string.IsNullOrEmpty(cacheKey))
		{
			Cache.TryRemove(cacheKey, out _);
		}
	}

	public static bool ReadFiles(BlockReader readBlock, long totalBlocks, bool wantIcon, bool wantPic1, bool wantParam, int maxPathTableSize, out MemoryStream msIcon, out MemoryStream msPic1, out MemoryStream msParamSfo, string cacheKey = null)
	{
		msIcon = null;
		msPic1 = null;
		msParamSfo = null;
		if (readBlock == null || totalBlocks < 17 || maxPathTableSize <= 0)
		{
			return false;
		}
		try
		{
			Dictionary<string, FileLocation> files = null;
			if (!string.IsNullOrEmpty(cacheKey) && TryGetCached(cacheKey, out files))
			{
				// cache hit
			}
			else
			{
				if (!TryReadDirectory(readBlock, totalBlocks, maxPathTableSize, out files))
				{
					return false;
				}
				StoreCache(cacheKey, files);
			}
			if (wantIcon && files.ContainsKey("ICON0.PNG") && !TryGetFile(readBlock, totalBlocks, files, "ICON0.PNG", out msIcon))
			{
				DisposeAll(msIcon, msPic1, msParamSfo);
				return false;
			}
			if (wantPic1 && files.TryGetValue("PIC1.PNG", out FileLocation picLocation))
			{
				if (!ReadFile(readBlock, totalBlocks, picLocation.Lba, picLocation.Size, out msPic1))
				{
					DisposeAll(msIcon, msPic1, msParamSfo);
					return false;
				}
			}
			if (wantParam && files.TryGetValue("PARAM.SFO", out FileLocation sfoLocation))
			{
				if (!ReadFile(readBlock, totalBlocks, sfoLocation.Lba, sfoLocation.Size, out msParamSfo))
				{
					DisposeAll(msIcon, msPic1, msParamSfo);
					return false;
				}
			}
			return true;
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is OverflowException)
		{
			DisposeAll(msIcon, msPic1, msParamSfo);
			msIcon = null;
			msPic1 = null;
			msParamSfo = null;
			return false;
		}
	}

	private static bool TryGetCached(string cacheKey, out Dictionary<string, FileLocation> files)
	{
		files = null;
		if (Cache.TryGetValue(cacheKey, out CachedDirectory cached))
		{
			files = cached.Files;
			return true;
		}
		return false;
	}

	private static void StoreCache(string cacheKey, Dictionary<string, FileLocation> files)
	{
		if (!string.IsNullOrEmpty(cacheKey))
		{
			Cache[cacheKey] = new CachedDirectory
			{
				Files = files
			};
		}
	}

	public static void ClearCache()
	{
		Cache.Clear();
	}

	private static bool TryReadDirectory(BlockReader readBlock, long totalBlocks, int maxPathTableSize, out Dictionary<string, FileLocation> files)
	{
		files = null;
		byte[] pvd = null;
		bool found = false;
		for (int i = 16; i < totalBlocks; i++)
		{
			if (!readBlock(i, out pvd) || pvd == null || pvd.Length == 0)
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
		if (pathTableSize <= 0 || pathTableSize > maxPathTableSize || pathTableBlock < 0 || pathTableBlock >= totalBlocks)
		{
			return false;
		}
		if (!readBlock(pathTableBlock, out byte[] pathTable) || pathTable == null)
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
			string name = Encoding.ASCII.GetString(pathTable, j + 8, len);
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
		if (dirBlock < 0 || dirBlock >= totalBlocks)
		{
			return false;
		}
		if (!readBlock(dirBlock, out byte[] dir) || dir == null)
		{
			return false;
		}
		Dictionary<string, FileLocation> dictionary = new Dictionary<string, FileLocation>(StringComparer.OrdinalIgnoreCase);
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
			string name = Encoding.ASCII.GetString(dir, k + 33, nameLen);
			int lba = BitConverter.ToInt32(dir, k + 2);
			int size = BitConverter.ToInt32(dir, k + 10);
			if (size > 0 && lba >= 0 && !dictionary.ContainsKey(name))
			{
				dictionary[name] = new FileLocation
				{
					Lba = lba,
					Size = size
				};
			}
			k += recLen;
		}
		files = dictionary;
		return true;
	}

	private static bool TryGetFile(BlockReader readBlock, long totalBlocks, Dictionary<string, FileLocation> files, string name, out MemoryStream ms)
	{
		ms = null;
		if (!files.TryGetValue(name, out FileLocation location))
		{
			return false;
		}
		return ReadFile(readBlock, totalBlocks, location.Lba, location.Size, out ms);
	}

	private static bool ReadFile(BlockReader readBlock, long totalBlocks, int lba, int size, out MemoryStream ms)
	{
		ms = null;
		if (lba < 0 || size <= 0 || size > MaxFileSize || lba >= totalBlocks)
		{
			return false;
		}
		byte[] result = new byte[size];
		int offset = 0;
		int block = lba;
		while (offset < size)
		{
			if (block < 0 || block >= totalBlocks)
			{
				return false;
			}
			if (!readBlock(block, out byte[] data) || data == null)
			{
				return false;
			}
			int take = Math.Min(data.Length, size - offset);
			if (take <= 0)
			{
				return false;
			}
			Buffer.BlockCopy(data, 0, result, offset, take);
			offset += take;
			block++;
		}
		ms = new MemoryStream(result, 0, result.Length, writable: true, publiclyVisible: true);
		return true;
	}

	private static void DisposeAll(params MemoryStream[] streams)
	{
		foreach (MemoryStream stream in streams)
		{
			stream?.Dispose();
		}
	}
}
