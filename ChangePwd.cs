using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static CaisseEnregistreuse.Login;

namespace CaisseEnregistreuse
{
    public partial class ChangePwd : Form
    {
        public ChangePwd()
        {
            InitializeComponent();
        }

        public static string IdProfilConnecte;
        public static string LoginConnecte;
        public string Connectionstring = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\Info\DotnetWindowsapp\Caisse Enregistreuse\CaisseEnregistreuse\BoutiquePOS.mdf"";Integrated Security=True";


        private void ChangePwd_Load(object sender, EventArgs e)
        {
            // TODO: cette ligne de code charge les données dans la table 'boutiquePOSDataSet2.Utilisateur'. Vous pouvez la déplacer ou la supprimer selon les besoins.
            this.utilisateurTableAdapter.Fill(this.boutiquePOSDataSet2.Utilisateur);
            ChargerUtilisateur();
            ChargerGrille();
        }

        private void ChargerUtilisateur()
        {
            using (SqlConnection cn = new SqlConnection(Connectionstring))
            {
                cn.Open();

                string sql = @"SELECT IdUtilisateur,
                              Nom,
                              Login,
                              Password,
                              Role
                       FROM Utilisateur
                       WHERE IdUtilisateur=@Id";

                SqlCommand cmd = new SqlCommand(sql, cn);

                cmd.Parameters.AddWithValue("@Id", Login.IdProfilConnecte);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtNom.Text = dr["Nom"].ToString();
                    txtLogin.Text = dr["Login"].ToString();
                    txtPwd.Text = dr["Password"].ToString();
                    txtRole.Text = dr["Role"].ToString();
                }
            }
        }

            private void ChargerGrille()
        {
            using (SqlConnection cn = new SqlConnection(Connectionstring))
            {
                cn.Open();

                string sql = @"SELECT IdUtilisateur,
                              Nom,
                              Login,
                              Password,
                              Role
                       FROM Utilisateur
                       WHERE IdUtilisateur=@Id";

                SqlDataAdapter da = new SqlDataAdapter(sql, cn);

                da.SelectCommand.Parameters.AddWithValue("@Id", Login.IdProfilConnecte);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }

        private void btnModifierPassword_Click(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(Connectionstring))
            {
                cn.Open();

                string sql = @"UPDATE Utilisateur
                       SET Password = @Password
                       WHERE IdUtilisateur = @Id";

                SqlCommand cmd = new SqlCommand(sql, cn);

                cmd.Parameters.AddWithValue("@Password", txtPwd.Text);
                cmd.Parameters.AddWithValue("@Id", Login.IdProfilConnecte);

                int ligne = cmd.ExecuteNonQuery();

                if (ligne > 0)
                {
                    MessageBox.Show("Mot de passe modifié avec succès.",
                                    "Information",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                    ChargerUtilisateur();
                    ChargerGrille();
                }
            }
        }

        private void btnModifierLogin_Click(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(Connectionstring))
            {
                cn.Open();

                string sql = @"UPDATE Utilisateur
                       SET Login = @LoginConnecte
                       WHERE IdUtilisateur = @Id";

                SqlCommand cmd = new SqlCommand(sql, cn);

                cmd.Parameters.AddWithValue("@LoginConnecte", txtLogin.Text);
                cmd.Parameters.AddWithValue("@Id", Login.IdProfilConnecte);

                int ligne = cmd.ExecuteNonQuery();

                if (ligne > 0)
                {
                    MessageBox.Show("Login modifié avec succès.");

                    LoginConnecte = txtLogin.Text;

                    ChargerUtilisateur();
                    ChargerGrille();
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Êtes-vous sûr de vouloir vous déconnecter ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question); 
            Login login = new Login();  
            login.Show();
            this.Hide();
        }
    }
}

