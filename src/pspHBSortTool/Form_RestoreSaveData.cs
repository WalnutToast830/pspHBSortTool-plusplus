using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic.FileIO;
using pspHBSortTool.Properties;

namespace pspHBSortTool;

public class Form_RestoreSaveData : Form
{
	private List<Image> _scanThumbs;

	private Exception _scanError;
	private List<SDItem> arrSDItems = new List<SDItem>();

	internal string pathToBackupData = "";

	internal string pathToSAVEDATA = "";

	private int currentSortColumn = -1;

	private mySortOrder currentSortOrder;

	private IContainer components;

	private StatusStrip statusStrip1;

	private ToolStripStatusLabel toolStripStatusLabel1;

	private ListView lvSavDat;

	private ColumnHeader chTitle;

	private ColumnHeader chDate;

	private Button btnReturn;

	private Button btnCancel;

	private ImageList imgLSDThumb;

	internal PictureBox pbxIcon0;

	private TextBox txtSDInfo;

	private ColumnHeader chFolder;

	private GroupBox gbDeletes;

	private Button btnDeleteAll;

	private Button btnDeleteSelected;

	private CheckBox chkEnableDeletes;

	private FolderBrowserDialog folderBrowserDialog1;

	private CheckBox chkEnableRestores;

	private GroupBox gbRestores;

	private Button btnRestoreAll;

	private Button btnRestoreSelected;

	private TextBox txtPath;

	private Button btnBrowse;

	private ToolStripStatusLabel toolStripStatusLabel2;

	private ToolStripProgressBar tspgbLoading;

	public Form_RestoreSaveData()
	{
		InitializeComponent();
	}

	private async void Form_RestoreSaveData_Load(object sender, EventArgs e)
	{
		Cursor = Cursors.WaitCursor;
		btnCancel.Location = btnReturn.Location;
		btnCancel.Width = btnReturn.Width - 2;
		btnCancel.Height = btnReturn.Height - 2;
		btnCancel.SendToBack();
		btnCancel.Visible = true;
		CancelButton = btnCancel;
		EnableAllControls(p: false);
		pathToSAVEDATA = ((Form_SaveData)Owner).pathToSAVEDATA;
		Visible = true;
		Cursor = Cursors.Default;
		btnBrowse_Click(this, EventArgs.Empty);
	}

