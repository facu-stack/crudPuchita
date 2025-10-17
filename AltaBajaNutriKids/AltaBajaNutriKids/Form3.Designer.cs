namespace WindowsFormsApplication1
{
    partial class loggin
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.UsuariotxtBx = new System.Windows.Forms.TextBox();
            this.contraseñatxtBx = new System.Windows.Forms.TextBox();
            this.Ingresobttn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(72, 75);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Usuario";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(72, 140);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Contraseña";
            // 
            // UsuariotxtBx
            // 
            this.UsuariotxtBx.Location = new System.Drawing.Point(179, 77);
            this.UsuariotxtBx.Name = "UsuariotxtBx";
            this.UsuariotxtBx.Size = new System.Drawing.Size(157, 20);
            this.UsuariotxtBx.TabIndex = 2;
            // 
            // contraseñatxtBx
            // 
            this.contraseñatxtBx.Location = new System.Drawing.Point(180, 140);
            this.contraseñatxtBx.Name = "contraseñatxtBx";
            this.contraseñatxtBx.Size = new System.Drawing.Size(157, 20);
            this.contraseñatxtBx.TabIndex = 3;
            // 
            // Ingresobttn
            // 
            this.Ingresobttn.Location = new System.Drawing.Point(191, 208);
            this.Ingresobttn.Name = "Ingresobttn";
            this.Ingresobttn.Size = new System.Drawing.Size(125, 33);
            this.Ingresobttn.TabIndex = 4;
            this.Ingresobttn.Text = "Ingresar";
            this.Ingresobttn.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(214, 23);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 24);
            this.label3.TabIndex = 5;
            this.label3.Text = "NutriKids";
            // 
            // loggin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(517, 301);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Ingresobttn);
            this.Controls.Add(this.contraseñatxtBx);
            this.Controls.Add(this.UsuariotxtBx);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "loggin";
            this.Text = "ntrKids";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox UsuariotxtBx;
        private System.Windows.Forms.TextBox contraseñatxtBx;
        private System.Windows.Forms.Button Ingresobttn;
        private System.Windows.Forms.Label label3;
    }
}