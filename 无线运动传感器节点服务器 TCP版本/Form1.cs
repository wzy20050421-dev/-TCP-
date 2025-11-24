using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net.Sockets;
using System.Net;
using System.Windows.Forms.DataVisualization.Charting;
using System.Threading;

namespace 无线运动传感器节点服务器
{
    public partial class Form1 : Form
    {
        private byte[] data = new byte[1024];
        private Thread t;
        private Thread t1;
        Socket clientSocket;
        bool tcp_flag = false;
        bool server_open_flag = false;
        bool server_open_change = false;
        bool tcp_sta_change = false;
        bool main_form_close_flag = false;
        Series series1;
        int osc_x = 1;  //波形横坐标
        private List<byte> data_buffer = new List<byte>(4096);//默认分配1页内存，并始终限制不允许超过
        private List<byte> ecg_buffer = new List<byte>(4096);//默认分配1页内存，并始终限制不允许超过

        public Form1()
        {
            InitializeComponent();
            Control.CheckForIllegalCrossThreadCalls = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tcp_flag = false;   //设备未连接
            createSeries();
            CreateChart();
            timer1.Interval = 1;//1ms检测周期
            timer1.Start();     //开启定时器1
            label_server_sta.Text = "设备未连接";          //显示未连接
            label_server_sta.ForeColor = Color.Silver;    //字体变灰
        }
        private void CreateChart()
        {
            ChartArea chartArea = new ChartArea();
            chartArea.Name = "FirstArea";

            chartArea.CursorX.AutoScroll = true;            //是否滚动
            chartArea.AxisX.ScrollBar.Enabled = true;       //开启滚动条
            chartArea.CursorX.IsUserEnabled = true;
            chartArea.CursorX.IsUserSelectionEnabled = true;
            chartArea.AxisX.ScaleView.Zoomable = true;
            chartArea.CursorX.SelectionColor = Color.SkyBlue;

            chartArea.CursorY.IsUserEnabled = true;
            chartArea.CursorY.AutoScroll = true;
            chartArea.CursorY.IsUserSelectionEnabled = true;
            chartArea.CursorY.SelectionColor = Color.SkyBlue;

            chartArea.CursorX.IntervalType = DateTimeIntervalType.Auto;
            
            
            chartArea.AxisX.ScrollBar.ButtonStyle = ScrollBarButtonStyles.All;//启用X轴滚动条按钮


            chartArea.BackColor = Color.AliceBlue;                      //背景色
            chartArea.BackSecondaryColor = Color.White;                 //渐变背景色
            chartArea.BackGradientStyle = GradientStyle.TopBottom;      //渐变方式
            chartArea.BackHatchStyle = ChartHatchStyle.None;            //背景阴影
            chartArea.BorderDashStyle = ChartDashStyle.NotSet;          //边框线样式
            chartArea.BorderWidth = 1;                                  //边框宽度
            chartArea.BorderColor = Color.Black;


            chartArea.AxisX.MajorGrid.Enabled = false;
            chartArea.AxisY.MajorGrid.Enabled = false;

            // Axis
            chartArea.AxisY.Title = @"Value";
            chartArea.AxisY.LabelAutoFitMinFontSize = 5;
            chartArea.AxisY.LineWidth = 2;
            chartArea.AxisY.LineColor = Color.Black;
            chartArea.AxisY.Enabled = AxisEnabled.True;

            chartArea.AxisX.Title = @"Time";
            chartArea.AxisX.IsLabelAutoFit = true;
            chartArea.AxisX.LabelAutoFitMinFontSize = 5;
            chartArea.AxisX.LabelStyle.Angle = -15;


            chartArea.AxisX.LabelStyle.IsEndLabelVisible = true;        //show the last label
            chartArea.AxisX.Interval = 10;
            chartArea.AxisX.IntervalAutoMode = IntervalAutoMode.FixedCount;
            chartArea.AxisX.IntervalType = DateTimeIntervalType.NotSet;
            chartArea.AxisX.TextOrientation = TextOrientation.Auto;
            chartArea.AxisX.LineWidth = 2;
            chartArea.AxisX.LineColor = Color.Black;
            chartArea.AxisX.Enabled = AxisEnabled.True;
            chartArea.AxisX.ScaleView.MinSizeType = DateTimeIntervalType.Months;
            chartArea.AxisX.Crossing = 0;

            chartArea.Position.Height = 85;
            chartArea.Position.Width = 85;
            chartArea.Position.X = 5;
            chartArea.Position.Y = 7;

            chart_ecg.ChartAreas.Add(chartArea);
            chart_ecg.BackGradientStyle = GradientStyle.TopBottom;
            //图表的边框颜色、
            chart_ecg.BorderlineColor = Color.FromArgb(26, 59, 105);
            //图表的边框线条样式
            chart_ecg.BorderlineDashStyle = ChartDashStyle.Solid;
            //图表边框线条的宽度
            chart_ecg.BorderlineWidth = 2;
            //图表边框的皮肤(有点丑)
            //chart_ecg.BorderSkin.SkinStyle = BorderSkinStyle.FrameThin3;

            chart_ecg.ChartAreas[0].AxisX.Interval = 1;        //设置横坐标的分辨率
            chart_ecg.ChartAreas[0].AxisX.ScaleView.Size = 320; //设置横坐标长度

        }
        private void createSeries()
        {
            //Series1
            series1 = new Series();
            series1.ChartArea = "FirstArea";
            chart_ecg.Series.Add(series1);

            //Series1 style
            series1.ToolTip = "#VALX,#VALY";    //鼠标停留在数据点上，显示XY值

            series1.Name = "series1";
            series1.ChartType = SeriesChartType.Line;  // type:折线
            series1.BorderWidth = 2;
            series1.Color = Color.Red;
            series1.XValueType = ChartValueType.Time;//x axis type
            series1.YValueType = ChartValueType.Int32;//y axis type

            //Marker
            series1.MarkerStyle = MarkerStyle.Square;
            series1.MarkerSize = 2;
            series1.MarkerColor = Color.Red;

            this.chart_ecg.Legends.Clear();
        }

