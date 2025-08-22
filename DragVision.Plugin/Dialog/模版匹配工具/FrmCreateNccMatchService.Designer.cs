namespace DragVision.Plugin.Dialog.模版匹配工具
{
    partial class FrmCreateNccMatchService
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
            halconDisplayControl1 = new Controls.HalconDisplayControl();
            splitContainer1 = new System.Windows.Forms.SplitContainer();
            btnExcuteComplete = new System.Windows.Forms.Button();
            btnCreateModel = new System.Windows.Forms.Button();
            textCreateTimeSpan = new System.Windows.Forms.TextBox();
            label11 = new System.Windows.Forms.Label();
            textContrast = new System.Windows.Forms.TextBox();
            label10 = new System.Windows.Forms.Label();
            cbMetric = new System.Windows.Forms.ComboBox();
            label7 = new System.Windows.Forms.Label();
            textAngleExtend = new System.Windows.Forms.TextBox();
            label4 = new System.Windows.Forms.Label();
            textAngleStart = new System.Windows.Forms.TextBox();
            label3 = new System.Windows.Forms.Label();
            cbNumLevels = new System.Windows.Forms.ComboBox();
            label2 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // halconDisplayControl1
            // 
            halconDisplayControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            halconDisplayControl1.Location = new System.Drawing.Point(0, 0);
            halconDisplayControl1.Name = "halconDisplayControl1";
            halconDisplayControl1.Size = new System.Drawing.Size(661, 572);
            halconDisplayControl1.TabIndex = 0;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            splitContainer1.Location = new System.Drawing.Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(halconDisplayControl1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(btnExcuteComplete);
            splitContainer1.Panel2.Controls.Add(btnCreateModel);
            splitContainer1.Panel2.Controls.Add(textCreateTimeSpan);
            splitContainer1.Panel2.Controls.Add(label11);
            splitContainer1.Panel2.Controls.Add(textContrast);
            splitContainer1.Panel2.Controls.Add(label10);
            splitContainer1.Panel2.Controls.Add(cbMetric);
            splitContainer1.Panel2.Controls.Add(label7);
            splitContainer1.Panel2.Controls.Add(textAngleExtend);
            splitContainer1.Panel2.Controls.Add(label4);
            splitContainer1.Panel2.Controls.Add(textAngleStart);
            splitContainer1.Panel2.Controls.Add(label3);
            splitContainer1.Panel2.Controls.Add(cbNumLevels);
            splitContainer1.Panel2.Controls.Add(label2);
            splitContainer1.Panel2.Controls.Add(label1);
            splitContainer1.Size = new System.Drawing.Size(1069, 572);
            splitContainer1.SplitterDistance = 661;
            splitContainer1.TabIndex = 1;
            // 
            // btnExcuteComplete
            // 
            btnExcuteComplete.BackColor = System.Drawing.Color.Teal;
            btnExcuteComplete.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnExcuteComplete.ForeColor = System.Drawing.Color.White;
            btnExcuteComplete.Location = new System.Drawing.Point(20, 513);
            btnExcuteComplete.Name = "btnExcuteComplete";
            btnExcuteComplete.Size = new System.Drawing.Size(130, 50);
            btnExcuteComplete.TabIndex = 30;
            btnExcuteComplete.Text = "执行完成";
            btnExcuteComplete.UseVisualStyleBackColor = false;
            btnExcuteComplete.Click += btnExcuteComplete_Click;
            // 
            // btnCreateModel
            // 
            btnCreateModel.BackColor = System.Drawing.Color.Teal;
            btnCreateModel.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnCreateModel.ForeColor = System.Drawing.Color.White;
            btnCreateModel.Location = new System.Drawing.Point(20, 370);
            btnCreateModel.Name = "btnCreateModel";
            btnCreateModel.Size = new System.Drawing.Size(130, 50);
            btnCreateModel.TabIndex = 29;
            btnCreateModel.Text = "创建模板";
            btnCreateModel.UseVisualStyleBackColor = false;
            btnCreateModel.Click += btnCreateModel_Click;
            // 
            // textCreateTimeSpan
            // 
            textCreateTimeSpan.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            textCreateTimeSpan.Location = new System.Drawing.Point(153, 273);
            textCreateTimeSpan.Name = "textCreateTimeSpan";
            textCreateTimeSpan.ReadOnly = true;
            textCreateTimeSpan.Size = new System.Drawing.Size(147, 26);
            textCreateTimeSpan.TabIndex = 28;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            label11.Location = new System.Drawing.Point(52, 277);
            label11.Name = "label11";
            label11.Size = new System.Drawing.Size(69, 19);
            label11.TabIndex = 27;
            label11.Text = "创建耗时:";
            // 
            // textContrast
            // 
            textContrast.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            textContrast.Location = new System.Drawing.Point(153, 232);
            textContrast.Name = "textContrast";
            textContrast.Size = new System.Drawing.Size(147, 26);
            textContrast.TabIndex = 26;
            textContrast.Text = "10";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            label10.Location = new System.Drawing.Point(52, 236);
            label10.Name = "label10";
            label10.Size = new System.Drawing.Size(69, 19);
            label10.TabIndex = 25;
            label10.Text = "对比度:";
            // 
            // cbMetric
            // 
            cbMetric.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            cbMetric.FormattingEnabled = true;
            cbMetric.Items.AddRange(new object[] { "ignore_color_polarity", "ignore_global_polarity", "ignore_local_polarity", "use_polarity" });
            cbMetric.Location = new System.Drawing.Point(153, 192);
            cbMetric.Name = "cbMetric";
            cbMetric.Size = new System.Drawing.Size(147, 28);
            cbMetric.TabIndex = 24;
            cbMetric.Text = "use_polarity";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            label7.Location = new System.Drawing.Point(80, 196);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(41, 19);
            label7.TabIndex = 23;
            label7.Text = "极性:";
            // 
            // textAngleExtend
            // 
            textAngleExtend.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            textAngleExtend.Location = new System.Drawing.Point(153, 155);
            textAngleExtend.Name = "textAngleExtend";
            textAngleExtend.Size = new System.Drawing.Size(147, 26);
            textAngleExtend.TabIndex = 18;
            textAngleExtend.Text = "360";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            label4.Location = new System.Drawing.Point(52, 159);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(69, 19);
            label4.TabIndex = 17;
            label4.Text = "角度范围:";
            // 
            // textAngleStart
            // 
            textAngleStart.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            textAngleStart.Location = new System.Drawing.Point(153, 117);
            textAngleStart.Name = "textAngleStart";
            textAngleStart.Size = new System.Drawing.Size(147, 26);
            textAngleStart.TabIndex = 16;
            textAngleStart.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            label3.Location = new System.Drawing.Point(52, 121);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(69, 19);
            label3.TabIndex = 15;
            label3.Text = "起始角度:";
            // 
            // cbNumLevels
            // 
            cbNumLevels.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            cbNumLevels.FormattingEnabled = true;
            cbNumLevels.Items.AddRange(new object[] { "auto", "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "10" });
            cbNumLevels.Location = new System.Drawing.Point(153, 78);
            cbNumLevels.Name = "cbNumLevels";
            cbNumLevels.Size = new System.Drawing.Size(147, 28);
            cbNumLevels.TabIndex = 14;
            cbNumLevels.Text = "auto";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            label2.Location = new System.Drawing.Point(52, 79);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(83, 19);
            label2.TabIndex = 13;
            label2.Text = "金字塔层数:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            label1.Location = new System.Drawing.Point(141, 9);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(154, 22);
            label1.TabIndex = 12;
            label1.Text = "创建NCC模板参数";
            // 
            // FrmCreateNccMatchService
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1069, 572);
            Controls.Add(splitContainer1);
            Name = "FrmCreateNccMatchService";
            Text = "FrmCreateNccMatchService";
            Load += FrmCreateNccMatchService_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Controls.HalconDisplayControl halconDisplayControl1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button btnExcuteComplete;
        private System.Windows.Forms.Button btnCreateModel;
        private System.Windows.Forms.TextBox textCreateTimeSpan;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox textContrast;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cbMetric;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textAngleExtend;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textAngleStart;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbNumLevels;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}