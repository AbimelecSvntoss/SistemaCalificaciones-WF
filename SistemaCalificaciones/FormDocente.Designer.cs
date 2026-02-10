namespace SistemaCalificaciones
{
    partial class FormDocente
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblCal1;
        private System.Windows.Forms.TextBox txtCal1;
        private System.Windows.Forms.Label lblCal2;
        private System.Windows.Forms.TextBox txtCal2;
        private System.Windows.Forms.Label lblCal3;
        private System.Windows.Forms.TextBox txtCal3;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Label lblPromedio;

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
            this.components = new System.ComponentModel.Container();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblCal1 = new System.Windows.Forms.Label();
            this.txtCal1 = new System.Windows.Forms.TextBox();
            this.lblCal2 = new System.Windows.Forms.Label();
            this.txtCal2 = new System.Windows.Forms.TextBox();
            this.lblCal3 = new System.Windows.Forms.Label();
            this.txtCal3 = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.lblPromedio = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(24, 22);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(56, 15);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(120, 19);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(260, 23);
            this.txtNombre.TabIndex = 1;
            // 
            // lblCal1
            // 
            this.lblCal1.AutoSize = true;
            this.lblCal1.Location = new System.Drawing.Point(24, 62);
            this.lblCal1.Name = "lblCal1";
            this.lblCal1.Size = new System.Drawing.Size(83, 15);
            this.lblCal1.TabIndex = 2;
            this.lblCal1.Text = "Calificación 1:";
            // 
            // txtCal1
            // 
            this.txtCal1.Location = new System.Drawing.Point(120, 59);
            this.txtCal1.Name = "txtCal1";
            this.txtCal1.Size = new System.Drawing.Size(100, 23);
            this.txtCal1.TabIndex = 3;
            // 
            // lblCal2
            // 
            this.lblCal2.AutoSize = true;
            this.lblCal2.Location = new System.Drawing.Point(24, 100);
            this.lblCal2.Name = "lblCal2";
            this.lblCal2.Size = new System.Drawing.Size(83, 15);
            this.lblCal2.TabIndex = 4;
            this.lblCal2.Text = "Calificación 2:";
            // 
            // txtCal2
            // 
            this.txtCal2.Location = new System.Drawing.Point(120, 97);
            this.txtCal2.Name = "txtCal2";
            this.txtCal2.Size = new System.Drawing.Size(100, 23);
            this.txtCal2.TabIndex = 5;
            // 
            // lblCal3
            // 
            this.lblCal3.AutoSize = true;
            this.lblCal3.Location = new System.Drawing.Point(24, 138);
            this.lblCal3.Name = "lblCal3";
            this.lblCal3.Size = new System.Drawing.Size(83, 15);
            this.lblCal3.TabIndex = 6;
            this.lblCal3.Text = "Calificación 3:";
            // 
            // txtCal3
            // 
            this.txtCal3.Location = new System.Drawing.Point(120, 135);
            this.txtCal3.Name = "txtCal3";
            this.txtCal3.Size = new System.Drawing.Size(100, 23);
            this.txtCal3.TabIndex = 7;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(300, 130);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(80, 28);
            this.btnGuardar.TabIndex = 8;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // lblPromedio
            // 
            this.lblPromedio.AutoSize = true;
            this.lblPromedio.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPromedio.Location = new System.Drawing.Point(24, 185);
            this.lblPromedio.Name = "lblPromedio";
            this.lblPromedio.Size = new System.Drawing.Size(0, 19);
            this.lblPromedio.TabIndex = 9;
            // 
            // FormDocente
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 230);
            this.Controls.Add(this.lblPromedio);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtCal3);
            this.Controls.Add(this.lblCal3);
            this.Controls.Add(this.txtCal2);
            this.Controls.Add(this.lblCal2);
            this.Controls.Add(this.txtCal1);
            this.Controls.Add(this.lblCal1);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblNombre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FormDocente";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Docente - Registrar calificaciones";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}