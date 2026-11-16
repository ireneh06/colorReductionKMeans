using System.Reflection.Emit;
using Label = System.Windows.Forms.Label;

namespace ColorReductionKMeans;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code
    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    //private void InitializeComponent()
    //{
    //    Refresh = new Button();
    //    tableLayoutPanel1 = new TableLayoutPanel();
    //    label2 = new Label();
    //    label3 = new Label();
    //    label1 = new Label();
    //    ColorCount = new TextBox();
    //    changeImg = new Button();
    //    pictureOld = new PictureBox();
    //    pictureNew = new PictureBox();
    //    tableLayoutPanel1.SuspendLayout();
    //    ((System.ComponentModel.ISupportInitialize)pictureOld).BeginInit();
    //    ((System.ComponentModel.ISupportInitialize)pictureNew).BeginInit();
    //    SuspendLayout();
    //    // 
    //    // Refresh
    //    // 
    //    Refresh.BackColor = Color.LavenderBlush;
    //    Refresh.Dock = DockStyle.Fill;
    //    Refresh.Location = new Point(868, 846);
    //    Refresh.Margin = new Padding(5);
    //    Refresh.Name = "Refresh";
    //    Refresh.Size = new Size(854, 41);
    //    Refresh.TabIndex = 0;
    //    Refresh.Text = "Refresh";
    //    Refresh.UseVisualStyleBackColor = false;
    //    Refresh.Click += Refresh_Click;
    //    // 
    //    // tableLayoutPanel1
    //    // 
    //    tableLayoutPanel1.ColumnCount = 2;
    //    tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
    //    tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
    //    tableLayoutPanel1.Controls.Add(label2, 0, 0);
    //    tableLayoutPanel1.Controls.Add(Refresh, 1, 3);
    //    tableLayoutPanel1.Controls.Add(label3, 1, 0);
    //    tableLayoutPanel1.Controls.Add(label1, 0, 2);
    //    tableLayoutPanel1.Controls.Add(ColorCount, 0, 3);
    //    tableLayoutPanel1.Controls.Add(changeImg, 1, 2);
    //    tableLayoutPanel1.Controls.Add(pictureOld, 0, 1);
    //    tableLayoutPanel1.Controls.Add(pictureNew, 1, 1);
    //    tableLayoutPanel1.Dock = DockStyle.Fill;
    //    tableLayoutPanel1.Location = new Point(0, 0);
    //    tableLayoutPanel1.Margin = new Padding(5);
    //    tableLayoutPanel1.Name = "tableLayoutPanel1";
    //    tableLayoutPanel1.RowCount = 5;
    //    tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 53F));
    //    tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 91.40811F));
    //    tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 8.591886F));
    //    tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 51F));
    //    tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 51F));
    //    tableLayoutPanel1.Size = new Size(1727, 944);
    //    tableLayoutPanel1.TabIndex = 1;
    //    // 
    //    // label2
    //    // 
    //    label2.AutoSize = true;
    //    label2.Dock = DockStyle.Fill;
    //    label2.Font = new Font("Ebrima", 10.8F, FontStyle.Bold);
    //    label2.Location = new Point(5, 0);
    //    label2.Margin = new Padding(5, 0, 5, 0);
    //    label2.Name = "label2";
    //    label2.Size = new Size(853, 53);
    //    label2.TabIndex = 3;
    //    label2.Text = "Original Picture:";
    //    label2.TextAlign = ContentAlignment.MiddleCenter;
    //    // 
    //    // label3
    //    // 
    //    label3.AutoSize = true;
    //    label3.Dock = DockStyle.Fill;
    //    label3.Font = new Font("Ebrima", 10.8F, FontStyle.Bold);
    //    label3.Location = new Point(868, 0);
    //    label3.Margin = new Padding(5, 0, 5, 0);
    //    label3.Name = "label3";
    //    label3.Size = new Size(854, 53);
    //    label3.TabIndex = 4;
    //    label3.Text = "Altered Picture:";
    //    label3.TextAlign = ContentAlignment.MiddleCenter;
    //    // 
    //    // label1
    //    // 
    //    label1.AutoSize = true;
    //    label1.Dock = DockStyle.Fill;
    //    label1.Font = new Font("Ebrima", 10.8F, FontStyle.Bold);
    //    label1.Location = new Point(5, 774);
    //    label1.Margin = new Padding(5, 0, 5, 0);
    //    label1.Name = "label1";
    //    label1.Size = new Size(853, 67);
    //    label1.TabIndex = 2;
    //    label1.Text = "Number of Colors:";
    //    label1.TextAlign = ContentAlignment.MiddleCenter;
    //    // 
    //    // ColorCount
    //    // 
    //    ColorCount.Dock = DockStyle.Fill;
    //    ColorCount.Location = new Point(5, 846);
    //    ColorCount.Margin = new Padding(5);
    //    ColorCount.Name = "ColorCount";
    //    ColorCount.Size = new Size(853, 39);
    //    ColorCount.TabIndex = 1;
    //    ColorCount.UseWaitCursor = true;
    //    // 
    //    // changeImg
    //    // 
    //    changeImg.BackColor = Color.LavenderBlush;
    //    changeImg.Dock = DockStyle.Fill;
    //    changeImg.Location = new Point(868, 779);
    //    changeImg.Margin = new Padding(5);
    //    changeImg.Name = "changeImg";
    //    changeImg.Size = new Size(854, 57);
    //    changeImg.TabIndex = 5;
    //    changeImg.Text = "ChangeImage";
    //    changeImg.UseVisualStyleBackColor = false;
    //    changeImg.Click += changeImg_Click;
    //    // 
    //    // pictureOld
    //    // 
    //    pictureOld.Dock = DockStyle.Fill;
    //    pictureOld.Location = new Point(5, 58);
    //    pictureOld.Margin = new Padding(5);
    //    pictureOld.Name = "pictureOld";
    //    pictureOld.Size = new Size(853, 711);
    //    pictureOld.SizeMode = PictureBoxSizeMode.Zoom;
    //    pictureOld.TabIndex = 6;
    //    pictureOld.TabStop = false;
    //    // 
    //    // pictureNew
    //    // 
    //    pictureNew.Dock = DockStyle.Fill;
    //    pictureNew.Location = new Point(868, 58);
    //    pictureNew.Margin = new Padding(5);
    //    pictureNew.Name = "pictureNew";
    //    pictureNew.Size = new Size(854, 711);
    //    pictureNew.SizeMode = PictureBoxSizeMode.Zoom;
    //    pictureNew.TabIndex = 7;
    //    pictureNew.TabStop = false;
    //    // 
    //    // Form1
    //    // 
    //    AutoScaleDimensions = new SizeF(13F, 32F);
    //    AutoScaleMode = AutoScaleMode.Font;
    //    AutoSize = true;
    //    BackColor = Color.PaleTurquoise;
    //    ClientSize = new Size(1727, 944);
    //    Controls.Add(tableLayoutPanel1);
    //    Margin = new Padding(5);
    //    Name = "Form1";
    //    Text = "kMeans";
    //    tableLayoutPanel1.ResumeLayout(false);
    //    tableLayoutPanel1.PerformLayout();
    //    ((System.ComponentModel.ISupportInitialize)pictureOld).EndInit();
    //    ((System.ComponentModel.ISupportInitialize)pictureNew).EndInit();
    //    ResumeLayout(false);
    //}



    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        tableLayoutPanel1 = new TableLayoutPanel();
        label2 = new Label();
        label3 = new Label();
        pictureOld = new PictureBox();
        pictureNew = new PictureBox();
        leftControls = new FlowLayoutPanel();
        rightControls = new FlowLayoutPanel();
        changeImg = new Button();
        label1 = new Label();
        ColorCount = new TextBox();
        Refresh = new Button();
        SaveBtn = new Button();
        tableLayoutPanel1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureOld).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pictureNew).BeginInit();
        leftControls.SuspendLayout();
        rightControls.SuspendLayout();
        SuspendLayout();
        // 
        // tableLayoutPanel1
        // 
        tableLayoutPanel1.ColumnCount = 2;
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tableLayoutPanel1.Controls.Add(label2, 0, 0);
        tableLayoutPanel1.Controls.Add(label3, 1, 0);
        tableLayoutPanel1.Controls.Add(pictureOld, 0, 1);
        tableLayoutPanel1.Controls.Add(pictureNew, 1, 1);
        tableLayoutPanel1.Controls.Add(leftControls, 0, 2);
        tableLayoutPanel1.Controls.Add(rightControls, 1, 2);
        tableLayoutPanel1.Dock = DockStyle.Fill;
        tableLayoutPanel1.Location = new Point(0, 0);
        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.Padding = new Padding(16);
        tableLayoutPanel1.RowCount = 3;
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        tableLayoutPanel1.Size = new Size(1100, 680);
        tableLayoutPanel1.TabIndex = 0;
        // 
        // label2
        // 
        label2.Dock = DockStyle.Fill;
        label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        label2.ForeColor = Color.FromArgb(31, 41, 55);
        label2.Location = new Point(19, 16);
        label2.Name = "label2";
        label2.Size = new Size(528, 44);
        label2.TabIndex = 0;
        label2.Text = "Original Picture";
        label2.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // label3
        // 
        label3.Dock = DockStyle.Fill;
        label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        label3.ForeColor = Color.FromArgb(31, 41, 55);
        label3.Location = new Point(553, 16);
        label3.Name = "label3";
        label3.Size = new Size(528, 44);
        label3.TabIndex = 1;
        label3.Text = "Altered Picture";
        label3.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pictureOld
        // 
        pictureOld.BackColor = Color.White;
        pictureOld.BorderStyle = BorderStyle.FixedSingle;
        pictureOld.Dock = DockStyle.Fill;
        pictureOld.Location = new Point(27, 68);
        pictureOld.Margin = new Padding(8);
        pictureOld.Name = "pictureOld";
        pictureOld.Size = new Size(512, 488);
        pictureOld.SizeMode = PictureBoxSizeMode.Zoom;
        pictureOld.TabIndex = 2;
        pictureOld.TabStop = false;
        // 
        // pictureNew
        // 
        pictureNew.BackColor = Color.White;
        pictureNew.BorderStyle = BorderStyle.FixedSingle;
        pictureNew.Dock = DockStyle.Fill;
        pictureNew.Location = new Point(561, 68);
        pictureNew.Margin = new Padding(8);
        pictureNew.Name = "pictureNew";
        pictureNew.Size = new Size(512, 488);
        pictureNew.SizeMode = PictureBoxSizeMode.Zoom;
        pictureNew.TabIndex = 3;
        pictureNew.TabStop = false;
        // 
        // leftControls
        // 
        leftControls.Controls.Add(changeImg);
        leftControls.Dock = DockStyle.Fill;
        leftControls.Location = new Point(19, 603);
        leftControls.Name = "leftControls";
        leftControls.Padding = new Padding(8, 12, 8, 8);
        leftControls.Size = new Size(528, 58);
        leftControls.TabIndex = 4;
        leftControls.WrapContents = false;
        // 
        // rightControls
        // 
        rightControls.Controls.Add(label1);
        rightControls.Controls.Add(ColorCount);
        rightControls.Controls.Add(Refresh);
        rightControls.Controls.Add(SaveBtn);
        rightControls.Dock = DockStyle.Fill;
        rightControls.Location = new Point(553, 603);
        rightControls.Name = "rightControls";
        rightControls.Padding = new Padding(8, 12, 8, 8);
        rightControls.Size = new Size(528, 58);
        rightControls.TabIndex = 5;
        rightControls.WrapContents = false;
        // 
        // changeImg
        // 
        changeImg.BackColor = Color.White;
        changeImg.Cursor = Cursors.Hand;
        changeImg.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
        changeImg.FlatStyle = FlatStyle.Flat;
        changeImg.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        changeImg.ForeColor = Color.FromArgb(31, 41, 55);
        changeImg.Location = new Point(11, 15);
        changeImg.Margin = new Padding(3, 3, 8, 3);
        changeImg.Name = "changeImg";
        changeImg.Size = new Size(150, 40);
        changeImg.TabIndex = 0;
        changeImg.Text = "Change Image";
        changeImg.UseVisualStyleBackColor = false;
        changeImg.Click += changeImg_Click;
        // 
        // label1
        // 
        label1.Font = new Font("Segoe UI", 10F);
        label1.ForeColor = Color.FromArgb(31, 41, 55);
        label1.Location = new Point(11, 15);
        label1.Margin = new Padding(3, 3, 3, 0);
        label1.Name = "label1";
        label1.Size = new Size(135, 40);
        label1.TabIndex = 0;
        label1.Text = "Number of Colors:";
        label1.TextAlign = ContentAlignment.MiddleRight;
        // 
        // ColorCount
        // 
        ColorCount.Font = new Font("Segoe UI", 12F);
        ColorCount.Location = new Point(152, 20);
        ColorCount.Margin = new Padding(3, 8, 12, 3);
        ColorCount.MaxLength = 3;
        ColorCount.Name = "ColorCount";
        ColorCount.Size = new Size(60, 29);
        ColorCount.TabIndex = 1;
        ColorCount.Text = "8";
        ColorCount.TextAlign = HorizontalAlignment.Center;
        // 
        // Refresh
        // 
        Refresh.BackColor = Color.FromArgb(79, 70, 229);
        Refresh.Cursor = Cursors.Hand;
        Refresh.FlatAppearance.BorderSize = 0;
        Refresh.FlatStyle = FlatStyle.Flat;
        Refresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        Refresh.ForeColor = Color.White;
        Refresh.Location = new Point(227, 15);
        Refresh.Margin = new Padding(3, 3, 8, 3);
        Refresh.Name = "Refresh";
        Refresh.Size = new Size(110, 40);
        Refresh.TabIndex = 2;
        Refresh.Text = "Refresh";
        Refresh.UseVisualStyleBackColor = false;
        Refresh.Click += Refresh_Click;
        // 
        // SaveBtn
        // 
        SaveBtn.BackColor = Color.FromArgb(16, 185, 129);
        SaveBtn.Cursor = Cursors.Hand;
        SaveBtn.Enabled = false;
        SaveBtn.FlatAppearance.BorderSize = 0;
        SaveBtn.FlatStyle = FlatStyle.Flat;
        SaveBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        SaveBtn.ForeColor = Color.White;
        SaveBtn.Location = new Point(348, 15);
        SaveBtn.Name = "SaveBtn";
        SaveBtn.Size = new Size(130, 40);
        SaveBtn.TabIndex = 3;
        SaveBtn.Text = "Save Picture";
        SaveBtn.UseVisualStyleBackColor = false;
        SaveBtn.Click += SaveBtn_Click;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(244, 246, 250);
        ClientSize = new Size(1100, 680);
        Controls.Add(tableLayoutPanel1);
        MinimumSize = new Size(900, 560);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "K-Means Color Reduction";
        tableLayoutPanel1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pictureOld).EndInit();
        ((System.ComponentModel.ISupportInitialize)pictureNew).EndInit();
        leftControls.ResumeLayout(false);
        rightControls.ResumeLayout(false);
        rightControls.PerformLayout();
        ResumeLayout(false);
    }
    #endregion

    private FlowLayoutPanel leftControls;
    private FlowLayoutPanel rightControls;
    private Button SaveBtn;
    private Button Refresh;
    private TableLayoutPanel tableLayoutPanel1;
    private TextBox ColorCount;
    private Label label1;
    private Label label2;
    private Label label3;
    private Button changeImg;
    private PictureBox pictureOld;
    private PictureBox pictureNew;

}