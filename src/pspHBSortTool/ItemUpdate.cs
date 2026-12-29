using System;

namespace pspHBSortTool;

internal class ItemUpdate
{
	private string _fullPath;

	private DateTime _origDateTime;

	private bool _isFile;

	private bool _isModifiedDateTime;

	private bool _isReadOnly;

	public string FullPath
	{
		get
		{
			return _fullPath;
		}
		set
		{
			_fullPath = value;
		}
	}

	public DateTime OrigDateTime
	{
		get
		{
			return _origDateTime;
		}
		set
		{
			_origDateTime = value;
		}
	}

	public bool IsFile
	{
		get
		{
			return _isFile;
		}
		set
		{
			_isFile = value;
		}
	}

	public bool IsModifiedDateTime
	{
		get
		{
			return _isModifiedDateTime;
		}
		set
		{
			_isModifiedDateTime = value;
		}
	}

	public bool IsReadOnly
	{
		get
		{
			return _isReadOnly;
		}
		set
		{
			_isReadOnly = value;
		}
	}

	public ItemUpdate(string fullPath, DateTime origDateTime, bool isFile, bool isModifiedDateTime, bool isReadOnly)
	{
		_fullPath = fullPath;
		_origDateTime = origDateTime;
		_isFile = isFile;
		_isModifiedDateTime = isModifiedDateTime;
		_isReadOnly = isReadOnly;
	}
}
