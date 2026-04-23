using System.Windows.Forms;
using System.Drawing;

namespace StarBuko
{
    partial class SizeSelectionDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.btnGrande = new System.Windows.Forms.Button();
            this.btnVenti = new System.Windows.Forms.Button();
            this.btnRegular = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // label1
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(12, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Choose Cup Size:";

            // btnGrande
            this.btnGrande.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnGrande.Location = new System.Drawing.Point(12, 60);
            this.btnGrande.Name = "btnGrande";
            this.btnGrande.Size = new System.Drawing.Size(75, 50);
            this.btnGrande.TabIndex = 1;
            this.btnGrande.Text = "Grande\r\n(+₱20)";
            this.btnGrande.UseVisualStyleBackColor = true;
            this.btnGrande.Click += new System.EventHandler(this.btnGrande_Click);

            // btnVenti
            this.btnVenti.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnVenti.Location = new System.Drawing.Point(112, 60);
            this.btnVenti.Name = "btnVenti";
            this.btnVenti.Size = new System.Drawing.Size(75, 50);
            this.btnVenti.TabIndex = 2;
            this.btnVenti.Text = "Venti\r\n(+₱30)";
            this.btnVenti.UseVisualStyleBackColor = true;
            this.btnVenti.Click += new System.EventHandler(this.btnVenti_Click);

            // btnRegular
            this.btnRegular.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRegular.Location = new System.Drawing.Point(212, 60);
            this.btnRegular.Name = "btnRegular";
            this.btnRegular.Size = new System.Drawing.Size(75, 50);
            this.btnRegular.TabIndex = 3;
            this.btnRegular.Text = "Regular";
            this.btnRegular.UseVisualStyleBackColor = true;
            this.btnRegular.Click += new System.EventHandler(this.btnRegular_Click);

            // SizeSelectionDialog
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(299, 130);
            this.Controls.Add(this.btnRegular);
            this.Controls.Add(this.btnVenti);
            this.Controls.Add(this.btnGrande);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SizeSelectionDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Select Cup Size";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnGrande;
        private System.Windows.Forms.Button btnVenti;
        private System.Windows.Forms.Button btnRegular;
    }
}