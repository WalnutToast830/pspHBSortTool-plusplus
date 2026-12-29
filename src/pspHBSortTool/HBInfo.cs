using System.Drawing;
using System.IO;

namespace pspHBSortTool;

internal class HBInfo
{
	public Image hbiIcon0 { get; set; }

	public Image hbiPic1 { get; set; }

	public MemoryStream hbiIconStream { get; set; }

	public MemoryStream hbiPic1Stream { get; set; }

	public int hbiThumbnail_Index { get; set; }

	public ParamSfo hbiParamSfo { get; set; }

	public bool hbiCisoMagicFound { get; set; }

	public HBInfo()
	{
		hbiIcon0 = null;
		hbiPic1 = null;
		hbiIconStream = null;
		hbiPic1Stream = null;
		hbiThumbnail_Index = 0;
		hbiParamSfo = new ParamSfo();
		hbiCisoMagicFound = false;
	}
}
