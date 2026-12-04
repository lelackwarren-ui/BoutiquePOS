using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static CaisseEnregistreuse.Login;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace CaisseEnregistreuse
{
    public partial class Dashbord : Form
    {

        PrintDocument printDocument = new PrintDocument();
        PrintPreviewDialog preview = new PrintPreviewDialog();
        Bitmap chartImage;
        public Dashbord()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }


        #region Initialisation


        
        private void Dashbord_Load(object sender, EventArgs e)
        {
            // TODO: cette ligne de code charge les données dans la table 'boutiquePOSDataSet1.Achat'. Vous pouvez la déplacer ou la supprimer selon les besoins.
            this.achatTableAdapter.Fill(this.boutiquePOSDataSet1.Achat);
            // TODO: cette ligne de code charge les données dans la table 'boutiquePOSDataSet.Vente'. Vous pouvez la déplacer ou la supprimer selon les besoins.
            this.venteTableAdapter.Fill(this.boutiquePOSDataSet.Vente);
            ChargerVentes();
            ChargerRecettes();
            ChargerClients();
            ChargerStock();
            ChargerGraphique();

            using (SqlConnection cn = new SqlConnection(Connectionstring))
            {
                cn.Open();

                string sql = @"SELECT Nom
                       FROM Utilisateur
                       WHERE IdUtilisateur = @Id";

                SqlCommand cmd = new SqlCommand(sql, cn);

                cmd.Parameters.AddWithValue("@Id", Login.IdProfilConnecte);

                object resultat = cmd.ExecuteScalar();

                if (resultat != null)
                {
                    lbltitle.Text = resultat.ToString();
                }
            }


            if (Login.Session.Role == "User")
            {
                btnrapport.Enabled = false;
                btnAchat.Enabled = false;
                btnUser.Enabled = false;
                btnparametre.Enabled = false;
                btnfournisseur.Enabled = false;
            }

        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font titre = new Font("Arial", 18, FontStyle.Bold);
            Font texte = new Font("Arial", 12);

            int x = 50;
            int y = 40;

            // Titre
            e.Graphics.DrawString("RAPPORT BOUTIQUEPOS",
                titre, Brushes.Black, x + 180, y);

            y += 60;

            // Statistiques
            e.Graphics.DrawString("Nombre de ventes : " + lblVente.Text,
                texte, Brushes.Black, x, y);

            y += 30;

            e.Graphics.DrawString("Recettes : " + lblRecette.Text,
                texte, Brushes.Black, x, y);

            y += 30;

            e.Graphics.DrawString("Stock : " + lblStock.Text,
                texte, Brushes.Black, x, y);

            y += 30;

            e.Graphics.DrawString("Clients : " + lblClient.Text,
                texte, Brushes.Black, x, y);

            y += 50;

            // Dessiner une ligne
            e.Graphics.DrawLine(Pens.Black, x, y, 750, y);

            y += 20;

            // Titre du graphique
            e.Graphics.DrawString("Diagramme",
                titre, Brushes.Black, x, y);

            y += 50;

            // Graphique
            e.Graphics.DrawImage(chartImage, x, y, 650, 350);

            y += 380;

            e.Graphics.DrawString("Imprimé le : " + DateTime.Now,
                texte, Brushes.Black, x, y);
        }


        public string Connectionstring = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\Info\DotnetWindowsapp\Caisse Enregistreuse\CaisseEnregistreuse\BoutiquePOS.mdf"";Integrated Security=True";

        private void ChargerGraphique()
        {
            chartVentes.Series.Clear();

            Series serie = new Series("Ventes");
            serie.ChartType = SeriesChartType.Column;
            serie.IsValueShownAsLabel = true;

            chartVentes.Series.Add(serie);

            using (SqlConnection cn = new SqlConnection(Connectionstring))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand(
                    @"SELECT CONVERT(date, Date) AS Jour,
                     COUNT(*) AS NombreVentes
              FROM Vente
              GROUP BY CONVERT(date, Date)
              ORDER BY Jour", cn);

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    chartVentes.Series["Ventes"].Points.AddXY(
                        Convert.ToDateTime(dr["Jour"]).ToString("dd/MM"),
                        dr["NombreVentes"]);
                }
            }
        }

        private void ChargerVentes()
        {

            using (SqlConnection con = new SqlConnection(Connectionstring))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Vente", con);

                lblVente.Text = cmd.ExecuteScalar().ToString();
            }
        }

        private void ChargerRecettes()
        {
            string Connectionstring = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\Info\DotnetWindowsapp\Caisse Enregistreuse\CaisseEnregistreuse\BoutiquePOS.mdf"";Integrated Security=True";
            using (SqlConnection con = new SqlConnection(Connectionstring))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT ISNULL(SUM(Total),0) FROM Vente", con);

                decimal recette = Convert.ToDecimal(cmd.ExecuteScalar());

                lblRecette.Text = "Ar " + recette.ToString("N2");
            }
        }

        private void ChargerClients()
        {


            using (SqlConnection cn = new SqlConnection(Connectionstring))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Client", cn);

                lblClient.Text = cmd.ExecuteScalar().ToString();
            }
        }

        private void ChargerStock()
        {
            using (SqlConnection cn = new SqlConnection(Connectionstring))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT ISNULL(SUM(Quantite),0) FROM Produits", cn);

                lblStock.Text = cmd.ExecuteScalar().ToString();
            }
        }
        #endregion

        #region Button Events
        private void btnDiag_Click(object sender, EventArgs e)
        {

            if (rbVente.Checked)
            {
                chartVentes.Series.Clear();

                chartVentes.Titles.Clear();
                chartVentes.Titles.Add("Ventes par jour");

                Series serie = new Series("Ventes");
                serie.ChartType = SeriesChartType.Column;
                serie.IsValueShownAsLabel = true;

                chartVentes.Series.Add(serie);

                using (SqlConnection cn = new SqlConnection(Connectionstring))
                {
                    cn.Open();

                    SqlCommand cmd = new SqlCommand(@"
        SELECT
        CAST(Date AS DATE) AS Jour,
        SUM(Total) AS Total
        FROM Vente
        GROUP BY CAST(Date AS DATE)
        ORDER BY Jour", cn);

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        chartVentes.Series["Ventes"].Points.AddXY(
                            Convert.ToDateTime(dr["Jour"]).ToString("dd/MM"),
                            Convert.ToDecimal(dr["Total"])
                        );
                    }
                }
            }
            else if (rbAchat.Checked)
            {
                chartVentes.Series.Clear();

                chartVentes.Titles.Clear();
                chartVentes.Titles.Add("Achats par jour");

                Series serie = new Series("Achats");
                serie.ChartType = SeriesChartType.Column;
                serie.IsValueShownAsLabel = true;

                chartVentes.Series.Add(serie);

                using (SqlConnection cn = new SqlConnection(Connectionstring))
                {
                    cn.Open();

                    SqlCommand cmd = new SqlCommand(@"
        SELECT
        CAST(Date AS DATE) AS Jour,
        SUM(Total) AS Total
        FROM Achat
        GROUP BY CAST(Date AS DATE)
        ORDER BY Jour", cn);

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        chartVentes.Series["Achats"].Points.AddXY(
                            Convert.ToDateTime(dr["Jour"]).ToString("dd/MM"),
                            Convert.ToDecimal(dr["Total"])
                        );
                    }
                }
            }

        }

        private void btnCSV_Click(object sender, EventArgs e)
        {
            ExportCSV(chartVentes);
        }

        private void ExportCSV(Chart chart)
        {
            SaveFileDialog save = new SaveFileDialog();

            save.Filter = "CSV (*.csv)|*.csv";

            if (save.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(save.FileName))
                {
                    sw.WriteLine("Date;Valeur");

                    foreach (DataPoint p in chart.Series[0].Points)
                    {
                        sw.WriteLine(p.AxisLabel + ";" + p.YValues[0]);
                    }
                }

                MessageBox.Show("Export CSV terminé.");
            }
        }



        #endregion

        #region Menu Events

        private void btndash_Click(object sender, EventArgs e)
        {
            Dashbord dashbord = new Dashbord();
            dashbord.Show();
            this.Hide();
        }

        private void btnvente_Click(object sender, EventArgs e)
        {
            Vente vente = new Vente();
            vente.Show();
            this.Hide();
        }

        private void btnproduit_Click(object sender, EventArgs e)
        {
            Produits produits = new Produits();
            produits.Show();
            this.Hide();
        }

        private void btnstock_Click(object sender, EventArgs e)
        {
            Stock stock = new Stock();
            stock.Show();
            this.Hide();
        }

        private void btnclient_Click(object sender, EventArgs e)
        {
            Client client = new Client();
            client.Show();
            this.Hide();
        }

        private void btnAchat_Click(object sender, EventArgs e)
        {
            if (Login.Session.Role != "Admin")
            {
                MessageBox.Show(
                    "Vous n'avez pas l'autorisation d'accéder aux rapports.",
                    "Accès refusé",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }
            else
            {
                Achats achats = new Achats();
                achats.Show();
                this.Hide();
            }
        }

        private void btnfournisseur_Click(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(Connectionstring))
            {
                string query = "select role"

                if (Login.Session.Role != "Admin")
                {
                    MessageBox.Show(
                        "Vous n'avez pas l'autorisation d'accéder aux rapports.",
                        "Accès refusé",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }
                else
                {
                    Fourniseurs fournisseur = new Fourniseurs();
                    fournisseur.Show();
                    this.Hide();
                }
            }
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            if (Login.Session.Role != "Admin")
            {
                MessageBox.Show(
                    "Vous n'avez pas l'autorisation d'accéder aux rapports.",
                    "Accès refusé",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            Utilisateur utilisateur = new Utilisateur();
            utilisateur.Show();
            this.Hide();
        }

        private void btnrapport_Click(object sender, EventArgs e)
        {
            if (Login.Session.Role != "Admin")
            {
                MessageBox.Show(
                    "Vous n'avez pas l'autorisation d'accéder aux rapports.",
                    "Accès refusé",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            Rapport rapport = new Rapport();
            rapport.Show();
            this.Hide();
        }

        private void btnparametre_Click(object sender, EventArgs e)
        {
            if (Login.Session.Role != "Admin")
            {
                MessageBox.Show(
                    "Vous n'avez pas l'autorisation d'accéder aux rapports.",
                    "Accès refusé",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            Parametre parametre = new Parametre();
            parametre.Show();
            this.Hide();
        }

        private void btndec_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Voulez-vous vraiment vous déconnecter ?", "Déconnexion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Login login = new Login();
                login.Show();
                this.Hide();
            }
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            chartImage = new Bitmap(chartVentes.Width, chartVentes.Height);
            chartVentes.DrawToBitmap(chartImage,
                new Rectangle(0, 0, chartVentes.Width, chartVentes.Height));

            printDocument.PrintPage += PrintDocument_PrintPage;

            preview.Document = printDocument;
            preview.ShowDialog();
        }


        #endregion

        
    }

}