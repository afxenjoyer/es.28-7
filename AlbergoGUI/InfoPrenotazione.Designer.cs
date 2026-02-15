namespace AlbergoGUI
{
    partial class frmInfoPrenotazione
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
            lblCliente = new Label();
            lblDatiCliente = new Label();
            lblCamera = new Label();
            lblDatiCamera = new Label();
            lblDataPrenotazione = new Label();
            dtpDataPrenotazione = new DateTimePicker();
            lblNumPrenotazione = new Label();
            lblDatiNumPrenotazione = new Label();
            dtpCheckIn = new DateTimePicker();
            lblPeriodoDal = new Label();
            dtpCheckOut = new DateTimePicker();
            lblCheckOut = new Label();
            lblCaparra = new Label();
            lblDatiCaparra = new Label();
            lblTariffaApplicata = new Label();
            lblDatiTariffaApplicata = new Label();
            lblTrattamento = new Label();
            lblDatiTrattamento = new Label();
            lstServizi = new ListBox();
            lblServizi = new Label();
            btnAggiungiServizio = new Button();
            btnRimuoviServizio = new Button();
            SuspendLayout();
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(12, 9);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(71, 15);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Dati Cliente:";
            // 
            // lblDatiCliente
            // 
            lblDatiCliente.AutoSize = true;
            lblDatiCliente.Location = new Point(12, 24);
            lblDatiCliente.Name = "lblDatiCliente";
            lblDatiCliente.Size = new Size(38, 15);
            lblDatiCliente.TabIndex = 1;
            lblDatiCliente.Text = "label1";
            // 
            // lblCamera
            // 
            lblCamera.AutoSize = true;
            lblCamera.Location = new Point(12, 59);
            lblCamera.Name = "lblCamera";
            lblCamera.Size = new Size(75, 15);
            lblCamera.TabIndex = 2;
            lblCamera.Text = "Dati Camera:";
            // 
            // lblDatiCamera
            // 
            lblDatiCamera.AutoSize = true;
            lblDatiCamera.Location = new Point(12, 74);
            lblDatiCamera.Name = "lblDatiCamera";
            lblDatiCamera.Size = new Size(38, 15);
            lblDatiCamera.TabIndex = 3;
            lblDatiCamera.Text = "label1";
            // 
            // lblDataPrenotazione
            // 
            lblDataPrenotazione.AutoSize = true;
            lblDataPrenotazione.Location = new Point(12, 106);
            lblDataPrenotazione.Name = "lblDataPrenotazione";
            lblDataPrenotazione.Size = new Size(106, 15);
            lblDataPrenotazione.TabIndex = 4;
            lblDataPrenotazione.Text = "Data Prenotazione:";
            // 
            // dtpDataPrenotazione
            // 
            dtpDataPrenotazione.Enabled = false;
            dtpDataPrenotazione.Location = new Point(12, 124);
            dtpDataPrenotazione.Name = "dtpDataPrenotazione";
            dtpDataPrenotazione.Size = new Size(193, 23);
            dtpDataPrenotazione.TabIndex = 5;
            // 
            // lblNumPrenotazione
            // 
            lblNumPrenotazione.AutoSize = true;
            lblNumPrenotazione.Location = new Point(12, 166);
            lblNumPrenotazione.Name = "lblNumPrenotazione";
            lblNumPrenotazione.Size = new Size(126, 15);
            lblNumPrenotazione.TabIndex = 6;
            lblNumPrenotazione.Text = "Numero Prenotazione:";
            // 
            // lblDatiNumPrenotazione
            // 
            lblDatiNumPrenotazione.AutoSize = true;
            lblDatiNumPrenotazione.Location = new Point(12, 181);
            lblDatiNumPrenotazione.Name = "lblDatiNumPrenotazione";
            lblDatiNumPrenotazione.Size = new Size(38, 15);
            lblDatiNumPrenotazione.TabIndex = 7;
            lblDatiNumPrenotazione.Text = "label1";
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.Enabled = false;
            dtpCheckIn.Location = new Point(12, 223);
            dtpCheckIn.Name = "dtpCheckIn";
            dtpCheckIn.Size = new Size(193, 23);
            dtpCheckIn.TabIndex = 9;
            // 
            // lblPeriodoDal
            // 
            lblPeriodoDal.AutoSize = true;
            lblPeriodoDal.Location = new Point(12, 205);
            lblPeriodoDal.Name = "lblPeriodoDal";
            lblPeriodoDal.Size = new Size(71, 15);
            lblPeriodoDal.TabIndex = 8;
            lblPeriodoDal.Text = "Periodo Dal:";
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.Enabled = false;
            dtpCheckOut.Location = new Point(225, 223);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.Size = new Size(193, 23);
            dtpCheckOut.TabIndex = 11;
            // 
            // lblCheckOut
            // 
            lblCheckOut.AutoSize = true;
            lblCheckOut.Location = new Point(225, 205);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(65, 15);
            lblCheckOut.TabIndex = 10;
            lblCheckOut.Text = "Periodo Al:";
            // 
            // lblCaparra
            // 
            lblCaparra.AutoSize = true;
            lblCaparra.Location = new Point(12, 261);
            lblCaparra.Name = "lblCaparra";
            lblCaparra.Size = new Size(51, 15);
            lblCaparra.TabIndex = 12;
            lblCaparra.Text = "Caparra:";
            // 
            // lblDatiCaparra
            // 
            lblDatiCaparra.AutoSize = true;
            lblDatiCaparra.Location = new Point(12, 276);
            lblDatiCaparra.Name = "lblDatiCaparra";
            lblDatiCaparra.Size = new Size(38, 15);
            lblDatiCaparra.TabIndex = 13;
            lblDatiCaparra.Text = "label1";
            // 
            // lblTariffaApplicata
            // 
            lblTariffaApplicata.AutoSize = true;
            lblTariffaApplicata.Location = new Point(12, 305);
            lblTariffaApplicata.Name = "lblTariffaApplicata";
            lblTariffaApplicata.Size = new Size(95, 15);
            lblTariffaApplicata.TabIndex = 14;
            lblTariffaApplicata.Text = "Tariffa Applicata:";
            // 
            // lblDatiTariffaApplicata
            // 
            lblDatiTariffaApplicata.AutoSize = true;
            lblDatiTariffaApplicata.Location = new Point(12, 320);
            lblDatiTariffaApplicata.Name = "lblDatiTariffaApplicata";
            lblDatiTariffaApplicata.Size = new Size(38, 15);
            lblDatiTariffaApplicata.TabIndex = 15;
            lblDatiTariffaApplicata.Text = "label1";
            // 
            // lblTrattamento
            // 
            lblTrattamento.AutoSize = true;
            lblTrattamento.Location = new Point(13, 348);
            lblTrattamento.Name = "lblTrattamento";
            lblTrattamento.Size = new Size(74, 15);
            lblTrattamento.TabIndex = 16;
            lblTrattamento.Text = "Trattamento:";
            // 
            // lblDatiTrattamento
            // 
            lblDatiTrattamento.AutoSize = true;
            lblDatiTrattamento.Location = new Point(12, 363);
            lblDatiTrattamento.Name = "lblDatiTrattamento";
            lblDatiTrattamento.Size = new Size(38, 15);
            lblDatiTrattamento.TabIndex = 17;
            lblDatiTrattamento.Text = "label1";
            // 
            // lstServizi
            // 
            lstServizi.FormattingEnabled = true;
            lstServizi.HorizontalScrollbar = true;
            lstServizi.ItemHeight = 15;
            lstServizi.Location = new Point(441, 119);
            lstServizi.Name = "lstServizi";
            lstServizi.Size = new Size(287, 259);
            lstServizi.TabIndex = 18;
            // 
            // lblServizi
            // 
            lblServizi.AutoSize = true;
            lblServizi.Location = new Point(441, 101);
            lblServizi.Name = "lblServizi";
            lblServizi.Size = new Size(43, 15);
            lblServizi.TabIndex = 19;
            lblServizi.Text = "Servizi:";
            // 
            // btnAggiungiServizio
            // 
            btnAggiungiServizio.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAggiungiServizio.Location = new Point(734, 338);
            btnAggiungiServizio.Name = "btnAggiungiServizio";
            btnAggiungiServizio.Size = new Size(64, 40);
            btnAggiungiServizio.TabIndex = 20;
            btnAggiungiServizio.Text = "+";
            btnAggiungiServizio.UseVisualStyleBackColor = true;
            btnAggiungiServizio.Click += btnAggiungiServizio_Click;
            // 
            // btnRimuoviServizio
            // 
            btnRimuoviServizio.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRimuoviServizio.Location = new Point(734, 295);
            btnRimuoviServizio.Name = "btnRimuoviServizio";
            btnRimuoviServizio.Size = new Size(64, 40);
            btnRimuoviServizio.TabIndex = 21;
            btnRimuoviServizio.Text = "-";
            btnRimuoviServizio.UseVisualStyleBackColor = true;
            btnRimuoviServizio.Click += btnRimuoviServizio_Click;
            // 
            // frmInfoPrenotazione
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 390);
            Controls.Add(btnRimuoviServizio);
            Controls.Add(btnAggiungiServizio);
            Controls.Add(lblServizi);
            Controls.Add(lstServizi);
            Controls.Add(lblDatiTrattamento);
            Controls.Add(lblTrattamento);
            Controls.Add(lblDatiTariffaApplicata);
            Controls.Add(lblTariffaApplicata);
            Controls.Add(lblDatiCaparra);
            Controls.Add(lblCaparra);
            Controls.Add(dtpCheckOut);
            Controls.Add(lblCheckOut);
            Controls.Add(dtpCheckIn);
            Controls.Add(lblPeriodoDal);
            Controls.Add(lblDatiNumPrenotazione);
            Controls.Add(lblNumPrenotazione);
            Controls.Add(dtpDataPrenotazione);
            Controls.Add(lblDataPrenotazione);
            Controls.Add(lblDatiCamera);
            Controls.Add(lblCamera);
            Controls.Add(lblDatiCliente);
            Controls.Add(lblCliente);
            Name = "frmInfoPrenotazione";
            Text = "Info Prenotazione";
            Load += frmInfoPrenotazione_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCliente;
        private Label lblDatiCliente;
        private Label lblCamera;
        private Label lblDatiCamera;
        private Label lblDataPrenotazione;
        private DateTimePicker dtpDataPrenotazione;
        private Label lblNumPrenotazione;
        private Label lblDatiNumPrenotazione;
        private DateTimePicker dtpCheckIn;
        private Label lblPeriodoDal;
        private DateTimePicker dtpCheckOut;
        private Label lblCheckOut;
        private Label lblCaparra;
        private Label lblDatiCaparra;
        private Label lblTariffaApplicata;
        private Label lblDatiTariffaApplicata;
        private Label lblTrattamento;
        private Label lblDatiTrattamento;
        private ListBox lstServizi;
        private Label lblServizi;
        private Button btnAggiungiServizio;
        private Button btnRimuoviServizio;
    }
}