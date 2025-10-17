namespace WindowsFormsApplication1
{
    partial class Menu1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Agendarbttn = new System.Windows.Forms.Button();
            this.RevisarBttn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Agendarbttn
            // 
            this.Agendarbttn.Location = new System.Drawing.Point(136, 147);
            this.Agendarbttn.Name = "Agendarbttn";
            this.Agendarbttn.Size = new System.Drawing.Size(151, 67);
            this.Agendarbttn.TabIndex = 0;
            this.Agendarbttn.Text = "Agendar turnos";
            this.Agendarbttn.UseVisualStyleBackColor = true;
            // 
            // RevisarBttn
            // 
            this.RevisarBttn.Location = new System.Drawing.Point(397, 147);
            this.RevisarBttn.Name = "RevisarBttn";
            this.RevisarBttn.Size = new System.Drawing.Size(151, 67);
            this.RevisarBttn.TabIndex = 1;
            this.RevisarBttn.Text = "Revisar turnos";
            this.RevisarBttn.UseVisualStyleBackColor = true;
            // 
            // Menu1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(669, 381);
            this.Controls.Add(this.RevisarBttn);
            this.Controls.Add(this.Agendarbttn);
            this.Name = "Menu1";
            this.Text = "Menu";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Agendarbttn;
        private System.Windows.Forms.Button RevisarBttn;
    }
}