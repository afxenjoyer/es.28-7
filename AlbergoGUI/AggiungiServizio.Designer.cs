namespace AlbergoGUI
{
    partial class frmAggiungiServizio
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
            lblDescrizione = new Label();
            txtDescrizione = new TextBox();
            lblQuantita = new Label();
            nudQuantita = new NumericUpDown();
            lblData = new Label();
            dtpDataServizio = new DateTimePicker();
            lblMetodiPagamento = new Label();
            radUnita = new RadioButton();
            radGiornaliero = new RadioButton();
            txtPrezzo = new TextBox();
            lblPrezzo = new Label();
            btnAggiungiServizio = new Button();
            ((System.ComponentModel.ISupportInitialize)nudQuantita).BeginInit();
            SuspendLayout();
            // 
            // lblDescrizione
            // 
            lblDescrizione.AutoSize = true;
            lblDescrizione.Location = new Point(12, 9);
            lblDescrizione.Name = "lblDescrizione";
            lblDescrizione.Size = new Size(70, 15);
            lblDescrizione.TabIndex = 0;
            lblDescrizione.Text = "Descrizione:";
            // 
            // txtDescrizione
            // 
            txtDescrizione.Location = new Point(12, 27);
            txtDescrizione.Name = "txtDescrizione";
            txtDescrizione.Size = new Size(200, 23);
            txtDescrizione.TabIndex = 1;
            // 
            // lblQuantita
            // 
            lblQuantita.AutoSize = true;
            lblQuantita.Location = new Point(12, 54);
            lblQuantita.Name = "lblQuantita";
            lblQuantita.Size = new Size(56, 15);
            lblQuantita.TabIndex = 2;
            lblQuantita.Text = "Quantità:";
            // 
            // nudQuantita
            // 
            nudQuantita.Location = new Point(12, 72);
            nudQuantita.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudQuantita.Name = "nudQuantita";
            nudQuantita.Size = new Size(200, 23);
            nudQuantita.TabIndex = 3;
            // 
            // lblData
            // 
            lblData.AutoSize = true;
            lblData.Location = new Point(12, 104);
            lblData.Name = "lblData";
            lblData.Size = new Size(34, 15);
            lblData.TabIndex = 4;
            lblData.Text = "Data:";
            // 
            // dtpDataServizio
            // 
            dtpDataServizio.Location = new Point(12, 122);
            dtpDataServizio.Name = "dtpDataServizio";
            dtpDataServizio.Size = new Size(200, 23);
            dtpDataServizio.TabIndex = 5;
            // 
            // lblMetodiPagamento
            // 
            lblMetodiPagamento.AutoSize = true;
            lblMetodiPagamento.Location = new Point(253, 9);
            lblMetodiPagamento.Name = "lblMetodiPagamento";
            lblMetodiPagamento.Size = new Size(125, 15);
            lblMetodiPagamento.TabIndex = 6;
            lblMetodiPagamento.Text = "Metodi di Pagamento:";
            // 
            // radUnita
            // 
            radUnita.AutoSize = true;
            radUnita.Location = new Point(253, 28);
            radUnita.Name = "radUnita";
            radUnita.Size = new Size(140, 19);
            radUnita.TabIndex = 7;
            radUnita.TabStop = true;
            radUnita.Text = "Comprensivo di Unità";
            radUnita.UseVisualStyleBackColor = true;
            // 
            // radGiornaliero
            // 
            radGiornaliero.AutoSize = true;
            radGiornaliero.Location = new Point(399, 28);
            radGiornaliero.Name = "radGiornaliero";
            radGiornaliero.Size = new Size(147, 19);
            radGiornaliero.TabIndex = 8;
            radGiornaliero.TabStop = true;
            radGiornaliero.Text = "Pagamento Giornaliero";
            radGiornaliero.UseVisualStyleBackColor = true;
            // 
            // txtPrezzo
            // 
            txtPrezzo.Location = new Point(253, 72);
            txtPrezzo.Name = "txtPrezzo";
            txtPrezzo.Size = new Size(140, 23);
            txtPrezzo.TabIndex = 9;
            // 
            // lblPrezzo
            // 
            lblPrezzo.AutoSize = true;
            lblPrezzo.Location = new Point(253, 54);
            lblPrezzo.Name = "lblPrezzo";
            lblPrezzo.Size = new Size(44, 15);
            lblPrezzo.TabIndex = 10;
            lblPrezzo.Text = "Prezzo:";
            // 
            // btnAggiungiServizio
            // 
            btnAggiungiServizio.Location = new Point(399, 122);
            btnAggiungiServizio.Name = "btnAggiungiServizio";
            btnAggiungiServizio.Size = new Size(227, 23);
            btnAggiungiServizio.TabIndex = 11;
            btnAggiungiServizio.Text = "Aggiungi Servizio";
            btnAggiungiServizio.UseVisualStyleBackColor = true;
            btnAggiungiServizio.Click += btnAggiungiServizio_Click;
            // 
            // frmAggiungiServizio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(638, 170);
            Controls.Add(btnAggiungiServizio);
            Controls.Add(lblPrezzo);
            Controls.Add(txtPrezzo);
            Controls.Add(radGiornaliero);
            Controls.Add(radUnita);
            Controls.Add(lblMetodiPagamento);
            Controls.Add(dtpDataServizio);
            Controls.Add(lblData);
            Controls.Add(nudQuantita);
            Controls.Add(lblQuantita);
            Controls.Add(txtDescrizione);
            Controls.Add(lblDescrizione);
            Name = "frmAggiungiServizio";
            Text = "Aggiungi Servizio";
            ((System.ComponentModel.ISupportInitialize)nudQuantita).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDescrizione;
        private TextBox txtDescrizione;
        private Label lblQuantita;
        private NumericUpDown nudQuantita;
        private Label lblData;
        private DateTimePicker dtpDataServizio;
        private Label lblMetodiPagamento;
        private RadioButton radUnita;
        private RadioButton radGiornaliero;
        private TextBox txtPrezzo;
        private Label lblPrezzo;
        private Button btnAggiungiServizio;
    }
}