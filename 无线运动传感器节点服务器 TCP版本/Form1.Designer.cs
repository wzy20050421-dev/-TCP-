namespace 无线运动传感器节点服务器
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label_server_sta = new System.Windows.Forms.Label();
            this.chart_ecg = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.button_start = new System.Windows.Forms.Button();
            this.textBox_pace = new System.Windows.Forms.TextBox();
            this.textBox_distance = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_heart_rate = new System.Windows.Forms.TextBox();
            this.checkbox_chart_mode = new System.Windows.Forms.CheckBox();
            this.label_data_num = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_tmp = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.chart_ecg)).BeginInit();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label_server_sta
            // 
            this.label_server_sta.AutoSize = true;
            this.label_server_sta.BackColor = System.Drawing.SystemColors.Control;
            this.label_server_sta.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_server_sta.ForeColor = System.Drawing.Color.Silver;
            this.label_server_sta.Location = new System.Drawing.Point(18, 20);
            this.label_server_sta.Name = "label_server_sta";
            this.label_server_sta.Size = new System.Drawing.Size(142, 25);
            this.label_server_sta.TabIndex = 2;
            this.label_server_sta.Text = "设备未连接";
            // 
            // chart_ecg
            // 
            legend2.Name = "Legend1";
            this.chart_ecg.Legends.Add(legend2);
            this.chart_ecg.Location = new System.Drawing.Point(12, 69);
            this.chart_ecg.Name = "chart_ecg";
            this.chart_ecg.Size = new System.Drawing.Size(560, 325);
            this.chart_ecg.TabIndex = 3;
            this.chart_ecg.Text = "chart1";
            // 
            // button_start
            // 
            this.button_start.Location = new System.Drawing.Point(181, 11);
            this.button_start.Name = "button_start";
            this.button_start.Size = new System.Drawing.Size(122, 41);
            this.button_start.TabIndex = 4;
            this.button_start.Text = "开始采集";
            this.button_start.UseVisualStyleBackColor = true;
            this.button_start.Click += new System.EventHandler(this.button_start_Click);
            // 
            // textBox_pace
            // 
            this.textBox_pace.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox_pace.Location = new System.Drawing.Point(596, 276);
            this.textBox_pace.Multiline = true;
            this.textBox_pace.Name = "textBox_pace";
            this.textBox_pace.Size = new System.Drawing.Size(157, 65);
            this.textBox_pace.TabIndex = 5;
            // 
            // textBox_distance
            // 
            this.textBox_distance.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox_distance.Location = new System.Drawing.Point(596, 388);
            this.textBox_distance.Multiline = true;
            this.textBox_distance.Name = "textBox_distance";
            this.textBox_distance.Size = new System.Drawing.Size(157, 65);
            this.textBox_distance.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(591, 243);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 30);
            this.label1.TabIndex = 7;
            this.label1.Text = "步数";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(591, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 30);
            this.label2.TabIndex = 8;
            this.label2.Text = "心率";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(591, 355);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 30);
            this.label3.TabIndex = 9;
            this.label3.Text = "距离";
            // 
            // textBox_heart_rate
            // 
            this.textBox_heart_rate.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox_heart_rate.Location = new System.Drawing.Point(596, 55);
            this.textBox_heart_rate.Multiline = true;
            this.textBox_heart_rate.Name = "textBox_heart_rate";
            this.textBox_heart_rate.Size = new System.Drawing.Size(157, 65);
            this.textBox_heart_rate.TabIndex = 10;
            // 
            // checkbox_chart_mode
            // 
            this.checkbox_chart_mode.AutoSize = true;
            this.checkbox_chart_mode.Location = new System.Drawing.Point(383, 27);
            this.checkbox_chart_mode.Name = "checkbox_chart_mode";
            this.checkbox_chart_mode.Size = new System.Drawing.Size(89, 19);
            this.checkbox_chart_mode.TabIndex = 11;
            this.checkbox_chart_mode.Text = "覆盖模式";
            this.checkbox_chart_mode.UseVisualStyleBackColor = true;
            // 
            // label_data_num
            // 
            this.label_data_num.AutoSize = true;
            this.label_data_num.BackColor = System.Drawing.SystemColors.Control;
            this.label_data_num.Location = new System.Drawing.Point(546, 404);
            this.label_data_num.Name = "label_data_num";
            this.label_data_num.Size = new System.Drawing.Size(15, 15);
            this.label_data_num.TabIndex = 12;
            this.label_data_num.Text = "0";
            this.label_data_num.Click += new System.EventHandler(this.label_data_num_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(591, 131);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 30);
            this.label4.TabIndex = 13;
            this.label4.Text = "温度";
            // 
            // textBox_tmp
            // 
            this.textBox_tmp.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox_tmp.Location = new System.Drawing.Point(596, 164);
            this.textBox_tmp.Multiline = true;
            this.textBox_tmp.Name = "textBox_tmp";
            this.textBox_tmp.Size = new System.Drawing.Size(157, 65);
            this.textBox_tmp.TabIndex = 14;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(774, 466);
            this.Controls.Add(this.textBox_tmp);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label_data_num);
            this.Controls.Add(this.checkbox_chart_mode);
            this.Controls.Add(this.textBox_heart_rate);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox_distance);
            this.Controls.Add(this.textBox_pace);
            this.Controls.Add(this.button_start);
            this.Controls.Add(this.chart_ecg);
            this.Controls.Add(this.label_server_sta);
            this.Name = "Form1";
            this.Text = "无线运动传感器节点服务器";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chart_ecg)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label_server_sta;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_ecg;
        private System.Windows.Forms.Button button_start;
        private System.Windows.Forms.TextBox textBox_pace;
        private System.Windows.Forms.TextBox textBox_distance;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_heart_rate;
        private System.Windows.Forms.CheckBox checkbox_chart_mode;
        private System.Windows.Forms.Label label_data_num;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_tmp;
    }
}

