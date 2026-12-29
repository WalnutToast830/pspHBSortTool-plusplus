using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using pspHBSortTool.Properties;

namespace pspHBSortTool;

public class Form_CategorySort : Form
{
	private List<HBCategory> arrCat_Local;

	private List<FolderUpdate> arrFolderUpdates;

	private int currentSortColumn = -1;

	private mySortOrder currentSortOrder;

	private IContainer components;

	private StatusStrip statusStrip1;

	private ToolStripStatusLabel toolStripStatusLabel1;

	private ListView lvCAT;

	private ColumnHeader chCategory;

	private ColumnHeader chDate;

	private Panel panel2;

	private Button btnSave;

	private Button btnUp;

	private Button btnDown;

	private Button btnReturn;

	private Button btnCancel;

	private int CalcNumRowsDisplayedInGrid()
	{
		int num = lvCAT.Height;
		num -= lvCAT.Margin.Top;
		num -= lvCAT.Margin.Bottom;
		num -= lvCAT.TopItem.Bounds.Top;
		num -= SystemInformation.HorizontalScrollBarHeight;
		int num2 = lvCAT.Items[0].Bounds.Height;
		double d = (double)num / (double)num2;
		return (int)Math.Truncate(d);
	}

	private void EnableAllControls(bool p)
	{
		btnUp.Enabled = p;
		btnDown.Enabled = p;
		btnSave.Enabled = p;
		btnReturn.Enabled = p;
		lvCAT.Enabled = p;
	}

	private int MoveItem(myDirection mdDir)
	{
		int index = -1;
		int index2 = -1;
		int index3 = lvCAT.SelectedIndices[0];
		ListViewItem listViewItem = lvCAT.Items[index3];
		foreach (HBCategory item2 in arrCat_Local)
		{
			if (item2.DisplayName == listViewItem.Text)
			{
				index = arrCat_Local.IndexOf(item2);
			}
		}
		int num = ((mdDir != myDirection.Up) ? (lvCAT.SelectedIndices[0] + 1) : (lvCAT.SelectedIndices[0] - 1));
		ListViewItem listViewItem2 = lvCAT.Items[num];
		foreach (HBCategory item3 in arrCat_Local)
		{
			if (item3.DisplayName == listViewItem2.Text)
			{
				index2 = arrCat_Local.IndexOf(item3);
			}
		}
		HBCategory item = arrCat_Local[index];
		arrCat_Local.RemoveAt(index);
		arrCat_Local.Insert(index2, item);
		return num;
	}

	private void PopulateGrid()
	{
		lvCAT.BeginUpdate();
		lvCAT.Items.Clear();
		if (arrCat_Local != null)
		{
			foreach (HBCategory item in arrCat_Local)
			{
				string[] items = new string[2]
				{
					item.DisplayName,
					item.RelevantDate.ToShortDateString() + " " + item.RelevantDate.ToLongTimeString()
				};
				lvCAT.Items.Add(new ListViewItem(items));
			}
		}
		lvCAT.EndUpdate();
		SetGridHeaders();
	}

	private void ReduceCategories()
	{
		for (int num = arrCat_Local.Count - 1; num >= 0; num--)
		{
			if (arrCat_Local[num].DisplayName == "{Uncategorised}" || arrCat_Local[num].DisplayName == "{All Items}")
			{
				arrCat_Local.RemoveAt(num);
			}
		}
	}

	private void ReSelectRow(int gridRowToSelect)
	{
		if (gridRowToSelect >= 0 && gridRowToSelect <= lvCAT.Items.Count)
		{
			lvCAT.Select();
			lvCAT.Items[gridRowToSelect].Selected = true;
		}
	}

