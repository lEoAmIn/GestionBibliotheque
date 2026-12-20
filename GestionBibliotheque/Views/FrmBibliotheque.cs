using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using GestionBibliotheque.Controllers;
using GestionBibliotheque.Models;

namespace GestionBibliotheque.Views
{
    public partial class FrmBibliotheque : Form
    {
        private readonly BibliothequeController controller = new();
        public FrmBibliotheque()
        {
            InitializeComponent();
            dgvLivres.ReadOnly = true;
            dgvLivres.AllowUserToAddRows = false;
            dgvLivres.MultiSelect = false;

            dgvLivres.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvLivres.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            AfficherLivres(controller.ObtenirTous());
            InitialiserFiltres();
        }

        private void AfficherLivres(List<Livre> livres)
        {
            dgvLivres.DataSource = null;
            dgvLivres.DataSource = livres;
        }
        private void InitialiserFiltres()
        {
            cmbCategorie.Items.Clear();
            cmbCategorie.Items.Add("Toutes");

            foreach (Categorie categorie in Enum.GetValues<Categorie>())
            {
                cmbCategorie.Items.Add(categorie);
            }

            cmbCategorie.SelectedIndex = 0;
            cmbCategorie.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbType.Items.Clear();
            cmbType.Items.Add("Tous");

            foreach (TypeLivre type in Enum.GetValues<TypeLivre>())
            {
                cmbType.Items.Add(type);
            }

            cmbType.SelectedIndex = 0;
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            string titre = txtTitre.Text;

            Categorie? categorie =
                cmbCategorie.SelectedItem is Categorie c ? c : null;

            TypeLivre? type =
                cmbType.SelectedItem is TypeLivre t ? t : null;

            List<Livre> resultat =
                controller.Rechercher(titre, categorie, type);

            AfficherLivres(resultat);
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            txtTitre.Clear();

            cmbCategorie.SelectedIndex = 0;
            cmbType.SelectedIndex = 0;

            AfficherLivres(controller.ObtenirTous());
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Close();

        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgvLivres.CurrentRow?.DataBoundItem is Livre livre)
            {
                DialogResult confirmation = MessageBox.Show(
                    "Voulez-vous supprimer ce livre ?",
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmation == DialogResult.Yes)
                {
                    controller.Supprimer(livre.Id);

                    AfficherLivres(controller.ObtenirTous());
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un livre.");
            }
        }

        private void btnAjouter_Click(object? sender, EventArgs e)
        {
            using FrmLivre frm = new FrmLivre();

            if (frm.ShowDialog() == DialogResult.OK &&
                frm.LivreSaisi != null)
            {
                string erreur = controller.Ajouter(frm.LivreSaisi);

                if (erreur != "")
                {
                    MessageBox.Show(erreur);
                    return;
                }

                AfficherLivres(controller.ObtenirTous());
            }
        }

        private void btnModifier_Click(object? sender, EventArgs e)
        {
            if (dgvLivres.CurrentRow?.DataBoundItem is not Livre livre)
            {
                MessageBox.Show("Veuillez sélectionner un livre.");
                return;
            }

            using FrmLivre formulaire = new FrmLivre(livre);

            if (formulaire.ShowDialog() == DialogResult.OK &&
                formulaire.LivreSaisi != null)
            {
                string erreur = controller.Modifier(formulaire.LivreSaisi);

                if (erreur != "")
                {
                    MessageBox.Show(erreur);
                    return;
                }

                AfficherLivres(controller.ObtenirTous());
            }
        }
    }


}
