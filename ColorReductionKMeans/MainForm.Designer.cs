using Label = System.Windows.Forms.Label;

namespace ColorReductionKMeans;

partial class MainForm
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
    private void InitializeComponent()
    {
        tableLayoutPanel1 = new TableLayoutPanel();
        label2 = new Label();
        label3 = new Label();
        PictureOld = new PictureBox();
        PictureNew = new PictureBox();
        leftControls = new FlowLayoutPanel();
        rightControls = new FlowLayoutPanel();
        ChangeImg = new Button();
        label1 = new Label();
        ColorCount = new TextBox();
        Refresh = new Button();
        SaveBtn = new Button();
        UploadBtn = new Button();
        tableLayoutPanel1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)PictureOld).BeginInit();
        ((System.ComponentModel.ISupportInitialize)PictureNew).BeginInit();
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
        tableLayoutPanel1.Controls.Add(PictureOld, 0, 1);
        tableLayoutPanel1.Controls.Add(PictureNew, 1, 1);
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
        PictureOld.BackColor = Color.White;
        PictureOld.BorderStyle = BorderStyle.FixedSingle;
        PictureOld.Dock = DockStyle.Fill;
        PictureOld.Location = new Point(27, 68);
        PictureOld.Margin = new Padding(8);
        PictureOld.Name = "pictureOld";
        PictureOld.Size = new Size(512, 488);
        PictureOld.SizeMode = PictureBoxSizeMode.Zoom;
        PictureOld.TabIndex = 2;
        PictureOld.TabStop = false;
        // 
        // pictureNew
        // 
        PictureNew.BackColor = Color.White;
        PictureNew.BorderStyle = BorderStyle.FixedSingle;
        PictureNew.Dock = DockStyle.Fill;
        PictureNew.Location = new Point(561, 68);
        PictureNew.Margin = new Padding(8);
        PictureNew.Name = "pictureNew";
        PictureNew.Size = new Size(512, 488);
        PictureNew.SizeMode = PictureBoxSizeMode.Zoom;
        PictureNew.TabIndex = 3;
        PictureNew.TabStop = false;
        // 
        // leftControls
        // 
        leftControls.Controls.Add(ChangeImg);
        leftControls.Controls.Add(UploadBtn);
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
        // ChangeImg
        // 
        ChangeImg.BackColor = Color.White;
        ChangeImg.Cursor = Cursors.Hand;
        ChangeImg.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
        ChangeImg.FlatStyle = FlatStyle.Flat;
        ChangeImg.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        ChangeImg.ForeColor = Color.FromArgb(31, 41, 55);
        ChangeImg.Location = new Point(11, 15);
        ChangeImg.Margin = new Padding(3, 3, 8, 3);
        ChangeImg.Name = "changeImg";
        ChangeImg.Size = new Size(150, 40);
        ChangeImg.TabIndex = 0;
        ChangeImg.Text = "Change Image";
        ChangeImg.UseVisualStyleBackColor = false;
        ChangeImg.Click += ChangeImg_Click;
        //
        // UploadBtn
        //
        UploadBtn.BackColor = Color.White;
        UploadBtn.Cursor = Cursors.Hand;
        UploadBtn.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
        UploadBtn.FlatStyle = FlatStyle.Flat;
        UploadBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        UploadBtn.ForeColor = Color.FromArgb(31, 41, 55);
        UploadBtn.Location = new Point(300, 15);
        UploadBtn.Margin = new Padding(3, 3, 8, 3);
        UploadBtn.Name = "uploadBtn";
        UploadBtn.Size = new Size(150, 40);
        UploadBtn.TabIndex = 0;
        UploadBtn.Text = "Upload Image";
        UploadBtn.UseVisualStyleBackColor = false;
        UploadBtn.Click += UploadBtn_Click;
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
        ColorCount.Text = "2";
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
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(244, 246, 250);
        ClientSize = new Size(1100, 680);
        Controls.Add(tableLayoutPanel1);
        MinimumSize = new Size(900, 560);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "K-Means Color Reduction";
        tableLayoutPanel1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)PictureOld).EndInit();
        ((System.ComponentModel.ISupportInitialize)PictureNew).EndInit();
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
    private Button ChangeImg;
    private Button UploadBtn;
    private PictureBox PictureOld;
    private PictureBox PictureNew;

}