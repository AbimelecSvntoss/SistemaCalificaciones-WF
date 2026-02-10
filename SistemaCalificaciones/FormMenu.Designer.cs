namespace SistemaCalificaciones
{
    partial class FormMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnDocente;
        private System.Windows.Forms.Button btnAlumno;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMenu));
            btnDocente = new Button();
            btnAlumno = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnDocente
            // 
            btnDocente.Font = new Font("Dubai", 14.2499981F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnDocente.Location = new Point(113, 139);
            btnDocente.Name = "btnDocente";
            btnDocente.Size = new Size(160, 47);
            btnDocente.TabIndex = 0;
            btnDocente.Text = "Docente";
            btnDocente.UseVisualStyleBackColor = true;
            btnDocente.Click += btnDocente_Click;
            // 
            // btnAlumno
            // 
            btnAlumno.Font = new Font("Dubai", 14.2499981F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnAlumno.Location = new Point(305, 139);
            btnAlumno.Name = "btnAlumno";
            btnAlumno.Size = new Size(160, 47);
            btnAlumno.TabIndex = 1;
            btnAlumno.Text = "Alumno";
            btnAlumno.UseVisualStyleBackColor = true;
            btnAlumno.Click += btnAlumno_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaptionText;
            label1.Font = new Font("Sitka Banner", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(157, 34);
            label1.Name = "label1";
            label1.Size = new Size(261, 35);
            label1.TabIndex = 2;
            label1.Text = "Sistema de Calificaciones";
            // 
            // FormMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(596, 319);
            Controls.Add(label1);
            Controls.Add(btnAlumno);
            Controls.Add(btnDocente);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Calificaciones";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
    }
}