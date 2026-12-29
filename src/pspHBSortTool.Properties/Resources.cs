using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace pspHBSortTool.Properties;

[CompilerGenerated]
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
internal class Resources
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				ResourceManager resourceManager = new ResourceManager("pspHBSortTool.Properties.Resources", typeof(Resources).Assembly);
				resourceMan = resourceManager;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static Bitmap blank_bg1a
	{
		get
		{
			object obj = ResourceManager.GetObject("blank_bg1a", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap imgDown
	{
		get
		{
			object obj = ResourceManager.GetObject("imgDown", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap imgUp
	{
		get
		{
			object obj = ResourceManager.GetObject("imgUp", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap logo
	{
		get
		{
			object obj = ResourceManager.GetObject("logo", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap logo1a
	{
		get
		{
			object obj = ResourceManager.GetObject("logo1a", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap missing_icon_01
	{
		get
		{
			object obj = ResourceManager.GetObject("missing_icon_01", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap OpenFolder
	{
		get
		{
			object obj = ResourceManager.GetObject("OpenFolder", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Icon PSP_5
	{
		get
		{
			object obj = ResourceManager.GetObject("PSP_5", resourceCulture);
			return (Icon)obj;
		}
	}

	internal static Bitmap Save
	{
		get
		{
			object obj = ResourceManager.GetObject("Save", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap SaveAll
	{
		get
		{
			object obj = ResourceManager.GetObject("SaveAll", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap warning_icon_01
	{
		get
		{
			object obj = ResourceManager.GetObject("warning_icon_01", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal Resources()
	{
	}
}
