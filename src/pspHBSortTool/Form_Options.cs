using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace pspHBSortTool;

public class Form_Options : Form
{
	private IContainer components;

	private Button btnDone;

	private Button btnCancel;

	private GroupBox gbVariables;

	private NumericUpDown numericUpDown1;

	private GroupBox gbCheckBoxes;

	private CheckBox chkPic1;

	private GroupBox gbTextEntry;

	private Label label1;

	private TextBox txtGameFolder;

	private Label label2;

	private CheckBox chkStartMaximised;

	private Button btnSaveToIniFile;

	private ComboBox cboIconSize;

	private Label label3;

	private ComboBox cboEbootSize;

	private Label label4;

	public Form_Options()
	{
		InitializeComponent();
	}

	private void btnDone_Click(object sender, EventArgs e)
	{
		((Form_Main)Owner).myIniFile.WarningLength = (int)numericUpDown1.Value;
		((Form_Main)Owner).myIniFile.IconSize = cboIconSize.SelectedItem.ToString();
		((Form_Main)Owner).myIniFile.IncludePic1 = chkPic1.Checked;
		((Form_Main)Owner).myIniFile.EbootSize = cboEbootSize.SelectedItem.ToString();
		((Form_Main)Owner).myIniFile.StartMaximised = chkStartMaximised.Checked;
		((Form_Main)Owner).myIniFile.Game5xx = txtGameFolder.Text;
		Dispose();
	}

