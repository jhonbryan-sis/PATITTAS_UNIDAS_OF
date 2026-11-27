namespace PATITTAS_UNIDAS
{
    partial class PATITAS_UNIDAS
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
            panelMenu = new Panel();
            lblogo = new Label();
            btndasboard = new Button();
            btnanimales = new Button();
            btnrefugio = new Button();
            btnadoptantes = new Button();
            btnadopciones = new Button();
            btnsalud = new Button();
            btnmedicamentos = new Button();
            btntratamiento = new Button();
            panelMenu.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.Controls.Add(btntratamiento);
            panelMenu.Controls.Add(btnmedicamentos);
            panelMenu.Controls.Add(btnsalud);
            panelMenu.Controls.Add(btnadopciones);
            panelMenu.Controls.Add(btnadoptantes);
            panelMenu.Controls.Add(btnrefugio);
            panelMenu.Controls.Add(btnanimales);
            panelMenu.Controls.Add(btndasboard);
            panelMenu.Controls.Add(lblogo);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(262, 803);
            panelMenu.TabIndex = 0;
            // 
            // lblogo
            // 
            lblogo.AutoSize = true;
            lblogo.Font = new Font("Showcard Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblogo.ForeColor = Color.Black;
            lblogo.Location = new Point(20, 25);
            lblogo.Name = "lblogo";
            lblogo.Size = new Size(157, 18);
            lblogo.TabIndex = 0;
            lblogo.Text = "🐾PATITAS UNIDAS";
            // 
            // btndasboard
            // 
            btndasboard.FlatStyle = FlatStyle.Flat;
            btndasboard.Location = new Point(12, 135);
            btndasboard.Name = "btndasboard";
            btndasboard.Size = new Size(210, 45);
            btndasboard.TabIndex = 1;
            btndasboard.Text = "DASHBOARD";
            btndasboard.UseVisualStyleBackColor = true;
            // 
            // btnanimales
            // 
            btnanimales.Location = new Point(12, 187);
            btnanimales.Name = "btnanimales";
            btnanimales.Size = new Size(210, 45);
            btnanimales.TabIndex = 2;
            btnanimales.Text = "ANIMALES";
            btnanimales.UseVisualStyleBackColor = true;
            // 
            // btnrefugio
            // 
            btnrefugio.Location = new Point(12, 239);
            btnrefugio.Name = "btnrefugio";
            btnrefugio.Size = new Size(210, 45);
            btnrefugio.TabIndex = 3;
            btnrefugio.Text = "REFUGIO";
            btnrefugio.UseVisualStyleBackColor = true;
            // 
            // btnadoptantes
            // 
            btnadoptantes.Location = new Point(12, 290);
            btnadoptantes.Name = "btnadoptantes";
            btnadoptantes.Size = new Size(210, 45);
            btnadoptantes.TabIndex = 4;
            btnadoptantes.Text = "ADOPTANTE";
            btnadoptantes.UseVisualStyleBackColor = true;
            // 
            // btnadopciones
            // 
            btnadopciones.Location = new Point(12, 341);
            btnadopciones.Name = "btnadopciones";
            btnadopciones.Size = new Size(210, 45);
            btnadopciones.TabIndex = 5;
            btnadopciones.Text = "ADOPCIONES";
            btnadopciones.UseVisualStyleBackColor = true;
            // 
            // btnsalud
            // 
            btnsalud.Location = new Point(12, 392);
            btnsalud.Name = "btnsalud";
            btnsalud.Size = new Size(210, 45);
            btnsalud.TabIndex = 6;
            btnsalud.Text = "SALUD";
            btnsalud.UseVisualStyleBackColor = true;
            // 
            // btnmedicamentos
            // 
            btnmedicamentos.Location = new Point(12, 443);
            btnmedicamentos.Name = "btnmedicamentos";
            btnmedicamentos.Size = new Size(210, 45);
            btnmedicamentos.TabIndex = 7;
            btnmedicamentos.Text = "MEDICAMENTOS";
            btnmedicamentos.UseVisualStyleBackColor = true;
            // 
            // btntratamiento
            // 
            btntratamiento.Location = new Point(12, 494);
            btntratamiento.Name = "btntratamiento";
            btntratamiento.Size = new Size(210, 45);
            btntratamiento.TabIndex = 8;
            btntratamiento.Text = "TRATAMIENTOS";
            btntratamiento.UseVisualStyleBackColor = true;
            // 
            // PATITAS_UNIDAS
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 249);
            ClientSize = new Size(1382, 803);
            Controls.Add(panelMenu);
            Name = "PATITAS_UNIDAS";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PATITAS_UNIDAS";
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMenu;
        private Button btndasboard;
        private Label lblogo;
        private Button btnrefugio;
        private Button btnanimales;
        private Button btnmedicamentos;
        private Button btnsalud;
        private Button btnadopciones;
        private Button btnadoptantes;
        private Button btntratamiento;
    }
}
