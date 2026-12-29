using System.Drawing;

namespace pspHBSortTool;

internal class SDInfo
{
	public Image sdiIcon0 { get; set; }

	public int sdiThumbnail_Index { get; set; }

	public SDParamSfo sdiParamSfo { get; set; }

	public SDInfo()
	{
		sdiIcon0 = null;
		sdiThumbnail_Index = 0;
		sdiParamSfo = new SDParamSfo();
	}
}