	private void Form_Options_Load(object sender, EventArgs e)
	{
		numericUpDown1.Value = ((Form_Main)Owner).myIniFile.WarningLength;
		cboIconSize.SelectedItem = ((Form_Main)Owner).myIniFile.IconSize;
		chkPic1.Checked = ((Form_Main)Owner).myIniFile.IncludePic1;
		cboEbootSize.SelectedItem = ((Form_Main)Owner).myIniFile.EbootSize;
		chkStartMaximised.Checked = ((Form_Main)Owner).myIniFile.StartMaximised;
		txtGameFolder.Text = ((Form_Main)Owner).myIniFile.Game5xx;
		if (((Form_Main)Owner).myIniFile.IniFileExists)
		{
			btnSaveToIniFile.Text = "Ini File In Use";
			btnSaveToIniFile.Enabled = false;
		}
		else
		{
			btnSaveToIniFile.Text = "Save To Ini File";
			btnSaveToIniFile.Enabled = true;
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Dispose();
	}

	private void btnSaveToIniFile_Click(object sender, EventArgs e)
	{
		((Form_Main)Owner).myIniFile.SaveIniFile();
		btnSaveToIniFile.Text = "Ini File In Use";
		btnSaveToIniFile.Enabled = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pspHBSortTool.Form_Options));
		this.btnDone = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.gbVariables = new System.Windows.Forms.GroupBox();
		this.cboEbootSize = new System.Windows.Forms.ComboBox();
		this.label4 = new System.Windows.Forms.Label();
		this.cboIconSize = new System.Windows.Forms.ComboBox();
		this.label3 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
		this.gbCheckBoxes = new System.Windows.Forms.GroupBox();
		this.chkStartMaximised = new System.Windows.Forms.CheckBox();
		this.chkPic1 = new System.Windows.Forms.CheckBox();
		this.gbTextEntry = new System.Windows.Forms.GroupBox();
		this.label1 = new System.Windows.Forms.Label();
		this.txtGameFolder = new System.Windows.Forms.TextBox();
		this.btnSaveToIniFile = new System.Windows.Forms.Button();
		this.gbVariables.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown1).BeginInit();
		this.gbCheckBoxes.SuspendLayout();
		this.gbTextEntry.SuspendLayout();
		base.SuspendLayout();
		this.btnDone.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnDone.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.btnDone.Location = new System.Drawing.Point(465, 135);
		this.btnDone.Name = "btnDone";
		this.btnDone.Size = new System.Drawing.Size(75, 23);
		this.btnDone.TabIndex = 5;
		this.btnDone.Text = "Done";
		this.btnDone.UseVisualStyleBackColor = true;
		this.btnDone.Click += new System.EventHandler(this.btnDone_Click);
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Location = new System.Drawing.Point(384, 135);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(75, 23);
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
		this.gbVariables.Controls.Add(this.cboEbootSize);
		this.gbVariables.Controls.Add(this.label4);
		this.gbVariables.Controls.Add(this.cboIconSize);
		this.gbVariables.Controls.Add(this.label3);
		this.gbVariables.Controls.Add(this.label2);
		this.gbVariables.Controls.Add(this.numericUpDown1);
		this.gbVariables.Location = new System.Drawing.Point(12, 12);
		this.gbVariables.Name = "gbVariables";
		this.gbVariables.Size = new System.Drawing.Size(264, 106);
		this.gbVariables.TabIndex = 0;
		this.gbVariables.TabStop = false;
		this.gbVariables.Text = "Variable Options";
		this.cboEbootSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboEbootSize.FormattingEnabled = true;
		this.cboEbootSize.Items.AddRange(new object[2] { "Folder", "Eboot" });
		this.cboEbootSize.Location = new System.Drawing.Point(94, 45);
		this.cboEbootSize.Name = "cboEbootSize";
		this.cboEbootSize.Size = new System.Drawing.Size(121, 21);
		this.cboEbootSize.TabIndex = 3;
		this.label4.AutoSize = true;
		this.label4.Location = new System.Drawing.Point(6, 47);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(68, 13);
		this.label4.TabIndex = 2;
		this.label4.Text = "Eboot 'Size' :";
		this.cboIconSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboIconSize.FormattingEnabled = true;
		this.cboIconSize.Items.AddRange(new object[4] { "FullSize", "Large", "Medium", "Small" });
		this.cboIconSize.Location = new System.Drawing.Point(94, 72);
		this.cboIconSize.Name = "cboIconSize";
		this.cboIconSize.Size = new System.Drawing.Size(121, 21);
		this.cboIconSize.TabIndex = 5;
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(6, 74);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(57, 13);
		this.label3.TabIndex = 4;
		this.label3.Text = "Icon Size :";
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(6, 21);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(82, 13);
		this.label2.TabIndex = 0;
		this.label2.Text = "Warning Level :";
		this.numericUpDown1.Location = new System.Drawing.Point(94, 19);
		this.numericUpDown1.Maximum = new decimal(new int[4] { 99, 0, 0, 0 });
		this.numericUpDown1.Minimum = new decimal(new int[4] { 9, 0, 0, 0 });
		this.numericUpDown1.Name = "numericUpDown1";
		this.numericUpDown1.Size = new System.Drawing.Size(121, 20);
		this.numericUpDown1.TabIndex = 1;
		this.numericUpDown1.Value = new decimal(new int[4] { 60, 0, 0, 0 });
		this.gbCheckBoxes.Controls.Add(this.chkStartMaximised);
		this.gbCheckBoxes.Controls.Add(this.chkPic1);
		this.gbCheckBoxes.Location = new System.Drawing.Point(295, 12);
		this.gbCheckBoxes.Name = "gbCheckBoxes";
		this.gbCheckBoxes.Size = new System.Drawing.Size(245, 50);
		this.gbCheckBoxes.TabIndex = 1;
		this.gbCheckBoxes.TabStop = false;
		this.gbCheckBoxes.Text = "Toggle Options";
		this.chkStartMaximised.AutoSize = true;
		this.chkStartMaximised.Checked = true;
		this.chkStartMaximised.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkStartMaximised.Location = new System.Drawing.Point(127, 19);
		this.chkStartMaximised.Name = "chkStartMaximised";
		this.chkStartMaximised.Size = new System.Drawing.Size(100, 17);
		this.chkStartMaximised.TabIndex = 1;
		this.chkStartMaximised.Text = "Start Maximised";
		this.chkStartMaximised.UseVisualStyleBackColor = true;
		this.chkPic1.AutoSize = true;
		this.chkPic1.Checked = true;
		this.chkPic1.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkPic1.Location = new System.Drawing.Point(9, 19);
		this.chkPic1.Name = "chkPic1";
		this.chkPic1.Size = new System.Drawing.Size(97, 17);
		this.chkPic1.TabIndex = 0;
		this.chkPic1.Text = "Read Pic1.png";
		this.chkPic1.UseVisualStyleBackColor = true;
		this.gbTextEntry.Controls.Add(this.label1);
		this.gbTextEntry.Controls.Add(this.txtGameFolder);
		this.gbTextEntry.Location = new System.Drawing.Point(295, 68);
		this.gbTextEntry.Name = "gbTextEntry";
		this.gbTextEntry.Size = new System.Drawing.Size(245, 50);
		this.gbTextEntry.TabIndex = 2;
		this.gbTextEntry.TabStop = false;
		this.gbTextEntry.Text = "Manual Entry Values";
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(6, 21);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(86, 13);
		this.label1.TabIndex = 0;
		this.label1.Text = "GAMExx Folder :";
		this.txtGameFolder.Location = new System.Drawing.Point(98, 18);
		this.txtGameFolder.Name = "txtGameFolder";
		this.txtGameFolder.Size = new System.Drawing.Size(100, 20);
		this.txtGameFolder.TabIndex = 1;
		this.txtGameFolder.Text = "GAME5XX";
		this.btnSaveToIniFile.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.btnSaveToIniFile.Location = new System.Drawing.Point(12, 135);
		this.btnSaveToIniFile.Name = "btnSaveToIniFile";
		this.btnSaveToIniFile.Size = new System.Drawing.Size(115, 23);
		this.btnSaveToIniFile.TabIndex = 3;
		this.btnSaveToIniFile.Text = "Save To Ini File";
		this.btnSaveToIniFile.UseVisualStyleBackColor = true;
		this.btnSaveToIniFile.Click += new System.EventHandler(this.btnSaveToIniFile_Click);
		base.AcceptButton = this.btnDone;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.btnCancel;
		base.ClientSize = new System.Drawing.Size(552, 170);
		base.Controls.Add(this.btnSaveToIniFile);
		base.Controls.Add(this.gbTextEntry);
		base.Controls.Add(this.gbCheckBoxes);
		base.Controls.Add(this.gbVariables);
		base.Controls.Add(this.btnDone);
		base.Controls.Add(this.btnCancel);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "Form_Options";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Options";
		base.Load += new System.EventHandler(this.Form_Options_Load);
		this.gbVariables.ResumeLayout(false);
		this.gbVariables.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown1).EndInit();
		this.gbCheckBoxes.ResumeLayout(false);
		this.gbCheckBoxes.PerformLayout();
		this.gbTextEntry.ResumeLayout(false);
		this.gbTextEntry.PerformLayout();
		base.ResumeLayout(false);
	}
}
