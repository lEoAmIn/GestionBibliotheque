using System;
using System.Windows.Forms;
using GestionBibliotheque.Models;
namespace GestionBibliotheque.Views
{
    public partial class FrmLivre : Form
    {
        private readonly Livre? livreOriginal;

        public Livre? LivreSaisi { get; private set; }

        // Mode ajout
        public FrmLivre() : this(null)
        {
        }

        // Mode modification
        public FrmLivre(Livre? livre)
        {
            InitializeComponent();

            livreOriginal = livre;

            InitialiserChamps();

            if (livreOriginal != null)
                ChargerLivre();

            cmbType.SelectedIndexChanged += cmbType_SelectedIndexChanged;
            btnEnregistrer.Click += btnEnregistrer_Click;
            btnAnnuler.Click += btnAnnuler_Click;

            AfficherPanels();
        }

        // Initialisation des composants
        private void InitialiserChamps()
        {
            cmbCategorie.DataSource = Enum.GetValues<Categorie>();
            cmbType.DataSource = Enum.GetValues<TypeLivre>();
            cmbEtat.DataSource = Enum.GetValues<EtatLivre>();

            cmbFormat.Items.Clear();
            cmbFormat.Items.AddRange(new object[] { "PDF", "EPUB" });
            cmbFormat.SelectedIndex = 0;

            cmbCategorie.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEtat.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormat.DropDownStyle = ComboBoxStyle.DropDownList;

            txtId.ReadOnly = true;
            txtId.Text = "Automatique";

            // Année
            nudAnnee.Maximum = DateTime.Now.Year;
            nudAnnee.Minimum = 1450;
            nudAnnee.Value = DateTime.Now.Year;

            // Nombre de pages
            numericUpDown1.Maximum = 100000;
            numericUpDown1.Minimum = 1;
            numericUpDown1.Value = 1;

            // Taille du fichier en Mo
            numericUpDown2.Maximum = 1000000;
            numericUpDown2.DecimalPlaces = 2;
            numericUpDown2.Minimum = 0.01m;
            numericUpDown2.Value = 1;

            btnEnregistrer.DialogResult = DialogResult.None;
        }

        // Changement du type de livre
        private void cmbType_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            AfficherPanels();
        }

        // Affichage conditionnel des TableLayoutPanel
        private void AfficherPanels()
        {
            bool estPapier =
                cmbType.SelectedItem is TypeLivre type &&
                type == TypeLivre.Papier;

            tableLayoutPanel2.Visible = estPapier;
            tableLayoutPanel3.Visible = !estPapier;
        }

        // Charger les informations en mode modification
        private void ChargerLivre()
        {
            if (livreOriginal == null)
                return;

            txtId.Text = livreOriginal.Id.ToString();
            txtTitre.Text = livreOriginal.Titre;
            txtAuteur.Text = livreOriginal.Auteur;

            nudAnnee.Value = livreOriginal.Annee;

            cmbCategorie.SelectedItem = livreOriginal.Categorie;
            cmbType.SelectedItem = livreOriginal.Type;

            // Interdire le changement du type
            cmbType.Enabled = false;

            if (livreOriginal is LivrePapier papier)
            {
                numericUpDown1.Value = papier.NombrePages;
                cmbEtat.SelectedItem = papier.Etat;
            }
            else if (livreOriginal is LivreNumerique numerique)
            {
                cmbFormat.SelectedItem = numerique.Format;
                numericUpDown2.Value = numerique.TailleMo;
            }
        }

        // Bouton Enregistrer
        private void btnEnregistrer_Click(object? sender, EventArgs e)
        {
            string titre = txtTitre.Text.Trim();
            string auteur = txtAuteur.Text.Trim();
            int annee = (int)nudAnnee.Value;

            if (cmbCategorie.SelectedItem is not Categorie categorie ||
                cmbType.SelectedItem is not TypeLivre type)
            {
                MessageBox.Show(
                    "Veuillez sélectionner une catégorie et un type.");

                return;
            }

            // Livre papier
            if (type == TypeLivre.Papier)
            {
                int pages = (int)numericUpDown1.Value;

                if (cmbEtat.SelectedItem is not EtatLivre etat)
                {
                    MessageBox.Show("Veuillez sélectionner un état.");
                    return;
                }

                if (livreOriginal == null)
                {
                    LivreSaisi = new LivrePapier(
                        titre,
                        auteur,
                        annee,
                        categorie,
                        pages,
                        etat);
                }
                else
                {
                    LivreSaisi = new LivrePapier(
                        livreOriginal.Id,
                        titre,
                        auteur,
                        annee,
                        categorie,
                        pages,
                        etat);
                }
            }

            // Livre numérique
            else
            {
                string format = cmbFormat.Text;
                decimal taille = numericUpDown2.Value;

                if (livreOriginal == null)
                {
                    LivreSaisi = new LivreNumerique(
                        titre,
                        auteur,
                        annee,
                        categorie,
                        format,
                        taille);
                }
                else
                {
                    LivreSaisi = new LivreNumerique(
                        livreOriginal.Id,
                        titre,
                        auteur,
                        annee,
                        categorie,
                        format,
                        taille);
                }
            }

            // Validation
            string erreur = LivreSaisi.Verifier();

            if (erreur != "")
            {
                MessageBox.Show(
                    erreur,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        // Bouton Annuler
        private void btnAnnuler_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        
    }
}
