using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Camera_NET;
using System.Threading;
using System.IO.Ports;
using System.Media;
namespace IOTModel
{
    public partial class Form1 : Form
    {
        private CameraChoice _CameraChoice = new CameraChoice();
        private CameraControl cameraControl = new CameraControl();
        Thread thread;
        SerialPort SP = null;
        Db db = null;
        int refid;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _CameraChoice = new CameraChoice();
            cameraControl = new CameraControl();
            cameraControl.Width = 726;
            cameraControl.Height = 576;
             cameraControl.Dock = DockStyle.Fill;
            tableLayoutPanelForm.Controls.Add(cameraControl, 0, 0);
            SP = new SerialPort();
            FillCameraList();
            this.FillCameraList();
            if (this.comboBoxCameraList.Items.Count > 0)
            {
                this.comboBoxCameraList.SelectedIndex = 0;
            }
            this.FillResolutionList();
            TextBox.CheckForIllegalCrossThreadCalls = false;
            db = new Db();
        }

        private void btnStartStop_Click(object sender, EventArgs e)
        {
            if (btnStartStop.Text == "Start Service")
            {
                string port = "com8";// Mac.GetConnectedPort();  // get hardware port
                if (port == null)
                {
                    lblPort.Text = "H/W ?";
                    return;
                }
                lblPort.Text = port;

                SP.PortName = lblPort.Text;
                SP.BaudRate = 9600;
                SP.Open();
                btnStartStop.Text = "Stop Service";
                thread = new Thread(new ThreadStart(CaptureCard));
                thread.Start();
            }
            else
            {
                thread.Abort();
                SP.Close();
                btnStartStop.Text = "Start Service";
            }
        }

        private void CaptureCard()
        {
            while (thread.IsAlive)
            {
                try
                {
                    Thread.Sleep(3000);
                    string data = SP.ReadExisting();
                    if (data.Length <= 2 || data == null) continue;
                    TxtCardNo.Text = data.Substring(1);
                    Random rnd = new Random();
                    string filename = rnd.Next(9999) + ".jpg";
                    this.cameraControl.Camera.SnapshotSourceImage().Save(filename);

                    pictureBox1.Image = Image.FromFile(filename);
                    lblRs.Text = "Authentication sent to admin";
                    byte[] imagedata = System.IO.File.ReadAllBytes(filename);
                    db.NewTx(imagedata, TxtCardNo.Text , ref refid);
                    data = string.Empty;
                    MessageBox.Show("Transaction saved successfully !!", "Block chain", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception e)
                {
                    MessageBox.Show("Error while saving Transaction\n " + e.ToString(), "Block chain", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
        }

        private void FillCameraList()
        {
            comboBoxCameraList.Items.Clear();

            _CameraChoice.UpdateDeviceList();

            foreach (var camera_device in _CameraChoice.Devices)
            {
                comboBoxCameraList.Items.Add(camera_device.Name);
            }
        }

        private void FillResolutionList()
        {
            this.comboBoxResolutionList.Items.Clear();
            if (this.cameraControl.CameraCreated)
            {
                ResolutionList resolutionList = Camera.GetResolutionList(this.cameraControl.Moniker);
                if (resolutionList != null)
                {
                    int num = -1;
                    for (int i = 0; i < resolutionList.Count; i++)
                    {
                        this.comboBoxResolutionList.Items.Add(resolutionList[i].ToString());
                        if (resolutionList[i].CompareTo(this.cameraControl.Resolution) == 0)
                        {
                            num = i;
                        }
                    }
                    if (num >= 0)
                    {
                        this.comboBoxResolutionList.SelectedIndex = num;
                    }
                }
            }
        }

        private void comboBoxCameraList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.comboBoxCameraList.SelectedIndex < 0)
            {
                this.cameraControl.CloseCamera();
            }
            else
            {
                this.cameraControl.SetCamera(this._CameraChoice.Devices[this.comboBoxCameraList.SelectedIndex].Mon, null);
            }
            this.FillResolutionList();
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            cameraControl.CloseCamera();
            this.Close();
        }

        private void BtnStatus_Click(object sender, EventArgs e)
        {
            DataTable buffer =  db.isApproved(refid);
            if (buffer.Rows.Count == 1)
            {
                string status = buffer.Rows[0]["status"].ToString();
                if (status == "Y")
                {
                    MessageBox.Show("Approved..", "Authentication", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Door frm = new Door();
                    frm.ShowDialog();
                }
                else if (status == "N")
                    MessageBox.Show("Plz wait until approve");
                else if (status == "C")
                {
                    SoundPlayer player = new SoundPlayer("red.wav");
                    player.PlaySync();
                }
            }
        }



    }
}
