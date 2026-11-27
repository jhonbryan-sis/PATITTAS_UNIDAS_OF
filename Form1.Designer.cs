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
            btninventario = new Button();
            btnestadistica = new Button();
            panelcontenido = new Panel();
            paneldashboard = new Panel();
            lbltitulodashboard = new Label();
            cardtotal = new Panel();
            carddisponibles = new Panel();
            cardadoptados = new Panel();
            cardtratamiento = new Panel();
            lbltotaltitulo = new Label();
            lbltotalvalor = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            panelresumenrefudio = new Panel();
            panel1 = new Panel();
            label1 = new Label();
            dgbresumenrefugio = new DataGridView();
            REFUGIO = new DataGridViewTextBoxColumn();
            TOTAL = new DataGridViewTextBoxColumn();
            DISPO = new DataGridViewTextBoxColumn();
            ADOPTADOS = new DataGridViewTextBoxColumn();
            panelMenu.SuspendLayout();
            panelcontenido.SuspendLayout();
            paneldashboard.SuspendLayout();
            cardtotal.SuspendLayout();
            carddisponibles.SuspendLayout();
            cardadoptados.SuspendLayout();
            cardtratamiento.SuspendLayout();
            panelresumenrefudio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgbresumenrefugio).BeginInit();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.Controls.Add(btnestadistica);
            panelMenu.Controls.Add(btninventario);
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
            panelMenu.Size = new Size(237, 803);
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
            // btninventario
            // 
            btninventario.Location = new Point(12, 545);
            btninventario.Name = "btninventario";
            btninventario.Size = new Size(210, 45);
            btninventario.TabIndex = 9;
            btninventario.Text = "INVENTARIO";
            btninventario.UseVisualStyleBackColor = true;
            // 
            // btnestadistica
            // 
            btnestadistica.Location = new Point(12, 596);
            btnestadistica.Name = "btnestadistica";
            btnestadistica.Size = new Size(210, 45);
            btnestadistica.TabIndex = 10;
            btnestadistica.Text = "ESTADISTICA";
            btnestadistica.UseVisualStyleBackColor = true;
            // 
            // panelcontenido
            // 
            panelcontenido.BackColor = Color.FromArgb(243, 246, 249);
            panelcontenido.Controls.Add(paneldashboard);
            panelcontenido.Dock = DockStyle.Fill;
            panelcontenido.Location = new Point(237, 0);
            panelcontenido.Name = "panelcontenido";
            panelcontenido.Size = new Size(1145, 803);
            panelcontenido.TabIndex = 1;
            // 
            // paneldashboard
            // 
            paneldashboard.Controls.Add(panel1);
            paneldashboard.Controls.Add(panelresumenrefudio);
            paneldashboard.Controls.Add(cardtratamiento);
            paneldashboard.Controls.Add(cardadoptados);
            paneldashboard.Controls.Add(carddisponibles);
            paneldashboard.Controls.Add(cardtotal);
            paneldashboard.Controls.Add(lbltitulodashboard);
            paneldashboard.Dock = DockStyle.Fill;
            paneldashboard.Location = new Point(0, 0);
            paneldashboard.Name = "paneldashboard";
            paneldashboard.Size = new Size(1145, 803);
            paneldashboard.TabIndex = 0;
            // 
            // lbltitulodashboard
            // 
            lbltitulodashboard.AutoSize = true;
            lbltitulodashboard.Location = new Point(30, 25);
            lbltitulodashboard.Name = "lbltitulodashboard";
            lbltitulodashboard.Size = new Size(145, 20);
            lbltitulodashboard.TabIndex = 0;
            lbltitulodashboard.Text = "PANEL DE CONTROL";
            // 
            // cardtotal
            // 
            cardtotal.Controls.Add(lbltotalvalor);
            cardtotal.Controls.Add(lbltotaltitulo);
            cardtotal.Location = new Point(30, 120);
            cardtotal.Name = "cardtotal";
            cardtotal.Size = new Size(225, 115);
            cardtotal.TabIndex = 1;
            // 
            // carddisponibles
            // 
            carddisponibles.Controls.Add(label4);
            carddisponibles.Controls.Add(label3);
            carddisponibles.Location = new Point(285, 120);
            carddisponibles.Name = "carddisponibles";
            carddisponibles.Size = new Size(225, 115);
            carddisponibles.TabIndex = 2;
            // 
            // cardadoptados
            // 
            cardadoptados.Controls.Add(label6);
            cardadoptados.Controls.Add(label5);
            cardadoptados.Location = new Point(540, 120);
            cardadoptados.Name = "cardadoptados";
            cardadoptados.Size = new Size(225, 115);
            cardadoptados.TabIndex = 3;
            // 
            // cardtratamiento
            // 
            cardtratamiento.Controls.Add(label8);
            cardtratamiento.Controls.Add(label7);
            cardtratamiento.Location = new Point(795, 120);
            cardtratamiento.Name = "cardtratamiento";
            cardtratamiento.Size = new Size(225, 115);
            cardtratamiento.TabIndex = 4;
            // 
            // lbltotaltitulo
            // 
            lbltotaltitulo.AutoSize = true;
            lbltotaltitulo.Location = new Point(15, 15);
            lbltotaltitulo.Name = "lbltotaltitulo";
            lbltotaltitulo.Size = new Size(148, 20);
            lbltotaltitulo.TabIndex = 0;
            lbltotaltitulo.Text = "TOTAL DE ANIMALES";
            // 
            // lbltotalvalor
            // 
            lbltotalvalor.AutoSize = true;
            lbltotalvalor.Location = new Point(98, 57);
            lbltotalvalor.Name = "lbltotalvalor";
            lbltotalvalor.Size = new Size(17, 20);
            lbltotalvalor.TabIndex = 1;
            lbltotalvalor.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 15);
            label3.Name = "label3";
            label3.Size = new Size(98, 20);
            label3.TabIndex = 0;
            label3.Text = "DISPONIBLES";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(96, 57);
            label4.Name = "label4";
            label4.Size = new Size(17, 20);
            label4.TabIndex = 1;
            label4.Text = "0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 15);
            label5.Name = "label5";
            label5.Size = new Size(96, 20);
            label5.TabIndex = 0;
            label5.Text = "ADOPTADOS";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(110, 57);
            label6.Name = "label6";
            label6.Size = new Size(17, 20);
            label6.TabIndex = 1;
            label6.Text = "0";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 15);
            label7.Name = "label7";
            label7.Size = new Size(129, 20);
            label7.TabIndex = 0;
            label7.Text = "EN TRATAMIENTO";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(103, 57);
            label8.Name = "label8";
            label8.Size = new Size(17, 20);
            label8.TabIndex = 1;
            label8.Text = "0";
            // 
            // panelresumenrefudio
            // 
            panelresumenrefudio.Controls.Add(dgbresumenrefugio);
            panelresumenrefudio.Controls.Add(label1);
            panelresumenrefudio.Location = new Point(30, 270);
            panelresumenrefudio.Name = "panelresumenrefudio";
            panelresumenrefudio.Size = new Size(450, 280);
            panelresumenrefudio.TabIndex = 5;
            // 
            // panel1
            // 
            panel1.Location = new Point(540, 270);
            panel1.Name = "panel1";
            panel1.Size = new Size(441, 279);
            panel1.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Size = new Size(143, 20);
            label1.TabIndex = 0;
            label1.Text = "ANIMALES REFUGIO";
            // 
            // dgbresumenrefugio
            // 
            dgbresumenrefugio.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgbresumenrefugio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgbresumenrefugio.Columns.AddRange(new DataGridViewColumn[] { REFUGIO, TOTAL, DISPO, ADOPTADOS });
            dgbresumenrefugio.Location = new Point(15, 55);
            dgbresumenrefugio.Name = "dgbresumenrefugio";
            dgbresumenrefugio.RowHeadersWidth = 51;
            dgbresumenrefugio.Size = new Size(415, 200);
            dgbresumenrefugio.TabIndex = 1;
            dgbresumenrefugio.CellContentClick += dgbresumenrefugio_CellContentClick;
            // 
            // REFUGIO
            // 
            REFUGIO.HeaderText = "REFUGIO";
            REFUGIO.MinimumWidth = 6;
            REFUGIO.Name = "REFUGIO";
            // 
            // TOTAL
            // 
            TOTAL.HeaderText = "TOTAL ANIMALES";
            TOTAL.MinimumWidth = 6;
            TOTAL.Name = "TOTAL";
            // 
            // DISPO
            // 
            DISPO.HeaderText = "DISPONIBLES";
            DISPO.MinimumWidth = 6;
            DISPO.Name = "DISPO";
            // 
            // ADOPTADOS
            // 
            ADOPTADOS.HeaderText = "ADOPTADOS";
            ADOPTADOS.MinimumWidth = 6;
            ADOPTADOS.Name = "ADOPTADOS";
            // 
            // PATITAS_UNIDAS
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 249);
            ClientSize = new Size(1382, 803);
            Controls.Add(panelcontenido);
            Controls.Add(panelMenu);
            Name = "PATITAS_UNIDAS";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PATITAS_UNIDAS";
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            panelcontenido.ResumeLayout(false);
            paneldashboard.ResumeLayout(false);
            paneldashboard.PerformLayout();
            cardtotal.ResumeLayout(false);
            cardtotal.PerformLayout();
            carddisponibles.ResumeLayout(false);
            carddisponibles.PerformLayout();
            cardadoptados.ResumeLayout(false);
            cardadoptados.PerformLayout();
            cardtratamiento.ResumeLayout(false);
            cardtratamiento.PerformLayout();
            panelresumenrefudio.ResumeLayout(false);
            panelresumenrefudio.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgbresumenrefugio).EndInit();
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
        private Button btninventario;
        private Button btnestadistica;
        private Panel panelcontenido;
        private Panel paneldashboard;
        private Label lbltitulodashboard;
        private Panel cardtratamiento;
        private Panel cardadoptados;
        private Panel carddisponibles;
        private Panel cardtotal;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label lbltotalvalor;
        private Label lbltotaltitulo;
        private Panel panelresumenrefudio;
        private Panel panel1;
        private DataGridView dgbresumenrefugio;
        private Label label1;
        private DataGridViewTextBoxColumn REFUGIO;
        private DataGridViewTextBoxColumn TOTAL;
        private DataGridViewTextBoxColumn DISPO;
        private DataGridViewTextBoxColumn ADOPTADOS;
    }
}
