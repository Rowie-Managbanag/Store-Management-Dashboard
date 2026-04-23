using System;
using System.Windows.Forms;

namespace StarBuko
{
    public partial class SizeSelectionDialog : Form
    {
        public string SelectedSize { get; private set; }

        public SizeSelectionDialog()
        {
            InitializeComponent();
            SelectedSize = null;
        }

        private void btnGrande_Click(object sender, EventArgs e)
        {
            SelectedSize = "Grande";
            DialogResult = DialogResult.Yes;
            Close();
        }

        private void btnVenti_Click(object sender, EventArgs e)
        {
            SelectedSize = "Venti";
            DialogResult = DialogResult.No;
            Close();
        }

        private void btnRegular_Click(object sender, EventArgs e)
        {
            SelectedSize = "Regular";
            DialogResult = DialogResult.OK;
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (DialogResult == DialogResult.None)
            {
                SelectedSize = null;
            }
        }
    }
}
