namespace DragVision.Plugin.Dialog.模版匹配工具
{
    /// <summary>
    /// 查找NCC模板匹配对话框设计器
    /// </summary>
    partial class FrmFindNccMatchService
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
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
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            this.splitContainer1 = new SplitContainer();
            this.splitContainer2 = new SplitContainer();
            this.halconDisplayControl1 = new Controls.HalconDisplayControl();
            this.textMatchTimeSpan = new TextBox();
            this.label10 = new Label();
            this.dgMatchResult = new DataGridView();
            this.textMinScore = new TextBox();
            this.label4 = new Label();
            this.textNumMatch = new TextBox();
            this.label5 = new Label();
            this.btnExecute = new Button();
            this.btnComplete = new Button();
            this.Row = new DataGridViewTextBoxColumn();
            this.Column = new DataGridViewTextBoxColumn();
            this.Angle = new DataGridViewTextBoxColumn();
            this.Score = new DataGridViewTextBoxColumn();
            this.label11 = new Label();
            this.textMatchedNum = new TextBox();
            ((System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.splitContainer2).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.dgMatchResult).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = DockStyle.Fill;
            this.splitContainer1.Location = new Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.textMinScore);
            this.splitContainer1.Panel2.Controls.Add(this.label4);
            this.splitContainer1.Panel2.Controls.Add(this.textNumMatch);
            this.splitContainer1.Panel2.Controls.Add(this.label5);
            this.splitContainer1.Panel2.Controls.Add(this.btnComplete);
            this.splitContainer1.Panel2.Controls.Add(this.btnExecute);
            this.splitContainer1.Size = new Size(825, 546);
            this.splitContainer1.SplitterDistance = 564;
            this.splitContainer1.TabIndex = 0;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = DockStyle.Fill;
            this.splitContainer2.Location = new Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.halconDisplayControl1);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.textMatchedNum);
            this.splitContainer2.Panel2.Controls.Add(this.label11);
            this.splitContainer2.Panel2.Controls.Add(this.textMatchTimeSpan);
            this.splitContainer2.Panel2.Controls.Add(this.label10);
            this.splitContainer2.Panel2.Controls.Add(this.dgMatchResult);
            this.splitContainer2.Size = new Size(564, 546);
            this.splitContainer2.SplitterDistance = 320;
            this.splitContainer2.TabIndex = 0;
            // 
            // halconDisplayControl1
            // 
            this.halconDisplayControl1.Dock = DockStyle.Fill;
            this.halconDisplayControl1.Location = new Point(0, 0);
            this.halconDisplayControl1.Name = "halconDisplayControl1";
            this.halconDisplayControl1.Size = new Size(564, 320);
            this.halconDisplayControl1.TabIndex = 0;
            // 
            // textMatchTimeSpan
            // 
            this.textMatchTimeSpan.Font = new Font("微软雅黑", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.textMatchTimeSpan.Location = new Point(78, 4);
            this.textMatchTimeSpan.Name = "textMatchTimeSpan";
            this.textMatchTimeSpan.Size = new Size(147, 26);
            this.textMatchTimeSpan.TabIndex = 23;
            this.textMatchTimeSpan.Text = "0";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new Font("微软雅黑", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.label10.Location = new Point(3, 6);
            this.label10.Name = "label10";
            this.label10.Size = new Size(69, 19);
            this.label10.TabIndex = 22;
            this.label10.Text = "匹配耗时:";
            // 
            // dgMatchResult
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            this.dgMatchResult.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgMatchResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgMatchResult.Columns.AddRange(new DataGridViewColumn[] { this.Row, this.Column, this.Angle, this.Score });
            this.dgMatchResult.Dock = DockStyle.Bottom;
            this.dgMatchResult.Location = new Point(0, 42);
            this.dgMatchResult.Name = "dgMatchResult";
            this.dgMatchResult.RowHeadersVisible = false;
            this.dgMatchResult.RowTemplate.Height = 25;
            this.dgMatchResult.Size = new Size(564, 180);
            this.dgMatchResult.TabIndex = 0;
            // 
            // textMinScore
            // 
            this.textMinScore.Font = new Font("微软雅黑", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.textMinScore.Location = new Point(97, 118);
            this.textMinScore.Name = "textMinScore";
            this.textMinScore.Size = new Size(147, 26);
            this.textMinScore.TabIndex = 11;
            this.textMinScore.Text = "0.7";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new Font("微软雅黑", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.label4.Location = new Point(10, 122);
            this.label4.Name = "label4";
            this.label4.Size = new Size(69, 19);
            this.label4.TabIndex = 10;
            this.label4.Text = "最小分数:";
            // 
            // textNumMatch
            // 
            this.textNumMatch.Font = new Font("微软雅黑", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.textNumMatch.Location = new Point(97, 163);
            this.textNumMatch.Name = "textNumMatch";
            this.textNumMatch.Size = new Size(147, 26);
            this.textNumMatch.TabIndex = 13;
            this.textNumMatch.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new Font("微软雅黑", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.label5.Location = new Point(10, 167);
            this.label5.Name = "label5";
            this.label5.Size = new Size(69, 19);
            this.label5.TabIndex = 12;
            this.label5.Text = "匹配数量:";
            // 
            // btnExecute
            // 
            this.btnExecute.BackColor = Color.Teal;
            this.btnExecute.Font = new Font("微软雅黑", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnExecute.ForeColor = Color.White;
            this.btnExecute.Location = new Point(45, 423);
            this.btnExecute.Name = "btnExecute";
            this.btnExecute.Size = new Size(130, 50);
            this.btnExecute.TabIndex = 2;
            this.btnExecute.Text = "执行";
            this.btnExecute.UseVisualStyleBackColor = false;
            this.btnExecute.Click += new System.EventHandler(this.btnExecute_Click);
            // 
            // btnComplete
            // 
            this.btnComplete.BackColor = Color.Teal;
            this.btnComplete.Font = new Font("微软雅黑", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnComplete.ForeColor = Color.White;
            this.btnComplete.Location = new Point(45, 493);
            this.btnComplete.Name = "btnComplete";
            this.btnComplete.Size = new Size(130, 50);
            this.btnComplete.TabIndex = 3;
            this.btnComplete.Text = "完成";
            this.btnComplete.UseVisualStyleBackColor = false;
            this.btnComplete.Click += new System.EventHandler(this.btnComplete_Click);
            // 
            // Row
            // 
            this.Row.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.Row.DataPropertyName = "Row";
            this.Row.FillWeight = 150F;
            this.Row.HeaderText = "横坐标";
            this.Row.Name = "Row";
            // 
            // Column
            // 
            this.Column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.Column.DataPropertyName = "Column";
            this.Column.FillWeight = 120F;
            this.Column.HeaderText = "纵坐标";
            this.Column.Name = "Column";
            // 
            // Angle
            // 
            this.Angle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.Angle.DataPropertyName = "Angle";
            this.Angle.FillWeight = 120F;
            this.Angle.HeaderText = "角度";
            this.Angle.Name = "Angle";
            // 
            // Score
            // 
            this.Score.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.Score.DataPropertyName = "Score";
            this.Score.FillWeight = 120F;
            this.Score.HeaderText = "分数";
            this.Score.Name = "Score";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new Font("微软雅黑", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
            this.label11.Location = new Point(294, 8);
            this.label11.Name = "label11";
            this.label11.Size = new Size(97, 19);
            this.label11.TabIndex = 24;
            this.label11.Text = "匹配到的数量:";
            // 
            // textMatchedNum
            // 
            this.textMatchedNum.Font = new Font("微软雅黑", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            this.textMatchedNum.Location = new Point(397, 6);
            this.textMatchedNum.Name = "textMatchedNum";
            this.textMatchedNum.Size = new Size(147, 26);
            this.textMatchedNum.TabIndex = 25;
            this.textMatchedNum.Text = "0";
            // 
            // FrmFindNccMatchService
            // 
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(825, 546);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FrmFindNccMatchService";
            this.Text = "查找NCC模板匹配";
            this.Load += new System.EventHandler(this.FrmFindNccMatchService_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            this.splitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)this.splitContainer2).EndInit();
            this.splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)this.dgMatchResult).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private SplitContainer splitContainer2;
        private Controls.HalconDisplayControl halconDisplayControl1;
        private DataGridView dgMatchResult;
        private Button btnExecute;
        private Button btnComplete;
        private Label label4;
        private TextBox textMinScore;
        private TextBox textNumMatch;
        private Label label5;
        private TextBox textMatchTimeSpan;
        private Label label10;
        private TextBox textMatchedNum;
        private Label label11;
        private DataGridViewTextBoxColumn Row;
        private DataGridViewTextBoxColumn Column;
        private DataGridViewTextBoxColumn Angle;
        private DataGridViewTextBoxColumn Score;
    }
}