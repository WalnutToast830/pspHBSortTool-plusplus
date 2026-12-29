using System;

namespace pspHBSortTool;

internal class SDItem : IComparable
{
	private SDInfo _sdInfo;

	private string _title;

	private string _folder;

	private bool _isReadOnly;

	private DateTime _relDate;

	private long _size;

	public SDInfo SDInfo
	{
		get
		{
			return _sdInfo;
		}
		set
		{
			_sdInfo = value;
		}
	}

	public string Title
	{
		get
		{
			return _title;
		}
		set
		{
			_title = value;
		}
	}

	public string Folder
	{
		get
		{
			return _folder;
		}
		set
		{
			_folder = value;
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

	public DateTime RelDate
	{
		get
		{
			return _relDate;
		}
		set
		{
			_relDate = value;
		}
	}

	public long Size
	{
		get
		{
			return _size;
		}
		set
		{
			_size = value;
		}
	}

	public SDItem()
	{
		_sdInfo = new SDInfo();
		_title = "";
		_folder = "";
		_isReadOnly = false;
		_relDate = DateTime.Now;
		_size = -1L;
	}

	public int CompareTo(SDItem sdi2)
	{
		return _title.CompareTo(sdi2._title);
	}

	public int CompareTo(object sdi2)
	{
		return CompareTo((SDItem)sdi2);
	}
}
