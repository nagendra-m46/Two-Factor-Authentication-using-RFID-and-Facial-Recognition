using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Media;
using System.Threading;

namespace IOTModel
{
    public partial class Door : Form
    {
        Thread thread;
        public Door()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
          this.Close();
        }

        private void Door_Load(object sender, EventArgs e)
        {
            thread = new Thread(new ThreadStart(play));
            thread.Start();
        }

        void play()
        {
            SoundPlayer player = new SoundPlayer("door.wav");
            player.PlaySync();
        }
    }
}
