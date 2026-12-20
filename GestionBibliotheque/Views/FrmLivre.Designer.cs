namespace GestionBibliotheque.Views
{
    partial class FrmLivre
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLivre));
            tableLayoutPanel1 = new TableLayoutPanel();
            txtTitre = new TextBox();
            txtAuteur = new TextBox();
            nudAnnee = new NumericUpDown();
            cmbCategorie = new ComboBox();
            cmbType = new ComboBox();
            txtId = new TextBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            numericUpDown1 = new NumericUpDown();
            label1 = new Label();
            label2 = new Label();
            cmbEtat = new ComboBox();
            tableLayoutPanel3 = new TableLayoutPanel();
            label3 = new Label();
            label4 = new Label();
            cmbFormat = new ComboBox();
            numericUpDown2 = new NumericUpDown();
            btnEnregistrer = new Button();
            btnAnnuler = new Button();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAnnee).BeginInit();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(tableLayoutPanel1, "tableLayoutPanel1");
            tableLayoutPanel1.Controls.Add(txtTitre, 0, 1);
            tableLayoutPanel1.Controls.Add(txtAuteur, 0, 2);
            tableLayoutPanel1.Controls.Add(nudAnnee, 0, 3);
            tableLayoutPanel1.Controls.Add(cmbCategorie, 0, 4);
            tableLayoutPanel1.Controls.Add(cmbType, 0, 5);
            tableLayoutPanel1.Controls.Add(txtId, 0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // txtTitre
            // 
            resources.ApplyResources(txtTitre, "txtTitre");
            txtTitre.Name = "txtTitre";
            // 
            // txtAuteur
            // 
            resources.ApplyResources(txtAuteur, "txtAuteur");
            txtAuteur.Name = "txtAuteur";
            // 
            // nudAnnee
            // 
            resources.ApplyResources(nudAnnee, "nudAnnee");
            nudAnnee.Name = "nudAnnee";
            // 
            // cmbCategorie
            // 
            cmbCategorie.FormattingEnabled = true;
            resources.ApplyResources(cmbCategorie, "cmbCategorie");
            cmbCategorie.Name = "cmbCategorie";
            // 
            // cmbType
            // 
            cmbType.FormattingEnabled = true;
            resources.ApplyResources(cmbType, "cmbType");
            cmbType.Name = "cmbType";
            // 
            // txtId
            // 
            resources.ApplyResources(txtId, "txtId");
            txtId.Name = "txtId";
            // 
            // tableLayoutPanel2
            // 
            resources.ApplyResources(tableLayoutPanel2, "tableLayoutPanel2");
            tableLayoutPanel2.Controls.Add(numericUpDown1, 1, 0);
            tableLayoutPanel2.Controls.Add(label1, 0, 0);
            tableLayoutPanel2.Controls.Add(label2, 0, 1);
            tableLayoutPanel2.Controls.Add(cmbEtat, 1, 1);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            // 
            // numericUpDown1
            // 
            resources.ApplyResources(numericUpDown1, "numericUpDown1");
            numericUpDown1.Name = "numericUpDown1";
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.Name = "label2";
            // 
            // cmbEtat
            // 
            resources.ApplyResources(cmbEtat, "cmbEtat");
            cmbEtat.FormattingEnabled = true;
            cmbEtat.Name = "cmbEtat";
            // 
            // tableLayoutPanel3
            // 
            resources.ApplyResources(tableLayoutPanel3, "tableLayoutPanel3");
            tableLayoutPanel3.Controls.Add(label3, 0, 0);
            tableLayoutPanel3.Controls.Add(label4, 0, 1);
            tableLayoutPanel3.Controls.Add(cmbFormat, 1, 0);
            tableLayoutPanel3.Controls.Add(numericUpDown2, 1, 1);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.Name = "label3";
            // 
            // label4
            // 
            resources.ApplyResources(label4, "label4");
            label4.Name = "label4";
            // 
            // cmbFormat
            // 
            resources.ApplyResources(cmbFormat, "cmbFormat");
            cmbFormat.FormattingEnabled = true;
            cmbFormat.Name = "cmbFormat";
            // 
            // numericUpDown2
            // 
            resources.ApplyResources(numericUpDown2, "numericUpDown2");
            numericUpDown2.Name = "numericUpDown2";
            // 
            // btnEnregistrer
            // 
            resources.ApplyResources(btnEnregistrer, "btnEnregistrer");
            btnEnregistrer.Name = "btnEnregistrer";
            btnEnregistrer.UseVisualStyleBackColor = true;
            btnEnregistrer.Click += btnEnregistrer_Click;
            // 
            // btnAnnuler
            // 
            resources.ApplyResources(btnAnnuler, "btnAnnuler");
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            // 
            // FrmLivre
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnAnnuler);
            Controls.Add(btnEnregistrer);
            Controls.Add(tableLayoutPanel3);
            Controls.Add(tableLayoutPanel2);
            Controls.Add(tableLayoutPanel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmLivre";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAnnee).EndInit();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private TextBox txtId;
        private TextBox txtTitre;
        private TextBox txtAuteur;
        private NumericUpDown nudAnnee;
        private ComboBox cmbCategorie;
        private ComboBox cmbType;
        private TableLayoutPanel tableLayoutPanel2;
        private NumericUpDown numericUpDown1;
        private Label label1;
        private Label label2;
        private ComboBox cmbEtat;
        private TableLayoutPanel tableLayoutPanel3;
        private Label label3;
        private Label label4;
        private ComboBox cmbFormat;
        private NumericUpDown numericUpDown2;
        private Button btnEnregistrer;
        private Button btnAnnuler;
    }
}