        private void ReceiveMessage()//接收消息
        {
            int length;
            Socket tcpServer = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);//创建socket对象
            try
            {
                tcpServer.Bind(new IPEndPoint(IPAddress.Parse("192.168.43.71"), 8090));//绑定IP和申请端口
            }
            catch (Exception ex)
            {
                //MessageBox.Show("错误:" + ex.Message, "提示");
                MessageBox.Show("错误: ip地址设置失败，请正确连接热点并检查ip地址", "提示",MessageBoxButtons.OK);
                t.Abort();      //结束本线程
            }
            server_open_flag = true;    //标志服务器开启成功
            server_open_change = true;  //标志服务器开启状态改变

            tcpServer.Listen(100);//设置客户端最大连接数
            clientSocket = tcpServer.Accept();              //会一直阻塞等待连接
            tcp_flag = true;        //TCP已连接
            tcp_sta_change = true;  //标志TCP连接状态改变
            while (true)
            {
                length = clientSocket.Receive(data);//获取存放消息数据数组的长度
                for (int i = 0;i<length;i++)
                {
                    data_buffer.Add(data[i]); //存入缓存中
                }
                if (main_form_close_flag == true)
                {
                    t.Abort();      //结束本线程
                }
            }
        }

        //处理TCP透传信息
        private void deal_data()
        {
            while (true)
            {
                int buffer_num = data_buffer.Count;    //提前存好，防止处理过程中Count变化
                if (buffer_num >= 4)   //至少4字节
                {
                    if (data_buffer[0] == 0x5A)     //帧头
                    {
                        if (data_buffer[1] == 0x00)  //判断这一帧是否是心跳波形数据
                        {
                            Action act = delegate () { ecg_add_data(data_buffer[2]); label_data_num.Text = buffer_num.ToString(); };
                            this.Invoke(act);
                            data_buffer.RemoveRange(0, 3);      //从缓存中删除3个字节
                        }
                        else if (data_buffer[1] == 0x01)  //心率数据:byte型
                        {
                            Action act = delegate () { textBox_heart_rate.Text = data_buffer[2].ToString(); };
                            this.Invoke(act);
                            data_buffer.RemoveRange(0, 3);      //从缓存中删除3个字节
                        }
                        else if (data_buffer[1] == 0x02)  //温度数据：float型
                        {
                            Action act = delegate () { textBox_tmp.Text = data_buffer[2].ToString() + '.'+ data_buffer[3].ToString(); };
                            this.Invoke(act);
                            data_buffer.RemoveRange(0, 4);      //从缓存中删除4个字节
                        }
                        else if (data_buffer[1] == 0x03)  //步数数据：byte型
                        {
                            Action act = delegate () { textBox_pace.Text = ((float)data_buffer[2]).ToString(); };
                            this.Invoke(act);
                            data_buffer.RemoveRange(0, 3);      //从缓存中删除3个字节
                        }
                        else if (data_buffer[1] == 0x04)  //距离数据：float型
                        {
                            Action act = delegate () { textBox_distance.Text = data_buffer[2].ToString() + '.' + data_buffer[3].ToString(); };
                            this.Invoke(act);
                            data_buffer.RemoveRange(0, 4);      //从缓存中删除4个字节
                        }
                        else if (data_buffer[1] == 0x05)  //刷新定位
                        {
                            Action act = delegate () {checkbox_chart_mode.Checked = true;}; //转为覆盖模式
                            this.Invoke(act);
                            osc_x = 320;    //将刷新点移植最右
                            data_buffer.RemoveRange(0, 3);      //从缓存中删除3个字节
                        }
                    }
                    else
                    {
                        //这里是很重要的，如果数据开始不是帧头，就删除一位
                        data_buffer.RemoveAt(0);
                    }
                }
                if (main_form_close_flag == true)
                {
                    t1.Abort();      //结束本线程
                }
            }
        }
        //定时器，检测状态
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (tcp_sta_change == true)
            {
                tcp_sta_change = false;
                if (tcp_flag == false)
                {
                    label_server_sta.Text = "设备未连接";          //显示未连接
                    label_server_sta.ForeColor = Color.Silver;    //字体变灰
                }
                else
                {
                    label_server_sta.Text = "设备已连接";          //显示已连接
                    label_server_sta.ForeColor = Color.Red;       //字体变黑
                }
            }
            if(server_open_change == true)
            {
                server_open_change = false;
                if(server_open_flag == true)
                {
                    button_start.Text = "采集中";
                    button_start.Enabled = false;   //失能开始采集按键
                }
            }
        }

        //在示波器上刷新心电波形
        private void ecg_add_data(int data)
        {
            osc_x++;    //横坐标自增
            if (checkbox_chart_mode.Checked == true)
            {
                //覆盖模式
                chart_ecg.ChartAreas[0].AxisX.ScaleView.Position = 1;   //横轴起始位置设为1
                if (osc_x > 320)  //横轴刷新到右侧
                {
                    series1.Points.Clear(); //清空界面
                    osc_x = 0;
                }
            }
            else
            {
                //滚动模式
                if (osc_x <= chart_ecg.ChartAreas[0].AxisX.ScaleView.Size)
                    chart_ecg.ChartAreas[0].AxisX.ScaleView.Position = 1;   //如果曲线还未刷新到右侧，则保持起始点为1
                else
                    chart_ecg.ChartAreas[0].AxisX.ScaleView.Position = osc_x - chart_ecg.ChartAreas[0].AxisX.ScaleView.Size;//调整横轴起始点，实现滚动效果
            }
            series1.Points.AddXY(osc_x, data);   //画点
        }

        //开始采集按键
        private void button_start_Click(object sender, EventArgs e)
        {
            if (server_open_flag == false)
            {
                t = new Thread(ReceiveMessage);             //开启线程执行循环接收消息
                t.Start();
                t1 = new Thread(deal_data);                 //开启线程执行循环处理消息
                t1.Start();
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            main_form_close_flag = true;
            System.Windows.Forms.Application.Exit();
            System.Environment.Exit(0);//结束进程时，关闭所有线程  这个很重要，如果没有这个代码，页面关闭了，线程还在开启着
        }

        private void label_data_num_Click(object sender, EventArgs e)
        {

        }
    }
}
