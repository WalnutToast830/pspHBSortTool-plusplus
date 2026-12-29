using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic.FileIO;
using libCiso;
using pspHBSortTool.Properties;

namespace pspHBSortTool;

public class Form_Main : Form
{
	private delegate void Delegate_DragDrop();

	private const int WM_SCROLL = 276;

	private const int WM_VSCROLL = 277;

	private const int SB_LINEUP = 0;

	private const int SB_LINELEFT = 0;

	private const int SB_LINEDOWN = 1;

	private const int SB_LINERIGHT = 1;

	private const int SB_PAGEUP = 2;

	private const int SB_PAGELEFT = 2;

	private const int SB_PAGEDOWN = 3;

	private const int SB_PAGERIGTH = 3;

	private const int SB_PAGETOP = 6;

	private const int SB_LEFT = 6;

	private const int SB_PAGEBOTTOM = 7;

	private const int SB_RIGHT = 7;

	private const int SB_ENDSCROLL = 8;

	private int iScrollDirection;

	internal string driveText = "";

	internal List<HBCategory> arrCategories;

	private List<HBItem> arrHBItems;

	internal IniFile myIniFile;

	private List<ItemUpdate> arrItemUpdates;

	internal bool bCategoryOrderChanged;

	internal int iNewWarningLevel;

	internal string sChosenCategory = "";

	internal string sChosenFilename = "";

	internal string sChosenTitle = "";

	private bool bReadOnlyFoundDuringLoad;

	private List<HBItem> arrROItems;

	private int currentSortColumn = -1;

	private mySortOrder currentSortOrder;

	internal bool skipWarningsTemp;

	internal bool skipOverwriteWarnings;

	internal bool skipDeleteWarnings;

	private bool BatchRenameWillReduce;

	private bool skipBatchRenameWarnings;

	private bool skipBatchDeleteWarnings;

	private bool skipBatchDelete_NoWasClicked;

	private List<string> aDropList;

	private Delegate_DragDrop delDragDrop;

	private IContainer components;

	private Panel panel1;

	private Label label1;

	private ComboBox cboDrive;

	private StatusStrip statusStrip1;

	private ToolStripStatusLabel toolStripStatusLabel1;

	private MenuStrip menuStrip1;

	private ToolStripMenuItem mnuFile;

	private ToolStripMenuItem mnuFileExit;

	private ToolStripMenuItem mnuHelp;

	private ToolStripSeparator toolStripSeparator1;

	private ToolStripMenuItem mnuHelpAbout;

	private ListView lvISO;

	private ColumnHeader chFilename;

	private ColumnHeader chDate;

	private ColumnHeader chCategory;

	private Panel panel2;

	private ComboBox cboCategories;

	private Label label2;

	private Button btnSave;

	private Button btnReload;

	private Button btnUp;

	private Button btnDown;

	private ColumnHeader chLocation;

	private ColumnHeader chLen;

	private ColumnHeader chLenW;

	private Button btnExit;

	private Button btnSortCat;

	private Panel panel3;

	private ToolStripMenuItem mnuSettings;

	private ToolStripMenuItem mnuSettingsAdjustWarningLevel;

	private ToolStripSeparator toolStripSeparator2;

	private ToolStripMenuItem mnuSettingsSaveSettingsToIniFile;

	private ColumnHeader chSize;

	private ContextMenuStrip contextMenuStrip1;

	private ToolStripMenuItem cmnuChangeCategory;

	private ToolStripMenuItem cmnuEditFileName;

	private ToolStripMenuItem cmnuReduceFilenameToWarningLength;

	private ToolStripMenuItem mnuSettingsEbootSize;

	private ToolStripMenuItem mnuSettingsEbootSizeShowWholeFolder;

	private ToolStripMenuItem mnuSettingsEbootSizeShowEbootOnly;

	private ToolStripMenuItem mnuTools;

	private ToolStripMenuItem mnuToolsCleanUpCategoryFolders;

	private ImageList imgLThumbnail;

	private ColumnHeader chTitle;

	private ToolStripMenuItem cmnuShowFileInfo;

	private ToolStripMenuItem mnuToolsCleanUpReadOnlyItems;

	private Button btnSaveDataTool;

	private ToolStripMenuItem cmnuDeleteThisItem;

	private ToolStripMenuItem cmnuSetFilenameFromTitle;

	private ToolStripMenuItem cmnuHexEditTitle;

	private ToolStripSeparator toolStripSeparator5;

	private ToolStripSeparator toolStripSeparator4;

	private ToolStripSeparator toolStripSeparator3;

	private ToolStripStatusLabel toolStripStatusLabel2;

	private ToolStripProgressBar tspgbShared;

	private ToolStripSeparator toolStripMenuItem1;

	private ToolStripMenuItem mnuToolsOptions;

	private ComboBox cboSortMethod;

	private Label label3;

	private ContextMenuStrip contextMenuStrip2;

	private ToolStripMenuItem cmnuBatchChangeCategory;

	private ToolStripMenuItem cmnuBatchDeleteItems;

	private ToolStripSeparator toolStripSeparator6;

	private ToolStripMenuItem cmnuBatchReduceFilename;

	private ToolStripMenuItem cmnuBatchSetFilenameFromTitle;

	private ToolStripMenuItem mnuSettingsClearSkipWarningsFlags;

	private ToolStripSeparator toolStripSeparator7;

	private ToolStripSeparator toolStripSeparator8;

	private ToolStripMenuItem mnuToolsValidateCompressedItems;

	private Button btnRescan;

	private System.Windows.Forms.Timer tmrLVScroll;

	private List<Image> _scanThumbs;

	private Dictionary<string, int> _itemIndexLookup;

	private Exception _scanError;

	private bool _dirty;

	private bool _isBusy;

	private bool _pic1WarningShown;

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	private static extern int SendMessage(IntPtr hWnd, int wMsg, IntPtr wParam, IntPtr lParam);

	private void tmrLVScroll_Tick(object sender, EventArgs e)
	{
		SendMessage(lvISO.Handle, 277, (IntPtr)iScrollDirection, IntPtr.Zero);
	}

	private void AddCategories(string sLoc)
	{
		if (myIniFile.Target == myTarget.NoPlugin)
		{
			return;
		}
		string path = GenerateSearchPath(sLoc);
		if (!Directory.Exists(path))
		{
			ToolStripStatusLabel toolStripStatusLabel = toolStripStatusLabel1;
			toolStripStatusLabel.Text = toolStripStatusLabel.Text + " [" + sLoc + " folder not found]";
			return;
		}
		try
		{
			if (myIniFile.Target == myTarget.GCLight)
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(path);
				DirectoryInfo[] directories = directoryInfo.GetDirectories();
				DirectoryInfo[] array = directories;
				DirectoryInfo[] array2 = array;
				foreach (DirectoryInfo directoryInfo2 in array2)
				{
					if (!File.Exists(Path.Combine(directoryInfo2.FullName, "EBOOT.PBP")))
					{
						arrCategories.Add(new HBCategory(directoryInfo2.Name.ToString(), directoryInfo2.LastWriteTime, includesGCPrefix: false));
					}
				}
			}
			else
			{
				DirectoryInfo directoryInfo3 = new DirectoryInfo(path);
				DirectoryInfo[] directories2 = directoryInfo3.GetDirectories("CAT_*");
				DirectoryInfo[] array3 = directories2;
				DirectoryInfo[] array4 = array3;
				foreach (DirectoryInfo directoryInfo4 in array4)
				{
					arrCategories.Add(new HBCategory(directoryInfo4.Name.ToString(), directoryInfo4.LastWriteTime, includesGCPrefix: true));
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString());
		}
	}