	private async void btnBrowse_Click(object sender, EventArgs e)
	{
		DialogResult dialogResult = folderBrowserDialog1.ShowDialog(this);
		if (dialogResult == DialogResult.OK)
		{
			if (pathToSAVEDATA == folderBrowserDialog1.SelectedPath)
			{
				MessageBox.Show("Cannot restore from current SaveData folder", "Illegal Folder Choice...", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				toolStripStatusLabel1.Text = "Load Cancelled.";
				EnableAllControls(p: true);
				return;
			}
			pathToBackupData = folderBrowserDialog1.SelectedPath;
			txtPath.Text = pathToBackupData;
			Cursor = Cursors.WaitCursor;
			await PopulateSDItemsArrayAsync();
			PopulateGrid();
			EnableAllControls(p: true);
			toolStripStatusLabel1.Text = arrSDItems.Count + ((arrSDItems.Count == 1) ? " item" : " items") + " found.";
			Cursor = Cursors.Default;
		}
		else
		{
			toolStripStatusLabel1.Text = "Load Cancelled.";
			EnableAllControls(p: true);
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Dispose();
	}

	private async void btnDeleteAll_Click(object sender, EventArgs e)
	{
		if (arrSDItems.Count > 0)
		{
			Cursor = Cursors.WaitCursor;
			lvSavDat.SelectedIndices.Clear();
			await DeleteAllItems();
			await PopulateSDItemsArrayAsync();
			PopulateGrid();
			EnableAllControls(p: true);
			Cursor = Cursors.Default;
		}
	}

	private async void btnDeleteSelected_Click(object sender, EventArgs e)
	{
		if (lvSavDat.SelectedIndices.Count == 1)
		{
			Cursor = Cursors.WaitCursor;
			int index = lvSavDat.SelectedIndices[0];
			ListViewItem listViewItem = lvSavDat.Items[index];
			int indexOfSDItemFromArray = GetIndexOfSDItemFromArray(listViewItem.SubItems[1].Text);
			SDItem saveDataItemFromIndex = GetSaveDataItemFromIndex(indexOfSDItemFromArray);
			if (saveDataItemFromIndex != null)
			{
				await DeleteSelectedItem(saveDataItemFromIndex.Folder);
				await PopulateSDItemsArrayAsync();
				PopulateGrid();
				EnableAllControls(p: true);
			}
			Cursor = Cursors.Default;
		}
		else if (lvSavDat.SelectedIndices.Count > 1)
		{
			Cursor = Cursors.WaitCursor;
			await DeleteSelectedItems();
			await PopulateSDItemsArrayAsync();
			PopulateGrid();
			EnableAllControls(p: true);
			Cursor = Cursors.Default;
		}
	}

	private async void btnRestoreAll_Click(object sender, EventArgs e)
	{
		if (arrSDItems.Count > 0)
		{
			Cursor = Cursors.WaitCursor;
			lvSavDat.SelectedIndices.Clear();
			await RestoreAllItems();
			Cursor = Cursors.Default;
		}
	}

	private async void btnRestoreSelected_Click(object sender, EventArgs e)
	{
		if (lvSavDat.SelectedIndices.Count == 1)
		{
			Cursor = Cursors.WaitCursor;
			int index = lvSavDat.SelectedIndices[0];
			ListViewItem listViewItem = lvSavDat.Items[index];
			int indexOfSDItemFromArray = GetIndexOfSDItemFromArray(listViewItem.SubItems[1].Text);
			SDItem saveDataItemFromIndex = GetSaveDataItemFromIndex(indexOfSDItemFromArray);
			if (saveDataItemFromIndex != null)
			{
				await RestoreSelectedItem(saveDataItemFromIndex.Folder);
				lvSavDat.Select();
				lvSavDat.Items[index].Selected = true;
			}
			Cursor = Cursors.Default;
		}
		else if (lvSavDat.SelectedIndices.Count > 1)
		{
			Cursor = Cursors.WaitCursor;
			await RestoreSelectedItems();
			lvSavDat.Select();
			Cursor = Cursors.Default;
		}
	}

	private void btnReturn_Click(object sender, EventArgs e)
	{
		Dispose();
	}

	private void chkEnableDeletes_CheckedChanged(object sender, EventArgs e)
	{
		EnableDeleteControls(chkEnableDeletes.Checked);
		lvSavDat.Select();
	}

	private void chkEnableRestores_CheckedChanged(object sender, EventArgs e)
	{
		EnableRestoreControls(chkEnableRestores.Checked);
		lvSavDat.Select();
	}

	private void lvSavDat_Click(object sender, EventArgs e)
	{
		ShowScreenInfo();
	}

	private void lvSavDat_ColumnClick(object sender, ColumnClickEventArgs e)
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
		SortSaveDataArray();
		PopulateGrid();
	}

	private void lvSavDat_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode != Keys.A || !e.Control)
		{
			return;
		}
		lvSavDat.BeginUpdate();
		foreach (ListViewItem item in lvSavDat.Items)
		{
			item.Selected = true;
		}
		lvSavDat.EndUpdate();
	}

	private async void lvSavDat_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Delete)
		{
			if (gbDeletes.Enabled && btnDeleteSelected.Enabled)
			{
				btnDeleteSelected_Click(this, EventArgs.Empty);
			}
		}
		else if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
		{
			ShowScreenInfo();
		}
	}

	private void lvSavDat_SelectedIndexChanged(object sender, EventArgs e)
	{
		toolStripStatusLabel1.Text = lvSavDat.SelectedIndices.Count + ((lvSavDat.SelectedIndices.Count == 1) ? " item" : " items") + " selected.";
		EnableRestoreControls(p: true);
		EnableDeleteControls(p: true);
	}

	private bool AddSDItems()
	{
		if (!Directory.Exists(pathToBackupData))
		{
			return false;
		}
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(pathToBackupData);
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			DirectoryInfo[] array = directories;
			DirectoryInfo[] array2 = array;
			foreach (DirectoryInfo directoryInfo2 in array2)
			{
				SDItem sDItem = new SDItem();
				try
				{
					FileInfo[] files = directoryInfo2.GetFiles("icon0.png", System.IO.SearchOption.TopDirectoryOnly);
					if (files.Length == 1)
					{
						using FileStream fileStream = files[0].OpenRead();
						Image image = ImageUtil.LoadClone(fileStream);
						if (image != null)
						{
							sDItem.SDInfo.sdiIcon0 = image;
							Image thumbnailImage = image.GetThumbnailImage(72, 40, null, default);
							if (_scanThumbs != null)
							{
								_scanThumbs.Add(thumbnailImage);
								sDItem.SDInfo.sdiThumbnail_Index = _scanThumbs.Count;
							}
							else
							{
								imgLSDThumb.Images.Add(thumbnailImage);
								sDItem.SDInfo.sdiThumbnail_Index = imgLSDThumb.Images.Count - 1;
							}
						}
					}
				}
				catch (FileNotFoundException)
				{
				}
				try
				{
					FileInfo[] files2 = directoryInfo2.GetFiles("param.sfo", System.IO.SearchOption.TopDirectoryOnly);
					if (files2.Length == 1)
					{
						FileStream fileStream2 = files2[0].OpenRead();
						if (fileStream2 != null && DecodeSDParamSfo(fileStream2, out var sdParamSfo))
						{
							sDItem.SDInfo.sdiParamSfo = sdParamSfo;
						}
						fileStream2.Close();
					}
				}
				catch (FileNotFoundException)
				{
				}
				sDItem.Title = sDItem.SDInfo.sdiParamSfo.Title;
				sDItem.Folder = directoryInfo2.Name;
				sDItem.RelDate = directoryInfo2.LastWriteTime;
				arrSDItems.Add(sDItem);
			}
		}
		catch (Exception ex3)
		{
			_scanError = ex3;
			return false;
		}
		return true;
	}

	private bool DecodeSDParamSfo(Stream streamParamSfo, out SDParamSfo sdParamSfo)
	{
return SfoHelper.DecodeSDParamSfo(streamParamSfo, out sdParamSfo);
	}

	private async Task DeleteAllItems()
	{
		if (!((Form_Main)((Form_SaveData)Owner).Owner).skipDeleteWarnings)
		{
			Form_ApprovalRequired form_ApprovalRequired = new Form_ApprovalRequired();
			form_ApprovalRequired.SetText("This will permanently delete all items from the '" + pathToBackupData + "' folder.", bAddAreYouSureMsg: true);
			((Form_Main)((Form_SaveData)Owner).Owner).skipWarningsTemp = false;
			DialogResult dialogResult = form_ApprovalRequired.ShowDialog(this);
			((Form_Main)((Form_SaveData)Owner).Owner).skipDeleteWarnings = ((Form_Main)((Form_SaveData)Owner).Owner).skipWarningsTemp;
			if (dialogResult != DialogResult.Yes)
			{
				toolStripStatusLabel1.Text = "Delete Cancelled.";
				return;
			}
		}
		toolStripStatusLabel1.Text = "Deleting.";
		tspgbLoading.Maximum = arrSDItems.Count;
		tspgbLoading.Value = 0;
		tspgbLoading.Visible = true;
		EnableAllControls(p: false);
		try
		{
			await Task.Run(delegate
			{
				foreach (SDItem arrSDItem in arrSDItems)
				{
					if (arrSDItem != null)
					{
						myUtils.DeleteDirectoryRobust(Path.Combine(pathToBackupData, arrSDItem.Folder));
					}
				}
			});
			tspgbLoading.Value = tspgbLoading.Maximum;
			MessageBox.Show("Selected folders deleted...", "Delete All Items", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			toolStripStatusLabel1.Text = "Delete Complete.";
		}
		catch (OperationCanceledException)
		{
			MessageBox.Show("File/Folder delete was cancelled by user...\nSome files/folders may not have been deleted.", "Delete All Items", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			toolStripStatusLabel1.Text = "Delete Cancelled.";
		}
		catch
		{
			MessageBox.Show("File/Folder delete failed!!!\nSome files/folders may not have been deleted.", "Delete All Items", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			toolStripStatusLabel1.Text = "Delete Failed.";
		}
		finally
		{
			tspgbLoading.Visible = false;
		}
	}

	private async Task DeleteSelectedItem(string subFolderName)
	{
		if (!((Form_Main)((Form_SaveData)Owner).Owner).skipDeleteWarnings)
		{
			Form_ApprovalRequired form_ApprovalRequired = new Form_ApprovalRequired();
			form_ApprovalRequired.SetText("This will permanently delete folder '" + subFolderName + "' from '" + pathToBackupData + "'.", bAddAreYouSureMsg: true);
			((Form_Main)((Form_SaveData)Owner).Owner).skipWarningsTemp = false;
			DialogResult dialogResult = form_ApprovalRequired.ShowDialog(this);
			((Form_Main)((Form_SaveData)Owner).Owner).skipDeleteWarnings = ((Form_Main)((Form_SaveData)Owner).Owner).skipWarningsTemp;
			if (dialogResult != DialogResult.Yes)
			{
				toolStripStatusLabel1.Text = "Delete Cancelled.";
				return;
			}
		}
		toolStripStatusLabel1.Text = "Deleting.";
		EnableAllControls(p: false);
		try
		{
			string directory = Path.Combine(pathToBackupData, subFolderName);
			await Task.Run(() => myUtils.DeleteDirectoryRobust(directory));
			MessageBox.Show("Folder '" + subFolderName + "' deleted...", "Delete Selected Item", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			toolStripStatusLabel1.Text = "Delete Complete.";
		}
		catch
		{
			MessageBox.Show("File/Folder delete failed!!!\nSome files/folders may not have been deleted.", "Delete Selected Item", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			toolStripStatusLabel1.Text = "Delete Failed.";
		}
	}

	private async Task DeleteSelectedItems()
	{
		if (!((Form_Main)((Form_SaveData)Owner).Owner).skipDeleteWarnings)
		{
			Form_ApprovalRequired form_ApprovalRequired = new Form_ApprovalRequired();
			form_ApprovalRequired.SetText("This will permanently delete the selected items from the '" + pathToBackupData + "' folder.", bAddAreYouSureMsg: true);
			((Form_Main)((Form_SaveData)Owner).Owner).skipWarningsTemp = false;
			DialogResult dialogResult = form_ApprovalRequired.ShowDialog(this);
			((Form_Main)((Form_SaveData)Owner).Owner).skipDeleteWarnings = ((Form_Main)((Form_SaveData)Owner).Owner).skipWarningsTemp;
			if (dialogResult != DialogResult.Yes)
			{
				toolStripStatusLabel1.Text = "Delete Cancelled.";
				return;
			}
		}
		tspgbLoading.Maximum = lvSavDat.SelectedItems.Count;
		tspgbLoading.Value = 0;
		tspgbLoading.Visible = true;
		toolStripStatusLabel1.Text = "Deleting.";
		EnableAllControls(p: false);
		try
		{
			List<string> foldersToDelete = new List<string>();
			foreach (ListViewItem selectedItem in lvSavDat.SelectedItems)
			{
				int indexOfSDItemFromArray = GetIndexOfSDItemFromArray(selectedItem.SubItems[1].Text);
				SDItem saveDataItemFromIndex = GetSaveDataItemFromIndex(indexOfSDItemFromArray);
				if (saveDataItemFromIndex != null)
				{
					foldersToDelete.Add(saveDataItemFromIndex.Folder);
				}
			}
			await Task.Run(delegate
			{
				foreach (string folder in foldersToDelete)
				{
					myUtils.DeleteDirectoryRobust(Path.Combine(pathToBackupData, folder));
				}
			});
			tspgbLoading.Value = tspgbLoading.Maximum;
			MessageBox.Show("Selected folders deleted...", "Delete Selected Items", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			toolStripStatusLabel1.Text = "Delete Complete.";
		}
		catch (OperationCanceledException)
		{
			MessageBox.Show("File/Folder delete was cancelled by user...\nSome files/folders may not have been deleted.", "Delete Selected Items", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			toolStripStatusLabel1.Text = "Delete Cancelled.";
		}
		catch
		{
			MessageBox.Show("File/Folder delete failed!!!\nSome files/folders may not have been deleted.", "Delete Selected Items", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			toolStripStatusLabel1.Text = "Delete Failed.";
		}
		finally
		{
			tspgbLoading.Visible = false;
		}
	}

	private void EnableAllControls(bool p)
	{
		EnableNonGroupBoxControls(p);
		EnableRestoreControls(p);
		EnableDeleteControls(p);
	}

	private void EnableDeleteControls(bool p)
	{
		if (p)
		{
			if (chkEnableDeletes.Checked)
			{
				if (arrSDItems.Count > 0)
				{
					if (lvSavDat.SelectedItems.Count > 0)
					{
						btnDeleteSelected.Enabled = true;
					}
					else
					{
						btnDeleteSelected.Enabled = false;
					}
					gbDeletes.Enabled = true;
				}
				else
				{
					gbDeletes.Enabled = false;
				}
			}
			else
			{
				gbDeletes.Enabled = false;
			}
		}
		else
		{
			gbDeletes.Enabled = false;
		}
	}

	private void EnableNonGroupBoxControls(bool p)
	{
		txtPath.Enabled = p;
		btnBrowse.Enabled = p;
		lvSavDat.Enabled = p;
		pbxIcon0.Enabled = p;
		txtSDInfo.Enabled = p;
		chkEnableRestores.Enabled = p;
		chkEnableDeletes.Enabled = p;
		btnReturn.Enabled = p;
		btnCancel.Enabled = p;
	}

	private void EnableRestoreControls(bool p)
	{
		if (p)
		{
			if (chkEnableRestores.Checked)
			{
				if (arrSDItems.Count > 0)
				{
					if (lvSavDat.SelectedItems.Count > 0)
					{
						btnRestoreSelected.Enabled = true;
					}
					else
					{
						btnRestoreSelected.Enabled = false;
					}
					gbRestores.Enabled = true;
				}
				else
				{
					gbRestores.Enabled = false;
				}
			}
			else
			{
				gbRestores.Enabled = false;
			}
		}
		else
		{
			gbRestores.Enabled = false;
		}
	}

	private int GetIndexOfSDItemFromArray(string sFolder)
	{
		if (arrSDItems == null)
		{
			return -1;
		}
		string text = sFolder.ToUpperInvariant();
		for (int i = 0; i < arrSDItems.Count; i++)
		{
			if (arrSDItems[i].Folder.ToUpperInvariant() == text)
			{
				return i;
			}
		}
		return -1;
	}

	private SDItem GetSaveDataItemFromIndex(int idx)
	{
		if (idx < 0)
		{
			return null;
		}
		if (idx >= arrSDItems.Count)
		{
			return null;
		}
		return arrSDItems[idx];
	}

	private void PopulateGrid()
	{
		lvSavDat.BeginUpdate();
		lvSavDat.Items.Clear();
		if (arrSDItems != null)
		{
			List<ListViewItem> list = new List<ListViewItem>(arrSDItems.Count);
			foreach (SDItem arrSDItem in arrSDItems)
			{
				string[] items = new string[3]
				{
					arrSDItem.Title,
					arrSDItem.Folder,
					arrSDItem.RelDate.ToShortDateString() + " " + arrSDItem.RelDate.ToLongTimeString()
				};
				list.Add(new ListViewItem(items, arrSDItem.SDInfo.sdiThumbnail_Index));
			}
			lvSavDat.Items.AddRange(list.ToArray());
		}
		lvSavDat.EndUpdate();
		SetGridHeaders();
	}

	private async Task PopulateSDItemsArrayAsync()
	{
		if (arrSDItems != null)
		{
			foreach (SDItem item in arrSDItems)
			{
				item?.SDInfo?.sdiIcon0?.Dispose();
				if (item?.SDInfo != null)
				{
					item.SDInfo.sdiIcon0 = null;
				}
			}
			arrSDItems.Clear();
		}
		else
		{
			arrSDItems = new List<SDItem>();
		}
		ResetImageList();
		_scanThumbs = new List<Image>();
		_scanError = null;
		tspgbLoading.Style = ProgressBarStyle.Marquee;
		tspgbLoading.Enabled = true;
		tspgbLoading.Visible = true;
		toolStripStatusLabel1.Text = "Loading...";
		try
		{
			bool flag = await Task.Run(() => AddSDItems());
			if (!flag)
			{
				if (_scanThumbs != null)
				{
					foreach (Image image in _scanThumbs)
					{
						image?.Dispose();
					}
					_scanThumbs = null;
				}
				arrSDItems.Clear();
				if (Directory.Exists(pathToBackupData))
				{
					string text = "A problem was encountered when reading/refreshing SaveData Items.\nClose open files/folders and try again...\n\n\"" + ((_scanError != null) ? _scanError.Message : "Unknown error") + "\"";
					MessageBox.Show(text, "Problem Reading Data", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
				}
			}
			else if (_scanThumbs != null)
			{
				lvSavDat.BeginUpdate();
				foreach (Image image in _scanThumbs)
				{
					imgLSDThumb.Images.Add(image);
				}
				lvSavDat.EndUpdate();
				_scanThumbs = null;
			}
			arrSDItems.Sort();
		}
		finally
		{
			tspgbLoading.Style = ProgressBarStyle.Blocks;
			tspgbLoading.Visible = false;
			tspgbLoading.Enabled = false;
		}
	}

	private void ReSelectRow(int gridRowToSelect)
	{
		if (gridRowToSelect >= 0 && gridRowToSelect < lvSavDat.Items.Count)
		{
			lvSavDat.Select();
			lvSavDat.Items[gridRowToSelect].Selected = true;
		}
	}

	private void ResetImageList()
	{
		ImageUtil.DisposeImages(imgLSDThumb);
		try
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			using Stream manifestResourceStream = executingAssembly.GetManifestResourceStream("pspHBSortTool.Resources.missing_icon_01.png");
			using Image source = ImageUtil.LoadClone(manifestResourceStream);
			if (source != null)
			{
				imgLSDThumb.Images.Add(source.GetThumbnailImage(72, 40, null, default));
			}
		}
		catch
		{
			MessageBox.Show("Error accessing resources!");
		}
	}

	private async Task RestoreAllItems()
	{
		if (pathToSAVEDATA == pathToBackupData)
		{
			MessageBox.Show("Target folder same as source.\nCopy not possible.", "Restore All Items", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			toolStripStatusLabel1.Text = "Copy Cancelled.";
			return;
		}
		try
		{
			long num = 0L;
			foreach (SDItem arrSDItem in arrSDItems)
			{
				if (arrSDItem != null)
				{
					num += myUtils.getSizeOfFolder(Path.Combine(pathToBackupData, arrSDItem.Folder));
				}
			}
			long availableFreeSpace = myUtils.GetAvailableFreeSpace(pathToSAVEDATA);
			if (num > availableFreeSpace)
			{
				MessageBox.Show("Not enough free space available on target.\nCopy not possible.", "Restore All Items", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				toolStripStatusLabel1.Text = "Copy Cancelled.";
				return;
			}
		}
		catch
		{
			MessageBox.Show("File/Folder copy failed!!!\nSome files/folders may not have been copied.", "Restore All Items", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			toolStripStatusLabel1.Text = "Copy Failed.";
			return;
		}
		if (!((Form_Main)((Form_SaveData)Owner).Owner).skipOverwriteWarnings)
		{
			Form_ApprovalRequired form_ApprovalRequired = new Form_ApprovalRequired();
			form_ApprovalRequired.SetText("This process may overwrite data.", bAddAreYouSureMsg: true);
			((Form_Main)((Form_SaveData)Owner).Owner).skipWarningsTemp = false;
			DialogResult dialogResult = form_ApprovalRequired.ShowDialog(this);
			((Form_Main)((Form_SaveData)Owner).Owner).skipOverwriteWarnings = ((Form_Main)((Form_SaveData)Owner).Owner).skipWarningsTemp;
			if (dialogResult != DialogResult.Yes)
			{
				toolStripStatusLabel1.Text = "Copy Cancelled.";
				return;
			}
		}
		((Form_SaveData)Owner).dataWasRestored = true;
		toolStripStatusLabel1.Text = "Copying.";
		tspgbLoading.Maximum = arrSDItems.Count;
		tspgbLoading.Value = 0;
		tspgbLoading.Visible = true;
		EnableAllControls(p: false);
		try
		{
			await Task.Run(delegate
			{
				foreach (SDItem arrSDItem2 in arrSDItems)
				{
					if (arrSDItem2 != null)
					{
						string text = Path.Combine(pathToBackupData, arrSDItem2.Folder);
						string text2 = Path.Combine(pathToSAVEDATA, arrSDItem2.Folder);
						myUtils.CopyDirectoryReplacing(text, text2);
					}
				}
			});
			tspgbLoading.Value = tspgbLoading.Maximum;
			MessageBox.Show("Selected folders copied...", "Restore All Items", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			toolStripStatusLabel1.Text = "Copy Complete.";
		}
		catch (OperationCanceledException)
		{
			MessageBox.Show("File/Folder copy was cancelled by user...\nSome files/folders may not have been copied.", "Restore All Items", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			toolStripStatusLabel1.Text = "Copy Cancelled.";
		}
		catch
		{
			MessageBox.Show("File/Folder copy failed!!!\nSome files/folders may not have been copied.", "Restore All Items", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			toolStripStatusLabel1.Text = "Copy Failed.";
			return;
		}
		finally
		{
			tspgbLoading.Visible = false;
			EnableAllControls(p: true);
		}
	}

	private async Task RestoreSelectedItem(string subFolderName)
	{
		string text = Path.Combine(pathToBackupData, subFolderName);
		string text2 = Path.Combine(pathToSAVEDATA, subFolderName);
		if (text2 == text)
		{
			MessageBox.Show("Target folder same as source.\nCopy not possible.", "Restore Selected Item", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			toolStripStatusLabel1.Text = "Copy Cancelled.";
			return;
		}
		try
		{
			long sizeOfFolder = myUtils.getSizeOfFolder(text);
			long availableFreeSpace = myUtils.GetAvailableFreeSpace(text2);
			if (sizeOfFolder > availableFreeSpace)
			{
				MessageBox.Show("Not enough free space available on target.\nCopy not possible.", "Restore Selected Item", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				toolStripStatusLabel1.Text = "Copy Cancelled.";
				return;
			}
		}
		catch
		{
			MessageBox.Show("File/Folder copy failed!!!\nSome files/folders may not have been copied.", "Restore Selected Item", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			toolStripStatusLabel1.Text = "Copy Failed.";
			return;
		}
		if (!((Form_Main)((Form_SaveData)Owner).Owner).skipOverwriteWarnings)
		{
			Form_ApprovalRequired form_ApprovalRequired = new Form_ApprovalRequired();
			form_ApprovalRequired.SetText("This process may overwrite data.", bAddAreYouSureMsg: true);
			((Form_Main)((Form_SaveData)Owner).Owner).skipWarningsTemp = false;
			DialogResult dialogResult = form_ApprovalRequired.ShowDialog(this);
			((Form_Main)((Form_SaveData)Owner).Owner).skipOverwriteWarnings = ((Form_Main)((Form_SaveData)Owner).Owner).skipWarningsTemp;
			if (dialogResult != DialogResult.Yes)
			{
				toolStripStatusLabel1.Text = "Copy Cancelled.";
				return;
			}
		}
		((Form_SaveData)Owner).dataWasRestored = true;
		toolStripStatusLabel1.Text = "Copying.";
		EnableAllControls(p: false);
		try
		{
			await Task.Run(() => myUtils.CopyDirectoryReplacing(text, text2));
			MessageBox.Show("SAVEDATA\\" + subFolderName + " folder copied...", "Restore Selected Item", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			toolStripStatusLabel1.Text = "Copy Complete.";
		}
		catch (OperationCanceledException)
		{
			MessageBox.Show("File/Folder copy was cancelled by user...\nSome files/folders may not have been copied.", "Restore Selected Item", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			toolStripStatusLabel1.Text = "Copy Cancelled.";
		}
		catch
		{
			MessageBox.Show("File/Folder copy failed!!!\nSome files/folders may not have been copied.", "Restore Selected Item", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			toolStripStatusLabel1.Text = "Copy Failed.";
			return;
		}
		finally
		{
			EnableAllControls(p: true);
		}
	}

	private async Task RestoreSelectedItems()
	{
		if (pathToSAVEDATA == pathToBackupData)
		{
			MessageBox.Show("Target folder same as source.\nCopy not possible.", "Restore Selected Items", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			toolStripStatusLabel1.Text = "Copy Cancelled.";
			return;
		}
		try
		{
			long num = 0L;
			foreach (ListViewItem selectedItem in lvSavDat.SelectedItems)
			{
				int indexOfSDItemFromArray = GetIndexOfSDItemFromArray(selectedItem.SubItems[1].Text);
				SDItem saveDataItemFromIndex = GetSaveDataItemFromIndex(indexOfSDItemFromArray);
				if (saveDataItemFromIndex != null)
				{
					num += myUtils.getSizeOfFolder(Path.Combine(pathToBackupData, saveDataItemFromIndex.Folder));
				}
			}
			long availableFreeSpace = myUtils.GetAvailableFreeSpace(pathToSAVEDATA);
			if (num > availableFreeSpace)
			{
				MessageBox.Show("Not enough free space available on target.\nCopy not possible.", "Restore Selected Items", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				toolStripStatusLabel1.Text = "Copy Cancelled.";
				return;
			}
		}
		catch
		{
			MessageBox.Show("File/Folder copy failed!!!\nSome files/folders may not have been copied.", "Restore Selected Items", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			toolStripStatusLabel1.Text = "Copy Failed.";
			return;
		}
		if (!((Form_Main)((Form_SaveData)Owner).Owner).skipOverwriteWarnings)
		{
			Form_ApprovalRequired form_ApprovalRequired = new Form_ApprovalRequired();
			form_ApprovalRequired.SetText("This process may overwrite data.", bAddAreYouSureMsg: true);
			((Form_Main)((Form_SaveData)Owner).Owner).skipWarningsTemp = false;
			DialogResult dialogResult = form_ApprovalRequired.ShowDialog(this);
			((Form_Main)((Form_SaveData)Owner).Owner).skipOverwriteWarnings = ((Form_Main)((Form_SaveData)Owner).Owner).skipWarningsTemp;
			if (dialogResult != DialogResult.Yes)
			{
				toolStripStatusLabel1.Text = "Copy Cancelled.";
				return;
			}
		}
		((Form_SaveData)Owner).dataWasRestored = true;
		toolStripStatusLabel1.Text = "Copying.";
		tspgbLoading.Maximum = lvSavDat.SelectedItems.Count;
		tspgbLoading.Value = 0;
		tspgbLoading.Visible = true;
		EnableAllControls(p: false);
		try
		{
			List<string> foldersToCopy = new List<string>();
			foreach (ListViewItem selectedItem2 in lvSavDat.SelectedItems)
			{
				int indexOfSDItemFromArray2 = GetIndexOfSDItemFromArray(selectedItem2.SubItems[1].Text);
				SDItem saveDataItemFromIndex2 = GetSaveDataItemFromIndex(indexOfSDItemFromArray2);
				if (saveDataItemFromIndex2 != null)
				{
					foldersToCopy.Add(saveDataItemFromIndex2.Folder);
				}
			}
			await Task.Run(delegate
			{
				foreach (string folder in foldersToCopy)
				{
					string text = Path.Combine(pathToBackupData, folder);
					string text2 = Path.Combine(pathToSAVEDATA, folder);
					myUtils.CopyDirectoryReplacing(text, text2);
				}
			});
			tspgbLoading.Value = tspgbLoading.Maximum;
			MessageBox.Show("Selected folders copied...", "Restore Selected Items", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			toolStripStatusLabel1.Text = "Copy Complete.";
		}
		catch (OperationCanceledException)
		{
			MessageBox.Show("File/Folder copy was cancelled by user...\nSome files/folders may not have been copied.", "Restore Selected Items", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			toolStripStatusLabel1.Text = "Copy Cancelled.";
		}
		catch
		{
			MessageBox.Show("File/Folder copy failed!!!\nSome files/folders may not have been copied.", "Restore Selected Items", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			toolStripStatusLabel1.Text = "Copy Failed.";
			return;
		}
		finally
		{
			tspgbLoading.Visible = false;
			EnableAllControls(p: true);
		}
	}

	private void SetGridHeaders()
	{
		lvSavDat.Columns[0].Text = "Title";
		lvSavDat.Columns[1].Text = "Folder";
		lvSavDat.Columns[2].Text = "(Relevant) Date";
		if (currentSortColumn > -1 && currentSortColumn < lvSavDat.Columns.Count)
		{
			if (currentSortOrder == mySortOrder.Ascending)
			{
				lvSavDat.Columns[currentSortColumn].Text += " [>]";
			}
			else
			{
				lvSavDat.Columns[currentSortColumn].Text += " [<]";
			}
		}
	}

	private void ShowScreenInfo()
	{
		int index = lvSavDat.FocusedItem.Index;
		ListViewItem listViewItem = lvSavDat.Items[index];
		int indexOfSDItemFromArray = GetIndexOfSDItemFromArray(listViewItem.SubItems[1].Text);
		SDItem saveDataItemFromIndex = GetSaveDataItemFromIndex(indexOfSDItemFromArray);
		if (saveDataItemFromIndex != null)
		{
			pbxIcon0.Image = saveDataItemFromIndex.SDInfo.sdiIcon0;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(saveDataItemFromIndex.SDInfo.sdiParamSfo.SDTitle);
			stringBuilder.Append("\n----\n");
			stringBuilder.Append(saveDataItemFromIndex.SDInfo.sdiParamSfo.SDDetail);
			stringBuilder.Replace("\r\n", "\n");
			stringBuilder.Replace("\r", "\n");
			stringBuilder.Replace("\n", "\r\n");
			txtSDInfo.Text = stringBuilder.ToString();
		}
	}

	private void SortSaveDataArray()
	{
		switch (currentSortColumn)
		{
		case 0:
			SortSaveDataArrayByTitle(currentSortOrder);
			break;
		case 1:
			SortSaveDataArrayByFolder(currentSortOrder);
			break;
		case 2:
			SortSaveDataArrayByRelevantDate(currentSortOrder);
			break;
		}
	}

	private void SortSaveDataArrayByFolder(mySortOrder mso)
	{
		myUtils.SortByKey(arrSDItems, (SDItem sdi) => sdi.Folder.ToUpperInvariant(), mso == mySortOrder.Ascending);
	}

	private void SortSaveDataArrayByRelevantDate(mySortOrder mso)
	{
		myUtils.SortByKey(arrSDItems, (SDItem sdi) => sdi.RelDate, mso == mySortOrder.Ascending);
	}

	private void SortSaveDataArrayByTitle(mySortOrder mso)
	{
		myUtils.SortByKey(arrSDItems, (SDItem sdi) => sdi.Title.ToUpperInvariant(), mso == mySortOrder.Ascending);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (arrSDItems != null)
			{
				foreach (SDItem item in arrSDItems)
				{
					item?.SDInfo?.sdiIcon0?.Dispose();
				}
			}
			if (_scanThumbs != null)
			{
				foreach (Image image in _scanThumbs)
				{
					image?.Dispose();
				}
				_scanThumbs = null;
			}
			ImageUtil.DisposeImages(imgLSDThumb);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pspHBSortTool.Form_RestoreSaveData));
		this.statusStrip1 = new System.Windows.Forms.StatusStrip();
		this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
		this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
		this.tspgbLoading = new System.Windows.Forms.ToolStripProgressBar();
		this.lvSavDat = new System.Windows.Forms.ListView();
		this.chTitle = new System.Windows.Forms.ColumnHeader();
		this.chFolder = new System.Windows.Forms.ColumnHeader();
		this.chDate = new System.Windows.Forms.ColumnHeader();
		this.imgLSDThumb = new System.Windows.Forms.ImageList(this.components);
		this.btnReturn = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.pbxIcon0 = new System.Windows.Forms.PictureBox();
		this.txtSDInfo = new System.Windows.Forms.TextBox();
		this.gbDeletes = new System.Windows.Forms.GroupBox();
		this.btnDeleteAll = new System.Windows.Forms.Button();
		this.btnDeleteSelected = new System.Windows.Forms.Button();
		this.chkEnableDeletes = new System.Windows.Forms.CheckBox();
		this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
		this.chkEnableRestores = new System.Windows.Forms.CheckBox();
		this.gbRestores = new System.Windows.Forms.GroupBox();
		this.btnRestoreAll = new System.Windows.Forms.Button();
		this.btnRestoreSelected = new System.Windows.Forms.Button();
		this.txtPath = new System.Windows.Forms.TextBox();
		this.btnBrowse = new System.Windows.Forms.Button();
		this.statusStrip1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pbxIcon0).BeginInit();
		this.gbDeletes.SuspendLayout();
		this.gbRestores.SuspendLayout();
		base.SuspendLayout();
		this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.toolStripStatusLabel1, this.toolStripStatusLabel2, this.tspgbLoading });
		this.statusStrip1.Location = new System.Drawing.Point(0, 389);
		this.statusStrip1.Name = "statusStrip1";
		this.statusStrip1.Size = new System.Drawing.Size(676, 22);
		this.statusStrip1.SizingGrip = false;
		this.statusStrip1.TabIndex = 11;
		this.statusStrip1.Text = "statusStrip1";
		this.toolStripStatusLabel1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
		this.toolStripStatusLabel1.Size = new System.Drawing.Size(56, 17);
		this.toolStripStatusLabel1.Text = "Loading...";
		this.toolStripStatusLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
		this.toolStripStatusLabel2.Size = new System.Drawing.Size(605, 17);
		this.toolStripStatusLabel2.Spring = true;
		this.tspgbLoading.Enabled = false;
		this.tspgbLoading.Maximum = 20;
		this.tspgbLoading.Name = "tspgbLoading";
		this.tspgbLoading.Size = new System.Drawing.Size(150, 16);
		this.tspgbLoading.Step = 1;
		this.tspgbLoading.Visible = false;
		this.lvSavDat.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lvSavDat.AutoArrange = false;
		this.lvSavDat.Columns.AddRange(new System.Windows.Forms.ColumnHeader[3] { this.chTitle, this.chFolder, this.chDate });
		this.lvSavDat.FullRowSelect = true;
		this.lvSavDat.GridLines = true;
		this.lvSavDat.Location = new System.Drawing.Point(12, 41);
		this.lvSavDat.Name = "lvSavDat";
		this.lvSavDat.Size = new System.Drawing.Size(480, 327);
		this.lvSavDat.SmallImageList = this.imgLSDThumb;
		this.lvSavDat.TabIndex = 2;
		this.lvSavDat.UseCompatibleStateImageBehavior = false;
		this.lvSavDat.View = System.Windows.Forms.View.Details;
		this.lvSavDat.SelectedIndexChanged += new System.EventHandler(this.lvSavDat_SelectedIndexChanged);
		this.lvSavDat.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.lvSavDat_ColumnClick);
		this.lvSavDat.KeyUp += new System.Windows.Forms.KeyEventHandler(this.lvSavDat_KeyUp);
		this.lvSavDat.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lvSavDat_KeyDown);
		this.lvSavDat.Click += new System.EventHandler(this.lvSavDat_Click);
		this.chTitle.Text = "Title";
		this.chTitle.Width = 200;
		this.chFolder.Text = "Folder";
		this.chFolder.Width = 130;
		this.chDate.Text = "(Relevant) Date";
		this.chDate.Width = 120;
		this.imgLSDThumb.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
		this.imgLSDThumb.ImageSize = new System.Drawing.Size(72, 40);
		this.imgLSDThumb.TransparentColor = System.Drawing.Color.Transparent;
		this.btnReturn.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnReturn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnReturn.Location = new System.Drawing.Point(498, 343);
		this.btnReturn.Name = "btnReturn";
		this.btnReturn.Size = new System.Drawing.Size(150, 25);
		this.btnReturn.TabIndex = 9;
		this.btnReturn.Text = "Return";
		this.btnReturn.UseVisualStyleBackColor = true;
		this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Location = new System.Drawing.Point(535, 355);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(75, 23);
		this.btnCancel.TabIndex = 10;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Visible = false;
		this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
		this.pbxIcon0.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.pbxIcon0.BackColor = System.Drawing.Color.Black;
		this.pbxIcon0.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this.pbxIcon0.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.pbxIcon0.ErrorImage = pspHBSortTool.Properties.Resources.missing_icon_01;
		this.pbxIcon0.Image = pspHBSortTool.Properties.Resources.missing_icon_01;
		this.pbxIcon0.Location = new System.Drawing.Point(498, 12);
		this.pbxIcon0.Name = "pbxIcon0";
		this.pbxIcon0.Padding = new System.Windows.Forms.Padding(2);
		this.pbxIcon0.Size = new System.Drawing.Size(150, 86);
		this.pbxIcon0.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
		this.pbxIcon0.TabIndex = 6;
		this.pbxIcon0.TabStop = false;
		this.txtSDInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.txtSDInfo.Location = new System.Drawing.Point(498, 104);
		this.txtSDInfo.Multiline = true;
		this.txtSDInfo.Name = "txtSDInfo";
		this.txtSDInfo.ReadOnly = true;
		this.txtSDInfo.Size = new System.Drawing.Size(150, 86);
		this.txtSDInfo.TabIndex = 3;
		this.gbDeletes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.gbDeletes.Controls.Add(this.btnDeleteAll);
		this.gbDeletes.Controls.Add(this.btnDeleteSelected);
		this.gbDeletes.Enabled = false;
		this.gbDeletes.Location = new System.Drawing.Point(498, 287);
		this.gbDeletes.Name = "gbDeletes";
		this.gbDeletes.Size = new System.Drawing.Size(147, 48);
		this.gbDeletes.TabIndex = 7;
		this.gbDeletes.TabStop = false;
		this.gbDeletes.Text = "Delete Items";
		this.btnDeleteAll.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnDeleteAll.Location = new System.Drawing.Point(84, 17);
		this.btnDeleteAll.Name = "btnDeleteAll";
		this.btnDeleteAll.Size = new System.Drawing.Size(57, 25);
		this.btnDeleteAll.TabIndex = 1;
		this.btnDeleteAll.Text = "All";
		this.btnDeleteAll.UseVisualStyleBackColor = true;
		this.btnDeleteAll.Click += new System.EventHandler(this.btnDeleteAll_Click);
		this.btnDeleteSelected.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnDeleteSelected.Location = new System.Drawing.Point(6, 17);
		this.btnDeleteSelected.Name = "btnDeleteSelected";
		this.btnDeleteSelected.Size = new System.Drawing.Size(72, 25);
		this.btnDeleteSelected.TabIndex = 0;
		this.btnDeleteSelected.Text = "Selected";
		this.btnDeleteSelected.UseVisualStyleBackColor = true;
		this.btnDeleteSelected.Click += new System.EventHandler(this.btnDeleteSelected_Click);
		this.chkEnableDeletes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.chkEnableDeletes.AutoSize = true;
		this.chkEnableDeletes.Location = new System.Drawing.Point(584, 197);
		this.chkEnableDeletes.Name = "chkEnableDeletes";
		this.chkEnableDeletes.Size = new System.Drawing.Size(62, 30);
		this.chkEnableDeletes.TabIndex = 5;
		this.chkEnableDeletes.Text = "Enable\r\nDeletes";
		this.chkEnableDeletes.UseVisualStyleBackColor = true;
		this.chkEnableDeletes.CheckedChanged += new System.EventHandler(this.chkEnableDeletes_CheckedChanged);
		this.chkEnableRestores.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.chkEnableRestores.AutoSize = true;
		this.chkEnableRestores.Checked = true;
		this.chkEnableRestores.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkEnableRestores.Location = new System.Drawing.Point(503, 197);
		this.chkEnableRestores.Name = "chkEnableRestores";
		this.chkEnableRestores.Size = new System.Drawing.Size(68, 30);
		this.chkEnableRestores.TabIndex = 4;
		this.chkEnableRestores.Text = "Enable\r\nRestores";
		this.chkEnableRestores.UseVisualStyleBackColor = true;
		this.chkEnableRestores.CheckedChanged += new System.EventHandler(this.chkEnableRestores_CheckedChanged);
		this.gbRestores.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.gbRestores.Controls.Add(this.btnRestoreAll);
		this.gbRestores.Controls.Add(this.btnRestoreSelected);
		this.gbRestores.Enabled = false;
		this.gbRestores.Location = new System.Drawing.Point(498, 233);
		this.gbRestores.Name = "gbRestores";
		this.gbRestores.Size = new System.Drawing.Size(147, 48);
		this.gbRestores.TabIndex = 6;
		this.gbRestores.TabStop = false;
		this.gbRestores.Text = "Restore Items";
		this.btnRestoreAll.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnRestoreAll.Location = new System.Drawing.Point(84, 17);
		this.btnRestoreAll.Name = "btnRestoreAll";
		this.btnRestoreAll.Size = new System.Drawing.Size(57, 25);
		this.btnRestoreAll.TabIndex = 1;
		this.btnRestoreAll.Text = "All";
		this.btnRestoreAll.UseVisualStyleBackColor = true;
		this.btnRestoreAll.Click += new System.EventHandler(this.btnRestoreAll_Click);
		this.btnRestoreSelected.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnRestoreSelected.Location = new System.Drawing.Point(6, 17);
		this.btnRestoreSelected.Name = "btnRestoreSelected";
		this.btnRestoreSelected.Size = new System.Drawing.Size(72, 25);
		this.btnRestoreSelected.TabIndex = 0;
		this.btnRestoreSelected.Text = "Selected";
		this.btnRestoreSelected.UseVisualStyleBackColor = true;
		this.btnRestoreSelected.Click += new System.EventHandler(this.btnRestoreSelected_Click);
		this.txtPath.Location = new System.Drawing.Point(12, 12);
		this.txtPath.Name = "txtPath";
		this.txtPath.ReadOnly = true;
		this.txtPath.Size = new System.Drawing.Size(421, 20);
		this.txtPath.TabIndex = 0;
		this.btnBrowse.Location = new System.Drawing.Point(439, 12);
		this.btnBrowse.Name = "btnBrowse";
		this.btnBrowse.Size = new System.Drawing.Size(53, 23);
		this.btnBrowse.TabIndex = 1;
		this.btnBrowse.Text = "Browse";
		this.btnBrowse.UseVisualStyleBackColor = true;
		this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.btnCancel;
		base.ClientSize = new System.Drawing.Size(676, 411);
		base.Controls.Add(this.btnBrowse);
		base.Controls.Add(this.txtPath);
		base.Controls.Add(this.chkEnableDeletes);
		base.Controls.Add(this.chkEnableRestores);
		base.Controls.Add(this.gbDeletes);
		base.Controls.Add(this.gbRestores);
		base.Controls.Add(this.txtSDInfo);
		base.Controls.Add(this.pbxIcon0);
		base.Controls.Add(this.btnReturn);
		base.Controls.Add(this.lvSavDat);
		base.Controls.Add(this.statusStrip1);
		base.Controls.Add(this.btnCancel);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(684, 445);
		base.Name = "Form_RestoreSaveData";
		base.ShowInTaskbar = false;
		this.Text = "RestoreSaveData Tool";
		base.Load += new System.EventHandler(this.Form_RestoreSaveData_Load);
		this.statusStrip1.ResumeLayout(false);
		this.statusStrip1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pbxIcon0).EndInit();
		this.gbDeletes.ResumeLayout(false);
		this.gbRestores.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
