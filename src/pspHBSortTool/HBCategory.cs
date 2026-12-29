using System;

namespace pspHBSortTool;

internal class HBCategory : IComparable
{
	private string _fullName;

	private string _displayName;

	private DateTime _relevantDate;

	public string FullName
	{
		get
		{
			return _fullName;
		}
		set
		{
			_fullName = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return _displayName;
		}
		set
		{
			_displayName = value;
		}
	}

	public DateTime RelevantDate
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

	public HBCategory(string name, DateTime date, bool includesGCPrefix)
	{
		_fullName = name;
		if (includesGCPrefix)
		{
			_displayName = name.ToString().Substring(4);
		}
		else
		{
			_displayName = name.ToString();
		}
		_relevantDate = date;
	}

	public int CompareTo(HBCategory hbc2)
	{
		return _displayName.CompareTo(hbc2._displayName);
	}

	public int CompareTo(object hbc2)
	{
		return CompareTo((HBCategory)hbc2);
	}
}
