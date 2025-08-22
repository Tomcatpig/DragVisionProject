namespace DragVision.Plugin.Dialog.图像采集工具
{
    partial class FrmLocalImageCollect
    {
        /// <summary>
        /// 必需的设计器变量
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容
        /// </summary>
        private void InitializeComponent()
        {
            this.halconDisplayControl1 = new DragVision.Controls.HalconDisplayControl();
            this.btnLoadImage = new System.Windows.Forms.Button();
            this.btnExecuteComplete = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // halconDisplayControl1
            // 
            this.halconDisplayControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.halconDisplayControl1.Location = new System.Drawing.Point(0, 0);
            this.halconDisplayControl1.Name = "halconDisplayControl1";
            this.halconDisplayControl1.Size = new System.Drawing.Size(800, 400);
            this.halconDisplayControl1.TabIndex = 0;
            // 
            // btnLoadImage
            // 
            this.btnLoadImage.Location = new System.Drawing.Point(12, 416);
            this.btnLoadImage.Name = "btnLoadImage";
            this.btnLoadImage.Size = new System.Drawing.Size(120, 30);
            this.btnLoadImage.TabIndex = 1;
            this.btnLoadImage.Text = "加载图片";
            this.btnLoadImage.UseVisualStyleBackColor = true;
            this.btnLoadImage.Click += new System.EventHandler(this.btnLoadImage_Click);
            // 
            // btnExecuteComplete
            // 
            this.btnExecuteComplete.Location = new System.Drawing.Point(668, 416);
            this.btnExecuteComplete.Name = "btnExecuteComplete";
            this.btnExecuteComplete.Size = new System.Drawing.Size(120, 30);
            this.btnExecuteComplete.TabIndex = 2;
            this.btnExecuteComplete.Text = "确认完成";
            this.btnExecuteComplete.UseVisualStyleBackColor = true;
            this.btnExecuteComplete.Click += new System.EventHandler(this.btnExecuteComplete_Click);
            // 
            // FrmLocalImageCollect
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnExecuteComplete);
            this.Controls.Add(this.btnLoadImage);
            this.Controls.Add(this.halconDisplayControl1);
            this.Name = "FrmLocalImageCollect";
            this.Text = "本地图片读取";
            this.Load += new System.EventHandler(this.FrmLocalImageCollect_Load);
            this.ResumeLayout(false);
        }

        #endregion

        /// <summary>
        /// Halcon显示控件
        /// </summary>
        private DragVision.Controls.HalconDisplayControl halconDisplayControl1;

        /// <summary>
        /// 加载图片按钮
        /// </summary>
        private System.Windows.Forms.Button btnLoadImage;

        /// <summary>
        /// 执行完成按钮
        /// </summary>
        private System.Windows.Forms.Button btnExecuteComplete;
    }
}