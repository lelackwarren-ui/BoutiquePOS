using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Media;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CaisseEnregistreuse
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private bool isvalid()
        {
            if (txtid.Text.TrimStart() == string.Empty)
            {
                SystemSounds.Hand.Play();
                MessageBox.Show("Entrez un nom d'utilisateur valide", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            else if (txtpwd.Text.TrimStart() == string.Empty)
            {
                SystemSounds.Hand.Play();
                MessageBox.Show("Entrez un mot de passe valide", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;

            }
            return true;
        }


       

        public static string IdProfilConnecte;
        public static string LoginConnecte;
        public string Connectionstring = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\Info\DotnetWindowsapp\Caisse Enregistreuse\CaisseEnregistreuse\BoutiquePOS.mdf"";Integrated Security=True";
        public static class Session
        {
            public static string Role { get; set; }
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            if (isvalid())
            {
               
                using (SqlConnection conn = new SqlConnection(Connectionstring))
                {
                    string query = "SELECT * FROM Utilisateur WHERE Login = '" + txtid.Text.Trim() + "'AND Password = '" + txtpwd.Text.Trim() + "'";
                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    DataTable dta = new DataTable();
                    sda.Fill(dta);
                    if (dta.Rows.Count == 1)
                    {
                        Login.IdProfilConnecte =Convert.ToString(dta.Rows[0]["IdUtilisateur"]);
                        Login.LoginConnecte = Convert.ToString(dta.Rows[0]["Login"]);
                        Login.Session.Role = Convert.ToString(dta.Rows[0]["Role"]);

                        SystemSounds.Beep.Play();

                        Dashbord dashbord = new Dashbord();
                        this.Hide();
                        dashbord.Show();

                        MessageBox.Show("Bienvenue " + Login.LoginConnecte + ", voici votre IdUtilsateur " + Login.IdProfilConnecte + "!" + "Votre rôle est : " + Login.Session.Role, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        SystemSounds.Hand.Play();
                        MessageBox.Show("Invalide Identifiant or Mot de passe", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            txtid.Clear();
            txtpwd.Clear();
            txtid.Focus();  
        }

       

        private void btnchange_Click(object sender, EventArgs e)
        {
            if (isvalid())
            {

               
                using (SqlConnection conn = new SqlConnection(Connectionstring))
                {
                    string query = "SELECT * FROM Utilisateur WHERE Login = '" + txtid.Text.Trim() + "'AND Password = '" + txtpwd.Text.Trim() + "'";
                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    DataTable dta = new DataTable();
                    sda.Fill(dta);
                    if (dta.Rows.Count == 1)
                    {
                        
                        Login.IdProfilConnecte =
                       Convert.ToString(dta.Rows[0]["IdUtilisateur"]);
                        Login.LoginConnecte = Convert.ToString(dta.Rows[0]["Login"]);

                        SystemSounds.Beep.Play();

                        ChangePwd changePwd = new ChangePwd();
                        this.Hide();
                        changePwd.Show();
                        MessageBox.Show("Bienvenue" + Login.LoginConnecte + ", voici votre IdUtilsateur " + Login.IdProfilConnecte + "!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        SystemSounds.Hand.Play();
                        MessageBox.Show("Invalide Identifiant or Mot de passe", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
