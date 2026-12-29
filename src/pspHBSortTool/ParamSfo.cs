namespace pspHBSortTool;

internal class ParamSfo
{
	public string psDiscId { get; set; }

	public int psParentalLevel { get; set; }

	public string psSystemVer { get; set; }

	public string psTitle { get; set; }

	public string psCategory { get; set; }

	public ParamSfo()
	{
		psDiscId = "{not found}";
		psParentalLevel = -1;
		psSystemVer = "{not found}";
		psCategory = "{not found}";
		psTitle = "{not found}";
	}
}
