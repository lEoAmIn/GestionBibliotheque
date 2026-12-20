namespace GestionBibliotheque.Views
{
    partial class FrmBibliotheque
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
            dgvLivres = new DataGridView();
            flpRecherche = new FlowLayoutPanel();
            txtTitre = new TextBox();
            cmbCategorie = new ComboBox();
            cmbType = new ComboBox();
            btnRechercher = new Button();
            btnActualiser = new Button();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnSupprimer = new Button();
            btnQuitter = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvLivres).BeginInit();
            flpRecherche.SuspendLayout();
            SuspendLayout();
            // 
            // dgvLivres
            // 
            dgvLivres.AllowUserToAddRows = false;
            dgvLivres.AllowUserToDeleteRows = false;
            dgvLivres.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLivres.BackgroundColor = Color.White;
            dgvLivres.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLivres.Dock = DockStyle.Bottom;
            dgvLivres.Location = new Point(0, 79);
            dgvLivres.Margin = new Padding(3, 2, 3, 2);
            dgvLivres.MultiSelect = false;
            dgvLivres.Name = "dgvLivres";
            dgvLivres.ReadOnly = true;
            dgvLivres.RowHeadersVisible = false;
            dgvLivres.RowHeadersWidth = 51;
            dgvLivres.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLivres.Size = new Size(947, 373);
            dgvLivres.TabIndex = 3;
            // 
            // flpRecherche
            // 
            flpRecherche.Controls.Add(txtTitre);
            flpRecherche.Controls.Add(cmbCategorie);
            flpRecherche.Controls.Add(cmbType);
            flpRecherche.Controls.Add(btnRechercher);
            flpRecherche.Controls.Add(btnActualiser);
            flpRecherche.Dock = DockStyle.Top;
            flpRecherche.Location = new Point(0, 0);
            flpRecherche.Margin = new Padding(3, 2, 3, 2);
            flpRecherche.Name = "flpRecherche";
            flpRecherche.Padding = new Padding(10);
            flpRecherche.Size = new Size(947, 75);
            flpRecherche.TabIndex = 6;
            // 
            // txtTitre
            // 
            txtTitre.Location = new Point(13, 12);
            txtTitre.Margin = new Padding(3, 2, 3, 2);
            txtTitre.Name = "txtTitre";
            txtTitre.Size = new Size(120, 23);
            txtTitre.TabIndex = 7;
            // 
            // cmbCategorie
            // 
            cmbCategorie.FormattingEnabled = true;
            cmbCategorie.Location = new Point(139, 12);
            cmbCategorie.Margin = new Padding(3, 2, 3, 2);
            cmbCategorie.Name = "cmbCategorie";
            cmbCategorie.Size = new Size(117, 23);
            cmbCategorie.TabIndex = 1;
            // 
            // cmbType
            // 
            cmbType.FormattingEnabled = true;
            cmbType.Location = new Point(262, 12);
            cmbType.Margin = new Padding(3, 2, 3, 2);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(133, 23);
            cmbType.TabIndex = 3;
            // 
            // btnRechercher
            // 
            btnRechercher.BackColor = Color.RoyalBlue;
            btnRechercher.Cursor = Cursors.Hand;
            btnRechercher.FlatStyle = FlatStyle.Flat;
            btnRechercher.ForeColor = Color.White;
            btnRechercher.Location = new Point(401, 12);
            btnRechercher.Margin = new Padding(3, 2, 3, 2);
            btnRechercher.Name = "btnRechercher";
            btnRechercher.Size = new Size(120, 35);
            btnRechercher.TabIndex = 6;
            btnRechercher.Text = "Rechercher";
            btnRechercher.UseVisualStyleBackColor = false;
            btnRechercher.Click += btnRechercher_Click;
            // 
            // btnActualiser
            // 
            btnActualiser.BackColor = Color.SlateGray;
            btnActualiser.Cursor = Cursors.Hand;
            btnActualiser.FlatStyle = FlatStyle.Flat;
            btnActualiser.ForeColor = Color.White;
            btnActualiser.Location = new Point(527, 12);
            btnActualiser.Margin = new Padding(3, 2, 3, 2);
            btnActualiser.Name = "btnActualiser";
            btnActualiser.Size = new Size(120, 35);
            btnActualiser.TabIndex = 5;
            btnActualiser.Text = "Actualiser";
            btnActualiser.UseVisualStyleBackColor = false;
            btnActualiser.Click += btnActualiser_Click;
            // 
            // btnAjouter
            // 
            btnAjouter.Location = new Point(58, 417);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(75, 23);
            btnAjouter.TabIndex = 7;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.Location = new Point(278, 417);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(75, 23);
            btnModifier.TabIndex = 8;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Location = new Point(500, 417);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(75, 23);
            btnSupprimer.TabIndex = 9;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnQuitter
            // 
            btnQuitter.Location = new Point(725, 417);
            btnQuitter.Name = "btnQuitter";
            btnQuitter.Size = new Size(75, 23);
            btnQuitter.TabIndex = 10;
            btnQuitter.Text = "Quitter";
            btnQuitter.UseVisualStyleBackColor = true;
            btnQuitter.Click += btnQuitter_Click;
            // 
            // FrmBibliotheque
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(947, 452);
            Controls.Add(btnQuitter);
            Controls.Add(btnSupprimer);
            Controls.Add(btnModifier);
            Controls.Add(btnAjouter);
            Controls.Add(flpRecherche);
            Controls.Add(dgvLivres);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmBibliotheque";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion de la bibliothèque universitaire";
            ((System.ComponentModel.ISupportInitialize)dgvLivres).EndInit();
            flpRecherche.ResumeLayout(false);
            flpRecherche.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dgvLivres;
        private FlowLayoutPanel flpRecherche;
        private ComboBox cmbType;
        private Button button1;
        private Button btnRechercher;
        private Button btnActualiser;

        private ComboBox cmbCategorie;
        private TextBox txtTitre;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnSupprimer;
        private Button btnQuitter;
    }
}