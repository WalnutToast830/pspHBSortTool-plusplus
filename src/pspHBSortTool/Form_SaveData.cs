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

public class Form_SaveData : Form
{
	private List<Image> _scanThumbs;

	private Exception _scanError;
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

	private GroupBox gbBackups;

	private Button btnBackupAll;

	private Button btnBackupSelected;

	private GroupBox gbDeletes;

	private Button btnDeleteAll;

	private Button btnDeleteSelected;

	private CheckBox chkEnableBackups;

	private CheckBox chkEnableDeletes;

	private FolderBrowserDialog folderBrowserDialog1;

	private GroupBox gbRestores;

	private Button btnRestoreTool;

	private ToolStripStatusLabel toolStripStatusLabel2;

	private ToolStripProgressBar tspgbLoading;

	private List<SDItem> arrSDItems = new List<SDItem>();

	internal string pathToSAVEDATA = "";

	private int currentSortColumn = -1;

	private mySortOrder currentSortOrder;

	internal bool dataWasRestored;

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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pspHBSortTool.Form_SaveData));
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
		this.gbBackups = new System.Windows.Forms.GroupBox();
		this.btnBackupAll = new System.Windows.Forms.Button();
		this.btnBackupSelected = new System.Windows.Forms.Button();
		this.gbDeletes = new System.Windows.Forms.GroupBox();
		this.btnDeleteAll = new System.Windows.Forms.Button();
		this.btnDeleteSelected = new System.Windows.Forms.Button();
		this.chkEnableBackups = new System.Windows.Forms.CheckBox();
		this.chkEnableDeletes = new System.Windows.Forms.CheckBox();
		this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
		this.gbRestores = new System.Windows.Forms.GroupBox();
		this.btnRestoreTool = new System.Windows.Forms.Button();
		this.statusStrip1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pbxIcon0).BeginInit();
		this.gbBackups.SuspendLayout();
		this.gbDeletes.SuspendLayout();
		this.gbRestores.SuspendLayout();
		base.SuspendLayout();
		this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.toolStripStatusLabel1, this.toolStripStatusLabel2, this.tspgbLoading });
		this.statusStrip1.Location = new System.Drawing.Point(0, 438);
		this.statusStrip1.Name = "statusStrip1";
		this.statusStrip1.Size = new System.Drawing.Size(668, 22);
		this.statusStrip1.SizingGrip = false;
		this.statusStrip1.TabIndex = 3;
		this.statusStrip1.Text = "statusStrip1";
		this.toolStripStatusLabel1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
		this.toolStripStatusLabel1.Size = new System.Drawing.Size(59, 17);
		this.toolStripStatusLabel1.Text = "Loading...";
		this.toolStripStatusLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
		this.toolStripStatusLabel2.Size = new System.Drawing.Size(594, 17);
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
		this.lvSavDat.Location = new System.Drawing.Point(12, 12);
		this.lvSavDat.Name = "lvSavDat";
		this.lvSavDat.Size = new System.Drawing.Size(480, 409);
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
		this.btnReturn.Location = new System.Drawing.Point(498, 396);
		this.btnReturn.Name = "btnReturn";
		this.btnReturn.Size = new System.Drawing.Size(150, 25);
		this.btnReturn.TabIndex = 1;
		this.btnReturn.Text = "Return";
		this.btnReturn.UseVisualStyleBackColor = true;
		this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Location = new System.Drawing.Point(535, 408);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(75, 23);
		this.btnCancel.TabIndex = 4;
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
		this.txtSDInfo.TabIndex = 8;
		this.gbBackups.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.gbBackups.Controls.Add(this.btnBackupAll);
		this.gbBackups.Controls.Add(this.btnBackupSelected);
		this.gbBackups.Enabled = false;
		this.gbBackups.Location = new System.Drawing.Point(498, 233);
		this.gbBackups.Name = "gbBackups";
		this.gbBackups.Size = new System.Drawing.Size(147, 48);
		this.gbBackups.TabIndex = 10;
		this.gbBackups.TabStop = false;
		this.gbBackups.Text = "Backup Items";
		this.btnBackupAll.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnBackupAll.Location = new System.Drawing.Point(84, 17);
		this.btnBackupAll.Name = "btnBackupAll";
		this.btnBackupAll.Size = new System.Drawing.Size(57, 25);
		this.btnBackupAll.TabIndex = 9;
		this.btnBackupAll.Text = "All";
		this.btnBackupAll.UseVisualStyleBackColor = true;
		this.btnBackupAll.Click += new System.EventHandler(this.btnBackupAll_Click);
		this.btnBackupSelected.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnBackupSelected.Location = new System.Drawing.Point(6, 17);
		this.btnBackupSelected.Name = "btnBackupSelected";
		this.btnBackupSelected.Size = new System.Drawing.Size(72, 25);
		this.btnBackupSelected.TabIndex = 8;
		this.btnBackupSelected.Text = "Selected";
		this.btnBackupSelected.UseVisualStyleBackColor = true;
		this.btnBackupSelected.Click += new System.EventHandler(this.btnBackupSelected_Click);
		this.gbDeletes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.gbDeletes.Controls.Add(this.btnDeleteAll);
		this.gbDeletes.Controls.Add(this.btnDeleteSelected);
		this.gbDeletes.Enabled = false;
		this.gbDeletes.Location = new System.Drawing.Point(498, 341);
		this.gbDeletes.Name = "gbDeletes";
		this.gbDeletes.Size = new System.Drawing.Size(147, 48);
		this.gbDeletes.TabIndex = 11;
		this.gbDeletes.TabStop = false;
		this.gbDeletes.Text = "Delete Items";
		this.btnDeleteAll.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnDeleteAll.Location = new System.Drawing.Point(84, 17);
		this.btnDeleteAll.Name = "btnDeleteAll";
		this.btnDeleteAll.Size = new System.Drawing.Size(57, 25);
		this.btnDeleteAll.TabIndex = 9;
		this.btnDeleteAll.Text = "All";
		this.btnDeleteAll.UseVisualStyleBackColor = true;
		this.btnDeleteAll.Click += new System.EventHandler(this.btnDeleteAll_Click);
		this.btnDeleteSelected.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnDeleteSelected.Location = new System.Drawing.Point(6, 17);
		this.btnDeleteSelected.Name = "btnDeleteSelected";
		this.btnDeleteSelected.Size = new System.Drawing.Size(72, 25);
		this.btnDeleteSelected.TabIndex = 8;
		this.btnDeleteSelected.Text = "Selected";
		this.btnDeleteSelected.UseVisualStyleBackColor = true;
		this.btnDeleteSelected.Click += new System.EventHandler(this.btnDeleteSelected_Click);
		this.chkEnableBackups.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.chkEnableBackups.AutoSize = true;
		this.chkEnableBackups.Checked = true;
		this.chkEnableBackups.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkEnableBackups.Enabled = false;
		this.chkEnableBackups.Location = new System.Drawing.Point(503, 197);
		this.chkEnableBackups.Name = "chkEnableBackups";
		this.chkEnableBackups.Size = new System.Drawing.Size(68, 30);
		this.chkEnableBackups.TabIndex = 12;
		this.chkEnableBackups.Text = "Enable\r\nBackups";
		this.chkEnableBackups.UseVisualStyleBackColor = true;
		this.chkEnableBackups.CheckedChanged += new System.EventHandler(this.chkEnableBackups_CheckedChanged);
		this.chkEnableDeletes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.chkEnableDeletes.AutoSize = true;
		this.chkEnableDeletes.Enabled = false;
		this.chkEnableDeletes.Location = new System.Drawing.Point(584, 197);
		this.chkEnableDeletes.Name = "chkEnableDeletes";
		this.chkEnableDeletes.Size = new System.Drawing.Size(62, 30);
		this.chkEnableDeletes.TabIndex = 12;
		this.chkEnableDeletes.Text = "Enable\r\nDeletes";
		this.chkEnableDeletes.UseVisualStyleBackColor = true;
		this.chkEnableDeletes.CheckedChanged += new System.EventHandler(this.chkEnableDeletes_CheckedChanged);
		this.gbRestores.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.gbRestores.Controls.Add(this.btnRestoreTool);
		this.gbRestores.Enabled = false;
		this.gbRestores.Location = new System.Drawing.Point(498, 287);
		this.gbRestores.Name = "gbRestores";
		this.gbRestores.Size = new System.Drawing.Size(147, 48);
		this.gbRestores.TabIndex = 11;
		this.gbRestores.TabStop = false;
		this.gbRestores.Text = "Restore Items";
		this.btnRestoreTool.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnRestoreTool.Location = new System.Drawing.Point(6, 17);
		this.btnRestoreTool.Name = "btnRestoreTool";
		this.btnRestoreTool.Size = new System.Drawing.Size(135, 25);
		this.btnRestoreTool.TabIndex = 8;
		this.btnRestoreTool.Text = "Restore From Backup";
		this.btnRestoreTool.UseVisualStyleBackColor = true;
		this.btnRestoreTool.Click += new System.EventHandler(this.btnRestoreTool_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.btnCancel;
		base.ClientSize = new System.Drawing.Size(668, 460);
		base.Controls.Add(this.chkEnableDeletes);
		base.Controls.Add(this.chkEnableBackups);
		base.Controls.Add(this.gbRestores);
		base.Controls.Add(this.gbDeletes);
		base.Controls.Add(this.gbBackups);
		base.Controls.Add(this.txtSDInfo);
		base.Controls.Add(this.pbxIcon0);
		base.Controls.Add(this.btnReturn);
		base.Controls.Add(this.lvSavDat);
		base.Controls.Add(this.statusStrip1);
		base.Controls.Add(this.btnCancel);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(684, 498);
		base.Name = "Form_SaveData";
		base.ShowInTaskbar = false;
		this.Text = "SaveData Tool";
		base.Load += new System.EventHandler(this.Form_SaveData_Load);
		this.statusStrip1.ResumeLayout(false);
		this.statusStrip1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pbxIcon0).EndInit();
		this.gbBackups.ResumeLayout(false);
		this.gbDeletes.ResumeLayout(false);
		this.gbRestores.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public Form_SaveData()
	{
		InitializeComponent();
	}

	private async void Form_SaveData_Load(object sender, EventArgs e)
	{
		Cursor = Cursors.WaitCursor;
		btnCancel.Location = btnReturn.Location;
		btnCancel.Width = btnReturn.Width - 2;
		btnCancel.Height = btnReturn.Height - 2;
		btnCancel.SendToBack();
		btnCancel.Visible = true;
		CancelButton = btnCancel;
		EnableAllControls(p: false);
		pathToSAVEDATA = ((Form_Main)Owner).driveText + "PSP\\SAVEDATA";
		Visible = true;
		await PopulateSDItemsArrayAsync();
		PopulateGrid();
		EnableAllControls(p: true);
		toolStripStatusLabel1.Text = arrSDItems.Count + ((arrSDItems.Count == 1) ? " item" : " items") + " found.";
		Cursor = Cursors.Default;
	}

	private async void btnBackupAll_Click(object sender, EventArgs e)
	{
		if (arrSDItems.Count > 0)
		{
			Cursor = Cursors.WaitCursor;
			lvSavDat.SelectedIndices.Clear();
			await BackupAllItems();
			Cursor = Cursors.Default;
		}
	}

	private async void btnBackupSelected_Click(object sender, EventArgs e)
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
				await BackupSelectedItem(saveDataItemFromIndex.Folder);
				lvSavDat.Select();
				lvSavDat.Items[index].Selected = true;
			}
			Cursor = Cursors.Default;
		}
		else if (lvSavDat.SelectedIndices.Count > 1)
		{
			Cursor = Cursors.WaitCursor;
			await BackupSelectedItems();
			lvSavDat.Select();
			Cursor = Cursors.Default;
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

	private async void btnRestoreTool_Click(object sender, EventArgs e)
	{
		dataWasRestored = false;
		Form_RestoreSaveData form_RestoreSaveData = new Form_RestoreSaveData();
		form_RestoreSaveData.StartPosition = FormStartPosition.CenterParent;
		form_RestoreSaveData.ShowDialog(this);
		if (dataWasRestored)
		{
			Cursor = Cursors.WaitCursor;
			await PopulateSDItemsArrayAsync();
			PopulateGrid();
			EnableAllControls(p: true);
			Cursor = Cursors.Default;
		}
	}

	private void btnReturn_Click(object sender, EventArgs e)
	{
		Dispose();
	}

	private void chkEnableBackups_CheckedChanged(object sender, EventArgs e)
	{
		EnableBackupControls(chkEnableBackups.Checked);
		EnableRestoreControls(chkEnableBackups.Checked);
		lvSavDat.Select();
	}

	private void chkEnableDeletes_CheckedChanged(object sender, EventArgs e)
	{
		EnableDeleteControls(chkEnableDeletes.Checked);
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
			if (!gbDeletes.Enabled || !btnDeleteSelected.Enabled)
			{
				return;
			}
			if (lvSavDat.SelectedIndices.Count == 1)
			{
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
			}
			else if (lvSavDat.SelectedIndices.Count > 1)
			{
				await DeleteSelectedItems();
				await PopulateSDItemsArrayAsync();
				PopulateGrid();
				EnableAllControls(p: true);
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
		EnableBackupControls(p: true);
		EnableDeleteControls(p: true);
	}

	private bool AddSDItems()
	{
		string path = pathToSAVEDATA;
		if (!Directory.Exists(path))
		{
			return false;
		}
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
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
						FileStream fileStream2;
						using (fileStream2 = files2[0].OpenRead())
						{
							if (fileStream2 != null && DecodeSDParamSfo(fileStream2, out var sdParamSfo))
							{
								sDItem.SDInfo.sdiParamSfo = sdParamSfo;
							}
							fileStream2.Close();
						}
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

	private async Task BackupAllItems()
	{
		DialogResult dialogResult = folderBrowserDialog1.ShowDialog(this);
		if (dialogResult == DialogResult.OK)
		{
			string selectedPath = folderBrowserDialog1.SelectedPath;
			if (!(selectedPath == pathToSAVEDATA))
			{
				try
				{
					long num = 0L;
					foreach (SDItem arrSDItem in arrSDItems)
					{
						if (arrSDItem != null)
						{
							num += myUtils.getSizeOfFolder(Path.Combine(pathToSAVEDATA, arrSDItem.Folder));
						}
					}
					long availableFreeSpace = myUtils.GetAvailableFreeSpace(selectedPath);
					if (num > availableFreeSpace)
					{
						MessageBox.Show("Not enough free space available on target.\nCopy not possible.", "Backup All Items", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						toolStripStatusLabel1.Text = "Copy Cancelled.";
						return;
					}
				}
				catch
				{
					MessageBox.Show("File/Folder copy failed!!!\nSome files/folders may not have been copied.", "Backup All Items", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					toolStripStatusLabel1.Text = "Copy Failed.";
					return;
				}
				if (!((Form_Main)Owner).skipOverwriteWarnings)
				{
					Form_ApprovalRequired form_ApprovalRequired = new Form_ApprovalRequired();
					form_ApprovalRequired.SetText("This process may overwrite data.", bAddAreYouSureMsg: true);
					((Form_Main)Owner).skipWarningsTemp = false;
					DialogResult dialogResult2 = form_ApprovalRequired.ShowDialog(this);
					((Form_Main)Owner).skipOverwriteWarnings = ((Form_Main)Owner).skipWarningsTemp;
					if (dialogResult2 != DialogResult.Yes)
					{
						toolStripStatusLabel1.Text = "Copy Cancelled.";
						return;
					}
				}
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
								string text = Path.Combine(pathToSAVEDATA, arrSDItem2.Folder);
								string text2 = Path.Combine(selectedPath, arrSDItem2.Folder);
								myUtils.CopyDirectoryReplacing(text, text2);
							}
						}
					});
					tspgbLoading.Value = tspgbLoading.Maximum;
					MessageBox.Show("Selected folders copied...", "Backup All Items", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					toolStripStatusLabel1.Text = "Copy Complete.";
					return;
				}
				catch (OperationCanceledException)
				{
					MessageBox.Show("File/Folder copy was cancelled by user...\nSome files/folders may not have been copied.", "Backup All Items", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					toolStripStatusLabel1.Text = "Copy Cancelled.";
					return;
				}
				catch
				{
					MessageBox.Show("File/Folder copy failed!!!\nSome files/folders may not have been copied.", "Backup All Items", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					toolStripStatusLabel1.Text = "Copy Failed.";
					return;
				}
				finally
				{
					tspgbLoading.Visible = false;
					EnableAllControls(p: true);
				}
			}
			MessageBox.Show("Target folder same as source.\nCopy not possible.", "Backup All Items", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			toolStripStatusLabel1.Text = "Copy Cancelled.";
		}
		else
		{
			toolStripStatusLabel1.Text = "Copy Cancelled.";
		}
	}

	private async Task BackupSelectedItem(string subFolderName)
	{
		string text = Path.Combine(pathToSAVEDATA, subFolderName);
		DialogResult dialogResult = folderBrowserDialog1.ShowDialog(this);
		if (dialogResult == DialogResult.OK)
		{
			string text2 = Path.Combine(folderBrowserDialog1.SelectedPath, subFolderName);
			if (!(text2 == text))
			{
				try
				{
					long sizeOfFolder = myUtils.getSizeOfFolder(text);
					long availableFreeSpace = myUtils.GetAvailableFreeSpace(text2);
					if (sizeOfFolder > availableFreeSpace)
					{
						MessageBox.Show("Not enough free space available on target.\nCopy not possible.", "Backup Selected Item", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						toolStripStatusLabel1.Text = "Copy Cancelled.";
						return;
					}
				}
				catch
				{
					MessageBox.Show("File/Folder copy failed!!!\nSome files/folders may not have been copied.", "Backup Selected Item", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					toolStripStatusLabel1.Text = "Copy Failed.";
					return;
				}
				if (!((Form_Main)Owner).skipOverwriteWarnings)
				{
					Form_ApprovalRequired form_ApprovalRequired = new Form_ApprovalRequired();
					form_ApprovalRequired.SetText("This process may overwrite data.", bAddAreYouSureMsg: true);
					((Form_Main)Owner).skipWarningsTemp = false;
					DialogResult dialogResult2 = form_ApprovalRequired.ShowDialog(this);
					((Form_Main)Owner).skipOverwriteWarnings = ((Form_Main)Owner).skipWarningsTemp;
					if (dialogResult2 != DialogResult.Yes)
					{
						toolStripStatusLabel1.Text = "Copy Cancelled.";
						return;
					}
				}
				toolStripStatusLabel1.Text = "Copying.";
				EnableAllControls(p: false);
				try
				{
					await Task.Run(() => myUtils.CopyDirectoryReplacing(text, text2));
					MessageBox.Show("SAVEDATA\\" + subFolderName + " folder copied...", "Backup Selected Item", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					toolStripStatusLabel1.Text = "Copy Complete.";
					return;
				}
				catch (OperationCanceledException)
				{
					MessageBox.Show("File/Folder copy was cancelled by user...\nSome files/folders may not have been copied.", "Backup Selected Item", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					toolStripStatusLabel1.Text = "Copy Cancelled.";
					return;
				}
				catch
				{
					MessageBox.Show("File/Folder copy failed!!!\nSome files/folders may not have been copied.", "Backup Selected Item", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					toolStripStatusLabel1.Text = "Copy Failed.";
					return;
				}
				finally
				{
					EnableAllControls(p: true);
				}
			}
			MessageBox.Show("Target folder same as source.\nCopy not possible.", "Backup Selected Item", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			toolStripStatusLabel1.Text = "Copy Cancelled.";
		}
		else
		{
			toolStripStatusLabel1.Text = "Copy Cancelled.";
		}
	}

	private async Task BackupSelectedItems()
	{
		DialogResult dialogResult = folderBrowserDialog1.ShowDialog(this);
		if (dialogResult == DialogResult.OK)
		{
			string selectedPath = folderBrowserDialog1.SelectedPath;
			if (!(selectedPath == pathToSAVEDATA))
			{
				try
				{
					long num = 0L;
					foreach (ListViewItem selectedItem in lvSavDat.SelectedItems)
					{
						int indexOfSDItemFromArray = GetIndexOfSDItemFromArray(selectedItem.SubItems[1].Text);
						SDItem saveDataItemFromIndex = GetSaveDataItemFromIndex(indexOfSDItemFromArray);
						if (saveDataItemFromIndex != null)
						{
							num += myUtils.getSizeOfFolder(Path.Combine(pathToSAVEDATA, saveDataItemFromIndex.Folder));
						}
					}
					long availableFreeSpace = myUtils.GetAvailableFreeSpace(selectedPath);
					if (num > availableFreeSpace)
					{
						MessageBox.Show("Not enough free space available on target.\nCopy not possible.", "Backup Selected Items", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						toolStripStatusLabel1.Text = "Copy Cancelled.";
						return;
					}
				}
				catch
				{
					MessageBox.Show("File/Folder copy failed!!!\nSome files/folders may not have been copied.", "Backup Selected Items", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					toolStripStatusLabel1.Text = "Copy Failed.";
					return;
				}
				if (!((Form_Main)Owner).skipOverwriteWarnings)
				{
					Form_ApprovalRequired form_ApprovalRequired = new Form_ApprovalRequired();
					form_ApprovalRequired.SetText("This process may overwrite data.", bAddAreYouSureMsg: true);
					((Form_Main)Owner).skipWarningsTemp = false;
					DialogResult dialogResult2 = form_ApprovalRequired.ShowDialog(this);
					((Form_Main)Owner).skipOverwriteWarnings = ((Form_Main)Owner).skipWarningsTemp;
					if (dialogResult2 != DialogResult.Yes)
					{
						toolStripStatusLabel1.Text = "Copy Cancelled.";
						return;
					}
				}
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
							string text = Path.Combine(pathToSAVEDATA, folder);
							string text2 = Path.Combine(selectedPath, folder);
							myUtils.CopyDirectoryReplacing(text, text2);
						}
					});
					tspgbLoading.Value = tspgbLoading.Maximum;
					MessageBox.Show("Selected folders copied...", "Backup Selected Items", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					toolStripStatusLabel1.Text = "Copy Complete.";
					return;
				}
				catch (OperationCanceledException)
				{
					MessageBox.Show("File/Folder copy was cancelled by user...\nSome files/folders may not have been copied.", "Backup Selected Items", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					toolStripStatusLabel1.Text = "Copy Cancelled.";
					return;
				}
				catch
				{
					MessageBox.Show("File/Folder copy failed!!!\nSome files/folders may not have been copied.", "Backup Selected Items", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					toolStripStatusLabel1.Text = "Copy Failed.";
					return;
				}
				finally
				{
					tspgbLoading.Visible = false;
					EnableAllControls(p: true);
				}
			}
			MessageBox.Show("Target folder same as source.\nCopy not possible.", "Backup Selected Items", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			toolStripStatusLabel1.Text = "Copy Cancelled.";
		}
		else
		{
			toolStripStatusLabel1.Text = "Copy Cancelled.";
		}
	}

	private bool DecodeSDParamSfo(Stream streamParamSfo, out SDParamSfo sdParamSfo)
	{
return SfoHelper.DecodeSDParamSfo(streamParamSfo, out sdParamSfo);
	}

	private async Task DeleteAllItems()
	{
		if (!((Form_Main)Owner).skipDeleteWarnings)
		{
			Form_ApprovalRequired form_ApprovalRequired = new Form_ApprovalRequired();
			form_ApprovalRequired.SetText("This will permanently delete all items from the SAVEDATA folder.", bAddAreYouSureMsg: true);
			((Form_Main)Owner).skipWarningsTemp = false;
			DialogResult dialogResult = form_ApprovalRequired.ShowDialog(this);
			((Form_Main)Owner).skipDeleteWarnings = ((Form_Main)Owner).skipWarningsTemp;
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
						myUtils.DeleteDirectoryRobust(Path.Combine(pathToSAVEDATA, arrSDItem.Folder));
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
		if (!((Form_Main)Owner).skipDeleteWarnings)
		{
			Form_ApprovalRequired form_ApprovalRequired = new Form_ApprovalRequired();
			form_ApprovalRequired.SetText("This will permanently delete " + subFolderName + " from your SAVEDATA folder.", bAddAreYouSureMsg: true);
			((Form_Main)Owner).skipWarningsTemp = false;
			DialogResult dialogResult = form_ApprovalRequired.ShowDialog(this);
			((Form_Main)Owner).skipDeleteWarnings = ((Form_Main)Owner).skipWarningsTemp;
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
			string directory = Path.Combine(pathToSAVEDATA, subFolderName);
			await Task.Run(() => myUtils.DeleteDirectoryRobust(directory));
			MessageBox.Show("SAVEDATA\\" + subFolderName + " folder deleted...", "Delete Selected Item", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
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
		if (!((Form_Main)Owner).skipDeleteWarnings)
		{
			Form_ApprovalRequired form_ApprovalRequired = new Form_ApprovalRequired();
			form_ApprovalRequired.SetText("This will permanently delete the selected items from the SAVEDATA folder.", bAddAreYouSureMsg: true);
			((Form_Main)Owner).skipWarningsTemp = false;
			DialogResult dialogResult = form_ApprovalRequired.ShowDialog(this);
			((Form_Main)Owner).skipDeleteWarnings = ((Form_Main)Owner).skipWarningsTemp;
			if (dialogResult != DialogResult.Yes)
			{
				toolStripStatusLabel1.Text = "Delete Cancelled.";
				return;
			}
		}
		toolStripStatusLabel1.Text = "Deleting.";
		tspgbLoading.Maximum = lvSavDat.SelectedItems.Count;
		tspgbLoading.Value = 0;
		tspgbLoading.Visible = true;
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
					myUtils.DeleteDirectoryRobust(Path.Combine(pathToSAVEDATA, folder));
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
		EnableBackupControls(p);
		EnableRestoreControls(p);
		EnableDeleteControls(p);
	}

	private void EnableBackupControls(bool p)
	{
		if (p)
		{
			if (chkEnableBackups.Checked)
			{
				if (arrSDItems.Count > 0)
				{
					if (lvSavDat.SelectedItems.Count > 0)
					{
						btnBackupSelected.Enabled = true;
					}
					else
					{
						btnBackupSelected.Enabled = false;
					}
					gbBackups.Enabled = true;
				}
				else
				{
					gbBackups.Enabled = false;
				}
			}
			else
			{
				gbBackups.Enabled = false;
			}
		}
		else
		{
			gbBackups.Enabled = false;
		}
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
		lvSavDat.Enabled = p;
		pbxIcon0.Enabled = p;
		txtSDInfo.Enabled = p;
		chkEnableBackups.Enabled = p;
		chkEnableDeletes.Enabled = p;
		btnReturn.Enabled = p;
		btnCancel.Enabled = p;
	}

	private void EnableRestoreControls(bool p)
	{
		if (p)
		{
			if (chkEnableBackups.Checked)
			{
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
				if (Directory.Exists(pathToSAVEDATA))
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
}
