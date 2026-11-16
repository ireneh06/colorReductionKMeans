namespace ColorReductionKMeans
{
    partial class DIF
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            difBox = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)difBox).BeginInit();
            SuspendLayout();
            // 
            // difBox
            // 
            difBox.Dock = DockStyle.Fill;
            difBox.Location = new Point(0, 0);
            difBox.Name = "difBox";
            difBox.Size = new Size(800, 450);
            difBox.SizeMode = PictureBoxSizeMode.Zoom;
            difBox.TabIndex = 0;
            difBox.TabStop = false;
            // 
            // DIF
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(difBox);
            Name = "DIF";
            Text = "DIF";
            ((System.ComponentModel.ISupportInitialize)difBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox difBox;
    }
}