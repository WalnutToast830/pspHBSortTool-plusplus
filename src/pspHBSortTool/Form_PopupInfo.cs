using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using pspHBSortTool.Properties;

namespace pspHBSortTool;

public class Form_PopupInfo : Form
{
	private IContainer components;

	private Panel panel1;

	internal PictureBox pbxIcon0;

	internal ListView lvFileInfo;

	private ColumnHeader chPropertyFile;

	private ColumnHeader chValueFile;

	private Panel panel2;

	internal ListView lvHBInfo;

	private ColumnHeader chKeyHB;

	private ColumnHeader chValueHB;

	private Panel panel3;

	private Button btnDone;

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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pspHBSortTool.Form_PopupInfo));
		this.pbxIcon0 = new System.Windows.Forms.PictureBox();
		this.panel1 = new System.Windows.Forms.Panel();
		this.lvFileInfo = new System.Windows.Forms.ListView();
		this.chPropertyFile = new System.Windows.Forms.ColumnHeader();
		this.chValueFile = new System.Windows.Forms.ColumnHeader();
		this.panel2 = new System.Windows.Forms.Panel();
		this.lvHBInfo = new System.Windows.Forms.ListView();
		this.chKeyHB = new System.Windows.Forms.ColumnHeader();
		this.chValueHB = new System.Windows.Forms.ColumnHeader();
		this.panel3 = new System.Windows.Forms.Panel();
		this.btnDone = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.pbxIcon0).BeginInit();
		this.panel1.SuspendLayout();
		this.panel2.SuspendLayout();
		this.panel3.SuspendLayout();
		base.SuspendLayout();
		this.pbxIcon0.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.pbxIcon0.BackColor = System.Drawing.Color.Black;
		this.pbxIcon0.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this.pbxIcon0.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.pbxIcon0.ErrorImage = pspHBSortTool.Properties.Resources.missing_icon_01;
		this.pbxIcon0.Image = pspHBSortTool.Properties.Resources.missing_icon_01;
		this.pbxIcon0.Location = new System.Drawing.Point(318, 12);
		this.pbxIcon0.Name = "pbxIcon0";
		this.pbxIcon0.Padding = new System.Windows.Forms.Padding(2);
		this.pbxIcon0.Size = new System.Drawing.Size(150, 86);
		this.pbxIcon0.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
		this.pbxIcon0.TabIndex = 0;
		this.pbxIcon0.TabStop = false;
		this.panel1.BackColor = System.Drawing.Color.Black;
		this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.panel1.Controls.Add(this.lvFileInfo);
		this.panel1.Location = new System.Drawing.Point(12, 12);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(261, 121);
		this.panel1.TabIndex = 1;
		this.lvFileInfo.Columns.AddRange(new System.Windows.Forms.ColumnHeader[2] { this.chPropertyFile, this.chValueFile });
		this.lvFileInfo.FullRowSelect = true;
		this.lvFileInfo.GridLines = true;
		this.lvFileInfo.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
		this.lvFileInfo.Location = new System.Drawing.Point(1, 1);
		this.lvFileInfo.MultiSelect = false;
		this.lvFileInfo.Name = "lvFileInfo";
		this.lvFileInfo.Size = new System.Drawing.Size(255, 115);
		this.lvFileInfo.TabIndex = 0;
		this.lvFileInfo.UseCompatibleStateImageBehavior = false;
		this.lvFileInfo.View = System.Windows.Forms.View.Details;
		this.chPropertyFile.Text = "Property";
		this.chPropertyFile.Width = 100;
		this.chValueFile.Text = "Value";
		this.chValueFile.Width = 150;
		this.panel2.BackColor = System.Drawing.Color.Black;
		this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.panel2.Controls.Add(this.lvHBInfo);
		this.panel2.Location = new System.Drawing.Point(12, 139);
		this.panel2.Name = "panel2";
		this.panel2.Size = new System.Drawing.Size(367, 121);
		this.panel2.TabIndex = 3;
		this.lvHBInfo.Columns.AddRange(new System.Windows.Forms.ColumnHeader[2] { this.chKeyHB, this.chValueHB });
		this.lvHBInfo.FullRowSelect = true;
		this.lvHBInfo.GridLines = true;
		this.lvHBInfo.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
		this.lvHBInfo.Location = new System.Drawing.Point(1, 1);
		this.lvHBInfo.MultiSelect = false;
		this.lvHBInfo.Name = "lvHBInfo";
		this.lvHBInfo.Size = new System.Drawing.Size(361, 115);
		this.lvHBInfo.TabIndex = 0;
		this.lvHBInfo.UseCompatibleStateImageBehavior = false;
		this.lvHBInfo.View = System.Windows.Forms.View.Details;
		this.chKeyHB.Text = "Key";
		this.chKeyHB.Width = 116;
		this.chValueHB.Text = "Value";
		this.chValueHB.Width = 240;
		this.panel3.BackColor = System.Drawing.Color.Black;
		this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.panel3.Controls.Add(this.btnDone);
		this.panel3.Location = new System.Drawing.Point(412, 212);
		this.panel3.Name = "panel3";
		this.panel3.Size = new System.Drawing.Size(56, 48);
		this.panel3.TabIndex = 4;
		this.btnDone.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnDone.BackColor = System.Drawing.SystemColors.ButtonFace;
		this.btnDone.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnDone.FlatAppearance.BorderColor = System.Drawing.SystemColors.ButtonShadow;
		this.btnDone.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.ButtonHighlight;
		this.btnDone.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.ButtonHighlight;
		this.btnDone.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnDone.Location = new System.Drawing.Point(1, 1);
		this.btnDone.Name = "btnDone";
		this.btnDone.Size = new System.Drawing.Size(50, 42);
		this.btnDone.TabIndex = 3;
		this.btnDone.Text = "Done";
		this.btnDone.UseVisualStyleBackColor = false;
		base.AcceptButton = this.btnDone;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = pspHBSortTool.Properties.Resources.blank_bg1a;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		base.CancelButton = this.btnDone;
		base.ClientSize = new System.Drawing.Size(480, 272);
		base.Controls.Add(this.panel3);
		base.Controls.Add(this.panel2);
		base.Controls.Add(this.panel1);
		base.Controls.Add(this.pbxIcon0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "Form_PopupInfo";
		base.ShowInTaskbar = false;
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Form_PopupInfo";
		((System.ComponentModel.ISupportInitialize)this.pbxIcon0).EndInit();
		this.panel1.ResumeLayout(false);
		this.panel2.ResumeLayout(false);
		this.panel3.ResumeLayout(false);
		base.ResumeLayout(false);
	}

	public Form_PopupInfo()
	{
		InitializeComponent();
	}
}
