using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using pspHBSortTool.Properties;

namespace pspHBSortTool;

public class Form_GameFolderSelect : Form
{
	private IContainer components;

	private Button btnYes;

	private Button btnNo;

	internal Label label1;

	private PictureBox pictureBox1;

	private Button btnCancel;

	internal Label label2;

	private Button btnIgnore;

	public Form_GameFolderSelect()
	{
		InitializeComponent();
	}

	private void Form_GameFolderSelect_Load(object sender, EventArgs e)
	{
	}

	private void btnSHARED_Click(object sender, EventArgs e)
	{
		Dispose();
	}

	public void SetButtonText(string sTextForDialogResultIgnore, string sTextForDialogResultNo, string sTextForDialogResultYes)
	{
		btnIgnore.Text = sTextForDialogResultIgnore;
		btnNo.Text = sTextForDialogResultNo;
		btnYes.Text = sTextForDialogResultYes;
	}

	public void SetText(string sText, bool bAddAreYouSureMsg)
	{
		label1.Text = sText;
		if (bAddAreYouSureMsg)
		{
			label2.Top = label1.Top + label1.Height + 8;
			label2.Left = label1.Left;
			label2.Visible = true;
		}
		else
		{
			label2.Visible = false;
		}
		Height += label1.Height - 52;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pspHBSortTool.Form_GameFolderSelect));
		this.label1 = new System.Windows.Forms.Label();
		this.btnYes = new System.Windows.Forms.Button();
		this.btnNo = new System.Windows.Forms.Button();
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.btnCancel = new System.Windows.Forms.Button();
		this.label2 = new System.Windows.Forms.Label();
		this.btnIgnore = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		base.SuspendLayout();
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(58, 16);
		this.label1.MaximumSize = new System.Drawing.Size(280, 0);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(270, 26);
		this.label1.TabIndex = 0;
		this.label1.Text = "This will permanently delete the selected item. This may cause data to be overwritten.";
		this.btnYes.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnYes.DialogResult = System.Windows.Forms.DialogResult.Yes;
		this.btnYes.Location = new System.Drawing.Point(296, 119);
		this.btnYes.Name = "btnYes";
		this.btnYes.Size = new System.Drawing.Size(66, 29);
		this.btnYes.TabIndex = 2;
		this.btnYes.Text = "&Yes";
		this.btnYes.UseVisualStyleBackColor = true;
		this.btnYes.Click += new System.EventHandler(this.btnSHARED_Click);
		this.btnNo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnNo.DialogResult = System.Windows.Forms.DialogResult.No;
		this.btnNo.Location = new System.Drawing.Point(222, 119);
		this.btnNo.Name = "btnNo";
		this.btnNo.Size = new System.Drawing.Size(66, 29);
		this.btnNo.TabIndex = 4;
		this.btnNo.Text = "&No";
		this.btnNo.UseVisualStyleBackColor = true;
		this.btnNo.Click += new System.EventHandler(this.btnSHARED_Click);
		this.pictureBox1.Image = pspHBSortTool.Properties.Resources.warning_icon_01;
		this.pictureBox1.Location = new System.Drawing.Point(12, 12);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(40, 40);
		this.pictureBox1.TabIndex = 4;
		this.pictureBox1.TabStop = false;
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Location = new System.Drawing.Point(15, 119);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(66, 29);
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(this.btnSHARED_Click);
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(12, 98);
		this.label2.MaximumSize = new System.Drawing.Size(280, 0);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(76, 13);
		this.label2.TabIndex = 1;
		this.label2.Text = "Are You Sure?";
		this.label2.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.btnIgnore.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnIgnore.DialogResult = System.Windows.Forms.DialogResult.Ignore;
		this.btnIgnore.Location = new System.Drawing.Point(148, 119);
		this.btnIgnore.Name = "btnIgnore";
		this.btnIgnore.Size = new System.Drawing.Size(66, 29);
		this.btnIgnore.TabIndex = 6;
		this.btnIgnore.Text = "&Ignore";
		this.btnIgnore.UseVisualStyleBackColor = true;
		this.btnIgnore.Click += new System.EventHandler(this.btnSHARED_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.btnCancel;
		base.ClientSize = new System.Drawing.Size(374, 156);
		base.Controls.Add(this.btnIgnore);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.pictureBox1);
		base.Controls.Add(this.btnNo);
		base.Controls.Add(this.btnYes);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.btnCancel);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "Form_GameFolderSelect";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Choose GAMExx Folder";
		base.Load += new System.EventHandler(this.Form_GameFolderSelect_Load);
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
