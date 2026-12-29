using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace pspHBSortTool;

public class Form_HexEditTitle : Form
{
	private IContainer components;

	private Panel panel1;

	private Label label2;

	private Button btnDone;

	private Button btnCancel;

	private TextBox txtTitle;

	public Form_HexEditTitle()
	{
		InitializeComponent();
	}

	private void txtTitle_TextChanged(object sender, EventArgs e)
	{
		if (txtTitle.Text.Length > 0)
		{
			btnDone.Enabled = true;
		}
		else
		{
			btnDone.Enabled = false;
		}
	}

	private void btnDone_Click(object sender, EventArgs e)
	{
		((Form_Main)Owner).sChosenTitle = txtTitle.Text;
		Dispose();
	}

	private void Form_ChangeTitle_Load(object sender, EventArgs e)
	{
		btnCancel.Location = btnDone.Location;
		btnCancel.Width = 60;
		btnCancel.Height = 15;
		btnCancel.SendToBack();
		btnCancel.Visible = true;
		CancelButton = btnCancel;
		txtTitle.Text = ((Form_Main)Owner).sChosenTitle;
		txtTitle.MaxLength = ((Form_Main)Owner).sChosenTitle.Length;
		label2.Text = "Type new title (max length = " + txtTitle.MaxLength + ")...";
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Dispose();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pspHBSortTool.Form_HexEditTitle));
		this.panel1 = new System.Windows.Forms.Panel();
		this.label2 = new System.Windows.Forms.Label();
		this.btnDone = new System.Windows.Forms.Button();
		this.txtTitle = new System.Windows.Forms.TextBox();
		this.btnCancel = new System.Windows.Forms.Button();
		this.panel1.SuspendLayout();
		base.SuspendLayout();
		this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.panel1.Controls.Add(this.label2);
		this.panel1.Controls.Add(this.btnDone);
		this.panel1.Controls.Add(this.txtTitle);
		this.panel1.Controls.Add(this.btnCancel);
		this.panel1.Location = new System.Drawing.Point(13, 13);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(354, 67);
		this.panel1.TabIndex = 0;
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(9, 9);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(91, 13);
		this.label2.TabIndex = 0;
		this.label2.Text = "Type a new title...";
		this.btnDone.Location = new System.Drawing.Point(266, 24);
		this.btnDone.Name = "btnDone";
		this.btnDone.Size = new System.Drawing.Size(75, 23);
		this.btnDone.TabIndex = 2;
		this.btnDone.Text = "Done";
		this.btnDone.UseVisualStyleBackColor = true;
		this.btnDone.Click += new System.EventHandler(this.btnDone_Click);
		this.txtTitle.Location = new System.Drawing.Point(12, 25);
		this.txtTitle.Name = "txtTitle";
		this.txtTitle.Size = new System.Drawing.Size(244, 20);
		this.txtTitle.TabIndex = 1;
		this.txtTitle.TextChanged += new System.EventHandler(this.txtTitle_TextChanged);
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Location = new System.Drawing.Point(272, 37);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(75, 23);
		this.btnCancel.TabIndex = 6;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Visible = false;
		this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
		base.AcceptButton = this.btnDone;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(382, 94);
		base.Controls.Add(this.panel1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "Form_HexEditTitle";
		this.Text = "BETA    HexEdit Title    BETA";
		base.Load += new System.EventHandler(this.Form_ChangeTitle_Load);
		this.panel1.ResumeLayout(false);
		this.panel1.PerformLayout();
		base.ResumeLayout(false);
	}
}
