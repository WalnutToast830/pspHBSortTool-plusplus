namespace pspHBSortTool;

internal class HETitleInfo
{
	public string psTitle { get; set; }

	public int psTitleFirstByte { get; set; }

	public int psTitleLengthInBytes { get; set; }

	public HETitleInfo()
	{
		psTitle = "{not found}";
		psTitleFirstByte = -1;
		psTitleLengthInBytes = -1;
	}
}
