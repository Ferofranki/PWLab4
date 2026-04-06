namespace PWLab4
{
    partial class Form1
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.radioButton90 = new System.Windows.Forms.RadioButton();
            this.radioButton180 = new System.Windows.Forms.RadioButton();
            this.radioButton270 = new System.Windows.Forms.RadioButton();
            this.btnRotate = new System.Windows.Forms.Button();
            this.btnInvert = new System.Windows.Forms.Button();
            this.btnUpsideDown = new System.Windows.Forms.Button();
            this.btnOnlyGreen = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(177, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(322, 426);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(12, 396);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(141, 42);
            this.btnLoad.TabIndex = 1;
            this.btnLoad.Text = "Load";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // radioButton90
            // 
            this.radioButton90.AutoSize = true;
            this.radioButton90.Location = new System.Drawing.Point(12, 13);
            this.radioButton90.Name = "radioButton90";
            this.radioButton90.Size = new System.Drawing.Size(42, 20);
            this.radioButton90.TabIndex = 2;
            this.radioButton90.TabStop = true;
            this.radioButton90.Text = "90";
            this.radioButton90.UseVisualStyleBackColor = true;
            // 
            // radioButton180
            // 
            this.radioButton180.AutoSize = true;
            this.radioButton180.Location = new System.Drawing.Point(12, 40);
            this.radioButton180.Name = "radioButton180";
            this.radioButton180.Size = new System.Drawing.Size(49, 20);
            this.radioButton180.TabIndex = 3;
            this.radioButton180.TabStop = true;
            this.radioButton180.Text = "180";
            this.radioButton180.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radioButton180.UseVisualStyleBackColor = true;
            // 
            // radioButton270
            // 
            this.radioButton270.AutoSize = true;
            this.radioButton270.Location = new System.Drawing.Point(13, 67);
            this.radioButton270.Name = "radioButton270";
            this.radioButton270.Size = new System.Drawing.Size(49, 20);
            this.radioButton270.TabIndex = 4;
            this.radioButton270.TabStop = true;
            this.radioButton270.Text = "270";
            this.radioButton270.UseVisualStyleBackColor = true;
            // 
            // btnRotate
            // 
            this.btnRotate.Location = new System.Drawing.Point(12, 93);
            this.btnRotate.Name = "btnRotate";
            this.btnRotate.Size = new System.Drawing.Size(141, 43);
            this.btnRotate.TabIndex = 5;
            this.btnRotate.Text = "Rotate";
            this.btnRotate.UseVisualStyleBackColor = true;
            this.btnRotate.Click += new System.EventHandler(this.btnRotate_Click);
            // 
            // btnInvert
            // 
            this.btnInvert.Location = new System.Drawing.Point(13, 142);
            this.btnInvert.Name = "btnInvert";
            this.btnInvert.Size = new System.Drawing.Size(140, 41);
            this.btnInvert.TabIndex = 6;
            this.btnInvert.Text = "Invert Colors";
            this.btnInvert.UseVisualStyleBackColor = true;
            this.btnInvert.Click += new System.EventHandler(this.btnInvert_Click);
            // 
            // btnUpsideDown
            // 
            this.btnUpsideDown.Location = new System.Drawing.Point(13, 190);
            this.btnUpsideDown.Name = "btnUpsideDown";
            this.btnUpsideDown.Size = new System.Drawing.Size(140, 44);
            this.btnUpsideDown.TabIndex = 7;
            this.btnUpsideDown.Text = "Upside Down";
            this.btnUpsideDown.UseVisualStyleBackColor = true;
            this.btnUpsideDown.Click += new System.EventHandler(this.btnUpsideDown_Click);
            // 
            // btnOnlyGreen
            // 
            this.btnOnlyGreen.Location = new System.Drawing.Point(13, 349);
            this.btnOnlyGreen.Name = "btnOnlyGreen";
            this.btnOnlyGreen.Size = new System.Drawing.Size(140, 41);
            this.btnOnlyGreen.TabIndex = 2;
            this.btnOnlyGreen.Text = "Only Green";
            this.btnOnlyGreen.UseVisualStyleBackColor = true;
            this.btnOnlyGreen.Click += new System.EventHandler(this.btnOnlyGreen_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(511, 450);
            this.Controls.Add(this.btnOnlyGreen);
            this.Controls.Add(this.btnUpsideDown);
            this.Controls.Add(this.btnInvert);
            this.Controls.Add(this.btnRotate);
            this.Controls.Add(this.radioButton270);
            this.Controls.Add(this.radioButton180);
            this.Controls.Add(this.radioButton90);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnOnlyGreen;
        private System.Windows.Forms.RadioButton radioButton90;
        private System.Windows.Forms.RadioButton radioButton180;
        private System.Windows.Forms.RadioButton radioButton270;
        private System.Windows.Forms.Button btnRotate;
        private System.Windows.Forms.Button btnInvert;
        private System.Windows.Forms.Button btnUpsideDown;
    }
}

