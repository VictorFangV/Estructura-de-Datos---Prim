namespace PrimWinForms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnPrim = new Button();
            txtResultado = new TextBox();
            picGrafo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picGrafo).BeginInit();
            SuspendLayout();
            // 
            // btnPrim
            // 
            btnPrim.BackColor = Color.White;
            btnPrim.ForeColor = Color.Black;
            btnPrim.Location = new Point(84, 108);
            btnPrim.Name = "btnPrim";
            btnPrim.Size = new Size(358, 109);
            btnPrim.TabIndex = 0;
            btnPrim.Text = "Ejecutar Prim";
            btnPrim.UseVisualStyleBackColor = false;
            btnPrim.Click += btnPrim_Click;
            // 
            // txtResultado
            // 
            txtResultado.BackColor = Color.White;
            txtResultado.ForeColor = Color.Black;
            txtResultado.Location = new Point(39, 254);
            txtResultado.Multiline = true;
            txtResultado.Name = "txtResultado";
            txtResultado.ScrollBars = ScrollBars.Vertical;
            txtResultado.Size = new Size(449, 391);
            txtResultado.TabIndex = 1;
            // 
            // picGrafo
            // 
            picGrafo.BackColor = Color.White;
            picGrafo.Location = new Point(567, 45);
            picGrafo.Name = "picGrafo";
            picGrafo.Size = new Size(800, 600);
            picGrafo.TabIndex = 2;
            picGrafo.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1437, 699);
            Controls.Add(picGrafo);
            Controls.Add(txtResultado);
            Controls.Add(btnPrim);
            ForeColor = SystemColors.ControlText;
            Name = "Form1";
            Text = "PRIM";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picGrafo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnPrim;
        private TextBox txtResultado;
        private PictureBox picGrafo;
    }
}
