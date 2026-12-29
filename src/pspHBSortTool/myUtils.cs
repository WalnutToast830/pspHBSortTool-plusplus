using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;

namespace pspHBSortTool;

public class myUtils
{
	private static readonly Regex InvalidFilenameRegex = new Regex("[" + Regex.Escape(new string(Path.GetInvalidFileNameChars())) + "]", RegexOptions.Compiled);

	public static long getSizeOfFolder(string path)
	{
		long num = 0L;
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			foreach (FileInfo fileInfo in directoryInfo.EnumerateFiles("*", SearchOption.AllDirectories))
			{
				try
				{
					if ((fileInfo.Attributes & FileAttributes.ReparsePoint) == 0)
					{
						num += fileInfo.Length;
					}
				}
				catch (IOException)
				{
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
		return num;
	}

	public static void SortByKey<TItem, TKey>(List<TItem> list, Converter<TItem, TKey> getKey, bool ascending) where TKey : IComparable<TKey>
	{
		int count = list.Count;
		TKey[] keys = new TKey[count];
		int[] array = new int[count];
		for (int i = 0; i < count; i++)
		{
			keys[i] = getKey(list[i]);
			array[i] = i;
		}
		int sign = (ascending ? 1 : (-1));
		Array.Sort(array, (int x, int y) =>
		{
			int num3 = keys[x].CompareTo(keys[y]) * sign;
			return (num3 == 0) ? x.CompareTo(y) : num3;
		});
		TItem[] array2 = new TItem[count];
		for (int num = 0; num < count; num++)
		{
			array2[num] = list[array[num]];
		}
		for (int num2 = 0; num2 < count; num2++)
		{
			list[num2] = array2[num2];
		}
	}

	public static string MakeFilenameLegal(string filename)
	{
		return InvalidFilenameRegex.Replace(filename, GetUnderscore);
	}

	private static string GetUnderscore(Match m)
	{
		return "_";
	}

	public static bool RenameIndividualFile(string sPath, string sCurrentName, string sNewName)
	{
		if (string.Equals(sNewName, sCurrentName, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		string sourceFileName = Path.Combine(sPath, sCurrentName);
		string text = Path.Combine(sPath, sNewName);
		if (File.Exists(text))
		{
			return false;
		}
		File.Move(sourceFileName, text);
		return true;
	}

	public static long GetAvailableFreeSpace(string path)
	{
		try
		{
			string fullPath = Path.GetFullPath(path);
			string root = Path.GetPathRoot(fullPath);
			if (string.IsNullOrEmpty(root))
			{
				return long.MaxValue;
			}
			return new DriveInfo(root).AvailableFreeSpace;
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException)
		{
			return long.MaxValue;
		}
	}

	/// <summary>
	/// Replaces <paramref name="destDir"/> with a copy of <paramref name="sourceDir"/>.
	/// The copy is staged in a sibling temporary folder and swapped in only after it succeeds,
	/// so an interrupted copy never leaves a half-merged target folder behind.
	/// File and folder timestamps/attributes are preserved.
	/// </summary>
	public static void CopyDirectoryReplacing(string sourceDir, string destDir, CancellationToken token = default)
	{
		if (!Directory.Exists(sourceDir))
		{
			throw new DirectoryNotFoundException("Source folder not found: " + sourceDir);
		}
		string srcFull = TrimSeparators(Path.GetFullPath(sourceDir));
		string dstFull = TrimSeparators(Path.GetFullPath(destDir));
		if (string.Equals(srcFull, dstFull, StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException("Source and destination folders are the same.");
		}
		if (dstFull.StartsWith(srcFull + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) || srcFull.StartsWith(dstFull + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
		{
			throw new IOException("Source and destination folders must not be nested inside each other.");
		}
		string parent = Path.GetDirectoryName(dstFull);
		if (string.IsNullOrEmpty(parent))
		{
			throw new IOException("Invalid destination folder: " + destDir);
		}
		Directory.CreateDirectory(parent);
		string temp = Path.Combine(parent, "." + Path.GetFileName(dstFull) + ".tmp_" + Guid.NewGuid().ToString("N"));
		try
		{
			CopyDirectoryRecursive(srcFull, temp, token);
			Directory.SetLastWriteTimeUtc(temp, Directory.GetLastWriteTimeUtc(srcFull));
			Directory.SetCreationTimeUtc(temp, Directory.GetCreationTimeUtc(srcFull));
			if (Directory.Exists(dstFull))
			{
				DeleteDirectoryRobust(dstFull);
			}
			Directory.Move(temp, dstFull);
			Directory.SetLastWriteTimeUtc(dstFull, Directory.GetLastWriteTimeUtc(srcFull));
			Directory.SetCreationTimeUtc(dstFull, Directory.GetCreationTimeUtc(srcFull));
		}
		catch
		{
			try
			{
				if (Directory.Exists(temp))
				{
					DeleteDirectoryRobust(temp);
				}
			}
			catch
			{
			}
			throw;
		}
	}

	public static void CopyFileReplacing(string sourceFile, string destFile, CancellationToken token = default)
	{
		string dir = Path.GetDirectoryName(destFile);
		if (!string.IsNullOrEmpty(dir))
		{
			Directory.CreateDirectory(dir);
		}
		using FileStream source = new FileStream(sourceFile, FileMode.Open, FileAccess.Read, FileShare.Read);
		using FileStream dest = new FileStream(destFile, FileMode.Create, FileAccess.Write, FileShare.None);
		byte[] buffer = new byte[1024 * 1024];
		int read;
		while ((read = source.Read(buffer, 0, buffer.Length)) > 0)
		{
			token.ThrowIfCancellationRequested();
			dest.Write(buffer, 0, read);
		}
		dest.Flush();
	}

	private static string TrimSeparators(string path)
	{
		return path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
	}

	private static void CopyDirectoryRecursive(string sourceDir, string destDir, CancellationToken token)
	{
		token.ThrowIfCancellationRequested();
		Directory.CreateDirectory(destDir);
		foreach (string file in Directory.EnumerateFiles(sourceDir))
		{
			FileAttributes attributes = File.GetAttributes(file);
			if ((attributes & FileAttributes.ReparsePoint) != 0)
			{
				continue;
			}
			string target = Path.Combine(destDir, Path.GetFileName(file));
			CopyFileReplacing(file, target, token);
			File.SetCreationTimeUtc(target, File.GetCreationTimeUtc(file));
			File.SetLastWriteTimeUtc(target, File.GetLastWriteTimeUtc(file));
			File.SetLastAccessTimeUtc(target, File.GetLastAccessTimeUtc(file));
			File.SetAttributes(target, attributes);
		}
		foreach (string directory in Directory.EnumerateDirectories(sourceDir))
		{
			FileAttributes attributes = File.GetAttributes(directory);
			if ((attributes & FileAttributes.ReparsePoint) != 0)
			{
				continue;
			}
			string target = Path.Combine(destDir, Path.GetFileName(directory));
			CopyDirectoryRecursive(directory, target, token);
			Directory.SetCreationTimeUtc(target, Directory.GetCreationTimeUtc(directory));
			Directory.SetLastWriteTimeUtc(target, Directory.GetLastWriteTimeUtc(directory));
		}
	}

	public static void DeleteDirectoryRobust(string path)
	{
		if (!Directory.Exists(path))
		{
			return;
		}
		foreach (string file in Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories))
		{
			try
			{
				File.SetAttributes(file, FileAttributes.Normal);
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
		Directory.Delete(path, recursive: true);
	}
}
