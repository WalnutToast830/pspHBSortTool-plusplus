using System;

namespace pspHBSortTool;

internal class FolderUpdate
{
	private string _fullPath;

	private DateTime _origDateTime;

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

	public FolderUpdate(string fullPath, DateTime origDateTime)
	{
		_fullPath = fullPath;
		_origDateTime = origDateTime;
	}
}
