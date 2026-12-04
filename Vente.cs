using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CaisseEnregistreuse
{
    public partial class Vente : Form
    {
        public Vente()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private void Vente_Load(object sender, EventArgs e)
        {
            ChargerProduits();
        }

        public class Produit
        {
            private int _id;
            private string _nom;
            private decimal _prix;
            private byte[] _image;
            private int _stock;

            // Aliases pour Id
            public int Id { get => _id; set => _id = value; }
            public int IdProduit { get => _id; set => _id = value; }

            // Aliases pour Nom
            public string Nom { get => _nom; set => _nom = value; }
            public string NomProduit { get => _nom; set => _nom = value; }

            // Aliases pour Prix
            public decimal Prix { get => _prix; set => _prix = value; }
            // Certains endroits utilisent "PrixVente"
            public decimal PrixVente { get => _prix; set => _prix = value; }

            // Aliases pour Image
            public byte[] Image { get => _image; set => _image = value; }
            public byte[] ImageProduit { get => _image; set => _image = value; }

            // Stock (ajouté car utilisé dans ChargerProduits)
            public int Stock { get => _stock; set => _stock = value; }
        }
        public string Connectionstring = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\Info\DotnetWindowsapp\Caisse Enregistreuse\CaisseEnregistreuse\BoutiquePOS.mdf"";Integrated Security=True";

        private void ChargerUtilisateur()
        {
            using (SqlConnection cn = new SqlConnection(Connectionstring))
            {
                cn.Open();

                string sql = "SELECT * FROM Utilisateur where ";

                SqlCommand cmd = new SqlCommand(sql, cn);

                SqlDataReader dr = cmd.ExecuteReader();
            }

        }

        private void ChargerProduits()
        {
            

            using (SqlConnection cn = new SqlConnection(Connectionstring))
            {
                cn.Open();

                string sql = "SELECT * FROM Produits ORDER BY Nom";

                SqlCommand cmd = new SqlCommand(sql, cn);

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Produit p = new Produit();

                    p.IdProduit = Convert.ToInt32(dr["IdProduit"]);
                    p.NomProduit = dr["NomProduit"].ToString();
                    p.Prix = Convert.ToDecimal(dr["PrixVente"]);
                    p.Stock = Convert.ToInt32(dr["Stock"]);

                    if (dr["ImageProduit"] != DBNull.Value)
                        p.ImageProduit = (byte[])dr["ImageProduit"];

                    CreerCarteProduit(p);
                }
            }
        }
        private void Produit_Click(object sender, EventArgs e)
        {
            Control c = (Control)sender;

            Panel panel;

            if (c is Panel)
                panel = (Panel)c;
            else
                panel = (Panel)c.Parent;

            Produit produit = (Produit)panel.Tag;

            AjouterAuPanier(produit);
        }

        private void CreerCarteProduit(Produit p)
        {
            Panel panel = new Panel();

            panel.Width = 150;
            panel.Height = 190;
            panel.BorderStyle = BorderStyle.FixedSingle;

            PictureBox image = new PictureBox();

            image.Width = 120;
            image.Height = 90;
            image.Left = 15;
            image.Top = 10;
            image.SizeMode = PictureBoxSizeMode.Zoom;

            if (p.ImageProduit != null)
            {
                using (MemoryStream ms = new MemoryStream(p.ImageProduit))
                {
                    image.Image = Image.FromStream(ms);
                }
            }

            Label lblNom = new Label();

            lblNom.Text = p.NomProduit;
            lblNom.Top = 110;
            lblNom.Width = 150;
            lblNom.TextAlign = ContentAlignment.MiddleCenter;

            Label lblPrix = new Label();

            lblPrix.Text = p.Prix.ToString("0.00") + " Rs";
            lblPrix.Top = 135;
            lblPrix.Width = 150;
            lblPrix.TextAlign = ContentAlignment.MiddleCenter;

            panel.Tag = p;

            panel.Click += Produit_Click;
            image.Click += Produit_Click;
            lblNom.Click += Produit_Click;
            lblPrix.Click += Produit_Click;

            panel.Controls.Add(image);
            panel.Controls.Add(lblNom);
            panel.Controls.Add(lblPrix);

            flowProduits.Controls.Add(panel);
        }

        #region Menu Buttons Click
        private void btnvente_Click(object sender, EventArgs e)
        {
            Vente vente = new Vente();
            vente.Show();
            this.Hide();
        }

        private void btndash_Click(object sender, EventArgs e)
        {

        }

        private void btndec_Click(object sender, EventArgs e)
        {

        }

        private void btnparametre_Click(object sender, EventArgs e)
        {

        }

        private void btnrapport_Click(object sender, EventArgs e)
        {

        }

        private void btnfournisseur_Click(object sender, EventArgs e)
        {

        }


        private void btnclient_Click(object sender, EventArgs e)
        {

        }

        private void btnstock_Click(object sender, EventArgs e)
        {

        }

        private void btnproduit_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        #endregion
        #region Produits Click
        private void AjouterCarteProduit(Produit produit)
        {
            Panel carte = new Panel();

            carte.Width = 140;
            carte.Height = 180;
            carte.BorderStyle = BorderStyle.FixedSingle;

            PictureBox image = new PictureBox();

            image.Width = 100;
            image.Height = 90;
            image.Top = 10;
            image.Left = 20;
            image.SizeMode = PictureBoxSizeMode.Zoom;

            if (produit.Image != null)
            {
                using (MemoryStream ms =
                    new MemoryStream(produit.Image))
                {
                    image.Image = Image.FromStream(ms);
                }
            }

            Label nom = new Label();

            nom.Text = produit.Nom;
            nom.AutoSize = false;
            nom.Width = 120;
            nom.Top = 110;
            nom.TextAlign = ContentAlignment.MiddleCenter;

            Label prix = new Label();

            prix.Text = produit.Prix.ToString("0.00") + " Rs";
            prix.Width = 120;
            prix.Top = 135;
            prix.TextAlign = ContentAlignment.MiddleCenter;

            carte.Tag = produit;

            carte.Click += Carte_Click;
            image.Click += Carte_Click;
            nom.Click += Carte_Click;
            prix.Click += Carte_Click;

            carte.Controls.Add(image);
            carte.Controls.Add(nom);
            carte.Controls.Add(prix);

            flowProduits.Controls.Add(carte);
        }

        private void Carte_Click(object sender, EventArgs e)
        {
            Control c = (Control)sender;

            Panel carte;

            if (c is Panel)
                carte = (Panel)c;
            else
                carte = (Panel)c.Parent;

            Produit produit = (Produit)carte.Tag;

            AjouterAuPanier(produit);
        }


        private void AjouterAuPanier(Produit produit)
        {
            // Vérifie si le produit existe déjà dans le panier
            foreach (DataGridViewRow row in dgvPanier.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["Produit"].Value.ToString() == produit.Nom)
                {
                    int qte = Convert.ToInt32(row.Cells["Quantite"].Value);

                    qte++;

                    row.Cells["Quantite"].Value = qte;

                    row.Cells["Total"].Value = qte * produit.Prix;

                    CalculerTotal();

                    return;
                }
            }

            // Sinon, ajoute une nouvelle ligne
            dgvPanier.Rows.Add(
                produit.Nom,
                produit.Prix,
                1,
                produit.Prix
            );

            CalculerTotal();
        }

        private void CalculerTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvPanier.Rows)
            {
                total += Convert.ToDecimal(
                    row.Cells["Total"].Value);
            }

            lblTotal.Text = total.ToString("0.00") + " Rs";
        }



        #endregion
    }
}