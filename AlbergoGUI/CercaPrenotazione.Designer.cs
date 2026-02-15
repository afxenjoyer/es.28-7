namespace AlbergoGUI
{
    partial class CercaPrenotazione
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
            radNumAnno = new RadioButton();
            radNomeCognome = new RadioButton();
            radDataPrenotazione = new RadioButton();
            lblCerca = new Label();
            txtInput1 = new TextBox();
            txtInput2 = new TextBox();
            btnCerca = new Button();
            dtpDataPrenotazione = new DateTimePicker();
            SuspendLayout();
            // 
            // radNumAnno
            // 
            radNumAnno.AutoSize = true;
            radNumAnno.Location = new Point(14, 27);
            radNumAnno.Name = "radNumAnno";
            radNumAnno.Size = new Size(110, 19);
            radNumAnno.TabIndex = 0;
            radNumAnno.TabStop = true;
            radNumAnno.Text = "Numero e Anno";
            radNumAnno.UseVisualStyleBackColor = true;
            radNumAnno.Click += radNumAnno_Click;
            // 
            // radNomeCognome
            // 
            radNomeCognome.AutoSize = true;
            radNomeCognome.Location = new Point(14, 52);
            radNomeCognome.Name = "radNomeCognome";
            radNomeCognome.Size = new Size(163, 19);
            radNomeCognome.TabIndex = 1;
            radNomeCognome.TabStop = true;
            radNomeCognome.Text = "Nome e Cognome Cliente";
            radNomeCognome.UseVisualStyleBackColor = true;
            radNomeCognome.Click += radNomeCognome_Click;
            // 
            // radDataPrenotazione
            // 
            radDataPrenotazione.AutoSize = true;
            radDataPrenotazione.Location = new Point(14, 77);
            radDataPrenotazione.Name = "radDataPrenotazione";
            radDataPrenotazione.Size = new Size(121, 19);
            radDataPrenotazione.TabIndex = 2;
            radDataPrenotazione.TabStop = true;
            radDataPrenotazione.Text = "Data Prenotazione";
            radDataPrenotazione.UseVisualStyleBackColor = true;
            radDataPrenotazione.CheckedChanged += radDataPrenotazione_CheckedChanged;
            // 
            // lblCerca
            // 
            lblCerca.AutoSize = true;
            lblCerca.Location = new Point(12, 9);
            lblCerca.Name = "lblCerca";
            lblCerca.Size = new Size(195, 15);
            lblCerca.TabIndex = 3;
            lblCerca.Text = "Come vuoi cercare la prenotazione?";
            // 
            // txtInput1
            // 
            txtInput1.Location = new Point(205, 47);
            txtInput1.Name = "txtInput1";
            txtInput1.Size = new Size(200, 23);
            txtInput1.TabIndex = 4;
            // 
            // txtInput2
            // 
            txtInput2.Location = new Point(205, 76);
            txtInput2.Name = "txtInput2";
            txtInput2.Size = new Size(200, 23);
            txtInput2.TabIndex = 5;
            // 
            // btnCerca
            // 
            btnCerca.Location = new Point(422, 47);
            btnCerca.Name = "btnCerca";
            btnCerca.Size = new Size(75, 52);
            btnCerca.TabIndex = 6;
            btnCerca.Text = "Cerca";
            btnCerca.UseVisualStyleBackColor = true;
            btnCerca.Click += btnCerca_Click;
            // 
            // dtpDataPrenotazione
            // 
            dtpDataPrenotazione.Location = new Point(297, 12);
            dtpDataPrenotazione.Name = "dtpDataPrenotazione";
            dtpDataPrenotazione.Size = new Size(200, 23);
            dtpDataPrenotazione.TabIndex = 7;
            // 
            // CercaPrenotazione
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(509, 109);
            Controls.Add(dtpDataPrenotazione);
            Controls.Add(btnCerca);
            Controls.Add(txtInput2);
            Controls.Add(txtInput1);
            Controls.Add(lblCerca);
            Controls.Add(radDataPrenotazione);
            Controls.Add(radNomeCognome);
            Controls.Add(radNumAnno);
            Name = "CercaPrenotazione";
            Text = "Cerca Prenotazione";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton radNumAnno;
        private RadioButton radNomeCognome;
        private RadioButton radDataPrenotazione;
        private Label lblCerca;
        private TextBox txtInput1;
        private TextBox txtInput2;
        private Button btnCerca;
        private DateTimePicker dtpDataPrenotazione;
    }
}