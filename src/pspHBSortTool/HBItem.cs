using System;

namespace pspHBSortTool;

internal class HBItem : IComparable
{
	private string _title;

	private string _fileName;

	private string _filePath;

	private int _fileSizeMb;

	private bool _isReadOnly;

	private int _thumbIndex;

	private HBCategory _hbcCategory;

	private string _location;

	private myHBType _hbType;

	private DateTime _relevantDate;

	private HBInfo _hbInfo;

	private myEbootFound _ebootFound;

	private string _uniqueID;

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

	public string Name
	{
		get
		{
			return _fileName;
		}
		set
		{
			_fileName = value;
		}
	}

	public string Path
	{
		get
		{
			return _filePath;
		}
		set
		{
			_filePath = value;
		}
	}

	public int FileSizeMb
	{
		get
		{
			return _fileSizeMb;
		}
		set
		{
			_fileSizeMb = value;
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

	public int ThumbIndex
	{
		get
		{
			return _thumbIndex;
		}
		set
		{
			_thumbIndex = value;
		}
	}

	public HBCategory Category
	{
		get
		{
			return _hbcCategory;
		}
		set
		{
			_hbcCategory = value;
		}
	}

	public string Location
	{
		get
		{
			return _location;
		}
		set
		{
			_location = value;
		}
	}

	public myHBType HBType
	{
		get
		{
			return _hbType;
		}
		set
		{
			_hbType = value;
		}
	}

	public DateTime Date
	{
		get
		{
			return _relevantDate;
		}
		set
		{
			_relevantDate = value;
		}
	}

	public HBInfo HBInfo
	{
		get
		{
			return _hbInfo;
		}
		set
		{
			_hbInfo = value;
		}
	}

	public myEbootFound EbootFound
	{
		get
		{
			return _ebootFound;
		}
		set
		{
			_ebootFound = value;
		}
	}

	public string UniqueID => _uniqueID;

	public HBItem(string title, string fileName, string filePath, int fileSizeMb, bool isReadOnly, int thumbIndex, HBCategory hbcCategory, string location, myHBType hbType, DateTime relevantDate, HBInfo hbInfo, myEbootFound ebootFound)
	{
		_title = title;
		_fileName = fileName;
		_filePath = filePath;
		_fileSizeMb = fileSizeMb;
		_isReadOnly = isReadOnly;
		_thumbIndex = thumbIndex;
		_hbcCategory = hbcCategory;
		_location = location;
		_hbType = hbType;
		_relevantDate = relevantDate;
		_hbInfo = hbInfo;
		_ebootFound = ebootFound;
		_uniqueID = (_location + "£!" + _hbcCategory.DisplayName + "£!" + _fileName).ToUpperInvariant();
	}

	public HBItem(string title, string fileName, string filePath, int fileSizeMb, bool isReadOnly, int thumbIndex, HBCategory hbcCategory, string location, myHBType hbType, DateTime relevantDate, HBInfo hbInfo)
		: this(title, fileName, filePath, fileSizeMb, isReadOnly, thumbIndex, hbcCategory, location, hbType, relevantDate, hbInfo, myEbootFound.NotChecked)
	{
	}

	public int CompareTo(HBItem hbi2)
	{
		return -_relevantDate.CompareTo(hbi2._relevantDate);
	}

	public int CompareTo(object hbi2)
	{
		return CompareTo((HBItem)hbi2);
	}
}
