using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace pspHBSortTool;

/// <summary>
/// Bounds-checked PARAM.SFO reader/writer shared by the main grid and save-data tools.
/// </summary>
internal static class SfoHelper
{
	private sealed class Entry
	{
		public string Key;

		public int Size;

		public int Offset;
	}

	private sealed class Document
	{
		public byte[] Data;

		public int DataStart;

		public List<Entry> Entries;
	}

	public static bool DecodeParamSfo(Stream stream, out ParamSfo paramSfo)
	{
		paramSfo = new ParamSfo();
		if (!TryParse(stream, out Document document))
		{
			return false;
		}
		foreach (Entry entry in document.Entries)
		{
			if (string.Equals(entry.Key, "TITLE", StringComparison.OrdinalIgnoreCase))
			{
				paramSfo.psTitle = ReadString(document.Data, entry);
			}
			else if (string.Equals(entry.Key, "DISC_ID", StringComparison.OrdinalIgnoreCase))
			{
				paramSfo.psDiscId = ReadString(document.Data, entry);
			}
			else if (string.Equals(entry.Key, "CATEGORY", StringComparison.OrdinalIgnoreCase))
			{
				paramSfo.psCategory = ReadString(document.Data, entry);
			}
			else if (string.Equals(entry.Key, "PARENTAL_LEVEL", StringComparison.OrdinalIgnoreCase))
			{
				if (entry.Size >= 4)
				{
					paramSfo.psParentalLevel = BitConverter.ToInt32(document.Data, entry.Offset);
				}
			}
			else if (string.Equals(entry.Key, "PSP_SYSTEM_VER", StringComparison.OrdinalIgnoreCase))
			{
				paramSfo.psSystemVer = ReadString(document.Data, entry);
			}
		}
		return true;
	}

	public static bool DecodeSDParamSfo(Stream stream, out SDParamSfo sdParamSfo)
	{
		sdParamSfo = new SDParamSfo();
		if (!TryParse(stream, out Document document))
		{
			return false;
		}
		foreach (Entry entry in document.Entries)
		{
			if (string.Equals(entry.Key, "TITLE", StringComparison.OrdinalIgnoreCase))
			{
				sdParamSfo.Title = ReadString(document.Data, entry);
			}
			else if (string.Equals(entry.Key, "SAVEDATA_TITLE", StringComparison.OrdinalIgnoreCase))
			{
				sdParamSfo.SDTitle = ReadString(document.Data, entry);
			}
			else if (string.Equals(entry.Key, "SAVEDATA_DETAIL", StringComparison.OrdinalIgnoreCase))
			{
				sdParamSfo.SDDetail = ReadString(document.Data, entry);
			}
		}
		return true;
	}

	public static bool UpdateTitle(MemoryStream streamParamSfo, string sNewTitle)
	{
		if (streamParamSfo == null || sNewTitle == null || !TryParse(streamParamSfo, out Document document))
		{
			return false;
		}
		Entry title = null;
		foreach (Entry entry in document.Entries)
		{
			if (string.Equals(entry.Key, "TITLE", StringComparison.OrdinalIgnoreCase))
			{
				title = entry;
				break;
			}
		}
		if (title == null || title.Size <= 0)
		{
			return false;
		}
		byte[] bytes = Encoding.ASCII.GetBytes(sNewTitle);
		int capacity = title.Size;
		bool hasTerminator = document.Data[title.Offset + title.Size - 1] == 0;
		if (hasTerminator)
		{
			capacity--;
		}
		int originalLength = ReadString(document.Data, title).Length;
		int writeLength = Math.Min(originalLength, capacity);
		if (bytes.Length > writeLength)
		{
			return false;
		}
		for (int i = 0; i < writeLength; i++)
		{
			document.Data[title.Offset + i] = (i < bytes.Length) ? bytes[i] : (byte)'_';
		}
		if (hasTerminator)
		{
			document.Data[title.Offset + title.Size - 1] = 0;
		}
		try
		{
			streamParamSfo.Seek(document.DataStart, SeekOrigin.Begin);
			streamParamSfo.Write(document.Data, 0, document.Data.Length);
			streamParamSfo.SetLength(document.DataStart + document.Data.Length);
			streamParamSfo.Flush();
			return true;
		}
		catch (IOException)
		{
			return false;
		}
	}

	private static string ReadString(byte[] data, Entry entry)
	{
		if (entry.Size <= 0 || entry.Offset < 0 || entry.Offset + entry.Size > data.Length)
		{
			return "";
		}
		int length = entry.Size;
		for (int i = 0; i < entry.Size; i++)
		{
			if (data[entry.Offset + i] == 0)
			{
				length = i;
				break;
			}
		}
		return Encoding.ASCII.GetString(data, entry.Offset, length);
	}

	private static bool TryParse(Stream stream, out Document document)
	{
		document = null;
		if (stream == null || !stream.CanSeek)
		{
			return false;
		}
		try
		{
			long length = stream.Length;
			if (length < 20 || length > int.MaxValue)
			{
				return false;
			}
			stream.Seek(0L, SeekOrigin.Begin);
			byte[] header = new byte[20];
			if (!ReadExact(stream, header, 0, 20))
			{
				return false;
			}
			int keyStart = BitConverter.ToInt32(header, 8);
			int dataStart = BitConverter.ToInt32(header, 12);
			int count = BitConverter.ToInt32(header, 16);
			long entriesEnd = 20L + (long)count * 16L;
			if (count < 0 || count > 100000 || keyStart < 20 || entriesEnd > keyStart || dataStart <= keyStart || dataStart > length)
			{
				return false;
			}
			int keyLength = dataStart - keyStart;
			int dataLength = (int)(length - dataStart);
			if (keyLength <= 0 || dataLength <= 0)
			{
				return false;
			}
			byte[] entryBytes = new byte[count * 16];
			stream.Seek(20L, SeekOrigin.Begin);
			if (!ReadExact(stream, entryBytes, 0, entryBytes.Length))
			{
				return false;
			}
			byte[] keys = new byte[keyLength];
			stream.Seek(keyStart, SeekOrigin.Begin);
			if (!ReadExact(stream, keys, 0, keys.Length))
			{
				return false;
			}
			byte[] data = new byte[dataLength];
			stream.Seek(dataStart, SeekOrigin.Begin);
			if (!ReadExact(stream, data, 0, data.Length))
			{
				return false;
			}
			List<Entry> list = new List<Entry>(count);
			for (int i = 0; i < count; i++)
			{
				int baseIndex = i * 16;
				int keyOffset = BitConverter.ToInt16(entryBytes, baseIndex);
				int size = BitConverter.ToInt32(entryBytes, baseIndex + 4);
				int offset = BitConverter.ToInt32(entryBytes, baseIndex + 12);
				if (keyOffset < 0 || keyOffset >= keys.Length || size < 0 || offset < 0 || offset > data.Length || size > data.Length - offset)
				{
					continue;
				}
				int keyEnd = keyOffset;
				while (keyEnd < keys.Length && keys[keyEnd] != 0)
				{
					keyEnd++;
				}
				string key = Encoding.ASCII.GetString(keys, keyOffset, keyEnd - keyOffset);
				list.Add(new Entry
				{
					Key = key,
					Size = size,
					Offset = offset
				});
			}
			document = new Document
			{
				Data = data,
				DataStart = dataStart,
				Entries = list
			};
			return true;
		}
		catch (Exception ex) when (ex is IOException || ex is ArgumentException || ex is NotSupportedException)
		{
			return false;
		}
	}

	private static bool ReadExact(Stream stream, byte[] buffer, int offset, int count)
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
