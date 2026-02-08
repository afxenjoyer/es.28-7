namespace AlbergoGUI
{
    partial class frmMenuPrincipale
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
            lblMenuPrincipale = new Label();
            btnAggiungiPrenotazione = new Button();
            btnCercaPrenotazione = new Button();
            lstMenuPrincipale = new ListBox();
            SuspendLayout();
            // 
            // lblMenuPrincipale
            // 
            lblMenuPrincipale.AutoSize = true;
            lblMenuPrincipale.Font = new Font("Segoe UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMenuPrincipale.Location = new Point(87, 9);
            lblMenuPrincipale.Name = "lblMenuPrincipale";
            lblMenuPrincipale.Size = new Size(268, 47);
            lblMenuPrincipale.TabIndex = 0;
            lblMenuPrincipale.Text = "Menù Principale";
            // 
            // btnAggiungiPrenotazione
            // 
            btnAggiungiPrenotazione.Location = new Point(12, 65);
            btnAggiungiPrenotazione.Name = "btnAggiungiPrenotazione";
            btnAggiungiPrenotazione.Size = new Size(264, 23);
            btnAggiungiPrenotazione.TabIndex = 1;
            btnAggiungiPrenotazione.Text = "Aggiungi Prenotazione";
            btnAggiungiPrenotazione.UseVisualStyleBackColor = true;
            btnAggiungiPrenotazione.Click += btnAggiungiPrenotazione_Click;
            // 
            // btnCercaPrenotazione
            // 
            btnCercaPrenotazione.Location = new Point(12, 94);
            btnCercaPrenotazione.Name = "btnCercaPrenotazione";
            btnCercaPrenotazione.Size = new Size(264, 23);
            btnCercaPrenotazione.TabIndex = 2;
            btnCercaPrenotazione.Text = "Cerca Prenotazione";
            btnCercaPrenotazione.UseVisualStyleBackColor = true;
            btnCercaPrenotazione.Click += btnCercaPrenotazione_Click;
            // 
            // lstMenuPrincipale
            // 
            lstMenuPrincipale.FormattingEnabled = true;
            lstMenuPrincipale.ItemHeight = 15;
            lstMenuPrincipale.Location = new Point(286, 65);
            lstMenuPrincipale.Name = "lstMenuPrincipale";
            lstMenuPrincipale.Size = new Size(137, 124);
            lstMenuPrincipale.TabIndex = 3;
            // 
            // frmMenuPrincipale
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(435, 193);
            Controls.Add(lstMenuPrincipale);
            Controls.Add(btnCercaPrenotazione);
            Controls.Add(btnAggiungiPrenotazione);
            Controls.Add(lblMenuPrincipale);
            Name = "frmMenuPrincipale";
            Text = "Gestore Albergo";
            Load += this.frmMenuPrincipale_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMenuPrincipale;
        private Button btnAggiungiPrenotazione;
        private Button btnCercaPrenotazione;
        private ListBox lstMenuPrincipale;
    }
}
