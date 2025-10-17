namespace WindowsFormsApplication1
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén utilizando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben eliminar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido del método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.mostraBTTN = new System.Windows.Forms.Button();
            this.editarBTTN = new System.Windows.Forms.Button();
            this.eliminarBTTN = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // mostraBTTN
            // 
            this.mostraBTTN.Location = new System.Drawing.Point(95, 356);
            this.mostraBTTN.Name = "mostraBTTN";
            this.mostraBTTN.Size = new System.Drawing.Size(93, 34);
            this.mostraBTTN.TabIndex = 5;
            this.mostraBTTN.Text = "Mostrar";
            this.mostraBTTN.UseVisualStyleBackColor = true;
            // 
            // editarBTTN
            // 
            this.editarBTTN.Location = new System.Drawing.Point(225, 356);
            this.editarBTTN.Name = "editarBTTN";
            this.editarBTTN.Size = new System.Drawing.Size(93, 34);
            this.editarBTTN.TabIndex = 11;
            this.editarBTTN.Text = "Editar";
            this.editarBTTN.UseVisualStyleBackColor = true;
            // 
            // eliminarBTTN
            // 
            this.eliminarBTTN.Location = new System.Drawing.Point(346, 356);
            this.eliminarBTTN.Name = "eliminarBTTN";
            this.eliminarBTTN.Size = new System.Drawing.Size(93, 34);
            this.eliminarBTTN.TabIndex = 12;
            this.eliminarBTTN.Text = "Eliminar";
            this.eliminarBTTN.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(66, 74);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(497, 226);
            this.dataGridView1.TabIndex = 13;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(642, 425);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.eliminarBTTN);
            this.Controls.Add(this.editarBTTN);
            this.Controls.Add(this.mostraBTTN);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button mostraBTTN;
        private System.Windows.Forms.Button editarBTTN;
        private System.Windows.Forms.Button eliminarBTTN;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}

