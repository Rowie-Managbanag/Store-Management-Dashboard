using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StarBuko
{
    public partial class TextBoxWithLabel : UserControl
    {
        public event EventHandler ProductClicked;

        public TextBoxWithLabel()
        {
            InitializeComponent();
            
            pictureBox1.Click += (s, e) => OnProductClicked();
            label2.Click += (s, e) => OnProductClicked();
            label3.Click += (s, e) => OnProductClicked();
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            OnProductClicked();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            OnProductClicked();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        protected virtual void OnProductClicked()
        {
            ProductClicked?.Invoke(this, EventArgs.Empty);
        }

        public string TextBoxName
        {
            get => label2.Text;
            set => label2.Text = value;
        }

        public string TextBoxPrice
        {
            get => label3.Text;
            set => label3.Text = value;
        }

        public Image ProductImage
        {
            get => pictureBox1.Image;
            set => pictureBox1.Image = value;
        }
    }
}
