using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace pspHBSortTool;

internal class IniFile
{
	private int _warningLength;

	private string _game5xx;

	private myTarget _target;

	private string _ebootSize;

	private bool _includePic1;

	private bool _startMaximised;

	private string _iconSize;

	private string _iniFileName;

	private string _iniFilePath;

	private bool _iniFileExists;

	public int WarningLength
	{
		get
		{
			return _warningLength;
		}
		set
		{
			_warningLength = value;
		}
	}

	public string Game5xx
	{
		get
		{
			return _game5xx;
		}
		set
		{
			_game5xx = value;
		}
	}

	public myTarget Target
	{
		get
		{
			return _target;
		}
		set
		{
			_target = value;
		}
	}

	public string EbootSize
	{
		get
		{
			return _ebootSize;
		}
		set
		{
			_ebootSize = value;
		}
	}

	public bool IncludePic1
	{
		get
		{
			return _includePic1;
		}
		set
		{
			_includePic1 = value;
		}
	}

	public bool StartMaximised
	{
		get
		{
			return _startMaximised;
		}
		set
		{
			_startMaximised = value;
		}
	}

	public string IconSize
	{
		get
		{
			return _iconSize;
		}
		set
		{
			_iconSize = value;
		}
	}

	public string IniFileName => _iniFileName;

	public string IniFilePath => _iniFilePath;

	public bool IniFileExists => _iniFileExists;

	public IniFile()
	{
		_warningLength = 60;
		_game5xx = "GAME5XX";
		_target = myTarget.ContextMenu;
		_ebootSize = "Folder";
		_includePic1 = true;
		_startMaximised = true;
		_iconSize = "Medium";
		_iniFileName = "pspHBSortTool++.ini";
		_iniFilePath = CheckForPathOverride();
		_iniFileExists = DoesIniFileExist();
	}

	private string CheckForPathOverride()
	{
		try
		{
			string path = Path.Combine(Application.StartupPath, "useAppData.ini");
			if (File.Exists(path))
			{
				string localUserAppDataPath = Application.LocalUserAppDataPath;
				int length = localUserAppDataPath.LastIndexOf(Path.DirectorySeparatorChar);
				if (length > 0)
				{
					return localUserAppDataPath.Substring(0, length);
				}
			}
		}
		catch
		{
		}
		return Application.StartupPath;
	}

	private bool DoesIniFileExist()
	{
		try
		{
			return File.Exists(Path.Combine(_iniFilePath, _iniFileName));
		}
		catch
		{
			return false;
		}
	}

	private static bool TryGetValue(string line, string key, out string value)
	{
		value = null;
		if (string.IsNullOrEmpty(line))
		{
			return false;
		}
		int num = line.IndexOf('=');
		if (num <= 0)
		{
			return false;
		}
		string text = line.Substring(0, num).Trim();
		if (!string.Equals(text, key, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		value = line.Substring(num + 1).Trim();
		return true;
	}

	public bool ReadIniFile()
	{
		if (!_iniFileExists)
		{
			return true;
		}
		try
		{
			string[] array = File.ReadAllLines(Path.Combine(_iniFilePath, _iniFileName));
			foreach (string text in array)
			{
				if (TryGetValue(text, "WarningLength", out string value))
				{
					if (int.TryParse(value, out int result))
					{
						_warningLength = result;
					}
				}
				else if (TryGetValue(text, "GameFolder", out value))
				{
					if (value.Length > 0)
					{
						_game5xx = value;
					}
				}
				else if (TryGetValue(text, "Target", out value))
				{
					switch (value.ToUpperInvariant())
					{
					case "CONTEXTMENU":
						_target = myTarget.ContextMenu;
						break;
					case "CONTENTBROWSER":
						_target = myTarget.ContentBrowser;
						break;
					case "MULTIPLEMS":
						_target = myTarget.MultipleMS;
						break;
					case "GCLIGHT":
						_target = myTarget.GCLight;
						break;
					case "GCLITE":
						_target = myTarget.GCLite;
						break;
					case "NOPLUGIN":
						_target = myTarget.NoPlugin;
						break;
					}
				}
				else if (TryGetValue(text, "EbootSize", out value))
				{
					switch (value.ToUpperInvariant())
					{
					case "FOLDER":
						_ebootSize = "Folder";
						break;
					case "EBOOT":
						_ebootSize = "Eboot";
						break;
					}
				}
				else if (TryGetValue(text, "IncludePic1", out value))
				{
					switch (value.ToUpperInvariant())
					{
					case "TRUE":
					case "T":
					case "YES":
					case "Y":
						_includePic1 = true;
						break;
					case "FALSE":
					case "F":
					case "NO":
					case "N":
						_includePic1 = false;
						break;
					}
				}
				else if (TryGetValue(text, "StartMaximised", out value))
				{
					switch (value.ToUpperInvariant())
					{
					case "TRUE":
					case "T":
					case "YES":
					case "Y":
						_startMaximised = true;
						break;
					case "FALSE":
					case "F":
					case "NO":
					case "N":
						_startMaximised = false;
						break;
					}
				}
				else if (TryGetValue(text, "IconSize", out value))
				{
					switch (value.ToUpperInvariant())
					{
					case "FULLSIZE":
						_iconSize = "FullSize";
						break;
					case "LARGE":
						_iconSize = "Large";
						break;
					case "MEDIUM":
						_iconSize = "Medium";
						break;
					case "SMALL":
						_iconSize = "Small";
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString());
			return false;
		}
		if (_warningLength < 9)
		{
			_warningLength = 9;
		}
		if (_warningLength > 99)
		{
			_warningLength = 99;
		}
		return true;
	}

	public void SaveIniFile()
	{
		string path = Path.Combine(_iniFilePath, _iniFileName);
		string text = path + ".tmp";
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("WarningLength=" + _warningLength);
			stringBuilder.AppendLine("GameFolder=" + _game5xx);
			stringBuilder.AppendLine("Target=" + _target);
			stringBuilder.AppendLine("EbootSize=" + _ebootSize);
			stringBuilder.AppendLine("IncludePic1=" + (_includePic1 ? "Yes" : "No"));
			stringBuilder.AppendLine("StartMaximised=" + (_startMaximised ? "Yes" : "No"));
			stringBuilder.Append("IconSize=" + _iconSize);
			File.WriteAllText(text, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			if (File.Exists(path))
			{
				File.Replace(text, path, null);
			}
			else
			{
				File.Move(text, path);
			}
			_iniFileExists = true;
		}
		catch
		{
			try
			{
				if (File.Exists(text))
				{
					File.Delete(text);
				}
			}
			catch
			{
			}
			string text2 = "System is unable to create/update IniFile in the\nlocation you are running the application from.\n\nProcessing for this session will continue\nassuming there is no INI file.";
			MessageBox.Show(text2, "Unable to write to INI file...", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			_iniFileExists = false;
		}
	}

	public void SaveIniFileIfExists()
	{
		if (_iniFileExists)
		{
			SaveIniFile();
		}
	}
}
