using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace pspHBSortTool;

public class Form_CategoryTool : Form
{
	private List<HBCategory> arrCat_Local;

	private IContainer components;

	private Panel panel1;

	private Label label1;

	private Button btnGoExisting;

	private ComboBox cboCat;

	private Panel panel2;

	private Label label2;

	private Button btnCreateNew;

	private TextBox txtCat;

	private Button btnCancel;

	private void ReduceCategories()
	{
		for (int num = arrCat_Local.Count - 1; num >= 0; num--)
		{
			if (arrCat_Local[num].DisplayName == "{All Items}")
			{
				arrCat_Local.RemoveAt(num);
			}
		}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(pspHBSortTool.Form_CategoryTool));
		this.panel1 = new System.Windows.Forms.Panel();
		this.label1 = new System.Windows.Forms.Label();
		this.btnGoExisting = new System.Windows.Forms.Button();
		this.cboCat = new System.Windows.Forms.ComboBox();
		this.btnCancel = new System.Windows.Forms.Button();
		this.panel2 = new System.Windows.Forms.Panel();
		this.label2 = new System.Windows.Forms.Label();
		this.btnCreateNew = new System.Windows.Forms.Button();
		this.txtCat = new System.Windows.Forms.TextBox();
		this.panel1.SuspendLayout();
		this.panel2.SuspendLayout();
		base.SuspendLayout();
		this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.panel1.Controls.Add(this.label1);
		this.panel1.Controls.Add(this.btnGoExisting);
		this.panel1.Controls.Add(this.cboCat);
		this.panel1.Controls.Add(this.btnCancel);
		this.panel1.Location = new System.Drawing.Point(13, 13);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(252, 67);
		this.panel1.TabIndex = 0;
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(8, 8);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(143, 13);
		this.label1.TabIndex = 0;
		this.label1.Text = "Select an existing category...";
		this.btnGoExisting.Location = new System.Drawing.Point(161, 25);
		this.btnGoExisting.Name = "btnGoExisting";
		this.btnGoExisting.Size = new System.Drawing.Size(75, 23);
		this.btnGoExisting.TabIndex = 2;
		this.btnGoExisting.Text = "Use Existing";
		this.btnGoExisting.UseVisualStyleBackColor = true;
		this.btnGoExisting.Click += new System.EventHandler(this.btnGoExisting_Click);
		this.cboCat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCat.FormattingEnabled = true;
		this.cboCat.Location = new System.Drawing.Point(11, 26);
		this.cboCat.Name = "cboCat";
		this.cboCat.Size = new System.Drawing.Size(144, 21);
		this.cboCat.TabIndex = 1;
		this.cboCat.SelectedIndexChanged += new System.EventHandler(this.cboCat_SelectedIndexChanged);
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Location = new System.Drawing.Point(175, 37);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(75, 23);
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Visible = false;
		this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
		this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.panel2.Controls.Add(this.label2);
		this.panel2.Controls.Add(this.btnCreateNew);
		this.panel2.Controls.Add(this.txtCat);
		this.panel2.Location = new System.Drawing.Point(13, 86);
		this.panel2.Name = "panel2";
		this.panel2.Size = new System.Drawing.Size(252, 67);
		this.panel2.TabIndex = 1;
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(8, 8);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(111, 13);
		this.label2.TabIndex = 0;
		this.label2.Text = "Or type a new name...";
		this.btnCreateNew.Location = new System.Drawing.Point(161, 25);
		this.btnCreateNew.Name = "btnCreateNew";
		this.btnCreateNew.Size = new System.Drawing.Size(75, 23);
		this.btnCreateNew.TabIndex = 2;
		this.btnCreateNew.Text = "Create New";
		this.btnCreateNew.UseVisualStyleBackColor = true;
		this.btnCreateNew.Click += new System.EventHandler(this.btnCreateNew_Click);
		this.txtCat.Location = new System.Drawing.Point(11, 26);
		this.txtCat.Name = "txtCat";
		this.txtCat.Size = new System.Drawing.Size(144, 20);
		this.txtCat.TabIndex = 1;
		this.txtCat.TextChanged += new System.EventHandler(this.txtCat_TextChanged);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(277, 167);
		base.Controls.Add(this.panel2);
		base.Controls.Add(this.panel1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "Form_CategoryTool";
		base.ShowInTaskbar = false;
		this.Text = "Category Tool";
		base.Load += new System.EventHandler(this.Form_CategoryTool_Load);
		this.panel1.ResumeLayout(false);
		this.panel1.PerformLayout();
		this.panel2.ResumeLayout(false);
		this.panel2.PerformLayout();
		base.ResumeLayout(false);
	}

	public Form_CategoryTool()
	{
		InitializeComponent();
	}

	private void Form_CategoryTool_Load(object sender, EventArgs e)
	{
		btnCancel.Location = btnGoExisting.Location;
		btnCancel.Width = 60;
		btnCancel.Height = 15;
		btnCancel.SendToBack();
		btnCancel.Visible = true;
		CancelButton = btnCancel;
		btnCreateNew.Enabled = false;
		btnGoExisting.Enabled = false;
		arrCat_Local = new List<HBCategory>(((Form_Main)Owner).arrCategories);
		ReduceCategories();
		foreach (HBCategory item in arrCat_Local)
		{
			cboCat.Items.Add(item.DisplayName);
		}
		cboCat.Text = cboCat.Items[0].ToString();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Dispose();
	}

	private void btnCreateNew_Click(object sender, EventArgs e)
	{
		((Form_Main)Owner).sChosenCategory = txtCat.Text;
		Dispose();
	}

	private void btnGoExisting_Click(object sender, EventArgs e)
	{
		((Form_Main)Owner).sChosenCategory = cboCat.Text;
		Dispose();
	}

	private void cboCat_SelectedIndexChanged(object sender, EventArgs e)
	{
		btnGoExisting.Enabled = true;
	}

	private void txtCat_TextChanged(object sender, EventArgs e)
	{
		if (txtCat.Text.Length > 0)
		{
			btnCreateNew.Enabled = true;
		}
		else
		{
			btnCreateNew.Enabled = false;
		}
	}
}