	private void SaveList()
	{
		EnableAllControls(p: false);
		if (arrFolderUpdates != null)
		{
			arrFolderUpdates.Clear();
		}
		else
		{
			arrFolderUpdates = new List<FolderUpdate>();
		}
		DateTime dateTime = DateTime.Now;
		foreach (HBCategory item in arrCat_Local)
		{
			DateTime dateTime2 = (item.RelevantDate = dateTime.AddSeconds(-60.0));
			dateTime = dateTime2;
		}
		bool flag = false;
		flag = SaveListByFolder("ISO");
		if (!flag)
		{
			flag = SaveListByFolder("GAME");
		}
		if (!flag)
		{
			flag = SaveListByFolder("GAME150");
		}
		if (!flag)
		{
			flag = SaveListByFolder(((Form_Main)Owner).myIniFile.Game5xx.ToUpperInvariant());
		}
		EnableAllControls(p: true);
		lvCAT.Focus();
	}

	private bool SaveListByFolder(string sLoc)
	{
		string driveText = ((Form_Main)Owner).driveText;
		driveText = sLoc switch
		{
			"ISO" => driveText + "ISO", 
			"GAME" => driveText + "PSP\\GAME", 
			"GAME150" => driveText + "PSP\\GAME150", 
			_ => driveText + "PSP\\" + ((Form_Main)Owner).myIniFile.Game5xx.ToUpperInvariant(), 
		};
		if (!Directory.Exists(driveText))
		{
			return false;
		}
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(driveText);
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			DirectoryInfo[] array = directories;
			DirectoryInfo[] array2 = array;
			foreach (DirectoryInfo directoryInfo2 in array2)
			{
				foreach (HBCategory item in arrCat_Local)
				{
					if (!(directoryInfo2.Name.ToString().ToUpperInvariant() == item.FullName.ToUpperInvariant()))
					{
						continue;
					}
					try
					{
						DateTime lastWriteTime = directoryInfo2.LastWriteTime;
						bool flag = false;
						while (!flag)
						{
							try
							{
								directoryInfo2.LastWriteTime = item.RelevantDate;
								flag = true;
							}
							catch (IOException ex)
							{
								string text = "Unable to update folder " + directoryInfo2.Name + ".\n(Exception: " + ex.GetType().FullName + ")\n\nThe most likely reason is it is open in Explorer.\n\nTry Again?\n(Don't forget to close the folder first...)";
								DialogResult dialogResult = MessageBox.Show(text, "Problem Updating", MessageBoxButtons.YesNo, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
								if (dialogResult == DialogResult.Yes)
								{
									continue;
								}
								throw;
							}
							break;
						}
						arrFolderUpdates.Add(new FolderUpdate(directoryInfo2.FullName, lastWriteTime));
					}
					catch (IOException ex2)
					{
						string text2 = "Unable to update folder " + directoryInfo2.Name + ".\n(Exception: " + ex2.GetType().FullName + ")\n\nThe most likely reason is it is open in Explorer.\n\nDo you wish to attempt to rollback changes?\n(Or \"Cancel\" and resave manually)";
						DialogResult dialogResult2 = MessageBox.Show(text2, "Problem Updating", MessageBoxButtons.OKCancel, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
						if (dialogResult2 == DialogResult.OK)
						{
							foreach (FolderUpdate arrFolderUpdate in arrFolderUpdates)
							{
								Directory.SetLastWriteTime(arrFolderUpdate.FullPath, arrFolderUpdate.OrigDateTime);
							}
						}
						return true;
					}
				}
			}
		}
		catch (Exception ex3)
		{
			MessageBox.Show(ex3.ToString());
		}
		return false;
	}

	private void SetGridHeaders()
	{
		lvCAT.Columns[0].Text = "Category";
		lvCAT.Columns[1].Text = "(Relevant) Date";
		if (currentSortColumn > -1 && currentSortColumn < lvCAT.Columns.Count)
		{
			if (currentSortOrder == mySortOrder.Ascending)
			{
				lvCAT.Columns[currentSortColumn].Text += " [>]";
			}
			else
			{
				lvCAT.Columns[currentSortColumn].Text += " [<]";
			}
		}
	}

	private void SortCategoryArray()
	{
		switch (currentSortColumn)
		{
		case 0:
			SortCategoryArrayByDisplayName(currentSortOrder);
			break;
		case 1:
			SortCategoryArrayByRelevantDate(currentSortOrder);
			break;
		}
	}

	private void SortCategoryArrayByDisplayName(mySortOrder mso)
	{
		myUtils.SortByKey(arrCat_Local, (HBCategory hbc) => hbc.DisplayName.ToUpperInvariant(), mso == mySortOrder.Ascending);
	}

	private void SortCategoryArrayByRelevantDate(mySortOrder mso)
	{
		myUtils.SortByKey(arrCat_Local, (HBCategory hbc) => hbc.RelevantDate, mso == mySortOrder.Ascending);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pspHBSortTool.Form_CategorySort));
		this.statusStrip1 = new System.Windows.Forms.StatusStrip();
		this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
		this.lvCAT = new System.Windows.Forms.ListView();
		this.chCategory = new System.Windows.Forms.ColumnHeader();
		this.chDate = new System.Windows.Forms.ColumnHeader();
		this.panel2 = new System.Windows.Forms.Panel();
		this.btnUp = new System.Windows.Forms.Button();
		this.btnDown = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnReturn = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.statusStrip1.SuspendLayout();
		this.panel2.SuspendLayout();
		base.SuspendLayout();
		this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.toolStripStatusLabel1 });
		this.statusStrip1.Location = new System.Drawing.Point(0, 264);
		this.statusStrip1.Name = "statusStrip1";
		this.statusStrip1.Size = new System.Drawing.Size(414, 22);
		this.statusStrip1.SizingGrip = false;
		this.statusStrip1.TabIndex = 3;
		this.statusStrip1.Text = "statusStrip1";
		this.toolStripStatusLabel1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
		this.toolStripStatusLabel1.Size = new System.Drawing.Size(46, 17);
		this.toolStripStatusLabel1.Text = "Loaded";
		this.toolStripStatusLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.lvCAT.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lvCAT.AutoArrange = false;
		this.lvCAT.Columns.AddRange(new System.Windows.Forms.ColumnHeader[2] { this.chCategory, this.chDate });
		this.lvCAT.FullRowSelect = true;
		this.lvCAT.GridLines = true;
		this.lvCAT.Location = new System.Drawing.Point(12, 53);
		this.lvCAT.MultiSelect = false;
		this.lvCAT.Name = "lvCAT";
		this.lvCAT.Size = new System.Drawing.Size(389, 198);
		this.lvCAT.TabIndex = 2;
		this.lvCAT.UseCompatibleStateImageBehavior = false;
		this.lvCAT.View = System.Windows.Forms.View.Details;
		this.lvCAT.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.lvCAT_ColumnClick);
		this.chCategory.Text = "Category";
		this.chCategory.Width = 200;
		this.chDate.Text = "(Relevant) Date";
		this.chDate.Width = 150;
		this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.panel2.Controls.Add(this.btnUp);
		this.panel2.Controls.Add(this.btnDown);
		this.panel2.Controls.Add(this.btnSave);
		this.panel2.Location = new System.Drawing.Point(12, 12);
		this.panel2.Name = "panel2";
		this.panel2.Size = new System.Drawing.Size(286, 35);
		this.panel2.TabIndex = 0;
		this.btnUp.Image = pspHBSortTool.Properties.Resources.imgUp;
		this.btnUp.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnUp.Location = new System.Drawing.Point(3, 3);
		this.btnUp.Name = "btnUp";
		this.btnUp.Size = new System.Drawing.Size(72, 23);
		this.btnUp.TabIndex = 0;
		this.btnUp.Text = "Move Up";
		this.btnUp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.btnUp.UseVisualStyleBackColor = true;
		this.btnUp.Click += new System.EventHandler(this.btnUp_Click);
		this.btnDown.Image = pspHBSortTool.Properties.Resources.imgDown;
		this.btnDown.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnDown.Location = new System.Drawing.Point(81, 3);
		this.btnDown.Name = "btnDown";
		this.btnDown.Size = new System.Drawing.Size(85, 23);
		this.btnDown.TabIndex = 1;
		this.btnDown.Text = "Move Down";
		this.btnDown.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.btnDown.UseVisualStyleBackColor = true;
		this.btnDown.Click += new System.EventHandler(this.btnDown_Click);
		this.btnSave.Image = pspHBSortTool.Properties.Resources.Save;
		this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnSave.Location = new System.Drawing.Point(179, 3);
		this.btnSave.Name = "btnSave";
		this.btnSave.Size = new System.Drawing.Size(100, 23);
		this.btnSave.TabIndex = 2;
		this.btnSave.Text = "Save Changes";
		this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
		this.btnReturn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnReturn.Location = new System.Drawing.Point(304, 12);
		this.btnReturn.Name = "btnReturn";
		this.btnReturn.Size = new System.Drawing.Size(97, 35);
		this.btnReturn.TabIndex = 1;
		this.btnReturn.Text = "Return";
		this.btnReturn.UseVisualStyleBackColor = true;
		this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Location = new System.Drawing.Point(337, 34);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(75, 23);
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Visible = false;
		this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.btnCancel;
		base.ClientSize = new System.Drawing.Size(414, 286);
		base.Controls.Add(this.btnReturn);
		base.Controls.Add(this.panel2);
		base.Controls.Add(this.lvCAT);
		base.Controls.Add(this.statusStrip1);
		base.Controls.Add(this.btnCancel);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(430, 324);
		base.Name = "Form_CategorySort";
		base.ShowInTaskbar = false;
		this.Text = "Category Sorter";
		base.Load += new System.EventHandler(this.Form_CategorySort_Load);
		this.statusStrip1.ResumeLayout(false);
		this.statusStrip1.PerformLayout();
		this.panel2.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public Form_CategorySort()
	{
		InitializeComponent();
	}

	private void Form_CategorySort_Load(object sender, EventArgs e)
	{
		Cursor = Cursors.WaitCursor;
		btnCancel.Location = btnReturn.Location;
		btnCancel.Width = 60;
		btnCancel.Height = 15;
		btnCancel.SendToBack();
		btnCancel.Visible = true;
		CancelButton = btnCancel;
		arrCat_Local = new List<HBCategory>(((Form_Main)Owner).arrCategories);
		ReduceCategories();
		SortCategoryArrayByRelevantDate(mySortOrder.Descending);
		PopulateGrid();
		Cursor = Cursors.Default;
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Dispose();
	}

	private void btnDown_Click(object sender, EventArgs e)
	{
		if (lvCAT.SelectedIndices.Count <= 0)
		{
			return;
		}
		Cursor = Cursors.WaitCursor;
		int num = lvCAT.SelectedIndices[0];
		if (lvCAT.SelectedIndices[0] < lvCAT.Items.Count - 1)
		{
			int num2 = lvCAT.TopItem.Index;
			num = MoveItem(myDirection.Down);
			currentSortColumn = -1;
			PopulateGrid();
			int num3 = CalcNumRowsDisplayedInGrid();
			if (num > num2 + num3 - 1)
			{
				num2 = num - num3 + 1;
			}
			lvCAT.TopItem = lvCAT.Items[num2];
		}
		ReSelectRow(num);
		Cursor = Cursors.Default;
	}

	private void btnUp_Click(object sender, EventArgs e)
	{
		if (lvCAT.SelectedIndices.Count <= 0)
		{
			return;
		}
		Cursor = Cursors.WaitCursor;
		int num = lvCAT.SelectedIndices[0];
		if (lvCAT.SelectedIndices[0] > 0)
		{
			int num2 = lvCAT.TopItem.Index;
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
			lvCAT.TopItem = lvCAT.Items[num2];
		}
		ReSelectRow(num);
		Cursor = Cursors.Default;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		Cursor = Cursors.WaitCursor;
		((Form_Main)Owner).bCategoryOrderChanged = true;
		SaveList();
		Cursor = Cursors.Default;
	}

	private void btnReturn_Click(object sender, EventArgs e)
	{
		Dispose();
	}

	private void lvCAT_ColumnClick(object sender, ColumnClickEventArgs e)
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
		SortCategoryArray();
		PopulateGrid();
	}
}
