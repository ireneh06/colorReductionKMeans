using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ColorReductionKMeans
{
    public partial class DIF : Form
    {
        public DIF(Image dif)
        {
            InitializeComponent();
            difBox.Image = dif;
        }
    }
}