	private bool AddHBItems(string sLoc, HBCategory hbc)
	{
		string text = GenerateSearchPath(sLoc);
		if (hbc.DisplayName != "{Uncategorised}")
		{
			text = Path.Combine(text, hbc.FullName);
		}
		if (!Directory.Exists(text))
		{
			return true;
		}
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(text);
			if (sLoc == "ISO")
			{
				FileInfo[] files = directoryInfo.GetFiles("*.iso");
				FileInfo[] array = files;
				FileInfo[] array2 = array;
				foreach (FileInfo fileInfo in array2)
				{
					if (!GetHBInfoForIso2(fileInfo.FullName, out var hbInfo))
					{
						hbInfo = new HBInfo();
					}
					hbInfo.hbiCisoMagicFound = CheckForMagic(fileInfo.FullName);
					if (hbInfo.hbiThumbnail_Index < 0 || hbInfo.hbiThumbnail_Index >= GetThumbnailCount())
					{
						hbInfo.hbiThumbnail_Index = 0;
					}
					if (hbInfo.hbiParamSfo.psTitle == "")
					{
						hbInfo.hbiParamSfo.psTitle = "{cannot get title}";
					}
					HBItem item = new HBItem(hbInfo.hbiParamSfo.psTitle, fileInfo.Name, fileInfo.DirectoryName, (int)(fileInfo.Length / 1048576), fileInfo.IsReadOnly, hbInfo.hbiThumbnail_Index, hbc, sLoc, myHBType.ISO, fileInfo.CreationTime, hbInfo);
					arrHBItems.Add(item);
					if (fileInfo.IsReadOnly)
					{
						arrROItems.Add(item);
						bReadOnlyFoundDuringLoad = true;
					}
				}
				files = directoryInfo.GetFiles("*.cso");
				FileInfo[] array3 = files;
				FileInfo[] array4 = array3;
				foreach (FileInfo fileInfo2 in array4)
				{
					if (!GetHBInfoForCso(fileInfo2.FullName, out var hbInfo2))
					{
						hbInfo2 = new HBInfo();
					}
					hbInfo2.hbiCisoMagicFound = CheckForMagic(fileInfo2.FullName);
					if (hbInfo2.hbiThumbnail_Index < 0 || hbInfo2.hbiThumbnail_Index >= GetThumbnailCount())
					{
						hbInfo2.hbiThumbnail_Index = 0;
					}
					if (hbInfo2.hbiParamSfo.psTitle == "")
					{
						hbInfo2.hbiParamSfo.psTitle = "{cannot get title}";
					}
					HBItem item2 = new HBItem(hbInfo2.hbiParamSfo.psTitle, fileInfo2.Name, fileInfo2.DirectoryName, (int)(fileInfo2.Length / 1048576), fileInfo2.IsReadOnly, hbInfo2.hbiThumbnail_Index, hbc, sLoc, myHBType.CSO, fileInfo2.CreationTime, hbInfo2);
					arrHBItems.Add(item2);
					if (fileInfo2.IsReadOnly)
					{
						arrROItems.Add(item2);
						bReadOnlyFoundDuringLoad = true;
					}
				}
			}
			else
			{
				DirectoryInfo[] directories = directoryInfo.GetDirectories();
				Dictionary<string, bool> dictionary = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
				DirectoryInfo[] array5 = directories;
				foreach (DirectoryInfo directoryInfo2 in array5)
				{
					if (!directoryInfo2.Name.EndsWith("%"))
					{
						continue;
					}
					string text2 = "";
					text2 = ((directoryInfo2.Name.Length >= 4) ? directoryInfo2.Name.Substring(0, 4).ToUpperInvariant() : "ok");
					if (text2 == "CAT_")
					{
						continue;
					}
					FileInfo[] files2 = directoryInfo2.GetFiles("eboot.pbp", System.IO.SearchOption.TopDirectoryOnly);
					if (files2.Length != 0)
					{
						if (!GetHBInfoForPbp(files2[0].FullName, out var hbInfo3))
						{
							hbInfo3 = new HBInfo();
						}
						dictionary[directoryInfo2.Name] = true;
						if (hbInfo3.hbiThumbnail_Index < 0 || hbInfo3.hbiThumbnail_Index >= GetThumbnailCount())
						{
							hbInfo3.hbiThumbnail_Index = 0;
						}
						if (hbInfo3.hbiParamSfo.psTitle == "")
						{
							hbInfo3.hbiParamSfo.psTitle = "{cannot get title}";
						}
						long num = ((myIniFile.EbootSize == "Eboot") ? files2[0].Length : myUtils.getSizeOfFolder(directoryInfo2.FullName));
						int fileSizeMb = (int)((num > 0 && num < 1048576) ? 1 : (num / 1048576));
						if (myIniFile.Target == myTarget.ContentBrowser)
						{
							HBItem item3 = new HBItem(hbInfo3.hbiParamSfo.psTitle, directoryInfo2.Name, directoryInfo2.FullName, fileSizeMb, files2[0].IsReadOnly, hbInfo3.hbiThumbnail_Index, hbc, sLoc, myHBType.SPLIT_EBOOT, files2[0].LastWriteTime, hbInfo3, myEbootFound.Found);
							arrHBItems.Add(item3);
							if (files2[0].IsReadOnly)
							{
								arrROItems.Add(item3);
								bReadOnlyFoundDuringLoad = true;
							}
						}
						else
						{
							arrHBItems.Add(new HBItem(hbInfo3.hbiParamSfo.psTitle, directoryInfo2.Name, directoryInfo2.FullName, fileSizeMb, isReadOnly: false, hbInfo3.hbiThumbnail_Index, hbc, sLoc, myHBType.SPLIT_EBOOT, directoryInfo2.LastWriteTime, hbInfo3, myEbootFound.Found));
						}
					}
				}
				DirectoryInfo[] array6 = directories;
				foreach (DirectoryInfo directoryInfo3 in array6)
				{
					string text3 = "";
					text3 = ((directoryInfo3.Name.Length >= 4) ? directoryInfo3.Name.Substring(0, 4).ToUpperInvariant() : "ok");
					if (text3 == "CAT_" || directoryInfo3.Name.EndsWith("%") || dictionary.ContainsKey(directoryInfo3.Name + "%"))
					{
						continue;
					}
					FileInfo[] files3 = directoryInfo3.GetFiles("eboot.pbp", System.IO.SearchOption.TopDirectoryOnly);
					if (files3.Length != 0)
					{
						if (!GetHBInfoForPbp(files3[0].FullName, out var hbInfo4))
						{
							hbInfo4 = new HBInfo();
						}
						if (hbInfo4.hbiThumbnail_Index < 0 || hbInfo4.hbiThumbnail_Index >= GetThumbnailCount())
						{
							hbInfo4.hbiThumbnail_Index = 0;
						}
						if (hbInfo4.hbiParamSfo.psTitle == "")
						{
							hbInfo4.hbiParamSfo.psTitle = "{cannot get title}";
						}
						long num2 = ((myIniFile.EbootSize == "Eboot") ? files3[0].Length : myUtils.getSizeOfFolder(directoryInfo3.FullName));
						int fileSizeMb2 = (int)((num2 > 0 && num2 < 1048576) ? 1 : (num2 / 1048576));
						if (myIniFile.Target == myTarget.ContentBrowser)
						{
							HBItem item4 = new HBItem(hbInfo4.hbiParamSfo.psTitle, directoryInfo3.Name, directoryInfo3.FullName, fileSizeMb2, files3[0].IsReadOnly, hbInfo4.hbiThumbnail_Index, hbc, sLoc, myHBType.EBOOT, files3[0].LastWriteTime, hbInfo4, myEbootFound.Found);
							arrHBItems.Add(item4);
							if (files3[0].IsReadOnly)
							{
								arrROItems.Add(item4);
								bReadOnlyFoundDuringLoad = true;
							}
						}
						else
						{
							arrHBItems.Add(new HBItem(hbInfo4.hbiParamSfo.psTitle, directoryInfo3.Name, directoryInfo3.FullName, fileSizeMb2, isReadOnly: false, hbInfo4.hbiThumbnail_Index, hbc, sLoc, myHBType.EBOOT, directoryInfo3.LastWriteTime, hbInfo4, myEbootFound.Found));
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			_scanError = ex;
			return false;
		}
		return true;
	}

	
private int CalcNumRowsDisplayedInGrid()
	{
		int num = lvISO.Height;
		num -= lvISO.Margin.Top;
		num -= lvISO.Margin.Bottom;
		num -= lvISO.TopItem.Bounds.Top;
		num -= SystemInformation.HorizontalScrollBarHeight;
		int num2 = imgLThumbnail.ImageSize.Height;
		double d = (double)num / (double)num2;
		return (int)Math.Truncate(d);
	}

	private bool ChangeCategory(int gridIndex)
	{
		if (myIniFile.Target == myTarget.NoPlugin)
		{
			return false;
		}
		int num = -1;
		string text = "";
		ListViewItem listViewItem = lvISO.Items[gridIndex];
		num = GetIndexOfHBItemFromArray(listViewItem.SubItems[5].Text, listViewItem.SubItems[4].Text, listViewItem.SubItems[1].Text);
		if (num < 0)
		{
			return false;
		}
		ChooseCategory();
		if (sChosenCategory == "")
		{
			return false;
		}
		if (sChosenCategory == arrHBItems[num].Category.DisplayName)
		{
			return false;
		}
		if (HBItemExists(arrHBItems[num].Location, sChosenCategory, arrHBItems[num].Name))
		{
			string text2 = "Unable to move item \"" + arrHBItems[num].Name + "\"\nto category \"" + sChosenCategory + "\" as it already exists\nin that category in the \"" + arrHBItems[num].Location + "\" folder.";
			MessageBox.Show(text2, "Problem Changing Category", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		if (arrHBItems[num].HBType == myHBType.SPLIT_EBOOT)
		{
			text = arrHBItems[num].Name;
			text = text.Substring(0, text.Length - 1);
			if (HBItemExists(arrHBItems[num].Location, sChosenCategory, text))
			{
				string text3 = "Unable to move item \"" + arrHBItems[num].Name + "\"\nto category \"" + sChosenCategory + "\" as \"" + text + "\" already exists\nin that category in the \"" + arrHBItems[num].Location + "\" folder\nand this is a \"" + arrHBItems[num].HBType.ToString() + "\" item.";
				MessageBox.Show(text3, "Problem Changing Category", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
		}
		string text4 = GenerateSearchPath(arrHBItems[num].Location);
		string text5 = text4;
		if (sChosenCategory != "{Uncategorised}")
		{
			text5 = ((myIniFile.Target != myTarget.GCLight) ? Path.Combine(text5, "CAT_" + sChosenCategory) : Path.Combine(text5, sChosenCategory));
		}
		string location;
		if ((location = arrHBItems[num].Location) != null && location == "ISO")
		{
			string sourceFileName = Path.Combine(arrHBItems[num].Path, arrHBItems[num].Name);
			string text6 = Path.Combine(text5, arrHBItems[num].Name);
			if (File.Exists(text6))
			{
				string text7 = "Unable to move item \"" + arrHBItems[num].Name + "\"\nto category \"" + sChosenCategory + "\" as it already exists\nin that category in the \"" + arrHBItems[num].Location + "\" folder.";
				MessageBox.Show(text7, "Problem Changing Category", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			Directory.CreateDirectory(text5);
			File.Move(sourceFileName, text6);
		}
		else if (arrHBItems[num].HBType == myHBType.SPLIT_EBOOT)
		{
			string path = arrHBItems[num].Path;
			string text8 = Path.Combine(text5, arrHBItems[num].Name);
			string sourceDirName = path.Substring(0, path.Length - 1);
			string text9 = text8.Substring(0, text8.Length - 1);
			if (Directory.Exists(text8))
			{
				string text10 = "Unable to move item \"" + arrHBItems[num].Name + "\"\nto category \"" + sChosenCategory + "\" as it already exists\nin that category in the \"" + arrHBItems[num].Location + "\" folder.";
				MessageBox.Show(text10, "Problem Changing Category", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			if (Directory.Exists(text9))
			{
				string text11 = "Unable to move item \"" + arrHBItems[num].Name + "\"\nto category \"" + sChosenCategory + "\" as \"" + text + "\" already exists\nin that category in the \"" + arrHBItems[num].Location + "\" folder\nand this is a \"" + arrHBItems[num].HBType.ToString() + "\" item.";
				MessageBox.Show(text11, "Problem Changing Category", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			Directory.CreateDirectory(text5);
			Directory.Move(path, text8);
			Directory.Move(sourceDirName, text9);
		}
		else
		{
			string path2 = arrHBItems[num].Path;
			string text12 = Path.Combine(text5, arrHBItems[num].Name);
			if (Directory.Exists(text12))
			{
				string text13 = "Unable to move item \"" + arrHBItems[num].Name + "\"\nto category \"" + sChosenCategory + "\" as it already exists\nin that category in the \"" + arrHBItems[num].Location + "\" folder.";
				MessageBox.Show(text13, "Problem Changing Category", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			Directory.CreateDirectory(text5);
			Directory.Move(path2, text12);
		}
		return true;
	}

	private bool ChangeCategory_Batch(int gridIndex)
	{
		if (myIniFile.Target == myTarget.NoPlugin)
		{
			return false;
		}
		int num = -1;
		string text = "";
		ListViewItem listViewItem = lvISO.Items[gridIndex];
		num = GetIndexOfHBItemFromArray(listViewItem.SubItems[5].Text, listViewItem.SubItems[4].Text, listViewItem.SubItems[1].Text);
		if (num < 0)
		{
			return false;
		}
		if (sChosenCategory == "")
		{
			return false;
		}
		if (sChosenCategory == arrHBItems[num].Category.DisplayName)
		{
			return false;
		}
		if (HBItemExists(arrHBItems[num].Location, sChosenCategory, arrHBItems[num].Name))
		{
			string text2 = "Unable to move item \"" + arrHBItems[num].Name + "\"\nto category \"" + sChosenCategory + "\" as it already exists\nin that category in the \"" + arrHBItems[num].Location + "\" folder.";
			MessageBox.Show(text2, "Problem Changing Category", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		if (arrHBItems[num].HBType == myHBType.SPLIT_EBOOT)
		{
			text = arrHBItems[num].Name;
			text = text.Substring(0, text.Length - 1);
			if (HBItemExists(arrHBItems[num].Location, sChosenCategory, text))
			{
				string text3 = "Unable to move item \"" + arrHBItems[num].Name + "\"\nto category \"" + sChosenCategory + "\" as \"" + text + "\" already exists\nin that category in the \"" + arrHBItems[num].Location + "\" folder\nand this is a \"" + arrHBItems[num].HBType.ToString() + "\" item.";
				MessageBox.Show(text3, "Problem Changing Category", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
		}
		string text4 = GenerateSearchPath(arrHBItems[num].Location);
		string text5 = text4;
		if (sChosenCategory != "{Uncategorised}")
		{
			text5 = ((myIniFile.Target != myTarget.GCLight) ? Path.Combine(text5, "CAT_" + sChosenCategory) : Path.Combine(text5, sChosenCategory));
		}
		string location;
		if ((location = arrHBItems[num].Location) != null && location == "ISO")
		{
			string sourceFileName = Path.Combine(arrHBItems[num].Path, arrHBItems[num].Name);
			string text6 = Path.Combine(text5, arrHBItems[num].Name);
			if (File.Exists(text6))
			{
				string text7 = "Unable to move item \"" + arrHBItems[num].Name + "\"\nto category \"" + sChosenCategory + "\" as it already exists\nin that category in the \"" + arrHBItems[num].Location + "\" folder.";
				MessageBox.Show(text7, "Problem Changing Category", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			Directory.CreateDirectory(text5);
			File.Move(sourceFileName, text6);
		}
		else if (arrHBItems[num].HBType == myHBType.SPLIT_EBOOT)
		{
			string path = arrHBItems[num].Path;
			string text8 = Path.Combine(text5, arrHBItems[num].Name);
			string sourceDirName = path.Substring(0, path.Length - 1);
			string text9 = text8.Substring(0, text8.Length - 1);
			if (Directory.Exists(text8))
			{
				string text10 = "Unable to move item \"" + arrHBItems[num].Name + "\"\nto category \"" + sChosenCategory + "\" as it already exists\nin that category in the \"" + arrHBItems[num].Location + "\" folder.";
				MessageBox.Show(text10, "Problem Changing Category", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			if (Directory.Exists(text9))
			{
				string text11 = "Unable to move item \"" + arrHBItems[num].Name + "\"\nto category \"" + sChosenCategory + "\" as \"" + text + "\" already exists\nin that category in the \"" + arrHBItems[num].Location + "\" folder\nand this is a \"" + arrHBItems[num].HBType.ToString() + "\" item.";
				MessageBox.Show(text11, "Problem Changing Category", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			Directory.CreateDirectory(text5);
			Directory.Move(path, text8);
			Directory.Move(sourceDirName, text9);
		}
		else
		{
			string path2 = arrHBItems[num].Path;
			string text12 = Path.Combine(text5, arrHBItems[num].Name);
			if (Directory.Exists(text12))
			{
				string text13 = "Unable to move item \"" + arrHBItems[num].Name + "\"\nto category \"" + sChosenCategory + "\" as it already exists\nin that category in the \"" + arrHBItems[num].Location + "\" folder.";
				MessageBox.Show(text13, "Problem Changing Category", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			Directory.CreateDirectory(text5);
			Directory.Move(path2, text12);
		}
		return true;
	}

	private bool ChangeFilename(int gridIndex)
	{
		int num = -1;
		ListViewItem listViewItem = lvISO.Items[gridIndex];
		num = GetIndexOfHBItemFromArray(listViewItem.SubItems[5].Text, listViewItem.SubItems[4].Text, listViewItem.SubItems[1].Text);
		if (num < 0)
		{
			return false;
		}
		string text = arrHBItems[num].Name;
		if (arrHBItems[num].Location.ToUpperInvariant() == "ISO")
		{
			text = text.Substring(0, text.Length - 4);
		}
		if (arrHBItems[num].HBType == myHBType.SPLIT_EBOOT)
		{
			text = text.Substring(0, text.Length - 1);
		}
		sChosenFilename = text;
		Form_ChangeFilename form_ChangeFilename = new Form_ChangeFilename();
		form_ChangeFilename.Text = "Choose A Filename...";
		form_ChangeFilename.StartPosition = FormStartPosition.CenterParent;
		form_ChangeFilename.ShowDialog(this);
		if (sChosenFilename == "")
		{
			return false;
		}
		if (sChosenFilename == text)
		{
			return false;
		}
		string text2 = myUtils.MakeFilenameLegal(sChosenFilename);
		if (text2 != sChosenFilename)
		{
			string text3 = "The chosen filename \"" + sChosenFilename + "\" includes illegal characters...\nDo you wish to proceed using corrected filename \"" + text2 + "\" ?";
			DialogResult dialogResult = MessageBox.Show(text3, "Illegal Characters", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
			if (dialogResult == DialogResult.No)
			{
				return false;
			}
		}
		string text4 = "";
		string sourceDirName = "";
		string text5 = "";
		string text6 = "";
		string text7;
		if ((text7 = arrHBItems[num].Location.ToUpperInvariant()) != null && text7 == "ISO")
		{
			string text8 = ".iso";
			if (arrHBItems[num].HBType == myHBType.CSO)
			{
				text8 = ".cso";
			}
			text4 = Path.Combine(arrHBItems[num].Path, text + text8);
			text5 = Path.Combine(arrHBItems[num].Path, text2 + text8);
		}
		else
		{
			text4 = arrHBItems[num].Path;
			int length = arrHBItems[num].Name.Length;
			int length2 = arrHBItems[num].Path.Length;
			text5 = arrHBItems[num].Path.Substring(0, length2 - length);
			text5 += text2;
			if (arrHBItems[num].HBType == myHBType.SPLIT_EBOOT)
			{
				sourceDirName = text4.Substring(0, text4.Length - 1);
				text6 = text5;
				text5 += '%';
			}
		}
		string text9;
		if ((text9 = arrHBItems[num].Location.ToUpperInvariant()) != null && text9 == "ISO")
		{
			if (File.Exists(text5))
			{
				string text10 = "Unable to rename \"" + text + "\"\nto \"" + text2 + "\" as that name is in use.";
				MessageBox.Show(text10, "Problem Changing Filename", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			File.Move(text4, text5);
		}
		else
		{
			if (Directory.Exists(text5))
			{
				string text11 = "Unable to rename \"" + text + "\"\nto \"" + text2 + "\" as that name is in use.";
				MessageBox.Show(text11, "Problem Changing Filename", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			if (arrHBItems[num].HBType == myHBType.SPLIT_EBOOT && Directory.Exists(text6))
			{
				string text12 = "Unable to rename \"" + text + "\"\nto \"" + text2 + "\" as that name is in use.";
				MessageBox.Show(text12, "Problem Changing Filename", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			Directory.Move(text4, text5);
			if (arrHBItems[num].HBType == myHBType.SPLIT_EBOOT)
			{
				Directory.Move(sourceDirName, text6);
			}
		}
		return true;
	}

	private bool CheckForMagic(string sLoc)
	{
		try
		{
			using FileStream fileStream = new FileStream(sLoc, FileMode.Open, FileAccess.Read, FileShare.Read);
			byte[] array = new byte[4];
			if (!ReadExact(fileStream, array, 0, 4))
			{
				return false;
			}
			return array[0] == 67 && array[1] == 73 && array[2] == 83 && array[3] == 79;
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException)
		{
			return false;
		}
	}

	private void ChooseCategory()
	{
		sChosenCategory = "";
		Form_CategoryTool form_CategoryTool = new Form_CategoryTool();
		form_CategoryTool.Text = "Choose A Category...";
		form_CategoryTool.StartPosition = FormStartPosition.CenterParent;
		form_CategoryTool.ShowDialog(this);
	}

	private void CleanUpCategoryFolders()
	{
		if (myIniFile.Target != myTarget.NoPlugin)
		{
			CleanUpFolder("ISO");
			CleanUpFolder("GAME");
			CleanUpFolder("GAME150");
			CleanUpFolder(myIniFile.Game5xx.ToUpperInvariant());
		}
	}

	private void CleanUpFolder(string sLoc)
	{
		if (myIniFile.Target == myTarget.NoPlugin)
		{
			return;
		}
		string path = GenerateSearchPath(sLoc);
		if (!Directory.Exists(path))
		{
			return;
		}
		if (myIniFile.Target == myTarget.GCLight)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			foreach (DirectoryInfo directoryInfo2 in directoryInfo.GetDirectories())
			{
				if (!string.Equals(directoryInfo2.Name, "VIDEO", StringComparison.OrdinalIgnoreCase))
				{
					DirectoryInfo[] directories2 = directoryInfo2.GetDirectories();
					FileInfo[] files = directoryInfo2.GetFiles();
					if (directories2.Length == 0 && files.Length == 0)
					{
						directoryInfo2.Delete();
					}
				}
			}
			return;
		}
		DirectoryInfo directoryInfo3 = new DirectoryInfo(path);
		foreach (DirectoryInfo directoryInfo4 in directoryInfo3.GetDirectories("CAT_*"))
		{
			DirectoryInfo[] directories4 = directoryInfo4.GetDirectories();
			FileInfo[] files2 = directoryInfo4.GetFiles();
			if (directories4.Length == 0 && files2.Length == 0)
			{
				directoryInfo4.Delete();
			}
		}
	}
		private bool CopyOverNewFile(string sCopyFrom, string category, out string errorMessage, CancellationToken token)
	{
		errorMessage = null;
		try
		{
			string path = Path.Combine(driveText, "ISO");
			if (!string.IsNullOrEmpty(category))
			{
				path = Path.Combine(path, category);
			}
			FileInfo fileInfo = new FileInfo(sCopyFrom);
			path = Path.Combine(path, fileInfo.Name);
			myUtils.CopyFileReplacing(sCopyFrom, path, token);
			File.SetCreationTimeUtc(path, fileInfo.CreationTimeUtc);
			File.SetLastWriteTimeUtc(path, fileInfo.LastWriteTimeUtc);
			return true;
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
			return false;
		}
	}

	private bool CopyOverNewFolder(string sCopyFrom, string sGameLoc, string category, out string errorMessage, CancellationToken token)
	{
		errorMessage = null;
		try
		{
			string path = Path.Combine(driveText, "PSP", sGameLoc);
			if (!string.IsNullOrEmpty(category))
			{
				path = Path.Combine(path, category);
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(sCopyFrom);
			path = Path.Combine(path, directoryInfo.Name);
			myUtils.CopyDirectoryReplacing(sCopyFrom, path, token);
			return true;
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
			return false;
		}
	}

	private async void CopyOverNewItems()
	{
		if (aDropList == null || aDropList.Count <= 0)
		{
			return;
		}
		List<string> folders = new List<string>();
		List<string> files = new List<string>();
		long totalSize = 0L;
		foreach (string aDrop in aDropList)
		{
			if (Directory.Exists(aDrop))
			{
				if (File.Exists(Path.Combine(aDrop, "EBOOT.PBP")))
				{
					folders.Add(aDrop);
					totalSize += myUtils.getSizeOfFolder(aDrop);
				}
			}
			else if (File.Exists(aDrop))
			{
				string extension = Path.GetExtension(aDrop);
				if (string.Equals(extension, ".iso", StringComparison.OrdinalIgnoreCase) || string.Equals(extension, ".cso", StringComparison.OrdinalIgnoreCase))
				{
					files.Add(aDrop);
					totalSize += new FileInfo(aDrop).Length;
				}
			}
		}
		if (folders.Count + files.Count <= 0)
		{
			MessageBox.Show("Nothing dropped appears to be a valid item.\nProcessing will be cancelled.", "Add New Item Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		string text = "Objects to transfer:";
		if (folders.Count > 0)
		{
			text += "\n\nFolders:";
			foreach (string item in folders)
			{
				text = text + "\n  -  " + item;
			}
		}
		if (files.Count > 0)
		{
			text += "\n\nFiles:";
			foreach (string item2 in files)
			{
				text = text + "\n  -  " + item2;
			}
		}
		long availableFreeSpace = myUtils.GetAvailableFreeSpace(driveText);
		text = text + "\n\nTotal Size: " + totalSize + " bytes";
		text = text + "\n\nFree Space: " + availableFreeSpace + " bytes";
		if (totalSize >= availableFreeSpace)
		{
			MessageBox.Show("There does not appear to be enough free space.\nProcess will be cancelled.", "Add New Item Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		bool proceed = false;
		string sGameLoc = "";
		if (folders.Count > 0)
		{
			Form_GameFolderSelect form_GameFolderSelect = new Form_GameFolderSelect();
			form_GameFolderSelect.SetButtonText("GAME", myIniFile.Game5xx, "GAME150");
			form_GameFolderSelect.SetText(text, bAddAreYouSureMsg: false);
			switch (form_GameFolderSelect.ShowDialog(this))
			{
			case DialogResult.Ignore:
				proceed = true;
				sGameLoc = "GAME";
				break;
			case DialogResult.No:
				proceed = true;
				sGameLoc = myIniFile.Game5xx;
				break;
			case DialogResult.Yes:
				proceed = true;
				sGameLoc = "GAME150";
				break;
			}
		}
		else
		{
			proceed = MessageBox.Show(text, "Are You Sure", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button2) == DialogResult.OK;
		}
		if (!proceed)
		{
			return;
		}
		string category = GetNameOfCurrentCategory();
		string isoDest = Path.Combine(driveText, "ISO");
		if (category != "")
		{
			isoDest = Path.Combine(isoDest, category);
		}
		string gameDest = Path.Combine(driveText, "PSP", string.IsNullOrEmpty(sGameLoc) ? myIniFile.Game5xx : sGameLoc);
		if (category != "")
		{
			gameDest = Path.Combine(gameDest, category);
		}
		bool conflict = false;
		foreach (string file in files)
		{
			if (File.Exists(Path.Combine(isoDest, Path.GetFileName(file))))
			{
				conflict = true;
				break;
			}
		}
		if (!conflict)
		{
			foreach (string folder in folders)
			{
				if (Directory.Exists(Path.Combine(gameDest, Path.GetFileName(folder.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)))))
				{
					conflict = true;
					break;
				}
			}
		}
		if (conflict && MessageBox.Show("One or more items already exist in the destination.\nDo you want to replace them?", "Confirm Overwrite", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
		{
			return;
		}
		Cursor = Cursors.WaitCursor;
		EnableAllControls(p: false);
		bool anySuccess = false;
		bool cancelled = false;
		string errorMessage = null;
		using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		CancellationToken token = cancellationTokenSource.Token;
		try
		{
			await Task.Run(delegate
			{
				try
				{
					foreach (string file in files)
					{
						if (token.IsCancellationRequested)
						{
							cancelled = true;
							break;
						}
						try
						{
							if (!CopyOverNewFile(file, category, out errorMessage, token))
							{
								cancelled = true;
								break;
							}
							anySuccess = true;
						}
						catch (OperationCanceledException)
						{
							cancelled = true;
							break;
						}
					}
					if (!cancelled)
					{
						foreach (string folder in folders)
						{
							if (token.IsCancellationRequested)
							{
								cancelled = true;
								break;
							}
							try
							{
								if (!CopyOverNewFolder(folder, sGameLoc, category, out errorMessage, token))
								{
									cancelled = true;
									break;
								}
								anySuccess = true;
							}
							catch (OperationCanceledException)
							{
								cancelled = true;
								break;
							}
						}
					}
				}
				catch (OperationCanceledException)
				{
					cancelled = true;
				}
				catch (Exception ex)
				{
					errorMessage = ex.Message;
					cancelled = true;
				}
			});
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
			cancelled = true;
		}
		if (cancelled)
		{
			Activate();
			string message = (errorMessage != null) ? ("Copy failed:\n\n" + errorMessage + "\n\nSome items may have been copied.") : "User hit cancel part-way through copying items.\nSome items will not have been copied.";
			MessageBox.Show(message, (errorMessage != null) ? "Copy Error" : "Cancel Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		if (anySuccess)
		{
			LoadDrive(bReselectCurrent: true);
		}
		else
		{
			EnableAllControls(p: true);
		}
		Cursor = Cursors.Default;
	}

	private int CountItemsInCategory(string sCat)
	{
		int num = 0;
		foreach (HBItem arrHBItem in arrHBItems)
		{
			if (arrHBItem.Category.FullName == sCat)
			{
				num++;
			}
		}
		return num;
	}

	private bool DecodeParamSfo(Stream streamParamSfo, out ParamSfo paramSfo)
	{
return SfoHelper.DecodeParamSfo(streamParamSfo, out paramSfo);
	}

	private bool DeleteItem(int gridIndex)
	{
		int num = -1;
		if (!skipDeleteWarnings)
		{
			Form_ApprovalRequired form_ApprovalRequired = new Form_ApprovalRequired();
			form_ApprovalRequired.SetText("This will permanently delete the selected item.", bAddAreYouSureMsg: true);
			skipWarningsTemp = false;
			DialogResult dialogResult = form_ApprovalRequired.ShowDialog(this);
			skipDeleteWarnings = skipWarningsTemp;
			if (dialogResult != DialogResult.Yes)
			{
				toolStripStatusLabel1.Text = "Delete Cancelled.";
				return false;
			}
		}
		ListViewItem listViewItem = lvISO.Items[gridIndex];
		num = GetIndexOfHBItemFromArray(listViewItem.SubItems[5].Text, listViewItem.SubItems[4].Text, listViewItem.SubItems[1].Text);
		if (num < 0)
		{
			return false;
		}
		try
		{
			string location;
			if ((location = arrHBItems[num].Location) != null && location == "ISO")
			{
				string path = Path.Combine(arrHBItems[num].Path, arrHBItems[num].Name);
				File.Delete(path);
			}
			else if (arrHBItems[num].HBType == myHBType.SPLIT_EBOOT)
			{
				string path2 = arrHBItems[num].Path;
				string path3 = path2.Substring(0, path2.Length - 1);
				Directory.Delete(path2, recursive: true);
				Directory.Delete(path3, recursive: true);
			}
			else
			{
				string path4 = arrHBItems[num].Path;
				Directory.Delete(path4, recursive: true);
			}
		}
		catch
		{
			MessageBox.Show("File/Folder delete failed!!!\nSome files/folders may not have been deleted.", "Delete Selected Item", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return true;
		}
		return true;
	}

	private bool DeleteItem_Batch(int gridIndex)
	{
		int num = -1;
		ListViewItem listViewItem = lvISO.Items[gridIndex];
		num = GetIndexOfHBItemFromArray(listViewItem.SubItems[5].Text, listViewItem.SubItems[4].Text, listViewItem.SubItems[1].Text);
		if (num < 0)
		{
			return false;
		}
		if (!skipBatchDeleteWarnings)
		{
			string sText = "This will permanently delete selected item\n\"" + arrHBItems[num].Title + "\".";
			Form_ApprovalRequired form_ApprovalRequired = new Form_ApprovalRequired();
			form_ApprovalRequired.SetText(sText, bAddAreYouSureMsg: true, "Skip These Warnings\n(applies to this batch only)");
			skipWarningsTemp = false;
			DialogResult dialogResult = form_ApprovalRequired.ShowDialog(this);
			skipBatchDeleteWarnings = skipWarningsTemp;
			skipBatchDelete_NoWasClicked = dialogResult == DialogResult.No;
			if (skipBatchDelete_NoWasClicked)
			{
				return false;
			}
		}
		try
		{
			string location;
			if ((location = arrHBItems[num].Location) != null && location == "ISO")
			{
				string path = Path.Combine(arrHBItems[num].Path, arrHBItems[num].Name);
				File.Delete(path);
			}
			else if (arrHBItems[num].HBType == myHBType.SPLIT_EBOOT)
			{
				string path2 = arrHBItems[num].Path;
				string path3 = path2.Substring(0, path2.Length - 1);
				Directory.Delete(path2, recursive: true);
				Directory.Delete(path3, recursive: true);
			}
			else
			{
				string path4 = arrHBItems[num].Path;
				Directory.Delete(path4, recursive: true);
			}
		}
		catch
		{
			MessageBox.Show("File/Folder delete failed for \"" + arrHBItems[num].Title + "\"!!!\nSome files/folders may not have been deleted.\nProcessing will try to continue.", "Delete Selected Item", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return true;
		}
		return true;
	}

	private void DropIsoCache()
	{
		string path = driveText + "PSP\\SYSTEM\\ISOCACHE.BIN";
		if (File.Exists(path))
		{
			File.Delete(path);
		}
	}

	private void EnableAllControls(bool p)
	{
		cboDrive.Enabled = p;
		EnableAllControlsExceptDriveList(p);
	}

	private void EnableAllControlsExceptDriveList(bool p)
	{
		cboSortMethod.Enabled = p;
		cboCategories.Enabled = p;
		EnableUpDownButtons(p);
		btnReload.Enabled = p;
		btnRescan.Enabled = p;
		btnSave.Enabled = p;
		btnSaveDataTool.Enabled = p;
		btnExit.Enabled = p;
		if (myIniFile.Target == myTarget.ContentBrowser)
		{
			btnSortCat.Text = "Categories Alphabetical";
			btnSortCat.Enabled = false;
		}
		else if (myIniFile.Target == myTarget.NoPlugin)
		{
			btnSortCat.Text = "Categories DNE";
			btnSortCat.Enabled = false;
		}
		else
		{
			btnSortCat.Text = "Sort Categories";
			btnSortCat.Enabled = p;
		}
		lvISO.Enabled = p;
	}

	private void EnableUpDownButtons(bool p)
	{
		if (lvISO.SelectedIndices.Count == 1)
		{
			btnUp.Enabled = p;
			btnDown.Enabled = p;
		}
		else
		{
			btnUp.Enabled = false;
			btnDown.Enabled = false;
		}
	}

	private string GenerateSearchPath(string sLoc)
	{
		string text = driveText;
		return sLoc switch
		{
			"ISO" => text + "ISO", 
			"GAME" => text + "PSP\\GAME", 
			"GAME150" => text + "PSP\\GAME150", 
			_ => text + "PSP\\" + myIniFile.Game5xx.ToUpperInvariant(), 
		};
	}

	private async Task GetCategoriesAsync()
	{
		cboCategories.Enabled = false;
		arrCategories.Clear();
		AddCategories("ISO");
		AddCategories("GAME");
		AddCategories("GAME150");
		AddCategories(myIniFile.Game5xx.ToUpperInvariant());
		arrCategories.Sort();
		RefineCategories();
		if (myIniFile.Target == myTarget.GCLight)
		{
			arrCategories.Insert(0, new HBCategory("{Uncategorised}", DateTime.Now, includesGCPrefix: false));
			arrCategories.Insert(0, new HBCategory("{All Items}", DateTime.Now, includesGCPrefix: false));
		}
		else if (myIniFile.Target == myTarget.NoPlugin)
		{
			arrCategories.Insert(0, new HBCategory("{Uncategorised}", DateTime.Now, includesGCPrefix: false));
			arrCategories.Insert(0, new HBCategory("{All Items}", DateTime.Now, includesGCPrefix: false));
		}
		else
		{
			arrCategories.Insert(0, new HBCategory("CAT_{Uncategorised}", DateTime.Now, includesGCPrefix: true));
			arrCategories.Insert(0, new HBCategory("CAT_{All Items}", DateTime.Now, includesGCPrefix: true));
		}
		PopulateCategoriesCombo();
		await PopulateHBItemsArrayAsync();
		cboCategories.Enabled = true;
	}

	private string GetFirstItemInCategory(string sCat)
	{
		foreach (HBItem arrHBItem in arrHBItems)
		{
			if (arrHBItem.Category.FullName == sCat)
			{
				return arrHBItem.UniqueID;
			}
		}
		return "";
	}

	private void LoadIconAndSfo(HBInfo hbInfo, MemoryStream msIcon, MemoryStream msParamSfo)
	{
		if (msIcon != null)
		{
			try
			{
				msIcon.Position = 0L;
				Image image = Image.FromStream(msIcon);
				hbInfo.hbiIcon0 = image;
				hbInfo.hbiIconStream = msIcon;
				Image value;
				if (myIniFile.IconSize == "FullSize")
				{
					value = new Bitmap(image);
				}
				else if (myIniFile.IconSize == "Large")
				{
					value = image.GetThumbnailImage(108, 60, null, default);
				}
				else if (myIniFile.IconSize == "Small")
				{
					value = image.GetThumbnailImage(36, 20, null, default);
				}
				else
				{
					value = image.GetThumbnailImage(72, 40, null, default);
				}
				AddThumbnail(hbInfo, value);
			}
			catch (Exception ex) when (ex is ArgumentException || ex is OutOfMemoryException || ex is ExternalException)
			{
				msIcon.Dispose();
				hbInfo.hbiIconStream = null;
				hbInfo.hbiIcon0 = null;
			}
		}
		if (msParamSfo != null)
		{
			using (msParamSfo)
			{
				if (DecodeParamSfo(msParamSfo, out var paramSfo))
				{
					hbInfo.hbiParamSfo = paramSfo;
				}
			}
		}
	}

	private void AddThumbnail(HBInfo hbInfo, Image image)
	{
		if (_scanThumbs != null)
		{
			_scanThumbs.Add(image);
			hbInfo.hbiThumbnail_Index = _scanThumbs.Count;
		}
		else
		{
			imgLThumbnail.Images.Add(image);
			hbInfo.hbiThumbnail_Index = imgLThumbnail.Images.Count - 1;
		}
	}

	private int GetThumbnailCount()
	{
		if (_scanThumbs == null)
		{
			return imgLThumbnail.Images.Count;
		}
		return _scanThumbs.Count + 1;
	}

	private static bool ReadExact(Stream stream, byte[] buffer, int offset, int count)
	{
		int num = 0;
		while (num < count)
		{
			int num2 = stream.Read(buffer, offset + num, count - num);
			if (num2 <= 0)
			{
				return false;
			}
			num += num2;
		}
		return true;
	}

	private bool GetHBInfoForCso(string sLoc, out HBInfo hbInfo)
	{
		hbInfo = new HBInfo();
		try
		{
			cso cso2 = new cso(sLoc);
			if (!cso2.ValidHeader || !cso2.ValidIndex)
			{
				return false;
			}
			if (!cso2.GetIconAndParamSfo(out MemoryStream msIcon, out MemoryStream msParamSfo, 4096))
			{
				return false;
			}
			LoadIconAndSfo(hbInfo, msIcon, msParamSfo);
			return true;
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException)
		{
			return false;
		}
	}

	private bool GetHBInfoForIso2(string sLoc, out HBInfo hbInfo)
	{
		hbInfo = new HBInfo();
		try
		{
			iso iso2 = new iso(sLoc);
			if (!iso2.GetIconAndParamSfo(out MemoryStream msIcon, out MemoryStream msParamSfo, 4096))
			{
				return false;
			}
			LoadIconAndSfo(hbInfo, msIcon, msParamSfo);
			return true;
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException)
		{
			return false;
		}
	}

	private bool GetHBInfoForPbp(string sLoc, out HBInfo hbInfo)
	{
		hbInfo = new HBInfo();
		try
		{
			using FileStream fileStream = new FileStream(sLoc, FileMode.Open, FileAccess.Read, FileShare.Read);
			byte[] array = new byte[40];
			if (!ReadExact(fileStream, array, 0, 40))
			{
				return false;
			}
			int paramStart = BitConverter.ToInt32(array, 8);
			int iconStart = BitConverter.ToInt32(array, 12);
			int picStart = BitConverter.ToInt32(array, 16);
			long length = fileStream.Length;
			if (paramStart < 40 || iconStart < paramStart || picStart < iconStart || picStart > length)
			{
				return false;
			}
			int paramSize = iconStart - paramStart;
			int iconSize = picStart - iconStart;
			if (paramSize < 0 || iconSize < 0 || paramSize > 16 * 1024 * 1024 || iconSize > 16 * 1024 * 1024)
			{
				return false;
			}
			byte[] iconBuffer = null;
			if (iconSize > 0)
			{
				iconBuffer = new byte[iconSize];
				fileStream.Seek(iconStart, SeekOrigin.Begin);
				if (!ReadExact(fileStream, iconBuffer, 0, iconSize))
				{
					iconBuffer = null;
				}
			}
			byte[] paramBuffer = null;
			if (paramSize > 0)
			{
				paramBuffer = new byte[paramSize];
				fileStream.Seek(paramStart, SeekOrigin.Begin);
				if (!ReadExact(fileStream, paramBuffer, 0, paramSize))
				{
					paramBuffer = null;
				}
			}
			MemoryStream msIcon = (iconBuffer != null) ? new MemoryStream(iconBuffer) : null;
			MemoryStream msParam = (paramBuffer != null) ? new MemoryStream(paramBuffer) : null;
			LoadIconAndSfo(hbInfo, msIcon, msParam);
			return true;
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException)
		{
			return false;
		}
	}

	private void LoadPic1(HBItem hbItem)
	{
		if (!myIniFile.IncludePic1 || hbItem.HBInfo.hbiPic1 != null)
		{
			return;
		}
		try
		{
			MemoryStream msPic = null;
			MemoryStream msIcon = null;
			MemoryStream msParamSfo = null;
			if (hbItem.HBType == myHBType.ISO || hbItem.HBType == myHBType.CSO)
			{
				string sFileIn = Path.Combine(hbItem.Path, hbItem.Name);
				if (hbItem.HBType == myHBType.ISO)
				{
					new iso(sFileIn).GetPic1(out msPic);
				}
				else
				{
					cso cso2 = new cso(sFileIn);
					if (cso2.ValidHeader && cso2.ValidIndex)
					{
						cso2.GetPic1(out msPic);
					}
				}
			}
			else
			{
				using FileStream fileStream = new FileStream(Path.Combine(hbItem.Path, "EBOOT.PBP"), FileMode.Open, FileAccess.Read, FileShare.Read);
				byte[] array = new byte[40];
				if (ReadExact(fileStream, array, 0, 40))
				{
					int picStart = BitConverter.ToInt32(array, 16);
					int picEnd = BitConverter.ToInt32(array, 20);
					int num2 = picEnd - picStart;
					if (picStart >= 40 && num2 > 0 && num2 <= 32 * 1024 * 1024 && (long)picStart + (long)num2 <= fileStream.Length)
					{
						byte[] buffer = new byte[num2];
						fileStream.Seek(picStart, SeekOrigin.Begin);
						if (ReadExact(fileStream, buffer, 0, num2))
						{
							msPic = new MemoryStream(buffer);
						}
					}
				}
			}
			msIcon?.Dispose();
			msParamSfo?.Dispose();
			if (msPic != null)
			{
				try
				{
					msPic.Position = 0L;
					Image image = Image.FromStream(msPic);
					hbItem.HBInfo.hbiPic1 = image;
					hbItem.HBInfo.hbiPic1Stream = msPic;
				}
				catch (Exception ex) when (ex is ArgumentException || ex is OutOfMemoryException || ex is ExternalException)
				{
					msPic.Dispose();
				}
			}
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException || ex is OutOfMemoryException)
		{
			if (!_pic1WarningShown)
			{
				_pic1WarningShown = true;
				MessageBox.Show("Unable to load PIC1.PNG for \"" + hbItem.Name + "\".\n\n" + ex.Message, "PIC1 Image Problem", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}
	}

	private void InvalidateItemLookup()
	{
		_itemIndexLookup = null;
	}

	private Dictionary<string, int> GetItemLookup()
	{
		if (_itemIndexLookup == null)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>(arrHBItems.Count, StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < arrHBItems.Count; i++)
			{
				dictionary[arrHBItems[i].UniqueID] = i;
			}
			_itemIndexLookup = dictionary;
		}
		return _itemIndexLookup;
	}

	private int GetIndexOfHBItemFromArray(string sLoc, string sCat, string sName)
	{
		if (arrHBItems == null)
		{
			return -1;
		}
		string text = (sLoc + "\ufffd!" + sCat + "\ufffd!" + sName).ToUpperInvariant();
		if (GetItemLookup().TryGetValue(text, out int value))
		{
			return value;
		}
		return -1;
	}

	private string GetLastItemInCategory(string sCat)
	{
		string result = "";
		foreach (HBItem arrHBItem in arrHBItems)
		{
			if (arrHBItem.Category.FullName == sCat)
			{
				result = arrHBItem.UniqueID;
			}
		}
		return result;
	}

	private string GetNameOfCurrentCategory()
	{
		foreach (HBCategory arrCategory in arrCategories)
		{
			if (cboCategories.SelectedItem.ToString() == arrCategory.DisplayName)
			{
				if (arrCategory.DisplayName == "{Uncategorised}")
				{
					return "";
				}
				if (arrCategory.DisplayName == "{All Items}")
				{
					return "";
				}
				return arrCategory.FullName;
			}
		}
		return "";
	}

	private string GetNameOfFirstCategory()
	{
		List<HBCategory> list = new List<HBCategory>();
		foreach (HBCategory arrCategory in arrCategories)
		{
			if (arrCategory.FullName != "{All Items}" && arrCategory.FullName != "{Uncategorised}")
			{
				list.Add(arrCategory);
			}
		}
		if (list.Count == 0)
		{
			return "";
		}
		list.Sort((HBCategory h1, HBCategory h2) => h2.RelevantDate.CompareTo(h1.RelevantDate));
		return list[0].FullName;
	}

	private bool HBItemExists(string sLoc, string sCat, string sName)
	{
		if (arrHBItems == null)
		{
			return false;
		}
		string text = (sLoc + "\ufffd!" + sCat + "\ufffd!" + sName).ToUpperInvariant();
		return GetItemLookup().ContainsKey(text);
	}

	private bool HexEditTitle(int gridIndex)
	{
		string text = "BETA FUNCTIONALITY\n\nThis BETA function will attempt to HexEdit the title.\n\nThis operation CANNOT be undone,\nand will PERMANENTLY CHANGE THE FILE.\n\nIt is STRONGLY recommended that you BACKUP this item first.\n\nAre you sure you wish to proceed?";
		DialogResult dialogResult = MessageBox.Show(text, "BETA  HexEdit Title  BETA", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
		if (dialogResult != DialogResult.Yes)
		{
			toolStripStatusLabel1.Text = "Update Cancelled.";
			return false;
		}
		int num = -1;
		ListViewItem listViewItem = lvISO.Items[gridIndex];
		num = GetIndexOfHBItemFromArray(listViewItem.SubItems[5].Text, listViewItem.SubItems[4].Text, listViewItem.SubItems[1].Text);
		if (num < 0)
		{
			return false;
		}
		string text2 = (sChosenTitle = arrHBItems[num].Title);
		Form_HexEditTitle form_HexEditTitle = new Form_HexEditTitle();
		form_HexEditTitle.StartPosition = FormStartPosition.CenterParent;
		form_HexEditTitle.ShowDialog(this);
		sChosenTitle = sChosenTitle.Trim(" .".ToCharArray());
		sChosenTitle = sChosenTitle.PadRight(text2.Length, '_');
		if (sChosenTitle == "")
		{
			return false;
		}
		if (sChosenTitle == text2)
		{
			return false;
		}
		if (arrHBItems[num].HBInfo.hbiCisoMagicFound)
		{
			text = "This BETA function has detected that this file is\nmarked internally as compressed.\n\nOperation cannot continue on a compressed file.";
			MessageBox.Show(text, "System detected a compressed file marker...", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		string text3 = "";
		string text4;
		text3 = (((text4 = arrHBItems[num].Location.ToUpperInvariant()) == null || !(text4 == "ISO")) ? Path.Combine(arrHBItems[num].Path, "EBOOT.PBP") : Path.Combine(arrHBItems[num].Path, arrHBItems[num].Name));
		string text5;
		if ((text5 = arrHBItems[num].Location.ToUpperInvariant()) != null && text5 == "ISO")
		{
			if (!UpdateTitleInfoIso2(text3, sChosenTitle))
			{
				text = "BETA FUNCTIONALITY\n\nThis BETA function experienced an issue attempting to HexEdit the title.\n\nIt is STRONGLY recommended that you VERIFY the item on your MS before trying to use it.";
				MessageBox.Show(text, "Problem trying to update the Title...", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return true;
			}
		}
		else if (!UpdateTitleInfoPbp(text3, sChosenTitle))
		{
			text = "BETA FUNCTIONALITY\n\nThis BETA function experienced an issue attempting to HexEdit the title.\n\nIt is STRONGLY recommended that you VERIFY the item on your MS before trying to use it.";
			MessageBox.Show(text, "Problem trying to update the Title...", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return true;
		}
		return true;
	}

	private void InterpretIniFile()
	{
		if (myIniFile.Target == myTarget.ContextMenu)
		{
			cboSortMethod.Text = "Game Categories - Context Menu";
		}
		else if (myIniFile.Target == myTarget.ContentBrowser)
		{
			cboSortMethod.Text = "Game Categories - Content Browser";
		}
		else if (myIniFile.Target == myTarget.MultipleMS)
		{
			cboSortMethod.Text = "Game Categories - Multiple MS";
		}
		else if (myIniFile.Target == myTarget.GCLight)
		{
			cboSortMethod.Text = "Game Categories Light";
		}
		else if (myIniFile.Target == myTarget.GCLite)
		{
			cboSortMethod.Text = "Game Categories Lite";
		}
		else
		{
			cboSortMethod.Text = "No plugin in use";
		}
		if (myIniFile.EbootSize == "Eboot")
		{
			mnuSettingsEbootSizeShowWholeFolder.Checked = false;
			mnuSettingsEbootSizeShowEbootOnly.Checked = true;
		}
		else
		{
			mnuSettingsEbootSizeShowWholeFolder.Checked = true;
			mnuSettingsEbootSizeShowEbootOnly.Checked = false;
		}
		if (myIniFile.StartMaximised)
		{
			WindowState = FormWindowState.Maximized;
		}
		else
		{
			WindowState = FormWindowState.Normal;
		}
	}

	private void LoadDrive(bool bReselectCurrent)
	{
		if (_isBusy)
		{
			return;
		}
		_ = LoadDriveAsync(bReselectCurrent);
	}

	private async Task LoadDriveAsync(bool bReselectCurrent)
	{
		_isBusy = true;
		try
		{
			if (!(driveText != ""))
			{
				return;
			}
			EnableAllControls(p: false);
			currentSortColumn = -1;
			string text = "";
			if (bReselectCurrent)
			{
				text = cboCategories.Text;
			}
			lvISO.Items.Clear();
			cboCategories.Items.Clear();
			cboCategories.Text = "";
			toolStripStatusLabel1.Text = "Drive " + driveText + " Loading.";
			arrCategories = new List<HBCategory>();
			ImageDirectory.ClearCache();
			await GetCategoriesAsync();
			if (cboCategories.Items.Count > 0)
			{
				cboCategories.SelectedIndex = 0;
			}
			if (bReselectCurrent && text.Length > 0)
			{
				cboCategories.Text = text;
			}
			if (arrHBItems.Count > 0)
			{
				EnableAllControls(p: true);
			}
			else
			{
				cboDrive.Enabled = true;
				btnReload.Enabled = true;
				btnRescan.Enabled = true;
				btnExit.Enabled = true;
				cboCategories.Enabled = false;
				cboSortMethod.Enabled = true;
			}
			_dirty = false;
			cboCategories.Focus();
		}
		catch (Exception ex)
		{
			MessageBox.Show("A problem was encountered when loading the drive.\n\n\"" + ex.Message + "\"", "Problem Loading Drive", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			EnableAllControls(p: true);
		}
		finally
		{
			_isBusy = false;
		}
	}

	private int MoveItem(myDirection mdDir)
	{
		int num = -1;
		int num2 = -1;
		int index = lvISO.SelectedIndices[0];
		ListViewItem listViewItem = lvISO.Items[index];
		num = GetIndexOfHBItemFromArray(listViewItem.SubItems[5].Text, listViewItem.SubItems[4].Text, listViewItem.SubItems[1].Text);
		if (num < 0)
		{
			return -1;
		}
		int num3 = ((mdDir != myDirection.Up) ? (lvISO.SelectedIndices[0] + 1) : (lvISO.SelectedIndices[0] - 1));
		ListViewItem listViewItem2 = lvISO.Items[num3];
		num2 = GetIndexOfHBItemFromArray(listViewItem2.SubItems[5].Text, listViewItem2.SubItems[4].Text, listViewItem2.SubItems[1].Text);
		if (num2 < 0)
		{
			return -1;
		}
		HBItem item = arrHBItems[num];
		arrHBItems.RemoveAt(num);
		arrHBItems.Insert(num2, item);
		_dirty = true;
		InvalidateItemLookup();
		return num3;
	}

	private int MoveItem(int gridIndexFrom, int gridIndexTo)
	{
		int num = -1;
		int num2 = -1;
		ListViewItem listViewItem = lvISO.Items[gridIndexFrom];
		num = GetIndexOfHBItemFromArray(listViewItem.SubItems[5].Text, listViewItem.SubItems[4].Text, listViewItem.SubItems[1].Text);
		if (num < 0)
		{
			return -1;
		}
		ListViewItem listViewItem2 = lvISO.Items[gridIndexTo];
		num2 = GetIndexOfHBItemFromArray(listViewItem2.SubItems[5].Text, listViewItem2.SubItems[4].Text, listViewItem2.SubItems[1].Text);
		if (num2 < 0)
		{
			return -1;
		}
		HBItem item = arrHBItems[num];
		arrHBItems.RemoveAt(num);
		arrHBItems.Insert(num2, item);
		_dirty = true;
		InvalidateItemLookup();
		return gridIndexTo;
	}

	private int MoveItemToEnd(int gridIndexFrom)
	{
		int num = -1;
		ListViewItem listViewItem = lvISO.Items[gridIndexFrom];
		num = GetIndexOfHBItemFromArray(listViewItem.SubItems[5].Text, listViewItem.SubItems[4].Text, listViewItem.SubItems[1].Text);
		if (num < 0)
		{
			return -1;
		}
		HBItem item = arrHBItems[num];
		arrHBItems.RemoveAt(num);
		arrHBItems.Add(item);
		_dirty = true;
		InvalidateItemLookup();
		return lvISO.Items.Count - 1;
	}

	private void PopulateCategoriesCombo()
	{
		cboCategories.Items.Clear();
		foreach (HBCategory arrCategory in arrCategories)
		{
			cboCategories.Items.Add(arrCategory.DisplayName);
		}
	}

	private async Task PopulateDriveListAsync()
	{
		string text = "";
		DriveInfo[] drives = DriveInfo.GetDrives();
		bool[] ready = await Task.Run(delegate
		{
			Task<bool>[] tasks = new Task<bool>[drives.Length];
			for (int i = 0; i < drives.Length; i++)
			{
				DriveInfo d = drives[i];
				tasks[i] = Task.Run(() =>
				{
					try
					{
						return d.IsReady;
					}
					catch
					{
						return false;
					}
				});
			}
			bool[] results = new bool[drives.Length];
			for (int j = 0; j < drives.Length; j++)
			{
				int timeout = (drives[j].DriveType == DriveType.Network || drives[j].DriveType == DriveType.CDRom) ? 250 : 1500;
				try
				{
					if (tasks[j].Wait(timeout))
					{
						results[j] = tasks[j].Result;
					}
				}
				catch
				{
					results[j] = false;
				}
			}
			return results;
		});
		for (int num = 0; num < drives.Length; num++)
		{
			DriveInfo driveInfo = drives[num];
			if (!ready[num])
			{
				continue;
			}
			cboDrive.Items.Add(driveInfo.ToString());
			try
			{
				if (Directory.Exists(Path.Combine(driveInfo.Name, "ISO")) && Directory.Exists(Path.Combine(driveInfo.Name, "PSP", "GAME")))
				{
					text = driveInfo.ToString();
				}
			}
			catch (Exception ex3) when (ex3 is IOException || ex3 is UnauthorizedAccessException)
			{
			}
		}
		if (text != "")
		{
			cboDrive.SelectedItem = text;
			return;
		}
		EnableAllControls(p: false);
		cboDrive.Enabled = true;
		btnRescan.Enabled = true;
		btnExit.Enabled = true;
	}

	private void PopulateGrid()
	{
		InvalidateItemLookup();
		lvISO.BeginUpdate();
		lvISO.Items.Clear();
		if (arrHBItems != null)
		{
			string text = cboCategories.SelectedItem.ToString();
			bool flag = text == "{All Items}";
			List<ListViewItem> list = new List<ListViewItem>(arrHBItems.Count);
			foreach (HBItem arrHBItem in arrHBItems)
			{
				if (flag || text == arrHBItem.Category.DisplayName)
				{
					string[] array = new string[8]
					{
						arrHBItem.Title,
						arrHBItem.Name,
						arrHBItem.FileSizeMb + " mb",
						arrHBItem.Date.ToShortDateString() + " " + arrHBItem.Date.ToLongTimeString(),
						arrHBItem.Category.DisplayName,
						arrHBItem.Location,
						null,
						null
					};
					int num = arrHBItem.Category.FullName.Length + 1;
					if (arrHBItem.Category.DisplayName == "{Uncategorised}")
					{
						num = 0;
					}
					int length = arrHBItem.Name.Length;
					array[6] = num + length + " chars";
					array[7] = ((num + length > myIniFile.WarningLength) ? "X" : "");
					list.Add(new ListViewItem(array, arrHBItem.ThumbIndex));
				}
			}
			lvISO.Items.AddRange(list.ToArray());
		}
		lvISO.EndUpdate();
		toolStripStatusLabel1.Text = lvISO.Items.Count + " items.";
		SetGridHeaders();
	}

	private void DisposeItemImages()
	{
		if (arrHBItems == null)
		{
			return;
		}
		foreach (HBItem item in arrHBItems)
		{
			if (item.HBInfo != null)
			{
				item.HBInfo.hbiIcon0?.Dispose();
				item.HBInfo.hbiPic1?.Dispose();
				item.HBInfo.hbiIconStream?.Dispose();
				item.HBInfo.hbiPic1Stream?.Dispose();
				item.HBInfo.hbiIcon0 = null;
				item.HBInfo.hbiPic1 = null;
				item.HBInfo.hbiIconStream = null;
				item.HBInfo.hbiPic1Stream = null;
			}
		}
	}

	private void DisposeScanThumbs()
	{
		if (_scanThumbs != null)
		{
			foreach (Image image in _scanThumbs)
			{
				image?.Dispose();
			}
			_scanThumbs = null;
		}
	}

	private async Task PopulateHBItemsArrayAsync()
	{
		InvalidateItemLookup();
		DisposeItemImages();
		if (arrHBItems != null)
		{
			arrHBItems.Clear();
		}
		else
		{
			arrHBItems = new List<HBItem>();
		}
		if (arrROItems != null)
		{
			arrROItems.Clear();
		}
		else
		{
			arrROItems = new List<HBItem>();
		}
		ResetImageLists();
		_scanThumbs = new List<Image>();
		_scanError = null;
		bReadOnlyFoundDuringLoad = false;
		tspgbShared.Style = ProgressBarStyle.Marquee;
		tspgbShared.Enabled = true;
		tspgbShared.Visible = true;
		toolStripStatusLabel1.Text = "Loading...";
		try
		{
			Exception error = await Task.Run(delegate
			{
				try
				{
					foreach (HBCategory arrCategory in arrCategories)
					{
						if (arrCategory.DisplayName != "{All Items}")
						{
							if (!AddHBItems("ISO", arrCategory))
							{
								return _scanError ?? new InvalidOperationException("Failed to read ISO folder.");
							}
							if (!AddHBItems("GAME", arrCategory))
							{
								return _scanError ?? new InvalidOperationException("Failed to read GAME folder.");
							}
							if (!AddHBItems("GAME150", arrCategory))
							{
								return _scanError ?? new InvalidOperationException("Failed to read GAME150 folder.");
							}
							if (!AddHBItems(myIniFile.Game5xx.ToUpperInvariant(), arrCategory))
							{
								return _scanError ?? new InvalidOperationException("Failed to read game folder.");
							}
						}
					}
					arrHBItems.Sort();
					if (myIniFile.Target == myTarget.GCLight)
					{
						string nameOfFirstCategory = GetNameOfFirstCategory();
						string firstItemInCategory = GetFirstItemInCategory(nameOfFirstCategory);
						UpdateRelevantDate(firstItemInCategory);
						arrHBItems.Sort();
					}
					if (myIniFile.Target == myTarget.ContentBrowser)
					{
						arrHBItems.Reverse();
					}
					return null;
				}
				catch (Exception ex)
				{
					return ex;
				}
			});
			if (error != null)
			{
				DisposeItemImages();
				DisposeScanThumbs();
				arrHBItems.Clear();
				string text = "A problem was encountered when reading/refreshing item data.\nYour system says there's a lock...\n\n\"" + error.Message + "\"\n\nClose all open files/folders and click 'Reload'";
				MessageBox.Show(text, "Problem Reading Data", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
			}
			else if (_scanThumbs != null)
			{
				lvISO.BeginUpdate();
				foreach (Image image in _scanThumbs)
				{
					imgLThumbnail.Images.Add(image);
				}
				lvISO.EndUpdate();
				_scanThumbs = null;
			}
		}
		finally
		{
			tspgbShared.Style = ProgressBarStyle.Blocks;
			tspgbShared.Visible = false;
			tspgbShared.Enabled = false;
			tspgbShared.Maximum = Math.Max(1, arrHBItems.Count);
			toolStripStatusLabel1.Text = arrHBItems.Count + " items.";
		}
	}

	private void PopulateSortMethods()
	{
		cboSortMethod.Items.Add("Game Categories - Context Menu");
		cboSortMethod.Items.Add("Game Categories - Content Browser");
		cboSortMethod.Items.Add("Game Categories - Multiple MS");
		cboSortMethod.Items.Add("Game Categories Light");
		cboSortMethod.Items.Add("Game Categories Lite");
		cboSortMethod.Items.Add("No plugin in use");
	}

	private bool ReduceFilename(int gridIndex)
	{
		int num = -1;
		ListViewItem listViewItem = lvISO.Items[gridIndex];
		num = GetIndexOfHBItemFromArray(listViewItem.SubItems[5].Text, listViewItem.SubItems[4].Text, listViewItem.SubItems[1].Text);
		if (num < 0)
		{
			return false;
		}
		string name = arrHBItems[num].Name;
		string fullName = arrHBItems[num].Category.FullName;
		int num2 = ((!(arrHBItems[num].Category.DisplayName == "{Uncategorised}")) ? (fullName.Length + 1) : 0);
		if (num2 + name.Length <= myIniFile.WarningLength)
		{
			return false;
		}
		int num3 = myIniFile.WarningLength;
		if (arrHBItems[num].Category.DisplayName != "{Uncategorised}")
		{
			num3 = myIniFile.WarningLength - fullName.Length - 1;
		}
		if (arrHBItems[num].Location.ToUpperInvariant() == "ISO")
		{
			string text = ".iso";
			if (arrHBItems[num].HBType == myHBType.CSO)
			{
				text = ".cso";
			}
			sChosenFilename = name.Substring(0, num3 - 9) + "[...]" + text;
		}
		else if (arrHBItems[num].HBType == myHBType.SPLIT_EBOOT)
		{
			sChosenFilename = name.Substring(0, num3 - 6) + "[...]";
		}
		else
		{
			sChosenFilename = name.Substring(0, num3 - 5) + "[...]";
		}
		if (sChosenFilename == "")
		{
			return false;
		}
		if (sChosenFilename == name)
		{
			return false;
		}
		string text2 = "";
		string sourceDirName = "";
		string text3 = "";
		string text4 = "";
		string text5;
		if ((text5 = arrHBItems[num].Location.ToUpperInvariant()) != null && text5 == "ISO")
		{
			text2 = Path.Combine(arrHBItems[num].Path, name);
			text3 = Path.Combine(arrHBItems[num].Path, sChosenFilename);
		}
		else
		{
			text2 = arrHBItems[num].Path;
			int length = arrHBItems[num].Name.Length;
			int length2 = arrHBItems[num].Path.Length;
			text3 = arrHBItems[num].Path.Substring(0, length2 - length);
			text3 += sChosenFilename;
			if (arrHBItems[num].HBType == myHBType.SPLIT_EBOOT)
			{
				sourceDirName = text2.Substring(0, text2.Length - 1);
				text4 = text3;
				text3 += '%';
			}
		}
		string text6;
		if ((text6 = arrHBItems[num].Location.ToUpperInvariant()) != null && text6 == "ISO")
		{
			if (File.Exists(text3))
			{
				string text7 = "Unable to rename \"" + name + "\"\nto \"" + sChosenFilename + "\" as that name is in use.";
				MessageBox.Show(text7, "Problem Changing Filename", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			File.Move(text2, text3);
		}
		else
		{
			if (Directory.Exists(text3))
			{
				string text8 = "Unable to rename \"" + name + "\"\nto \"" + sChosenFilename + "\" as that name is in use.";
				MessageBox.Show(text8, "Problem Changing Filename", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			if (arrHBItems[num].HBType == myHBType.SPLIT_EBOOT && Directory.Exists(text4))
			{
				string text9 = "Unable to rename \"" + name + "\"\nto \"" + sChosenFilename + "\" as that name is in use.";
				MessageBox.Show(text9, "Problem Changing Filename", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			Directory.Move(text2, text3);
			if (arrHBItems[num].HBType == myHBType.SPLIT_EBOOT)
			{
				Directory.Move(sourceDirName, text4);
			}
		}
		return true;
	}

	private void RefineCategories()
	{
		if (arrCategories.Count <= 1)
		{
			return;
		}
		for (int num = arrCategories.Count - 1; num > 0; num--)
		{
			if (arrCategories[num - 1].DisplayName.ToUpperInvariant() == arrCategories[num].DisplayName.ToUpperInvariant())
			{
				arrCategories.RemoveAt(num);
			}
		}
	}

	private void RemoveReadOnlyFlags()
	{
		if (arrROItems == null || arrROItems.Count <= 0)
		{
			return;
		}
		foreach (HBItem arrROItem in arrROItems)
		{
			string path = arrROItem.Path;
			path = (((arrROItem.HBType != myHBType.EBOOT && arrROItem.HBType != myHBType.SPLIT_EBOOT) || arrROItem.EbootFound != myEbootFound.Found || myIniFile.Target != myTarget.ContentBrowser) ? (path + "\\" + arrROItem.Name) : (path + "\\EBOOT.pbp"));
			SetReadOnlyStatus(path, bStatus: false);
		}
	}

	private void ReSelectRow(int gridRowToSelect)
	{
		if (gridRowToSelect >= 0 && gridRowToSelect < lvISO.Items.Count)
		{
			lvISO.Select();
			lvISO.Items[gridRowToSelect].Selected = true;
			EnableUpDownButtons(p: true);
		}
	}

	private void ResetImageLists()
	{
		ImageUtil.DisposeImages(imgLThumbnail);
		int width;
		int height;
		if (myIniFile.IconSize == "FullSize")
		{
			width = 144;
			height = 80;
		}
		else if (myIniFile.IconSize == "Large")
		{
			width = 108;
			height = 60;
		}
		else if (myIniFile.IconSize == "Small")
		{
			width = 36;
			height = 20;
		}
		else
		{
			width = 72;
			height = 40;
		}
		imgLThumbnail.ImageSize = new Size(width, height);
		try
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			using Stream manifestResourceStream = executingAssembly.GetManifestResourceStream("pspHBSortTool.Resources.missing_icon_01.png");
			using Image source = ImageUtil.LoadClone(manifestResourceStream);
			if (source == null)
			{
				throw new InvalidOperationException("Missing icon resource could not be loaded.");
			}
			imgLThumbnail.Images.Add(source.GetThumbnailImage(width, height, null, default));
		}
		catch
		{
			MessageBox.Show("Error accessing resources!");
		}
	}

	private void RollbackItems()
	{
		foreach (ItemUpdate arrItemUpdate in arrItemUpdates)
		{
			if (arrItemUpdate.IsFile)
			{
				if (arrItemUpdate.IsModifiedDateTime)
				{
					if (arrItemUpdate.IsReadOnly)
					{
						SetReadOnlyStatus(arrItemUpdate.FullPath, bStatus: false);
						File.SetLastWriteTime(arrItemUpdate.FullPath, arrItemUpdate.OrigDateTime);
						SetReadOnlyStatus(arrItemUpdate.FullPath, bStatus: true);
					}
					else
					{
						File.SetLastWriteTime(arrItemUpdate.FullPath, arrItemUpdate.OrigDateTime);
					}
				}
				else if (arrItemUpdate.IsReadOnly)
				{
					SetReadOnlyStatus(arrItemUpdate.FullPath, bStatus: false);
					File.SetCreationTime(arrItemUpdate.FullPath, arrItemUpdate.OrigDateTime);
					SetReadOnlyStatus(arrItemUpdate.FullPath, bStatus: true);
				}
				else
				{
					File.SetCreationTime(arrItemUpdate.FullPath, arrItemUpdate.OrigDateTime);
				}
			}
			else if (arrItemUpdate.IsModifiedDateTime)
			{
				Directory.SetLastWriteTime(arrItemUpdate.FullPath, arrItemUpdate.OrigDateTime);
			}
			else
			{
				Directory.SetCreationTime(arrItemUpdate.FullPath, arrItemUpdate.OrigDateTime);
			}
			tspgbShared.Increment(-1);
		}
	}

	private void SaveList()
	{
		if (arrHBItems == null)
		{
			return;
		}
		if (bReadOnlyFoundDuringLoad)
		{
			string text = "Read-Only items will need to be updated.\nIs it OK to update these?";
			DialogResult dialogResult = MessageBox.Show(text, "Update ReadOnly Files?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
			if (dialogResult != DialogResult.Yes)
			{
				return;
			}
		}
		if (arrItemUpdates != null)
		{
			arrItemUpdates.Clear();
		}
		else
		{
			arrItemUpdates = new List<ItemUpdate>();
		}
		tspgbShared.Value = 0;
		tspgbShared.Enabled = true;
		tspgbShared.Visible = true;
		DateTime dateTime = DateTime.Now;
		foreach (HBItem arrHBItem in arrHBItems)
		{
			dateTime = dateTime.AddSeconds(-60.0);
			if (arrHBItem.Location.ToUpperInvariant() == "ISO")
			{
				string text2 = Path.Combine(arrHBItem.Path, arrHBItem.Name);
				DateTime creationTime = File.GetCreationTime(text2);
				try
				{
					bool flag = false;
					while (!flag)
					{
						try
						{
							if (arrHBItem.IsReadOnly)
							{
								SetReadOnlyStatus(text2, bStatus: false);
								File.SetCreationTime(text2, dateTime);
								SetReadOnlyStatus(text2, bStatus: true);
							}
							else
							{
								File.SetCreationTime(text2, dateTime);
							}
							flag = true;
						}
						catch (IOException ex)
						{
							string text3 = "Unable to update file " + text2 + ".\n(Exception: " + ex.GetType().FullName + ")\n\nThe most likely reason is it is open in another application.\n\nTry Again?\n(Don't forget to close the file first...)";
							DialogResult dialogResult2 = MessageBox.Show(text3, "Problem Updating", MessageBoxButtons.YesNo, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
							if (dialogResult2 == DialogResult.Yes)
							{
								continue;
							}
							throw;
						}
						break;
					}
					arrItemUpdates.Add(new ItemUpdate(text2, creationTime, isFile: true, isModifiedDateTime: false, arrHBItem.IsReadOnly));
					tspgbShared.PerformStep();
				}
				catch (IOException ex2)
				{
					string text4 = "Unable to update file " + text2 + ".\n(Exception: " + ex2.GetType().FullName + ")\n\nThe most likely reason is it is open in another application.\n\nDo you wish to attempt to rollback changes?\n(Or \"Cancel\" and resave manually)";
					DialogResult dialogResult3 = MessageBox.Show(text4, "Problem Updating", MessageBoxButtons.OKCancel, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
					if (dialogResult3 == DialogResult.OK)
					{
						RollbackItems();
					}
					tspgbShared.Visible = false;
					tspgbShared.Enabled = false;
					return;
				}
				continue;
			}
			string path = arrHBItem.Path;
			DateTime lastWriteTime = Directory.GetLastWriteTime(path);
			try
			{
				bool flag2 = false;
				while (!flag2)
				{
					try
					{
						Directory.SetLastWriteTime(path, dateTime);
						flag2 = true;
					}
					catch (IOException ex3)
					{
						string text5 = "Unable to update folder " + path + ".\n(Exception: " + ex3.GetType().FullName + ")\n\nThe most likely reason is it is open in Explorer.\n\nTry Again?\n(Don't forget to close the folder first...)";
						DialogResult dialogResult4 = MessageBox.Show(text5, "Problem Updating", MessageBoxButtons.YesNo, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
						if (dialogResult4 == DialogResult.Yes)
						{
							continue;
						}
						throw;
					}
					break;
				}
				arrItemUpdates.Add(new ItemUpdate(path, lastWriteTime, isFile: false, isModifiedDateTime: true, arrHBItem.IsReadOnly));
				tspgbShared.PerformStep();
			}
			catch (IOException ex4)
			{
				string text6 = "Unable to update folder " + path + ".\n(Exception: " + ex4.GetType().FullName + ")\n\nThe most likely reason is it is open in Explorer.\n\nDo you wish to attempt to rollback changes?\n(Or \"Cancel\" and resave manually)";
				DialogResult dialogResult5 = MessageBox.Show(text6, "Problem Updating", MessageBoxButtons.OKCancel, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
				if (dialogResult5 == DialogResult.OK)
				{
					RollbackItems();
				}
				tspgbShared.Visible = false;
				tspgbShared.Enabled = false;
				return;
			}
			if (arrHBItem.HBType != myHBType.SPLIT_EBOOT)
			{
				continue;
			}
			path = arrHBItem.Path;
			path = path.Substring(0, path.Length - 1);
			lastWriteTime = Directory.GetLastWriteTime(path);
			DateTime lastWriteTime2 = dateTime.AddMonths(-1);
			try
			{
				bool flag3 = false;
				while (!flag3)
				{
					try
					{
						Directory.SetLastWriteTime(path, lastWriteTime2);
						flag3 = true;
					}
					catch (IOException ex5)
					{
						string text7 = "Unable to update folder " + path + ".\n(Exception: " + ex5.GetType().FullName + ")\n\nThe most likely reason is it is open in Explorer.\n\nTry Again?\n(Don't forget to close the folder first...)";
						DialogResult dialogResult6 = MessageBox.Show(text7, "Problem Updating", MessageBoxButtons.YesNo, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
						if (dialogResult6 == DialogResult.Yes)
						{
							continue;
						}
						throw;
					}
					break;
				}
				arrItemUpdates.Add(new ItemUpdate(path, lastWriteTime, isFile: false, isModifiedDateTime: true, arrHBItem.IsReadOnly));
			}
			catch (IOException ex6)
			{
				string text8 = "Unable to update folder " + path + ".\n(Exception: " + ex6.GetType().FullName + ")\n\nThe most likely reason is it is open in Explorer.\n\nDo you wish to attempt to rollback changes?\n(Or \"Cancel\" and resave manually)";
				DialogResult dialogResult7 = MessageBox.Show(text8, "Problem Updating", MessageBoxButtons.OKCancel, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
				if (dialogResult7 == DialogResult.OK)
				{
					RollbackItems();
				}
				tspgbShared.Visible = false;
				tspgbShared.Enabled = false;
				return;
			}
		}
		DropIsoCache();
		_dirty = false;
		tspgbShared.Visible = false;
		tspgbShared.Enabled = false;
	}

	private void SaveList_TargetBrowser()
	{
		if (arrHBItems == null)
		{
			return;
		}
		if (bReadOnlyFoundDuringLoad)
		{
			string text = "Read-Only items will need to be updated.\nIs it OK to update these?";
			DialogResult dialogResult = MessageBox.Show(text, "Update ReadOnly Files?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
			if (dialogResult != DialogResult.Yes)
			{
				return;
			}
		}
		if (arrItemUpdates != null)
		{
			arrItemUpdates.Clear();
		}
		else
		{
			arrItemUpdates = new List<ItemUpdate>();
		}
		tspgbShared.Value = 0;
		tspgbShared.Enabled = true;
		tspgbShared.Visible = true;
		DateTime dateTime = DateTime.Now;
		foreach (HBItem arrHBItem in arrHBItems)
		{
			dateTime = dateTime.AddSeconds(60.0);
			if (arrHBItem.Location.ToUpperInvariant() == "ISO")
			{
				string text2 = Path.Combine(arrHBItem.Path, arrHBItem.Name);
				DateTime creationTime = File.GetCreationTime(text2);
				try
				{
					bool flag = false;
					while (!flag)
					{
						try
						{
							if (arrHBItem.IsReadOnly)
							{
								SetReadOnlyStatus(text2, bStatus: false);
								File.SetCreationTime(text2, dateTime);
								SetReadOnlyStatus(text2, bStatus: true);
							}
							else
							{
								File.SetCreationTime(text2, dateTime);
							}
							flag = true;
						}
						catch (IOException ex)
						{
							string text3 = "Unable to update file " + text2 + ".\n(Exception: " + ex.GetType().FullName + ")\n\nThe most likely reason is it is open in another application.\n\nTry Again?\n(Don't forget to close the file first...)";
							DialogResult dialogResult2 = MessageBox.Show(text3, "Problem Updating", MessageBoxButtons.YesNo, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
							if (dialogResult2 == DialogResult.Yes)
							{
								continue;
							}
							throw;
						}
						break;
					}
					arrItemUpdates.Add(new ItemUpdate(text2, creationTime, isFile: true, isModifiedDateTime: false, arrHBItem.IsReadOnly));
					tspgbShared.PerformStep();
				}
				catch (IOException ex2)
				{
					string text4 = "Unable to update file " + text2 + ".\n(Exception: " + ex2.GetType().FullName + ")\n\nThe most likely reason is it is open in another application.\n\nDo you wish to attempt to rollback changes?\n(Or \"Cancel\" and resave manually)";
					DialogResult dialogResult3 = MessageBox.Show(text4, "Problem Updating", MessageBoxButtons.OKCancel, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
					if (dialogResult3 == DialogResult.OK)
					{
						RollbackItems();
					}
					tspgbShared.Visible = false;
					tspgbShared.Enabled = false;
					return;
				}
			}
			else
			{
				if (arrHBItem.EbootFound != myEbootFound.Found)
				{
					continue;
				}
				string text5 = Path.Combine(arrHBItem.Path, "eboot.pbp");
				DateTime lastWriteTime = File.GetLastWriteTime(text5);
				try
				{
					bool flag2 = false;
					while (!flag2)
					{
						try
						{
							if (arrHBItem.IsReadOnly)
							{
								SetReadOnlyStatus(text5, bStatus: false);
								File.SetLastWriteTime(text5, dateTime);
								SetReadOnlyStatus(text5, bStatus: true);
							}
							else
							{
								File.SetLastWriteTime(text5, dateTime);
							}
							flag2 = true;
						}
						catch (IOException ex3)
						{
							string text6 = "Unable to update file " + text5 + ".\n(Exception: " + ex3.GetType().FullName + ")\n\nThe most likely reason is it is open in another application.\n\nTry Again?\n(Don't forget to close the file first...)";
							DialogResult dialogResult4 = MessageBox.Show(text6, "Problem Updating", MessageBoxButtons.YesNo, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
							if (dialogResult4 == DialogResult.Yes)
							{
								continue;
							}
							throw;
						}
						break;
					}
					arrItemUpdates.Add(new ItemUpdate(text5, lastWriteTime, isFile: true, isModifiedDateTime: true, arrHBItem.IsReadOnly));
					tspgbShared.PerformStep();
				}
				catch (IOException ex4)
				{
					string text7 = "Unable to update file " + text5 + ".\n(Exception: " + ex4.GetType().FullName + ")\n\nThe most likely reason is it is open in another application.\n\nDo you wish to attempt to rollback changes?\n(Or \"Cancel\" and resave manually)";
					DialogResult dialogResult5 = MessageBox.Show(text7, "Problem Updating", MessageBoxButtons.OKCancel, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
					if (dialogResult5 == DialogResult.OK)
					{
						RollbackItems();
					}
					tspgbShared.Visible = false;
					tspgbShared.Enabled = false;
					return;
				}
				if (arrHBItem.HBType != myHBType.SPLIT_EBOOT)
				{
					continue;
				}
				text5 = arrHBItem.Path;
				text5 = text5.Substring(0, text5.Length - 1);
				text5 = Path.Combine(text5, "eboot.pbp");
				if (!File.Exists(text5))
				{
					continue;
				}
				lastWriteTime = File.GetLastWriteTime(text5);
				DateTime lastWriteTime2 = dateTime.AddMonths(1);
				try
				{
					bool flag3 = false;
					while (!flag3)
					{
						try
						{
							if (arrHBItem.IsReadOnly)
							{
								SetReadOnlyStatus(text5, bStatus: false);
								File.SetLastWriteTime(text5, lastWriteTime2);
								SetReadOnlyStatus(text5, bStatus: true);
							}
							else
							{
								File.SetLastWriteTime(text5, lastWriteTime2);
							}
							flag3 = true;
						}
						catch (IOException ex5)
						{
							string text8 = "Unable to update file " + text5 + ".\n(Exception: " + ex5.GetType().FullName + ")\n\nThe most likely reason is it is open in another application.\n\nTry Again?\n(Don't forget to close the file first...)";
							DialogResult dialogResult6 = MessageBox.Show(text8, "Problem Updating", MessageBoxButtons.YesNo, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
							if (dialogResult6 == DialogResult.Yes)
							{
								continue;
							}
							throw;
						}
						break;
					}
					arrItemUpdates.Add(new ItemUpdate(text5, lastWriteTime, isFile: true, isModifiedDateTime: true, arrHBItem.IsReadOnly));
				}
				catch (IOException ex6)
				{
					string text9 = "Unable to update file " + text5 + ".\n(Exception: " + ex6.GetType().FullName + ")\n\nThe most likely reason is it is open in another application.\n\nDo you wish to attempt to rollback changes?\n(Or \"Cancel\" and resave manually)";
					DialogResult dialogResult7 = MessageBox.Show(text9, "Problem Updating", MessageBoxButtons.OKCancel, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
					if (dialogResult7 == DialogResult.OK)
					{
						RollbackItems();
					}
					tspgbShared.Visible = false;
					tspgbShared.Enabled = false;
					return;
				}
			}
		}
		DropIsoCache();
		_dirty = false;
		tspgbShared.Visible = false;
		tspgbShared.Enabled = false;
	}

	private void SaveList_TargetGCLight()
	{
		if (arrHBItems == null)
		{
			return;
		}
		if (bReadOnlyFoundDuringLoad)
		{
			string text = "Read-Only items will need to be updated.\nIs it OK to update these?";
			DialogResult dialogResult = MessageBox.Show(text, "Update ReadOnly Files?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
			if (dialogResult != DialogResult.Yes)
			{
				return;
			}
		}
		if (arrItemUpdates != null)
		{
			arrItemUpdates.Clear();
		}
		else
		{
			arrItemUpdates = new List<ItemUpdate>();
		}
		tspgbShared.Value = 0;
		tspgbShared.Enabled = true;
		tspgbShared.Visible = true;
		DateTime dateTime = DateTime.Now;
		DateTime dateTime2 = dateTime;
		string nameOfFirstCategory = GetNameOfFirstCategory();
		string lastItemInCategory = GetLastItemInCategory(nameOfFirstCategory);
		foreach (HBItem arrHBItem in arrHBItems)
		{
			dateTime = dateTime.AddSeconds(-60.0);
			dateTime2 = ((!(arrHBItem.UniqueID == lastItemInCategory)) ? dateTime : dateTime.AddMonths(1));
			if (arrHBItem.Location.ToUpperInvariant() == "ISO")
			{
				string text2 = Path.Combine(arrHBItem.Path, arrHBItem.Name);
				DateTime creationTime = File.GetCreationTime(text2);
				try
				{
					bool flag = false;
					while (!flag)
					{
						try
						{
							if (arrHBItem.IsReadOnly)
							{
								SetReadOnlyStatus(text2, bStatus: false);
								File.SetCreationTime(text2, dateTime2);
								SetReadOnlyStatus(text2, bStatus: true);
							}
							else
							{
								File.SetCreationTime(text2, dateTime2);
							}
							flag = true;
						}
						catch (IOException ex)
						{
							string text3 = "Unable to update file " + text2 + ".\n(Exception: " + ex.GetType().FullName + ")\n\nThe most likely reason is it is open in another application.\n\nTry Again?\n(Don't forget to close the file first...)";
							DialogResult dialogResult2 = MessageBox.Show(text3, "Problem Updating", MessageBoxButtons.YesNo, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
							if (dialogResult2 == DialogResult.Yes)
							{
								continue;
							}
							throw;
						}
						break;
					}
					arrItemUpdates.Add(new ItemUpdate(text2, creationTime, isFile: true, isModifiedDateTime: false, arrHBItem.IsReadOnly));
					tspgbShared.PerformStep();
				}
				catch (IOException ex2)
				{
					string text4 = "Unable to update file " + text2 + ".\n(Exception: " + ex2.GetType().FullName + ")\n\nThe most likely reason is it is open in another application.\n\nDo you wish to attempt to rollback changes?\n(Or \"Cancel\" and resave manually)";
					DialogResult dialogResult3 = MessageBox.Show(text4, "Problem Updating", MessageBoxButtons.OKCancel, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
					if (dialogResult3 == DialogResult.OK)
					{
						RollbackItems();
					}
					tspgbShared.Visible = false;
					tspgbShared.Enabled = false;
					return;
				}
				continue;
			}
			string path = arrHBItem.Path;
			DateTime lastWriteTime = Directory.GetLastWriteTime(path);
			try
			{
				bool flag2 = false;
				while (!flag2)
				{
					try
					{
						Directory.SetLastWriteTime(path, dateTime2);
						flag2 = true;
					}
					catch (IOException ex3)
					{
						string text5 = "Unable to update folder " + path + ".\n(Exception: " + ex3.GetType().FullName + ")\n\nThe most likely reason is it is open in Explorer.\n\nTry Again?\n(Don't forget to close the folder first...)";
						DialogResult dialogResult4 = MessageBox.Show(text5, "Problem Updating", MessageBoxButtons.YesNo, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
						if (dialogResult4 == DialogResult.Yes)
						{
							continue;
						}
						throw;
					}
					break;
				}
				arrItemUpdates.Add(new ItemUpdate(path, lastWriteTime, isFile: false, isModifiedDateTime: true, arrHBItem.IsReadOnly));
				tspgbShared.PerformStep();
			}
			catch (IOException ex4)
			{
				string text6 = "Unable to update folder " + path + ".\n(Exception: " + ex4.GetType().FullName + ")\n\nThe most likely reason is it is open in Explorer.\n\nDo you wish to attempt to rollback changes?\n(Or \"Cancel\" and resave manually)";
				DialogResult dialogResult5 = MessageBox.Show(text6, "Problem Updating", MessageBoxButtons.OKCancel, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
				if (dialogResult5 == DialogResult.OK)
				{
					RollbackItems();
				}
				tspgbShared.Visible = false;
				tspgbShared.Enabled = false;
				return;
			}
			if (arrHBItem.HBType != myHBType.SPLIT_EBOOT)
			{
				continue;
			}
			path = arrHBItem.Path;
			path = path.Substring(0, path.Length - 1);
			lastWriteTime = Directory.GetLastWriteTime(path);
			DateTime lastWriteTime2 = dateTime2.AddMonths(-1);
			try
			{
				bool flag3 = false;
				while (!flag3)
				{
					try
					{
						Directory.SetLastWriteTime(path, lastWriteTime2);
						flag3 = true;
					}
					catch (IOException ex5)
					{
						string text7 = "Unable to update folder " + path + ".\n(Exception: " + ex5.GetType().FullName + ")\n\nThe most likely reason is it is open in Explorer.\n\nTry Again?\n(Don't forget to close the folder first...)";
						DialogResult dialogResult6 = MessageBox.Show(text7, "Problem Updating", MessageBoxButtons.YesNo, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
						if (dialogResult6 == DialogResult.Yes)
						{
							continue;
						}
						throw;
					}
					break;
				}
				arrItemUpdates.Add(new ItemUpdate(path, lastWriteTime, isFile: false, isModifiedDateTime: true, arrHBItem.IsReadOnly));
			}
			catch (IOException ex6)
			{
				string text8 = "Unable to update folder " + path + ".\n(Exception: " + ex6.GetType().FullName + ")\n\nThe most likely reason is it is open in Explorer.\n\nDo you wish to attempt to rollback changes?\n(Or \"Cancel\" and resave manually)";
				DialogResult dialogResult7 = MessageBox.Show(text8, "Problem Updating", MessageBoxButtons.OKCancel, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
				if (dialogResult7 == DialogResult.OK)
				{
					RollbackItems();
				}
				tspgbShared.Visible = false;
				tspgbShared.Enabled = false;
				return;
			}
		}
		DropIsoCache();
		_dirty = false;
		tspgbShared.Visible = false;
		tspgbShared.Enabled = false;
	}

	private bool SetFilenameFromTitle(int gridIndex)
	{
		int num = -1;
		ListViewItem listViewItem = lvISO.Items[gridIndex];
		num = GetIndexOfHBItemFromArray(listViewItem.SubItems[5].Text, listViewItem.SubItems[4].Text, listViewItem.SubItems[1].Text);
		if (num < 0)
		{
			return false;
		}
		if (arrHBItems[num].Title == "{not found}")
		{
			return false;
		}
		string name = arrHBItems[num].Name;
		string fullName = arrHBItems[num].Category.FullName;
		string title = arrHBItems[num].Title;
		title = myUtils.MakeFilenameLegal(title);
		if (title.Replace("_", "").Length == 0)
		{
			string text = "The title \"" + arrHBItems[num].Title + "\"\nappears to have no legal characters.\n\nUnable to continue with proposed filename \"" + title + "\".";
			MessageBox.Show(text, "Illegal Characters", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		int num2 = ((!(arrHBItems[num].Category.DisplayName == "{Uncategorised}")) ? (fullName.Length + 1) : 0);
		num2 += title.Length;
		if (arrHBItems[num].Location.ToUpperInvariant() == "ISO")
		{
			num2 += 4;
		}
		if (arrHBItems[num].HBType == myHBType.SPLIT_EBOOT)
		{
			num2++;
		}
		if (num2 > myIniFile.WarningLength)
		{
			if (!skipBatchRenameWarnings)
			{
				string sText = "The chosen filename \"" + title + "\"\nbreaks the warning length rule...\n\nWould you prefer to use a reduced filename?";
				Form_ApprovalRequired form_ApprovalRequired = new Form_ApprovalRequired();
				form_ApprovalRequired.SetText(sText, bAddAreYouSureMsg: false);
				skipWarningsTemp = false;
				DialogResult dialogResult = form_ApprovalRequired.ShowDialog(this);
				skipBatchRenameWarnings = skipWarningsTemp;
				BatchRenameWillReduce = dialogResult == DialogResult.Yes;
			}
			if (BatchRenameWillReduce)
			{
				int num3 = myIniFile.WarningLength;
				if (arrHBItems[num].Category.DisplayName != "{Uncategorised}")
				{
					num3 = myIniFile.WarningLength - fullName.Length - 1;
				}
				if (!(arrHBItems[num].Location.ToUpperInvariant() == "ISO"))
				{
					title = ((arrHBItems[num].HBType != myHBType.SPLIT_EBOOT) ? (title.Substring(0, num3 - 5) + "[...]") : (title.Substring(0, num3 - 6) + "[...]%"));
				}
				else
				{
					string text2 = ".iso";
					if (arrHBItems[num].HBType == myHBType.CSO)
					{
						text2 = ".cso";
					}
					title = title.Substring(0, num3 - 9) + "[...]" + text2;
				}
			}
			else if (arrHBItems[num].Location.ToUpperInvariant() == "ISO")
			{
				string text3 = ".iso";
				if (arrHBItems[num].HBType == myHBType.CSO)
				{
					text3 = ".cso";
				}
				title += text3;
			}
			else if (arrHBItems[num].HBType == myHBType.SPLIT_EBOOT)
			{
				title += "%";
			}
		}
		else if (arrHBItems[num].Location.ToUpperInvariant() == "ISO")
		{
			string text4 = ".iso";
			if (arrHBItems[num].HBType == myHBType.CSO)
			{
				text4 = ".cso";
			}
			title += text4;
		}
		else if (arrHBItems[num].HBType == myHBType.SPLIT_EBOOT)
		{
			title += "%";
		}
		if (title == "")
		{
			return false;
		}
		if (title == name)
		{
			return false;
		}
		string text5 = "";
		string sourceDirName = "";
		string text6 = "";
		string text7 = "";
		string text8;
		if ((text8 = arrHBItems[num].Location.ToUpperInvariant()) != null && text8 == "ISO")
		{
			text5 = Path.Combine(arrHBItems[num].Path, name);
			text6 = Path.Combine(arrHBItems[num].Path, title);
		}
		else
		{
			text5 = arrHBItems[num].Path;
			int length = arrHBItems[num].Name.Length;
			int length2 = arrHBItems[num].Path.Length;
			text6 = arrHBItems[num].Path.Substring(0, length2 - length);
			text6 += title;
			if (arrHBItems[num].HBType == myHBType.SPLIT_EBOOT)
			{
				sourceDirName = text5.Substring(0, text5.Length - 1);
				text7 = text6.Substring(0, text6.Length - 1);
			}
		}
		string text9;
		if ((text9 = arrHBItems[num].Location.ToUpperInvariant()) != null && text9 == "ISO")
		{
			if (File.Exists(text6))
			{
				string text10 = "Unable to rename \"" + name + "\"\nto \"" + title + "\" as that name is in use.";
				MessageBox.Show(text10, "Problem Changing Filename", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			File.Move(text5, text6);
		}
		else
		{
			if (Directory.Exists(text6))
			{
				string text11 = "Unable to rename \"" + name + "\"\nto \"" + title + "\" as that name is in use.";
				MessageBox.Show(text11, "Problem Changing Filename", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			if (arrHBItems[num].HBType == myHBType.SPLIT_EBOOT && Directory.Exists(text7))
			{
				string text12 = "Unable to rename \"" + name + "\"\nto \"" + title + "\" as that name is in use.";
				MessageBox.Show(text12, "Problem Changing Filename", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			Directory.Move(text5, text6);
			if (arrHBItems[num].HBType == myHBType.SPLIT_EBOOT)
			{
				Directory.Move(sourceDirName, text7);
			}
		}
		return true;
	}

	private void SetGridHeaders()
	{
		lvISO.Columns[0].Text = "Title";
		lvISO.Columns[1].Text = "Filename";
		lvISO.Columns[2].Text = "Size";
		lvISO.Columns[3].Text = "(Relevant) Date";
		lvISO.Columns[4].Text = "Category";
		lvISO.Columns[5].Text = "Source";
		lvISO.Columns[6].Text = "Length";
		lvISO.Columns[7].Text = "!";
		if (currentSortColumn > -1 && currentSortColumn < lvISO.Columns.Count)
		{
			if (currentSortOrder == mySortOrder.Ascending)
			{
				lvISO.Columns[currentSortColumn].Text += " [>]";
			}
			else
			{
				lvISO.Columns[currentSortColumn].Text += " [<]";
			}
		}
	}

	private void SetReadOnlyStatus(string sFilePath, bool bStatus)
	{
		FileInfo fileInfo = new FileInfo(sFilePath);
		fileInfo.IsReadOnly = bStatus;
	}

	private void ShowPopupInfo(int gridIndex)
	{
		int num = -1;
		ListViewItem listViewItem = lvISO.Items[gridIndex];
		num = GetIndexOfHBItemFromArray(listViewItem.SubItems[5].Text, listViewItem.SubItems[4].Text, listViewItem.SubItems[1].Text);
		if (num >= 0)
		{
			Form_PopupInfo form_PopupInfo = new Form_PopupInfo();
			form_PopupInfo.StartPosition = FormStartPosition.CenterParent;
			HBItem hBItem = arrHBItems[num];
			string[] array = new string[2];
			form_PopupInfo.Text = "File Information for " + hBItem.Name;
			if (hBItem.HBInfo.hbiIcon0 != null)
			{
				form_PopupInfo.pbxIcon0.Image = hBItem.HBInfo.hbiIcon0;
			}
			LoadPic1(hBItem);
			if (hBItem.HBInfo.hbiPic1 != null)
			{
				form_PopupInfo.BackgroundImage = hBItem.HBInfo.hbiPic1;
			}
			form_PopupInfo.lvFileInfo.Items.Clear();
			array[0] = "FileName";
			array[1] = hBItem.Name;
			form_PopupInfo.lvFileInfo.Items.Add(new ListViewItem(array));
			array[0] = "FileType";
			array[1] = hBItem.HBType.ToString();
			form_PopupInfo.lvFileInfo.Items.Add(new ListViewItem(array));
			array[0] = "FileSize";
			array[1] = hBItem.FileSizeMb + " mb";
			form_PopupInfo.lvFileInfo.Items.Add(new ListViewItem(array));
			array[0] = "Location";
			array[1] = hBItem.Location + " folder";
			form_PopupInfo.lvFileInfo.Items.Add(new ListViewItem(array));
			array[0] = "Category";
			array[1] = hBItem.Category.DisplayName;
			form_PopupInfo.lvFileInfo.Items.Add(new ListViewItem(array));
			form_PopupInfo.lvHBInfo.Items.Clear();
			array[0] = "TITLE";
			array[1] = hBItem.HBInfo.hbiParamSfo.psTitle;
			form_PopupInfo.lvHBInfo.Items.Add(new ListViewItem(array));
			array[0] = "DISC_ID";
			array[1] = ((hBItem.HBInfo.hbiParamSfo.psDiscId == "UCJS10041") ? "n/a" : hBItem.HBInfo.hbiParamSfo.psDiscId);
			form_PopupInfo.lvHBInfo.Items.Add(new ListViewItem(array));
			array[0] = "PSP_SYSTEM_VER";
			array[1] = hBItem.HBInfo.hbiParamSfo.psSystemVer;
			form_PopupInfo.lvHBInfo.Items.Add(new ListViewItem(array));
			array[0] = "CATEGORY";
			array[1] = hBItem.HBInfo.hbiParamSfo.psCategory;
			form_PopupInfo.lvHBInfo.Items.Add(new ListViewItem(array));
			array[0] = "PARENTAL_LEVEL";
			array[1] = ((hBItem.HBInfo.hbiParamSfo.psParentalLevel == -1) ? "{not found}" : hBItem.HBInfo.hbiParamSfo.psParentalLevel.ToString());
			form_PopupInfo.lvHBInfo.Items.Add(new ListViewItem(array));
			form_PopupInfo.ShowDialog(this);
		}
	}

	private void SortItemArray()
	{
		switch (currentSortColumn)
		{
		case 0:
			SortItemArrayByTitle(currentSortOrder);
			break;
		case 1:
			SortItemArrayByFilename(currentSortOrder);
			break;
		case 2:
			SortItemArrayByFileSize(currentSortOrder);
			break;
		case 3:
			SortItemArrayByRelevantDate(currentSortOrder);
			break;
		case 4:
			SortItemArrayByCategory(currentSortOrder);
			break;
		case 5:
			SortItemArrayBySource(currentSortOrder);
			break;
		case 6:
			SortItemArrayByLength(currentSortOrder);
			break;
		case 7:
			SortItemArrayByWarning(currentSortOrder);
			break;
		}
	}

	private void SortItemsInCurrentCategory<T>(Converter<HBItem, T> getKey, mySortOrder mso) where T : IComparable<T>
	{
		string text = cboCategories.Text;
		bool flag = text == "{All Items}";
		List<int> list = new List<int>();
		List<HBItem> list2 = new List<HBItem>();
		for (int i = 0; i < arrHBItems.Count; i++)
		{
			if (flag || text == arrHBItems[i].Category.DisplayName)
			{
				list.Add(i);
				list2.Add(arrHBItems[i]);
			}
		}
		myUtils.SortByKey(list2, getKey, mso == mySortOrder.Ascending);
		for (int j = 0; j < list.Count; j++)
		{
			arrHBItems[list[j]] = list2[j];
		}
		_dirty = true;
		InvalidateItemLookup();
	}

	private int GetFullNameLength(HBItem hbi)
	{
		int num = ((!(hbi.Category.DisplayName == "{Uncategorised}")) ? (hbi.Category.FullName.Length + 1) : 0);
		return num + hbi.Name.Length;
	}

	private void SortItemArrayByCategory(mySortOrder mso)
	{
		SortItemsInCurrentCategory((HBItem hbi) => hbi.Category.DisplayName.ToUpperInvariant(), mso);
	}

	private void SortItemArrayByFilename(mySortOrder mso)
	{
		SortItemsInCurrentCategory((HBItem hbi) => hbi.Name.ToUpperInvariant(), mso);
	}

	private void SortItemArrayByFileSize(mySortOrder mso)
	{
		SortItemsInCurrentCategory((HBItem hbi) => hbi.FileSizeMb, mso);
	}

	private void SortItemArrayByLength(mySortOrder mso)
	{
		SortItemsInCurrentCategory((HBItem hbi) => GetFullNameLength(hbi), mso);
	}

	private void SortItemArrayByRelevantDate(mySortOrder mso)
	{
		SortItemsInCurrentCategory((HBItem hbi) => hbi.Date, mso);
	}

	private void SortItemArrayBySource(mySortOrder mso)
	{
		SortItemsInCurrentCategory((HBItem hbi) => hbi.Location.ToUpperInvariant(), mso);
	}

	private void SortItemArrayByTitle(mySortOrder mso)
	{
		SortItemsInCurrentCategory((HBItem hbi) => hbi.Title.ToUpperInvariant(), mso);
	}

	private void SortItemArrayByWarning(mySortOrder mso)
	{
		SortItemsInCurrentCategory((HBItem hbi) => (GetFullNameLength(hbi) > myIniFile.WarningLength) ? 1 : 0, mso);
	}

	private bool SwapCisoExtension(string sIn, out string sOut)
	{
		sOut = "";
		if (sIn.Length < 5)
		{
			return false;
		}
		int num = sIn.LastIndexOf(".");
		if (num < 0)
		{
			return false;
		}
		string text = sIn.Substring(num).ToLowerInvariant();
		if (!(text == ".iso") && !(text == ".cso"))
		{
			return false;
		}
		if (text == ".iso")
		{
			sOut = sIn.Substring(0, num) + ".cso";
		}
		else
		{
			sOut = sIn.Substring(0, num) + ".iso";
		}
		return true;
	}

	private bool UpdateParamSfo_Title(MemoryStream streamParamSfo, string sNewTitle)
	{
return SfoHelper.UpdateTitle(streamParamSfo, sNewTitle);
	}

	private void UpdateRelevantDate(string sUniqueID)
	{
		foreach (HBItem arrHBItem in arrHBItems)
		{
			if (arrHBItem.UniqueID == sUniqueID)
			{
				arrHBItem.Date = arrHBItem.Date.AddMonths(-1);
				break;
			}
		}
	}

	private bool UpdateTitleInfoIso2(string sLoc, string sNewTitle)
	{
		iso iso2 = new iso(sLoc);
		if (!iso2.GetParamSfo(out MemoryStream msParamSfo) || msParamSfo == null)
		{
			return false;
		}
		using (msParamSfo)
		{
			if (!UpdateParamSfo_Title(msParamSfo, sNewTitle))
			{
				return false;
			}
			return iso2.UpdateParamSfo(msParamSfo);
		}
	}

	private bool UpdateTitleInfoPbp(string sLoc, string sNewTitle)
	{
		try
		{
			using FileStream fileStream = new FileStream(sLoc, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
			byte[] array = new byte[40];
			if (!ReadExact(fileStream, array, 0, 40))
			{
				return false;
			}
			int sfoStart = BitConverter.ToInt32(array, 8);
			int sfoEnd = BitConverter.ToInt32(array, 12);
			if (sfoStart < 40 || sfoEnd <= sfoStart || sfoEnd > fileStream.Length)
			{
				return false;
			}
			int length = sfoEnd - sfoStart;
			byte[] buffer = new byte[length];
			fileStream.Seek(sfoStart, SeekOrigin.Begin);
			if (!ReadExact(fileStream, buffer, 0, length))
			{
				return false;
			}
			using MemoryStream streamParamSfo = new MemoryStream(buffer, 0, buffer.Length, writable: true, publiclyVisible: true);
			if (!UpdateParamSfo_Title(streamParamSfo, sNewTitle))
			{
				return false;
			}
			byte[] updated = streamParamSfo.ToArray();
			if (updated.Length != length)
			{
				return false;
			}
			fileStream.Seek(sfoStart, SeekOrigin.Begin);
			fileStream.Write(updated, 0, updated.Length);
			fileStream.Flush();
			return true;
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException)
		{
			return false;
		}
	}

	private bool ValidateCompressedFiles()
	{
		bool flag = false;
		if (arrHBItems == null)
		{
			return false;
		}
		if (arrHBItems.Count <= 0)
		{
			return false;
		}
		List<HBItem> list = new List<HBItem>();
		List<HBItem> list2 = new List<HBItem>();
		foreach (HBItem arrHBItem in arrHBItems)
		{
			if (arrHBItem.HBType == myHBType.ISO && arrHBItem.HBInfo.hbiCisoMagicFound)
			{
				list.Add(arrHBItem);
			}
			else if (arrHBItem.HBType == myHBType.CSO && !arrHBItem.HBInfo.hbiCisoMagicFound)
			{
				list2.Add(arrHBItem);
			}
		}
		if (list.Count + list2.Count > 0)
		{
			string text = "The following items were detected:";
			if (list.Count > 0)
			{
				text += "\n\nISO - With 'magic' Indicator:";
				for (int i = 0; i < Math.Min(list.Count, 4); i++)
				{
					text = text + "\n -  " + list[i].Name;
				}
				if (list.Count > 4)
				{
					object obj = text;
					text = string.Concat(obj, "\n    (others found - total ", list.Count, " items)");
				}
			}
			if (list2.Count > 0)
			{
				text += "\n\nCSO - Without 'magic' Indicator:";
				for (int j = 0; j < Math.Min(list2.Count, 4); j++)
				{
					text = text + "\n -  " + list2[j].Name;
				}
				if (list2.Count > 4)
				{
					object obj2 = text;
					text = string.Concat(obj2, "\n    (others found - total ", list2.Count, " items)");
				}
			}
			text += "\n\nDo you wish to try to adjust the file extension for these items?";
			text += "\n(note - if adjusted filename already exists item will be skipped)";
			DialogResult dialogResult = MessageBox.Show(text, "Mislabelled Files Found", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
			if (dialogResult == DialogResult.Yes)
			{
				foreach (HBItem item in list)
				{
					if (SwapCisoExtension(item.Name, out var sOut))
					{
						flag |= myUtils.RenameIndividualFile(item.Path, item.Name, sOut);
					}
				}
				foreach (HBItem item2 in list2)
				{
					if (SwapCisoExtension(item2.Name, out var sOut2))
					{
						flag |= myUtils.RenameIndividualFile(item2.Path, item2.Name, sOut2);
					}
				}
			}
		}
		else
		{
			MessageBox.Show("No Invalid Items Found.", "No Items Found", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
		}
		return flag;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			DisposeItemImages();
			DisposeScanThumbs();
			ImageUtil.DisposeImages(imgLThumbnail);
			if (components != null)
			{
				components.Dispose();
			}
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pspHBSortTool.Form_Main));
		this.panel1 = new System.Windows.Forms.Panel();
		this.btnRescan = new System.Windows.Forms.Button();
		this.btnReload = new System.Windows.Forms.Button();
		this.cboDrive = new System.Windows.Forms.ComboBox();
		this.label1 = new System.Windows.Forms.Label();
		this.statusStrip1 = new System.Windows.Forms.StatusStrip();
		this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
		this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
		this.tspgbShared = new System.Windows.Forms.ToolStripProgressBar();
		this.menuStrip1 = new System.Windows.Forms.MenuStrip();
		this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuFileExit = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSettings = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSettingsAdjustWarningLevel = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSettingsEbootSize = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSettingsEbootSizeShowWholeFolder = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSettingsEbootSizeShowEbootOnly = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuSettingsClearSkipWarningsFlags = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuSettingsSaveSettingsToIniFile = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuTools = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuToolsCleanUpCategoryFolders = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuToolsCleanUpReadOnlyItems = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuToolsValidateCompressedItems = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuToolsOptions = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuHelp = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuHelpAbout = new System.Windows.Forms.ToolStripMenuItem();
		this.lvISO = new System.Windows.Forms.ListView();
		this.chTitle = new System.Windows.Forms.ColumnHeader();
		this.chFilename = new System.Windows.Forms.ColumnHeader();
		this.chSize = new System.Windows.Forms.ColumnHeader();
		this.chDate = new System.Windows.Forms.ColumnHeader();
		this.chCategory = new System.Windows.Forms.ColumnHeader();
		this.chLocation = new System.Windows.Forms.ColumnHeader();
		this.chLen = new System.Windows.Forms.ColumnHeader();
		this.chLenW = new System.Windows.Forms.ColumnHeader();
		this.imgLThumbnail = new System.Windows.Forms.ImageList(this.components);
		this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.cmnuChangeCategory = new System.Windows.Forms.ToolStripMenuItem();
		this.cmnuShowFileInfo = new System.Windows.Forms.ToolStripMenuItem();
		this.cmnuDeleteThisItem = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
		this.cmnuEditFileName = new System.Windows.Forms.ToolStripMenuItem();
		this.cmnuReduceFilenameToWarningLength = new System.Windows.Forms.ToolStripMenuItem();
		this.cmnuSetFilenameFromTitle = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
		this.cmnuHexEditTitle = new System.Windows.Forms.ToolStripMenuItem();
		this.panel2 = new System.Windows.Forms.Panel();
		this.btnUp = new System.Windows.Forms.Button();
		this.btnDown = new System.Windows.Forms.Button();
		this.cboCategories = new System.Windows.Forms.ComboBox();
		this.label2 = new System.Windows.Forms.Label();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSortCat = new System.Windows.Forms.Button();
		this.panel3 = new System.Windows.Forms.Panel();
		this.cboSortMethod = new System.Windows.Forms.ComboBox();
		this.label3 = new System.Windows.Forms.Label();
		this.btnSaveDataTool = new System.Windows.Forms.Button();
		this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.cmnuBatchChangeCategory = new System.Windows.Forms.ToolStripMenuItem();
		this.cmnuBatchDeleteItems = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
		this.cmnuBatchReduceFilename = new System.Windows.Forms.ToolStripMenuItem();
		this.cmnuBatchSetFilenameFromTitle = new System.Windows.Forms.ToolStripMenuItem();
		this.tmrLVScroll = new System.Windows.Forms.Timer(this.components);
		this.panel1.SuspendLayout();
		this.statusStrip1.SuspendLayout();
		this.menuStrip1.SuspendLayout();
		this.contextMenuStrip1.SuspendLayout();
		this.panel2.SuspendLayout();
		this.panel3.SuspendLayout();
		this.contextMenuStrip2.SuspendLayout();
		base.SuspendLayout();
		this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.panel1.Controls.Add(this.btnRescan);
		this.panel1.Controls.Add(this.btnReload);
		this.panel1.Controls.Add(this.cboDrive);
		this.panel1.Controls.Add(this.label1);
		this.panel1.Location = new System.Drawing.Point(12, 34);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(282, 35);
		this.panel1.TabIndex = 1;
		this.btnRescan.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnRescan.Location = new System.Drawing.Point(210, 4);
		this.btnRescan.Name = "btnRescan";
		this.btnRescan.Size = new System.Drawing.Size(65, 23);
		this.btnRescan.TabIndex = 3;
		this.btnRescan.Text = "Rescan";
		this.btnRescan.UseVisualStyleBackColor = true;
		this.btnRescan.Click += new System.EventHandler(this.btnRescan_Click);
		this.btnReload.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnReload.Location = new System.Drawing.Point(139, 4);
		this.btnReload.Name = "btnReload";
		this.btnReload.Size = new System.Drawing.Size(65, 23);
		this.btnReload.TabIndex = 2;
		this.btnReload.Text = "Reload";
		this.btnReload.UseVisualStyleBackColor = true;
		this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
		this.cboDrive.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboDrive.FormattingEnabled = true;
		this.cboDrive.Location = new System.Drawing.Point(68, 5);
		this.cboDrive.Name = "cboDrive";
		this.cboDrive.Size = new System.Drawing.Size(65, 21);
		this.cboDrive.TabIndex = 1;
		this.cboDrive.SelectedIndexChanged += new System.EventHandler(this.cboDrive_SelectedIndexChanged);
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(3, 9);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(59, 13);
		this.label1.TabIndex = 0;
		this.label1.Text = "PSP Drive:";
		this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.toolStripStatusLabel1, this.toolStripStatusLabel2, this.tspgbShared });
		this.statusStrip1.Location = new System.Drawing.Point(0, 398);
		this.statusStrip1.Name = "statusStrip1";
		this.statusStrip1.Size = new System.Drawing.Size(1028, 22);
		this.statusStrip1.TabIndex = 8;
		this.statusStrip1.Text = "statusStrip1";
		this.toolStripStatusLabel1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
		this.toolStripStatusLabel1.Size = new System.Drawing.Size(46, 17);
		this.toolStripStatusLabel1.Text = "Loaded";
		this.toolStripStatusLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
		this.toolStripStatusLabel2.Size = new System.Drawing.Size(967, 17);
		this.toolStripStatusLabel2.Spring = true;
		this.tspgbShared.Enabled = false;
		this.tspgbShared.Maximum = 20;
		this.tspgbShared.Name = "tspgbShared";
		this.tspgbShared.Size = new System.Drawing.Size(200, 16);
		this.tspgbShared.Step = 1;
		this.tspgbShared.Visible = false;
		this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.mnuFile, this.mnuSettings, this.mnuTools, this.mnuHelp });
		this.menuStrip1.Location = new System.Drawing.Point(0, 0);
		this.menuStrip1.Name = "menuStrip1";
		this.menuStrip1.Size = new System.Drawing.Size(1028, 24);
		this.menuStrip1.TabIndex = 0;
		this.menuStrip1.Text = "menuStrip1";
		this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.toolStripSeparator5, this.mnuFileExit });
		this.mnuFile.Name = "mnuFile";
		this.mnuFile.Size = new System.Drawing.Size(37, 20);
		this.mnuFile.Text = "&File";
		this.toolStripSeparator5.Name = "toolStripSeparator5";
		this.toolStripSeparator5.Size = new System.Drawing.Size(89, 6);
		this.mnuFileExit.Name = "mnuFileExit";
		this.mnuFileExit.Size = new System.Drawing.Size(92, 22);
		this.mnuFileExit.Text = "E&xit";
		this.mnuFileExit.Click += new System.EventHandler(this.mnuFileExit_Click);
		this.mnuSettings.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[6] { this.mnuSettingsAdjustWarningLevel, this.mnuSettingsEbootSize, this.toolStripSeparator7, this.mnuSettingsClearSkipWarningsFlags, this.toolStripSeparator2, this.mnuSettingsSaveSettingsToIniFile });
		this.mnuSettings.Name = "mnuSettings";
		this.mnuSettings.Size = new System.Drawing.Size(61, 20);
		this.mnuSettings.Text = "&Settings";
		this.mnuSettingsAdjustWarningLevel.Name = "mnuSettingsAdjustWarningLevel";
		this.mnuSettingsAdjustWarningLevel.Size = new System.Drawing.Size(215, 22);
		this.mnuSettingsAdjustWarningLevel.Text = "Adjust &Warning Level";
		this.mnuSettingsAdjustWarningLevel.Click += new System.EventHandler(this.mnuSettingsAdjustWarningLevel_Click);
		this.mnuSettingsEbootSize.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.mnuSettingsEbootSizeShowWholeFolder, this.mnuSettingsEbootSizeShowEbootOnly });
		this.mnuSettingsEbootSize.Name = "mnuSettingsEbootSize";
		this.mnuSettingsEbootSize.Size = new System.Drawing.Size(215, 22);
		this.mnuSettingsEbootSize.Text = "&Eboot Size";
		this.mnuSettingsEbootSizeShowWholeFolder.Checked = true;
		this.mnuSettingsEbootSizeShowWholeFolder.CheckState = System.Windows.Forms.CheckState.Checked;
		this.mnuSettingsEbootSizeShowWholeFolder.Name = "mnuSettingsEbootSizeShowWholeFolder";
		this.mnuSettingsEbootSizeShowWholeFolder.Size = new System.Drawing.Size(176, 22);
		this.mnuSettingsEbootSizeShowWholeFolder.Text = "Show Whole &Folder";
		this.mnuSettingsEbootSizeShowWholeFolder.Click += new System.EventHandler(this.mnuSettingsEbootSizeShowWholeFolder_Click);
		this.mnuSettingsEbootSizeShowEbootOnly.Name = "mnuSettingsEbootSizeShowEbootOnly";
		this.mnuSettingsEbootSizeShowEbootOnly.Size = new System.Drawing.Size(176, 22);
		this.mnuSettingsEbootSizeShowEbootOnly.Text = "Show &Eboot Only";
		this.mnuSettingsEbootSizeShowEbootOnly.Click += new System.EventHandler(this.mnuSettingsEbootSizeShowEbootOnly_Click);
		this.toolStripSeparator7.Name = "toolStripSeparator7";
		this.toolStripSeparator7.Size = new System.Drawing.Size(212, 6);
		this.mnuSettingsClearSkipWarningsFlags.Name = "mnuSettingsClearSkipWarningsFlags";
		this.mnuSettingsClearSkipWarningsFlags.Size = new System.Drawing.Size(215, 22);
		this.mnuSettingsClearSkipWarningsFlags.Text = "&Clear 'Skip Warnings' Flags";
		this.mnuSettingsClearSkipWarningsFlags.Click += new System.EventHandler(this.mnuSettingsClearSkipWarningsFlags_Click);
		this.toolStripSeparator2.Name = "toolStripSeparator2";
		this.toolStripSeparator2.Size = new System.Drawing.Size(212, 6);
		this.mnuSettingsSaveSettingsToIniFile.Name = "mnuSettingsSaveSettingsToIniFile";
		this.mnuSettingsSaveSettingsToIniFile.Size = new System.Drawing.Size(215, 22);
		this.mnuSettingsSaveSettingsToIniFile.Text = "&Save Settings To Ini File";
		this.mnuSettingsSaveSettingsToIniFile.Click += new System.EventHandler(this.mnuSettingsSaveSettingsToIniFile_Click);
		this.mnuTools.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[6] { this.mnuToolsCleanUpCategoryFolders, this.mnuToolsCleanUpReadOnlyItems, this.toolStripSeparator8, this.mnuToolsValidateCompressedItems, this.toolStripMenuItem1, this.mnuToolsOptions });
		this.mnuTools.Name = "mnuTools";
		this.mnuTools.Size = new System.Drawing.Size(48, 20);
		this.mnuTools.Text = "&Tools";
		this.mnuToolsCleanUpCategoryFolders.Name = "mnuToolsCleanUpCategoryFolders";
		this.mnuToolsCleanUpCategoryFolders.Size = new System.Drawing.Size(217, 22);
		this.mnuToolsCleanUpCategoryFolders.Text = "Clean Up &Category Folders";
		this.mnuToolsCleanUpCategoryFolders.Click += new System.EventHandler(this.mnuToolsCleanUpCategoryFolders_Click);
		this.mnuToolsCleanUpReadOnlyItems.Name = "mnuToolsCleanUpReadOnlyItems";
		this.mnuToolsCleanUpReadOnlyItems.Size = new System.Drawing.Size(217, 22);
		this.mnuToolsCleanUpReadOnlyItems.Text = "Clean Up &ReadOnly Items";
		this.mnuToolsCleanUpReadOnlyItems.Click += new System.EventHandler(this.mnuToolsCleanUpReadOnlyItems_Click);
		this.toolStripSeparator8.Name = "toolStripSeparator8";
		this.toolStripSeparator8.Size = new System.Drawing.Size(214, 6);
		this.mnuToolsValidateCompressedItems.Name = "mnuToolsValidateCompressedItems";
		this.mnuToolsValidateCompressedItems.Size = new System.Drawing.Size(217, 22);
		this.mnuToolsValidateCompressedItems.Text = "&Validate Compressed Items";
		this.mnuToolsValidateCompressedItems.Click += new System.EventHandler(this.mnuToolsValidateCompressedItems_Click);
		this.toolStripMenuItem1.Name = "toolStripMenuItem1";
		this.toolStripMenuItem1.Size = new System.Drawing.Size(214, 6);
		this.mnuToolsOptions.Name = "mnuToolsOptions";
		this.mnuToolsOptions.Size = new System.Drawing.Size(217, 22);
		this.mnuToolsOptions.Text = "&Options";
		this.mnuToolsOptions.Click += new System.EventHandler(this.mnuToolsOptions_Click);
		this.mnuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.toolStripSeparator1, this.mnuHelpAbout });
		this.mnuHelp.Name = "mnuHelp";
		this.mnuHelp.Size = new System.Drawing.Size(44, 20);
		this.mnuHelp.Text = "&Help";
		this.toolStripSeparator1.Name = "toolStripSeparator1";
		this.toolStripSeparator1.Size = new System.Drawing.Size(104, 6);
		this.mnuHelpAbout.Name = "mnuHelpAbout";
		this.mnuHelpAbout.Size = new System.Drawing.Size(107, 22);
		this.mnuHelpAbout.Text = "&About";
		this.mnuHelpAbout.Click += new System.EventHandler(this.mnuHelpAbout_Click);
		this.lvISO.AllowDrop = true;
		this.lvISO.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lvISO.AutoArrange = false;
		this.lvISO.Columns.AddRange(new System.Windows.Forms.ColumnHeader[8] { this.chTitle, this.chFilename, this.chSize, this.chDate, this.chCategory, this.chLocation, this.chLen, this.chLenW });
		this.lvISO.FullRowSelect = true;
		this.lvISO.GridLines = true;
		this.lvISO.Location = new System.Drawing.Point(12, 116);
		this.lvISO.Name = "lvISO";
		this.lvISO.Size = new System.Drawing.Size(996, 275);
		this.lvISO.SmallImageList = this.imgLThumbnail;
		this.lvISO.TabIndex = 7;
		this.lvISO.UseCompatibleStateImageBehavior = false;
		this.lvISO.View = System.Windows.Forms.View.Details;
		this.lvISO.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lvISO_MouseDoubleClick);
		this.lvISO.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lvISO_MouseClick);
		this.lvISO.SelectedIndexChanged += new System.EventHandler(this.lvISO_SelectedIndexChanged);
		this.lvISO.DragDrop += new System.Windows.Forms.DragEventHandler(this.lvISO_DragDrop);
		this.lvISO.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.lvISO_ColumnClick);
		this.lvISO.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.lvISO_ItemSelectionChanged);
		this.lvISO.DragEnter += new System.Windows.Forms.DragEventHandler(this.lvISO_DragEnter);
		this.lvISO.KeyUp += new System.Windows.Forms.KeyEventHandler(this.lvISO_KeyUp);
		this.lvISO.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lvISO_KeyDown);
		this.lvISO.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.lvISO_ItemDrag);
		this.lvISO.DragOver += new System.Windows.Forms.DragEventHandler(this.lvISO_DragOver);
		this.chTitle.Text = "Title";
		this.chTitle.Width = 255;
		this.chFilename.Tag = "tagFilename";
		this.chFilename.Text = "Filename";
		this.chFilename.Width = 275;
		this.chSize.Text = "Size";
		this.chDate.Text = "(Relevant) Date";
		this.chDate.Width = 125;
		this.chCategory.Text = "Category";
		this.chCategory.Width = 95;
		this.chLocation.Text = "Source";
		this.chLocation.Width = 65;
		this.chLen.Text = "Length";
		this.chLen.Width = 65;
		this.chLenW.Text = ">";
		this.chLenW.Width = 30;
		this.imgLThumbnail.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imgLThumbnail.ImageStream");
		this.imgLThumbnail.TransparentColor = System.Drawing.Color.Transparent;
		this.imgLThumbnail.Images.SetKeyName(0, "missing_icon_01.png");
		this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[9] { this.cmnuChangeCategory, this.cmnuShowFileInfo, this.cmnuDeleteThisItem, this.toolStripSeparator4, this.cmnuEditFileName, this.cmnuReduceFilenameToWarningLength, this.cmnuSetFilenameFromTitle, this.toolStripSeparator3, this.cmnuHexEditTitle });
		this.contextMenuStrip1.Name = "contextMenuStrip1";
		this.contextMenuStrip1.ShowImageMargin = false;
		this.contextMenuStrip1.Size = new System.Drawing.Size(183, 170);
		this.cmnuChangeCategory.Name = "cmnuChangeCategory";
		this.cmnuChangeCategory.Size = new System.Drawing.Size(182, 22);
		this.cmnuChangeCategory.Text = "Change Category...";
		this.cmnuChangeCategory.Click += new System.EventHandler(this.cmnuChangeCategory_Click);
		this.cmnuShowFileInfo.Name = "cmnuShowFileInfo";
		this.cmnuShowFileInfo.Size = new System.Drawing.Size(182, 22);
		this.cmnuShowFileInfo.Text = "Show File Info...";
		this.cmnuShowFileInfo.Click += new System.EventHandler(this.cmnuShowFileInfo_Click);
		this.cmnuDeleteThisItem.Name = "cmnuDeleteThisItem";
		this.cmnuDeleteThisItem.Size = new System.Drawing.Size(182, 22);
		this.cmnuDeleteThisItem.Text = "Delete This Item...";
		this.cmnuDeleteThisItem.Click += new System.EventHandler(this.cmnuDeleteThisItem_Click);
		this.toolStripSeparator4.Name = "toolStripSeparator4";
		this.toolStripSeparator4.Size = new System.Drawing.Size(179, 6);
		this.cmnuEditFileName.Name = "cmnuEditFileName";
		this.cmnuEditFileName.Size = new System.Drawing.Size(182, 22);
		this.cmnuEditFileName.Text = "Edit Filename...";
		this.cmnuEditFileName.Click += new System.EventHandler(this.cmnuEditFileName_Click);
		this.cmnuReduceFilenameToWarningLength.Name = "cmnuReduceFilenameToWarningLength";
		this.cmnuReduceFilenameToWarningLength.Size = new System.Drawing.Size(182, 22);
		this.cmnuReduceFilenameToWarningLength.Text = "Reduce Filename...";
		this.cmnuReduceFilenameToWarningLength.Click += new System.EventHandler(this.cmnuReduceFilenameToWarningLength_Click);
		this.cmnuSetFilenameFromTitle.Name = "cmnuSetFilenameFromTitle";
		this.cmnuSetFilenameFromTitle.Size = new System.Drawing.Size(182, 22);
		this.cmnuSetFilenameFromTitle.Text = "Set Filename From Title...";
		this.cmnuSetFilenameFromTitle.Click += new System.EventHandler(this.cmnuSetFilenameFromTitle_Click);
		this.toolStripSeparator3.Name = "toolStripSeparator3";
		this.toolStripSeparator3.Size = new System.Drawing.Size(179, 6);
		this.cmnuHexEditTitle.Name = "cmnuHexEditTitle";
		this.cmnuHexEditTitle.Size = new System.Drawing.Size(182, 22);
		this.cmnuHexEditTitle.Text = "[BETA] HexEdit Title...";
		this.cmnuHexEditTitle.Click += new System.EventHandler(this.cmnuHexEditTitle_Click);
		this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.panel2.Controls.Add(this.btnUp);
		this.panel2.Controls.Add(this.btnDown);
		this.panel2.Controls.Add(this.cboCategories);
		this.panel2.Controls.Add(this.label2);
		this.panel2.Controls.Add(this.btnSave);
		this.panel2.Location = new System.Drawing.Point(12, 75);
		this.panel2.Name = "panel2";
		this.panel2.Size = new System.Drawing.Size(477, 35);
		this.panel2.TabIndex = 4;
		this.btnUp.Image = pspHBSortTool.Properties.Resources.imgUp;
		this.btnUp.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnUp.Location = new System.Drawing.Point(302, 4);
		this.btnUp.Name = "btnUp";
		this.btnUp.Size = new System.Drawing.Size(72, 23);
		this.btnUp.TabIndex = 3;
		this.btnUp.Text = "Move Up";
		this.btnUp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.btnUp.UseVisualStyleBackColor = true;
		this.btnUp.Click += new System.EventHandler(this.btnUp_Click);
		this.btnDown.Image = pspHBSortTool.Properties.Resources.imgDown;
		this.btnDown.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnDown.Location = new System.Drawing.Point(380, 4);
		this.btnDown.Name = "btnDown";
		this.btnDown.Size = new System.Drawing.Size(85, 23);
		this.btnDown.TabIndex = 4;
		this.btnDown.Text = "Move Down";
		this.btnDown.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.btnDown.UseVisualStyleBackColor = true;
		this.btnDown.Click += new System.EventHandler(this.btnDown_Click);
		this.cboCategories.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCategories.FormattingEnabled = true;
		this.cboCategories.Location = new System.Drawing.Point(68, 5);
		this.cboCategories.Name = "cboCategories";
		this.cboCategories.Size = new System.Drawing.Size(121, 21);
		this.cboCategories.TabIndex = 1;
		this.cboCategories.SelectedIndexChanged += new System.EventHandler(this.cboCategories_SelectedIndexChanged);
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(3, 9);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(60, 13);
		this.label2.TabIndex = 0;
		this.label2.Text = "Categories:";
		this.btnSave.Image = pspHBSortTool.Properties.Resources.SaveAll;
		this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnSave.Location = new System.Drawing.Point(195, 4);
		this.btnSave.Name = "btnSave";
		this.btnSave.Size = new System.Drawing.Size(101, 23);
		this.btnSave.TabIndex = 2;
		this.btnSave.Text = "Save Changes";
		this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
		this.btnExit.Location = new System.Drawing.Point(495, 75);
		this.btnExit.Name = "btnExit";
		this.btnExit.Size = new System.Drawing.Size(84, 35);
		this.btnExit.TabIndex = 5;
		this.btnExit.Text = "Exit";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
		this.btnSortCat.Location = new System.Drawing.Point(585, 34);
		this.btnSortCat.Name = "btnSortCat";
		this.btnSortCat.Size = new System.Drawing.Size(99, 35);
		this.btnSortCat.TabIndex = 3;
		this.btnSortCat.Text = "Sort Categories";
		this.btnSortCat.UseVisualStyleBackColor = true;
		this.btnSortCat.Click += new System.EventHandler(this.btnSortCat_Click);
		this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.panel3.Controls.Add(this.cboSortMethod);
		this.panel3.Controls.Add(this.label3);
		this.panel3.Location = new System.Drawing.Point(300, 34);
		this.panel3.Name = "panel3";
		this.panel3.Size = new System.Drawing.Size(279, 35);
		this.panel3.TabIndex = 2;
		this.cboSortMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboSortMethod.FormattingEnabled = true;
		this.cboSortMethod.Location = new System.Drawing.Point(46, 5);
		this.cboSortMethod.Name = "cboSortMethod";
		this.cboSortMethod.Size = new System.Drawing.Size(214, 21);
		this.cboSortMethod.TabIndex = 1;
		this.cboSortMethod.SelectedIndexChanged += new System.EventHandler(this.cboSortMethod_SelectedIndexChanged);
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(3, 9);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(37, 13);
		this.label3.TabIndex = 0;
		this.label3.Text = "Mode:";
		this.btnSaveDataTool.Location = new System.Drawing.Point(585, 75);
		this.btnSaveDataTool.Name = "btnSaveDataTool";
		this.btnSaveDataTool.Size = new System.Drawing.Size(99, 35);
		this.btnSaveDataTool.TabIndex = 6;
		this.btnSaveDataTool.Text = "SaveData Tool";
		this.btnSaveDataTool.UseVisualStyleBackColor = true;
		this.btnSaveDataTool.Click += new System.EventHandler(this.btnSaveDataTool_Click);
		this.contextMenuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.cmnuBatchChangeCategory, this.cmnuBatchDeleteItems, this.toolStripSeparator6, this.cmnuBatchReduceFilename, this.cmnuBatchSetFilenameFromTitle });
		this.contextMenuStrip2.Name = "contextMenuStrip1";
		this.contextMenuStrip2.ShowImageMargin = false;
		this.contextMenuStrip2.Size = new System.Drawing.Size(183, 98);
		this.cmnuBatchChangeCategory.Name = "cmnuBatchChangeCategory";
		this.cmnuBatchChangeCategory.Size = new System.Drawing.Size(182, 22);
		this.cmnuBatchChangeCategory.Text = "Change Category...";
		this.cmnuBatchChangeCategory.Click += new System.EventHandler(this.cmnuChangeCategory_Click);
		this.cmnuBatchDeleteItems.Name = "cmnuBatchDeleteItems";
		this.cmnuBatchDeleteItems.Size = new System.Drawing.Size(182, 22);
		this.cmnuBatchDeleteItems.Text = "Delete Items...";
		this.cmnuBatchDeleteItems.Click += new System.EventHandler(this.cmnuDeleteThisItem_Click);
		this.toolStripSeparator6.Name = "toolStripSeparator6";
		this.toolStripSeparator6.Size = new System.Drawing.Size(179, 6);
		this.cmnuBatchReduceFilename.Name = "cmnuBatchReduceFilename";
		this.cmnuBatchReduceFilename.Size = new System.Drawing.Size(182, 22);
		this.cmnuBatchReduceFilename.Text = "Reduce Filename...";
		this.cmnuBatchReduceFilename.Click += new System.EventHandler(this.cmnuReduceFilenameToWarningLength_Click);
		this.cmnuBatchSetFilenameFromTitle.Name = "cmnuBatchSetFilenameFromTitle";
		this.cmnuBatchSetFilenameFromTitle.Size = new System.Drawing.Size(182, 22);
		this.cmnuBatchSetFilenameFromTitle.Text = "Set Filename From Title...";
		this.cmnuBatchSetFilenameFromTitle.Click += new System.EventHandler(this.cmnuSetFilenameFromTitle_Click);
		this.tmrLVScroll.Tick += new System.EventHandler(this.tmrLVScroll_Tick);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(1028, 420);
		base.Controls.Add(this.panel2);
		base.Controls.Add(this.btnSaveDataTool);
		base.Controls.Add(this.panel3);
		base.Controls.Add(this.lvISO);
		base.Controls.Add(this.statusStrip1);
		base.Controls.Add(this.btnSortCat);
		base.Controls.Add(this.btnExit);
		base.Controls.Add(this.menuStrip1);
		base.Controls.Add(this.panel1);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MinimumSize = new System.Drawing.Size(719, 400);
		base.Name = "Form_Main";
		this.Text = "pspHBSortTool++";
		base.Load += new System.EventHandler(this.Form_Main_Load);
		this.panel1.ResumeLayout(false);
		this.panel1.PerformLayout();
		this.statusStrip1.ResumeLayout(false);
		this.statusStrip1.PerformLayout();
		this.menuStrip1.ResumeLayout(false);
		this.menuStrip1.PerformLayout();
		this.contextMenuStrip1.ResumeLayout(false);
		this.panel2.ResumeLayout(false);
		this.panel2.PerformLayout();
		this.panel3.ResumeLayout(false);
		this.panel3.PerformLayout();
		this.contextMenuStrip2.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public Form_Main()
	{
		InitializeComponent();
	}

	private async void Form_Main_Load(object sender, EventArgs e)
	{
		Text = ((AssemblyTitleAttribute)Attribute.GetCustomAttribute(Assembly.GetExecutingAssembly(), typeof(AssemblyTitleAttribute))).Title + " v" + Assembly.GetExecutingAssembly().GetName().Version.Major + "." + Assembly.GetExecutingAssembly().GetName().Version.Minor;
		int build = Assembly.GetExecutingAssembly().GetName().Version.Build;
		Text = Text + "." + build;
		int revision = Assembly.GetExecutingAssembly().GetName().Version.Revision;
		if (revision > 0)
		{
			Text = Text + "   (BETA " + revision.ToString("00") + ")";
		}
		cboSortMethod.Items.Clear();
		PopulateSortMethods();
		myIniFile = new IniFile();
		myIniFile.ReadIniFile();
		InterpretIniFile();
		cboDrive.Items.Clear();
		await PopulateDriveListAsync();
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		if (_isBusy)
		{
			e.Cancel = true;
			MessageBox.Show("Please wait for the current operation to finish.", "Busy", MessageBoxButtons.OK, MessageBoxIcon.Information);
			return;
		}
		if (!ConfirmDiscardChanges())
		{
			e.Cancel = true;
			return;
		}
		base.OnFormClosing(e);
	}

	private bool ConfirmDiscardChanges()
	{
		if (!_dirty)
		{
			return true;
		}
		DialogResult dialogResult = MessageBox.Show("You have unsaved sort order changes.\n\nSave them before continuing?", "Unsaved Changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
		if (dialogResult == DialogResult.Cancel)
		{
			return false;
		}
		if (dialogResult == DialogResult.Yes)
		{
			SaveChangesNow();
			return !_dirty;
		}
		return true;
	}

	private void SaveChangesNow()
	{
		if (arrHBItems == null || arrHBItems.Count <= 0)
		{
			return;
		}
		Cursor = Cursors.WaitCursor;
		EnableAllControls(p: false);
		try
		{
			switch (myIniFile.Target)
			{
			case myTarget.GCLight:
				SaveList_TargetGCLight();
				break;
			case myTarget.ContentBrowser:
				SaveList_TargetBrowser();
				break;
			default:
				SaveList();
				break;
			}
		}
		finally
		{
			EnableAllControls(p: true);
			Cursor = Cursors.Default;
			lvISO.Focus();
		}
	}

	private void btnDown_Click(object sender, EventArgs e)
	{
		if (lvISO.SelectedIndices.Count == 1)
		{
			Cursor = Cursors.WaitCursor;
			int num = lvISO.SelectedIndices[0];
			if (lvISO.SelectedIndices[0] < lvISO.Items.Count - 1)
			{
				int num2 = lvISO.TopItem.Index;
				num = MoveItem(myDirection.Down);
				currentSortColumn = -1;
				PopulateGrid();
				int num3 = CalcNumRowsDisplayedInGrid();
				if (num > num2 + num3 - 1)
				{
					num2 = num - num3 + 1;
				}
				lvISO.TopItem = lvISO.Items[num2];
			}
			ReSelectRow(num);
			Cursor = Cursors.Default;
		}
		else if (lvISO.SelectedItems.Count > 1)
		{
			MessageBox.Show("Unable to move multiple items.\nPlease move one item at a time.", "Functionality Not Available", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnReload_Click(object sender, EventArgs e)
	{
		if (!ConfirmDiscardChanges())
		{
			return;
		}
		Cursor = Cursors.WaitCursor;
		LoadDrive(bReselectCurrent: true);
		Cursor = Cursors.Default;
	}

	private async void btnRescan_Click(object sender, EventArgs e)
	{
		Cursor = Cursors.WaitCursor;
		cboDrive.Items.Clear();
		await PopulateDriveListAsync();
		Cursor = Cursors.Default;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		SaveChangesNow();
	}

	private void btnSaveDataTool_Click(object sender, EventArgs e)
	{
		Form_SaveData form_SaveData = new Form_SaveData();
		form_SaveData.StartPosition = FormStartPosition.CenterParent;
		form_SaveData.ShowDialog(this);
	}

	private void btnSortCat_Click(object sender, EventArgs e)
	{
		if (!ConfirmDiscardChanges())
		{
			return;
		}
		if (arrCategories != null)
		{
			if (arrCategories.Count > 2)
			{
				bCategoryOrderChanged = false;
				Form_CategorySort form_CategorySort = new Form_CategorySort();
				form_CategorySort.StartPosition = FormStartPosition.CenterParent;
				form_CategorySort.ShowDialog(this);
				if (bCategoryOrderChanged)
				{
					Cursor = Cursors.WaitCursor;
					bCategoryOrderChanged = false;
					LoadDrive(bReselectCurrent: true);
					Cursor = Cursors.Default;
				}
			}
			else
			{
				MessageBox.Show("No categories exist to be sorted...\nCategory Sorter cannot be used...", "No Categories", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}
		else
		{
			MessageBox.Show("No categories exist to be sorted...\nCategory Sorter cannot be used...", "No Categories", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
	}

	private void btnUp_Click(object sender, EventArgs e)
	{
		if (lvISO.SelectedIndices.Count == 1)
		{
			Cursor = Cursors.WaitCursor;
			int num = lvISO.SelectedIndices[0];
			if (lvISO.SelectedIndices[0] > 0)
			{
				int num2 = lvISO.TopItem.Index;
				num = MoveItem(myDirection.Up);
				currentSortColumn = -1;
				PopulateGrid();
				if (num < num2 + 1)
				{
					num2 = num - 1;
				}
				if (num == 0)
				{
					num2 = 0;
				}
				lvISO.TopItem = lvISO.Items[num2];
			}
			ReSelectRow(num);
			Cursor = Cursors.Default;
		}
		else if (lvISO.SelectedItems.Count > 1)
		{
			MessageBox.Show("Unable to move multiple items.\nPlease move one item at a time.", "Functionality Not Available", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void cboDrive_SelectedIndexChanged(object sender, EventArgs e)
	{
		driveText = cboDrive.Text;
		Cursor = Cursors.WaitCursor;
		LoadDrive(bReselectCurrent: false);
		Cursor = Cursors.Default;
	}

	private void cboCategories_SelectedIndexChanged(object sender, EventArgs e)
	{
		currentSortColumn = -1;
		PopulateGrid();
		EnableUpDownButtons(p: true);
	}

	private void cboSortMethod_SelectedIndexChanged(object sender, EventArgs e)
	{
		switch (cboSortMethod.Text)
		{
		case "Game Categories - Context Menu":
			myIniFile.Target = myTarget.ContextMenu;
			break;
		case "Game Categories - Content Browser":
			myIniFile.Target = myTarget.ContentBrowser;
			break;
		case "Game Categories - Multiple MS":
			myIniFile.Target = myTarget.MultipleMS;
			break;
		case "Game Categories Light":
			myIniFile.Target = myTarget.GCLight;
			break;
		case "Game Categories Lite":
			myIniFile.Target = myTarget.GCLite;
			break;
		default:
			myIniFile.Target = myTarget.NoPlugin;
			break;
		}
		if (myIniFile.Target == myTarget.NoPlugin)
		{
			((ToolStripDropDownItem)menuStrip1.Items["mnuTools"]).DropDownItems["mnuToolsCleanUpCategoryFolders"].Enabled = false;
		}
		else
		{
			((ToolStripDropDownItem)menuStrip1.Items["mnuTools"]).DropDownItems["mnuToolsCleanUpCategoryFolders"].Enabled = true;
		}
		myIniFile.SaveIniFileIfExists();
		Cursor = Cursors.WaitCursor;
		LoadDrive(bReselectCurrent: true);
		Cursor = Cursors.Default;
	}

	private void cmnuChangeCategory_Click(object sender, EventArgs e)
	{
		if (lvISO.SelectedIndices.Count == 1)
		{
			Cursor = Cursors.WaitCursor;
			if (ChangeCategory(lvISO.SelectedIndices[0]))
			{
				LoadDrive(bReselectCurrent: true);
			}
			Cursor = Cursors.Default;
		}
		else
		{
			if (lvISO.SelectedIndices.Count <= 1)
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			tspgbShared.Maximum = lvISO.SelectedIndices.Count;
			tspgbShared.Value = 0;
			tspgbShared.Enabled = true;
			tspgbShared.Visible = true;
			Refresh();
			bool flag = false;
			ChooseCategory();
			foreach (int selectedIndex in lvISO.SelectedIndices)
			{
				if (ChangeCategory_Batch(selectedIndex))
				{
					flag = true;
				}
				tspgbShared.PerformStep();
			}
			tspgbShared.Maximum = arrHBItems.Count;
			tspgbShared.Visible = false;
			tspgbShared.Enabled = false;
			if (flag)
			{
				LoadDrive(bReselectCurrent: true);
			}
			Cursor = Cursors.Default;
		}
	}

	private void cmnuDeleteThisItem_Click(object sender, EventArgs e)
	{
		if (lvISO.SelectedIndices.Count == 1)
		{
			Cursor = Cursors.WaitCursor;
			if (DeleteItem(lvISO.SelectedIndices[0]))
			{
				LoadDrive(bReselectCurrent: true);
			}
			Cursor = Cursors.Default;
		}
		else
		{
			if (lvISO.SelectedIndices.Count <= 1)
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			tspgbShared.Maximum = lvISO.SelectedIndices.Count;
			tspgbShared.Value = 0;
			tspgbShared.Enabled = true;
			tspgbShared.Visible = true;
			Refresh();
			skipBatchDeleteWarnings = skipDeleteWarnings;
			bool flag = false;
			foreach (int selectedIndex in lvISO.SelectedIndices)
			{
				if (DeleteItem_Batch(selectedIndex))
				{
					flag = true;
				}
				tspgbShared.PerformStep();
				if (skipBatchDeleteWarnings && skipBatchDelete_NoWasClicked)
				{
					break;
				}
			}
			tspgbShared.Maximum = arrHBItems.Count;
			tspgbShared.Visible = false;
			tspgbShared.Enabled = false;
			if (flag)
			{
				LoadDrive(bReselectCurrent: true);
			}
			Cursor = Cursors.Default;
		}
	}

	private void cmnuEditFileName_Click(object sender, EventArgs e)
	{
		if (lvISO.SelectedIndices.Count == 1)
		{
			Cursor = Cursors.WaitCursor;
			if (ChangeFilename(lvISO.SelectedIndices[0]))
			{
				LoadDrive(bReselectCurrent: true);
			}
			Cursor = Cursors.Default;
		}
		else if (lvISO.SelectedItems.Count > 1)
		{
			MessageBox.Show("Unable to edit multiple items.\nPlease edit one item at a time.", "Functionality Not Available", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void cmnuHexEditTitle_Click(object sender, EventArgs e)
	{
		if (lvISO.SelectedIndices.Count == 1)
		{
			Cursor = Cursors.WaitCursor;
			if (HexEditTitle(lvISO.SelectedIndices[0]))
			{
				LoadDrive(bReselectCurrent: true);
			}
			Cursor = Cursors.Default;
		}
		else if (lvISO.SelectedItems.Count > 1)
		{
			MessageBox.Show("Unable to edit multiple items.\nPlease edit one item at a time.", "Functionality Not Available", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void cmnuReduceFilenameToWarningLength_Click(object sender, EventArgs e)
	{
		if (lvISO.SelectedIndices.Count == 1)
		{
			Cursor = Cursors.WaitCursor;
			if (ReduceFilename(lvISO.SelectedIndices[0]))
			{
				LoadDrive(bReselectCurrent: true);
			}
			Cursor = Cursors.Default;
		}
		else
		{
			if (lvISO.SelectedIndices.Count <= 1)
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			tspgbShared.Maximum = lvISO.SelectedIndices.Count;
			tspgbShared.Value = 0;
			tspgbShared.Enabled = true;
			tspgbShared.Visible = true;
			Refresh();
			bool flag = false;
			foreach (int selectedIndex in lvISO.SelectedIndices)
			{
				if (ReduceFilename(selectedIndex))
				{
					flag = true;
				}
				tspgbShared.PerformStep();
			}
			tspgbShared.Maximum = arrHBItems.Count;
			tspgbShared.Visible = false;
			tspgbShared.Enabled = false;
			if (flag)
			{
				LoadDrive(bReselectCurrent: true);
			}
			Cursor = Cursors.Default;
		}
	}

	private void cmnuSetFilenameFromTitle_Click(object sender, EventArgs e)
	{
		if (lvISO.SelectedIndices.Count == 1)
		{
			Cursor = Cursors.WaitCursor;
			if (SetFilenameFromTitle(lvISO.SelectedIndices[0]))
			{
				LoadDrive(bReselectCurrent: true);
			}
			Cursor = Cursors.Default;
		}
		else
		{
			if (lvISO.SelectedIndices.Count <= 1)
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			tspgbShared.Maximum = lvISO.SelectedIndices.Count;
			tspgbShared.Value = 0;
			tspgbShared.Enabled = true;
			tspgbShared.Visible = true;
			Refresh();
			bool flag = false;
			foreach (int selectedIndex in lvISO.SelectedIndices)
			{
				if (SetFilenameFromTitle(selectedIndex))
				{
					flag = true;
				}
				tspgbShared.PerformStep();
			}
			tspgbShared.Maximum = arrHBItems.Count;
			tspgbShared.Visible = false;
			tspgbShared.Enabled = false;
			if (flag)
			{
				LoadDrive(bReselectCurrent: true);
			}
			Cursor = Cursors.Default;
		}
	}

	private void cmnuShowFileInfo_Click(object sender, EventArgs e)
	{
		if (lvISO.SelectedIndices.Count > 0)
		{
			ShowPopupInfo(lvISO.SelectedIndices[0]);
		}
	}

	private void lvISO_ColumnClick(object sender, ColumnClickEventArgs e)
	{
		if (e.Column == currentSortColumn)
		{
			if (currentSortOrder == mySortOrder.Ascending)
			{
				currentSortOrder = mySortOrder.Descending;
			}
			else
			{
				currentSortOrder = mySortOrder.Ascending;
			}
		}
		else
		{
			currentSortColumn = e.Column;
		}
		SortItemArray();
		PopulateGrid();
	}

	private void lvISO_DragDrop(object sender, DragEventArgs e)
	{
		if (e.Data.GetDataPresent("System.Windows.Forms.ListView+SelectedListViewItemCollection"))
		{
			if (lvISO.SelectedItems.Count == 1)
			{
				Point point = lvISO.PointToClient(new Point(e.X, e.Y));
				ListViewItem itemAt = lvISO.GetItemAt(point.X, point.Y);
				int num2;
				if (itemAt == null)
				{
					int num = 0;
					foreach (ColumnHeader column in lvISO.Columns)
					{
						num += column.Width;
					}
					if (point.X >= num || point.Y >= lvISO.Height)
					{
						return;
					}
					num2 = -1;
				}
				else
				{
					num2 = itemAt.Index;
				}
				int num3 = lvISO.SelectedIndices[0];
				int gridRowToSelect = num3;
				if (num2 != num3)
				{
					int index = lvISO.TopItem.Index;
					gridRowToSelect = ((num2 != -1) ? MoveItem(num3, num2) : MoveItemToEnd(num3));
					currentSortColumn = -1;
					PopulateGrid();
					lvISO.TopItem = lvISO.Items[index];
				}
				ReSelectRow(gridRowToSelect);
			}
			else
			{
				if (lvISO.SelectedItems.Count <= 1)
				{
					return;
				}
				Point point2 = lvISO.PointToClient(new Point(e.X, e.Y));
				ListViewItem itemAt2 = lvISO.GetItemAt(point2.X, point2.Y);
				int num5;
				if (itemAt2 == null)
				{
					int num4 = 0;
					foreach (ColumnHeader column2 in lvISO.Columns)
					{
						num4 += column2.Width;
					}
					if (point2.X >= num4 || point2.Y >= lvISO.Height)
					{
						return;
					}
					num5 = -1;
				}
				else
				{
					num5 = itemAt2.Index;
				}
				int index2 = lvISO.TopItem.Index;
				List<int> list = new List<int>(lvISO.SelectedIndices.Count);
				List<int> list2 = new List<int>(lvISO.SelectedIndices.Count);
				List<int> list3 = new List<int>(lvISO.SelectedIndices.Count);
				foreach (int selectedIndex in lvISO.SelectedIndices)
				{
					if (selectedIndex < num5)
					{
						list2.Add(selectedIndex);
					}
					else
					{
						list3.Add(selectedIndex);
					}
				}
				list2.Sort();
				list2.Reverse();
				list3.Sort();
				foreach (int item2 in list2)
				{
					list.Add(item2);
				}
				foreach (int item3 in list3)
				{
					list.Add(item3);
				}
				int num7 = 0;
				foreach (int item4 in list)
				{
					if (num5 == -1)
					{
						num7 = MoveItemToEnd(item4);
						continue;
					}
					num7 = num5;
					if (item4 < num5)
					{
						num7--;
					}
					if (num7 != item4)
					{
						num7 = MoveItem(item4, num7);
					}
				}
				currentSortColumn = -1;
				PopulateGrid();
				lvISO.TopItem = lvISO.Items[index2];
				if (num5 < 0)
				{
					ReSelectRow(num7);
				}
				else
				{
					ReSelectRow(num5);
				}
			}
		}
		else
		{
			if (!e.Data.GetDataPresent(DataFormats.FileDrop))
			{
				return;
			}
			Array array = (Array)e.Data.GetData(DataFormats.FileDrop);
			if (array == null || array.Length <= 0)
			{
				return;
			}
			aDropList = new List<string>();
			foreach (object item5 in array)
			{
				string item = item5.ToString();
				aDropList.Add(item);
			}
			delDragDrop = CopyOverNewItems;
			BeginInvoke(delDragDrop);
			Activate();
		}
	}

	private void lvISO_DragEnter(object sender, DragEventArgs e)
	{
		if (e.Data.GetDataPresent("System.Windows.Forms.ListView+SelectedListViewItemCollection"))
		{
			e.Effect = DragDropEffects.Move;
		}
		else if (e.Data.GetDataPresent(DataFormats.FileDrop))
		{
			e.Effect = DragDropEffects.Copy;
		}
		else
		{
			e.Effect = DragDropEffects.None;
		}
	}

	private void lvISO_ItemDrag(object sender, ItemDragEventArgs e)
	{
		lvISO.DoDragDrop(lvISO.SelectedItems, DragDropEffects.Move);
	}

	private void lvISO_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
	{
		if (lvISO.SelectedIndices.Count == 1)
		{
			btnUp.Enabled = true;
			btnDown.Enabled = true;
		}
		else
		{
			btnUp.Enabled = false;
			btnDown.Enabled = false;
		}
	}

	private void lvISO_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode != Keys.A || !e.Control)
		{
			return;
		}
		lvISO.BeginUpdate();
		foreach (ListViewItem item in lvISO.Items)
		{
			item.Selected = true;
		}
		lvISO.EndUpdate();
	}

	private void lvISO_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return && lvISO.SelectedIndices.Count > 0)
		{
			ShowPopupInfo(lvISO.SelectedIndices[0]);
		}
	}

	private void lvISO_MouseClick(object sender, MouseEventArgs e)
	{
		if (e.Button != MouseButtons.Right)
		{
			return;
		}
		if (lvISO.SelectedIndices.Count == 1)
		{
			ListViewItem listViewItem = lvISO.Items[lvISO.SelectedIndices[0]];
			int num = -1;
			num = GetIndexOfHBItemFromArray(listViewItem.SubItems[5].Text, listViewItem.SubItems[4].Text, listViewItem.SubItems[1].Text);
			if (num >= 0)
			{
				contextMenuStrip1.Items["cmnuSetFilenameFromTitle"].Enabled = !(arrHBItems[num].Title == "{not found}");
				if (arrHBItems[num].HBType == myHBType.CSO || arrHBItems[num].HBInfo.hbiCisoMagicFound || arrHBItems[num].Title == "{not found}")
				{
					contextMenuStrip1.Items["cmnuHexEditTitle"].Enabled = false;
				}
				else
				{
					contextMenuStrip1.Items["cmnuHexEditTitle"].Enabled = true;
				}
			}
			if (myIniFile.Target == myTarget.NoPlugin)
			{
				contextMenuStrip1.Items["cmnuChangeCategory"].Enabled = false;
			}
			else
			{
				contextMenuStrip1.Items["cmnuChangeCategory"].Enabled = true;
			}
			contextMenuStrip1.Show(lvISO, e.X, e.Y);
		}
		else if (lvISO.SelectedIndices.Count > 1)
		{
			if (myIniFile.Target == myTarget.NoPlugin)
			{
				contextMenuStrip2.Items["cmnuBatchChangeCategory"].Enabled = false;
			}
			else
			{
				contextMenuStrip2.Items["cmnuBatchChangeCategory"].Enabled = true;
			}
			contextMenuStrip2.Show(lvISO, e.X, e.Y);
		}
	}

	private void lvISO_MouseDoubleClick(object sender, MouseEventArgs e)
	{
		if (lvISO.SelectedIndices.Count > 0)
		{
			ShowPopupInfo(lvISO.SelectedIndices[0]);
		}
	}

	private void lvISO_SelectedIndexChanged(object sender, EventArgs e)
	{
		toolStripStatusLabel1.Text = lvISO.SelectedIndices.Count + ((lvISO.SelectedIndices.Count == 1) ? " item" : " items") + " selected.";
	}

	private void mnuFileExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void mnuHelpAbout_Click(object sender, EventArgs e)
	{
		Form_About form_About = new Form_About();
		form_About.StartPosition = FormStartPosition.CenterParent;
		form_About.ShowDialog(this);
	}

	private void mnuSettingsAdjustWarningLevel_Click(object sender, EventArgs e)
	{
		iNewWarningLevel = myIniFile.WarningLength;
		int num = iNewWarningLevel;
		Form_WarningLevel form_WarningLevel = new Form_WarningLevel();
		form_WarningLevel.StartPosition = FormStartPosition.CenterParent;
		form_WarningLevel.ShowDialog(this);
		if (num != iNewWarningLevel)
		{
			myIniFile.WarningLength = iNewWarningLevel;
			myIniFile.SaveIniFileIfExists();
			PopulateGrid();
		}
	}

	private void mnuSettingsClearSkipWarningsFlags_Click(object sender, EventArgs e)
	{
		skipBatchRenameWarnings = false;
		skipDeleteWarnings = false;
		skipOverwriteWarnings = false;
	}

	private void mnuSettingsEbootSizeShowEbootOnly_Click(object sender, EventArgs e)
	{
		if (!mnuSettingsEbootSizeShowEbootOnly.Checked)
		{
			if (!ConfirmDiscardChanges())
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			mnuSettingsEbootSizeShowWholeFolder.Checked = false;
			mnuSettingsEbootSizeShowEbootOnly.Checked = true;
			myIniFile.EbootSize = "Eboot";
			myIniFile.SaveIniFileIfExists();
			LoadDrive(bReselectCurrent: true);
			Cursor = Cursors.Default;
		}
	}

	private void mnuSettingsEbootSizeShowWholeFolder_Click(object sender, EventArgs e)
	{
		if (!mnuSettingsEbootSizeShowWholeFolder.Checked)
		{
			if (!ConfirmDiscardChanges())
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			mnuSettingsEbootSizeShowWholeFolder.Checked = true;
			mnuSettingsEbootSizeShowEbootOnly.Checked = false;
			myIniFile.EbootSize = "Folder";
			myIniFile.SaveIniFileIfExists();
			LoadDrive(bReselectCurrent: true);
			Cursor = Cursors.Default;
		}
	}

	private void mnuSettingsSaveSettingsToIniFile_Click(object sender, EventArgs e)
	{
		myIniFile.SaveIniFile();
	}

	private async void mnuToolsCleanUpCategoryFolders_Click(object sender, EventArgs e)
	{
		if (!ConfirmDiscardChanges())
		{
			return;
		}
		DialogResult dialogResult = MessageBox.Show("This will delete all empty category folders.\nAre you sure?", "Are you sure?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
		if (dialogResult == DialogResult.Yes)
		{
			Cursor = Cursors.WaitCursor;
			EnableAllControls(p: false);
			try
			{
				await Task.Run(() => CleanUpCategoryFolders());
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
			LoadDrive(bReselectCurrent: false);
			Cursor = Cursors.Default;
		}
	}

	private async void mnuToolsCleanUpReadOnlyItems_Click(object sender, EventArgs e)
	{
		if (!ConfirmDiscardChanges())
		{
			return;
		}
		if (arrROItems == null)
		{
			MessageBox.Show("No ReadOnly Items Found.", "No Items Found", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
			return;
		}
		if (arrROItems.Count < 1)
		{
			MessageBox.Show("No ReadOnly Items Found.", "No Items Found", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
			return;
		}
		string text = "This will remove the read-only flag from the following items:";
		for (int i = 0; i < Math.Min(arrROItems.Count, 6); i++)
		{
			text = text + "\n -  " + arrROItems[i].Name;
		}
		if (arrROItems.Count > 6)
		{
			object obj = text;
			text = string.Concat(obj, "\n    (others found - total ", arrROItems.Count, " items)");
		}
		text += "\n\nIs it OK to proceed?";
		DialogResult dialogResult = MessageBox.Show(text, "Are you sure?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
		if (dialogResult == DialogResult.Yes)
		{
			Cursor = Cursors.WaitCursor;
			EnableAllControls(p: false);
			try
			{
				await Task.Run(() => RemoveReadOnlyFlags());
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
			LoadDrive(bReselectCurrent: false);
			Cursor = Cursors.Default;
		}
	}

	private void mnuToolsOptions_Click(object sender, EventArgs e)
	{
		if (!ConfirmDiscardChanges())
		{
			return;
		}
		Form_Options form_Options = new Form_Options();
		DialogResult dialogResult = form_Options.ShowDialog(this);
		if (dialogResult == DialogResult.OK)
		{
			Cursor = Cursors.WaitCursor;
			if (myIniFile.EbootSize == "Folder")
			{
				mnuSettingsEbootSizeShowWholeFolder.Checked = true;
				mnuSettingsEbootSizeShowEbootOnly.Checked = false;
			}
			else
			{
				mnuSettingsEbootSizeShowWholeFolder.Checked = false;
				mnuSettingsEbootSizeShowEbootOnly.Checked = true;
			}
			myIniFile.SaveIniFileIfExists();
			LoadDrive(bReselectCurrent: true);
			Cursor = Cursors.Default;
		}
	}

	private void mnuToolsValidateCompressedItems_Click(object sender, EventArgs e)
	{
		if (!ConfirmDiscardChanges())
		{
			return;
		}
		if (ValidateCompressedFiles())
		{
			Cursor = Cursors.WaitCursor;
			LoadDrive(bReselectCurrent: false);
			Cursor = Cursors.Default;
		}
	}

	private void lvISO_DragOver(object sender, DragEventArgs e)
	{
		Console.WriteLine("e.Y:" + e.Y + "  ::  PTS.Y" + PointToScreen(new Point(lvISO.Location.X, lvISO.Location.Y)).Y);
		int top = lvISO.TopItem.Bounds.Top;
		int num = lvISO.TopItem.Bounds.Height / 2;
		if (e.Y <= PointToScreen(new Point(lvISO.Location.X, lvISO.Location.Y)).Y + top && e.Y >= PointToScreen(new Point(lvISO.Location.X, lvISO.Location.Y)).Y + 4)
		{
			iScrollDirection = 0;
			tmrLVScroll.Enabled = true;
		}
		else if (e.Y >= PointToScreen(new Point(lvISO.Location.X + lvISO.Width, lvISO.Location.Y + lvISO.Height)).Y - num && e.Y <= PointToScreen(new Point(lvISO.Location.X + lvISO.Width, lvISO.Location.Y + lvISO.Height)).Y - 4)
		{
			iScrollDirection = 1;
			tmrLVScroll.Enabled = true;
		}
		else
		{
			tmrLVScroll.Enabled = false;
		}
	}
}
