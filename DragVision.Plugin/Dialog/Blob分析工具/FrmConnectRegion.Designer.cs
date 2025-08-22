namespace DragVision.Plugin.Dialog.Blob分析工具
{
    partial class FrmConnectRegion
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
            this.halconDisplayControl1 = new DragVision.Controls.HalconDisplayControl();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.trackBarMaxArea = new System.Windows.Forms.TrackBar();
            this.trackBarMinArea = new System.Windows.Forms.TrackBar();
            this.textMaxArea = new System.Windows.Forms.TextBox();
            this.textMinArea = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.trackBarCircularity = new System.Windows.Forms.TrackBar();
            this.textCircularity = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.trackBarWidth = new System.Windows.Forms.TrackBar();
            this.textWidth = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.trackBarHeight = new System.Windows.Forms.TrackBar();
            this.textHeight = new System.Windows.Forms.TextBox();
            this.btnExecuteComplete = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarMaxArea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarMinArea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarCircularity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarHeight)).BeginInit();
            this.SuspendLayout();
            // 
            // halconDisplayControl1
            // 
            this.halconDisplayControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.halconDisplayControl1.Location = new System.Drawing.Point(12, 12);
            this.halconDisplayControl1.Name = "halconDisplayControl1";
            this.halconDisplayControl1.Size = new System.Drawing.Size(500, 400);
            this.halconDisplayControl1.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.trackBarHeight);
            this.groupBox1.Controls.Add(this.textHeight);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.trackBarWidth);
            this.groupBox1.Controls.Add(this.textWidth);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.trackBarCircularity);
            this.groupBox1.Controls.Add(this.textCircularity);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.trackBarMaxArea);
            this.groupBox1.Controls.Add(this.trackBarMinArea);
            this.groupBox1.Controls.Add(this.textMaxArea);
            this.groupBox1.Controls.Add(this.textMinArea);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(530, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(250, 350);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "参数设置";
            // 
            // trackBarMaxArea
            // 
            this.trackBarMaxArea.Location = new System.Drawing.Point(10, 110);
            this.trackBarMaxArea.Maximum = 10000;
            this.trackBarMaxArea.Name = "trackBarMaxArea";
            this.trackBarMaxArea.Size = new System.Drawing.Size(230, 45);
            this.trackBarMaxArea.TabIndex = 5;
            this.trackBarMaxArea.Value = 1000;
            this.trackBarMaxArea.ValueChanged += new System.EventHandler(this.trackBarArea_ValueChanged);
            // 
            // trackBarMinArea
            // 
            this.trackBarMinArea.Location = new System.Drawing.Point(10, 45);
            this.trackBarMinArea.Maximum = 1000;
            this.trackBarMinArea.Name = "trackBarMinArea";
            this.trackBarMinArea.Size = new System.Drawing.Size(230, 45);
            this.trackBarMinArea.TabIndex = 4;
            this.trackBarMinArea.ValueChanged += new System.EventHandler(this.trackBarArea_ValueChanged);
            // 
            // textMaxArea
            // 
            this.textMaxArea.Location = new System.Drawing.Point(180, 85);
            this.textMaxArea.Name = "textMaxArea";
            this.textMaxArea.ReadOnly = true;
            this.textMaxArea.Size = new System.Drawing.Size(60, 21);
            this.textMaxArea.TabIndex = 3;
            this.textMaxArea.Text = "1000";
            // 
            // textMinArea
            // 
            this.textMinArea.Location = new System.Drawing.Point(180, 20);
            this.textMinArea.Name = "textMinArea";
            this.textMinArea.ReadOnly = true;
            this.textMinArea.Size = new System.Drawing.Size(60, 21);
            this.textMinArea.TabIndex = 2;
            this.textMinArea.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 155);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 12);
            this.label3.TabIndex = 6;
            this.label3.Text = "圆度值";
            // 
            // trackBarCircularity
            // 
            this.trackBarCircularity.Location = new System.Drawing.Point(10, 175);
            this.trackBarCircularity.Maximum = 100;
            this.trackBarCircularity.Name = "trackBarCircularity";
            this.trackBarCircularity.Size = new System.Drawing.Size(230, 45);
            this.trackBarCircularity.TabIndex = 7;
            this.trackBarCircularity.Value = 0;
            this.trackBarCircularity.ValueChanged += new System.EventHandler(this.trackBarArea_ValueChanged);
            // 
            // textCircularity
            // 
            this.textCircularity.Location = new System.Drawing.Point(180, 150);
            this.textCircularity.Name = "textCircularity";
            this.textCircularity.ReadOnly = true;
            this.textCircularity.Size = new System.Drawing.Size(60, 21);
            this.textCircularity.TabIndex = 8;
            this.textCircularity.Text = "0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 220);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 9;
            this.label4.Text = "宽度值";
            // 
            // trackBarWidth
            // 
            this.trackBarWidth.Location = new System.Drawing.Point(10, 240);
            this.trackBarWidth.Maximum = 1000;
            this.trackBarWidth.Name = "trackBarWidth";
            this.trackBarWidth.Size = new System.Drawing.Size(230, 45);
            this.trackBarWidth.TabIndex = 10;
            this.trackBarWidth.Value = 0;
            this.trackBarWidth.ValueChanged += new System.EventHandler(this.trackBarArea_ValueChanged);
            // 
            // textWidth
            // 
            this.textWidth.Location = new System.Drawing.Point(180, 215);
            this.textWidth.Name = "textWidth";
            this.textWidth.ReadOnly = true;
            this.textWidth.Size = new System.Drawing.Size(60, 21);
            this.textWidth.TabIndex = 11;
            this.textWidth.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 285);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 12);
            this.label5.TabIndex = 12;
            this.label5.Text = "高度值";
            // 
            // trackBarHeight
            // 
            this.trackBarHeight.Location = new System.Drawing.Point(10, 305);
            this.trackBarHeight.Maximum = 1000;
            this.trackBarHeight.Name = "trackBarHeight";
            this.trackBarHeight.Size = new System.Drawing.Size(230, 45);
            this.trackBarHeight.TabIndex = 13;
            this.trackBarHeight.Value = 0;
            this.trackBarHeight.ValueChanged += new System.EventHandler(this.trackBarArea_ValueChanged);
            // 
            // textHeight
            // 
            this.textHeight.Location = new System.Drawing.Point(180, 280);
            this.textHeight.Name = "textHeight";
            this.textHeight.ReadOnly = true;
            this.textHeight.Size = new System.Drawing.Size(60, 21);
            this.textHeight.TabIndex = 14;
            this.textHeight.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "最大面积";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "最小面积";
            // 
            // btnExecuteComplete
            // 
            this.btnExecuteComplete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExecuteComplete.Location = new System.Drawing.Point(680, 389);
            this.btnExecuteComplete.Name = "btnExecuteComplete";
            this.btnExecuteComplete.Size = new System.Drawing.Size(100, 30);
            this.btnExecuteComplete.TabIndex = 2;
            this.btnExecuteComplete.Text = "执行完成";
            this.btnExecuteComplete.UseVisualStyleBackColor = true;
            this.btnExecuteComplete.Click += new System.EventHandler(this.btnExecuteComplete_Click);
            // 
            // FrmConnectRegion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnExecuteComplete);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.halconDisplayControl1);
            this.Name = "FrmConnectRegion";
            this.Text = "连通区域分析";
            this.Load += new System.EventHandler(this.FrmConnectRegion_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarMaxArea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarMinArea)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DragVision.Controls.HalconDisplayControl halconDisplayControl1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TrackBar trackBarMaxArea;
        private System.Windows.Forms.TrackBar trackBarMinArea;
        private System.Windows.Forms.TextBox textMaxArea;
        private System.Windows.Forms.TextBox textMinArea;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TrackBar trackBarCircularity;
        private System.Windows.Forms.TextBox textCircularity;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TrackBar trackBarWidth;
        private System.Windows.Forms.TextBox textWidth;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TrackBar trackBarHeight;
        private System.Windows.Forms.TextBox textHeight;
        private System.Windows.Forms.Button btnExecuteComplete;
    }
}