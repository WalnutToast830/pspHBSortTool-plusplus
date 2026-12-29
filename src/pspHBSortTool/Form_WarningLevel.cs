using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace pspHBSortTool;

public class Form_WarningLevel : Form
{
	private IContainer components;

	private Panel panel2;

	private Button btnDone;

	private NumericUpDown numericUpDown1;

	private Button btnCancel;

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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pspHBSortTool.Form_WarningLevel));
		this.panel2 = new System.Windows.Forms.Panel();
		this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
		this.btnDone = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown1).BeginInit();
		base.SuspendLayout();
		this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.panel2.Controls.Add(this.numericUpDown1);
		this.panel2.Controls.Add(this.btnDone);
		this.panel2.Controls.Add(this.btnCancel);
		this.panel2.Location = new System.Drawing.Point(12, 12);
		this.panel2.Name = "panel2";
		this.panel2.Size = new System.Drawing.Size(184, 33);
		this.panel2.TabIndex = 0;
		this.numericUpDown1.Location = new System.Drawing.Point(3, 4);
		this.numericUpDown1.Maximum = new decimal(new int[4] { 99, 0, 0, 0 });
		this.numericUpDown1.Minimum = new decimal(new int[4] { 9, 0, 0, 0 });
		this.numericUpDown1.Name = "numericUpDown1";
		this.numericUpDown1.Size = new System.Drawing.Size(81, 20);
		this.numericUpDown1.TabIndex = 0;
		this.numericUpDown1.Value = new decimal(new int[4] { 59, 0, 0, 0 });
		this.btnDone.Location = new System.Drawing.Point(100, 3);
		this.btnDone.Name = "btnDone";
		this.btnDone.Size = new System.Drawing.Size(75, 23);
		this.btnDone.TabIndex = 1;
		this.btnDone.Text = "Done";
		this.btnDone.UseVisualStyleBackColor = true;
		this.btnDone.Click += new System.EventHandler(this.btnDone_Click);
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Location = new System.Drawing.Point(66, 18);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(75, 23);
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Visible = false;
		this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
		base.AcceptButton = this.btnDone;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(208, 54);
		base.Controls.Add(this.panel2);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "Form_WarningLevel";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
		this.Text = "Adjust Warning Level";
		base.Load += new System.EventHandler(this.Form_WarningLevel_Load);
		this.panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.numericUpDown1).EndInit();
		base.ResumeLayout(false);
	}

	public Form_WarningLevel()
	{
		InitializeComponent();
	}

	private void btnDone_Click(object sender, EventArgs e)
	{
		((Form_Main)Owner).iNewWarningLevel = (int)numericUpDown1.Value;
		Dispose();
	}

	private void Form_WarningLevel_Load(object sender, EventArgs e)
	{
		btnCancel.Location = btnDone.Location;
		btnCancel.Width = 60;
		btnCancel.Height = 15;
		btnCancel.SendToBack();
		btnCancel.Visible = true;
		CancelButton = btnCancel;
		numericUpDown1.Value = ((Form_Main)Owner).iNewWarningLevel;
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Dispose();
	}
}
