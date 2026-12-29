using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace pspHBSortTool;

internal static class ImageUtil
{
	/// <summary>
	/// Decodes an image from a stream and returns a detached Bitmap copy.
	/// GDI+ keeps a reference to the source stream for the lifetime of an Image,
	/// so the stream is consumed and disposed here instead of being left to the GC.
	/// </summary>
	public static Image LoadClone(Stream stream)
	{
		if (stream == null)
		{
			return null;
		}
		if (stream.CanSeek)
		{
			stream.Position = 0L;
		}
		using Image image = Image.FromStream(stream);
		return new Bitmap(image);
	}

	public static void DisposeImages(ImageList imageList)
	{
		if (imageList == null)
		{
			return;
		}
		foreach (Image image in imageList.Images)
		{
			image?.Dispose();
		}
		imageList.Images.Clear();
	}
}
