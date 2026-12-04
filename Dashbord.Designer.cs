namespace CaisseEnregistreuse
{
    partial class Dashbord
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashbord));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbluser = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btndec = new System.Windows.Forms.Button();
            this.btnparametre = new System.Windows.Forms.Button();
            this.btnrapport = new System.Windows.Forms.Button();
            this.btnfournisseur = new System.Windows.Forms.Button();
            this.vScrollBar1 = new System.Windows.Forms.VScrollBar();
            this.btnclient = new System.Windows.Forms.Button();
            this.btnstock = new System.Windows.Forms.Button();
            this.btnproduit = new System.Windows.Forms.Button();
            this.btnvente = new System.Windows.Forms.Button();
            this.btndash = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.rbVente = new System.Windows.Forms.RadioButton();
            this.rbAchat = new System.Windows.Forms.RadioButton();
            this.btnprint = new System.Windows.Forms.Button();
            this.btnCSV = new System.Windows.Forms.Button();
            this.btnDiag = new System.Windows.Forms.Button();
            this.btnDonnee = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.panel8 = new System.Windows.Forms.Panel();
            this.lblVente = new System.Windows.Forms.Label();
            this.panel7 = new System.Windows.Forms.Panel();
            this.lblClient = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.lblStock = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.lblRecette = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.chartVentes = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.achatBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.boutiquePOSDataSet1 = new CaisseEnregistreuse.BoutiquePOSDataSet1();
            this.venteBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.boutiquePOSDataSet = new CaisseEnregistreuse.BoutiquePOSDataSet();
            this.venteTableAdapter = new CaisseEnregistreuse.BoutiquePOSDataSetTableAdapters.VenteTableAdapter();
            this.achatTableAdapter = new CaisseEnregistreuse.BoutiquePOSDataSet1TableAdapters.AchatTableAdapter();
            this.btnUser = new System.Windows.Forms.Button();
            this.btnAchat = new System.Windows.Forms.Button();
            this.lbltitle = new System.Windows.Forms.Label();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel8.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartVentes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.achatBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.boutiquePOSDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.venteBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.boutiquePOSDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Blue;
            this.panel1.Controls.Add(this.lbltitle);
            this.panel1.Controls.Add(this.lbluser);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.panel2);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // lbluser
            // 
            resources.ApplyResources(this.lbluser, "lbluser");
            this.lbluser.Name = "lbluser";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Name = "label1";
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Name = "panel2";
            // 
            // dateTimePicker1
            // 
            resources.ApplyResources(this.dateTimePicker1, "dateTimePicker1");
            this.dateTimePicker1.Name = "dateTimePicker1";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Navy;
            this.panel3.Controls.Add(this.btnAchat);
            this.panel3.Controls.Add(this.btnUser);
            this.panel3.Controls.Add(this.btndec);
            this.panel3.Controls.Add(this.btnparametre);
            this.panel3.Controls.Add(this.btnrapport);
            this.panel3.Controls.Add(this.btnfournisseur);
            this.panel3.Controls.Add(this.vScrollBar1);
            this.panel3.Controls.Add(this.btnclient);
            this.panel3.Controls.Add(this.btnstock);
            this.panel3.Controls.Add(this.btnproduit);
            this.panel3.Controls.Add(this.btnvente);
            this.panel3.Controls.Add(this.btndash);
            this.panel3.Controls.Add(this.label2);
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.Name = "panel3";
            // 
            // btndec
            // 
            resources.ApplyResources(this.btndec, "btndec");
            this.btndec.Name = "btndec";
            this.btndec.UseVisualStyleBackColor = true;
            this.btndec.Click += new System.EventHandler(this.btndec_Click);
            // 
            // btnparametre
            // 
            resources.ApplyResources(this.btnparametre, "btnparametre");
            this.btnparametre.Name = "btnparametre";
            this.btnparametre.UseVisualStyleBackColor = true;
            this.btnparametre.Click += new System.EventHandler(this.btnparametre_Click);
            // 
            // btnrapport
            // 
            resources.ApplyResources(this.btnrapport, "btnrapport");
            this.btnrapport.Name = "btnrapport";
            this.btnrapport.UseVisualStyleBackColor = true;
            this.btnrapport.Click += new System.EventHandler(this.btnrapport_Click);
            // 
            // btnfournisseur
            // 
            resources.ApplyResources(this.btnfournisseur, "btnfournisseur");
            this.btnfournisseur.Name = "btnfournisseur";
            this.btnfournisseur.UseVisualStyleBackColor = true;
            this.btnfournisseur.Click += new System.EventHandler(this.btnfournisseur_Click);
            // 
            // vScrollBar1
            // 
            resources.ApplyResources(this.vScrollBar1, "vScrollBar1");
            this.vScrollBar1.Name = "vScrollBar1";
            // 
            // btnclient
            // 
            resources.ApplyResources(this.btnclient, "btnclient");
            this.btnclient.Name = "btnclient";
            this.btnclient.UseVisualStyleBackColor = true;
            this.btnclient.Click += new System.EventHandler(this.btnclient_Click);
            // 
            // btnstock
            // 
            resources.ApplyResources(this.btnstock, "btnstock");
            this.btnstock.Name = "btnstock";
            this.btnstock.UseVisualStyleBackColor = true;
            this.btnstock.Click += new System.EventHandler(this.btnstock_Click);
            // 
            // btnproduit
            // 
            resources.ApplyResources(this.btnproduit, "btnproduit");
            this.btnproduit.Name = "btnproduit";
            this.btnproduit.UseVisualStyleBackColor = true;
            this.btnproduit.Click += new System.EventHandler(this.btnproduit_Click);
            // 
            // btnvente
            // 
            resources.ApplyResources(this.btnvente, "btnvente");
            this.btnvente.Name = "btnvente";
            this.btnvente.UseVisualStyleBackColor = true;
            this.btnvente.Click += new System.EventHandler(this.btnvente_Click);
            // 
            // btndash
            // 
            resources.ApplyResources(this.btndash, "btndash");
            this.btndash.Name = "btndash";
            this.btndash.UseVisualStyleBackColor = true;
            this.btndash.Click += new System.EventHandler(this.btndash_Click);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.BackColor = System.Drawing.Color.AliceBlue;
            this.label2.Name = "label2";
            // 
            // panel4
            // 
            resources.ApplyResources(this.panel4, "panel4");
            this.panel4.Controls.Add(this.rbVente);
            this.panel4.Controls.Add(this.rbAchat);
            this.panel4.Controls.Add(this.btnprint);
            this.panel4.Controls.Add(this.btnCSV);
            this.panel4.Controls.Add(this.btnDiag);
            this.panel4.Controls.Add(this.btnDonnee);
            this.panel4.Controls.Add(this.label8);
            this.panel4.Controls.Add(this.panel8);
            this.panel4.Controls.Add(this.panel7);
            this.panel4.Controls.Add(this.panel6);
            this.panel4.Controls.Add(this.panel5);
            this.panel4.Controls.Add(this.label7);
            this.panel4.Controls.Add(this.label6);
            this.panel4.Controls.Add(this.label5);
            this.panel4.Controls.Add(this.chartVentes);
            this.panel4.Name = "panel4";
            // 
            // rbVente
            // 
            resources.ApplyResources(this.rbVente, "rbVente");
            this.rbVente.Name = "rbVente";
            this.rbVente.TabStop = true;
            this.rbVente.UseVisualStyleBackColor = true;
            // 
            // rbAchat
            // 
            resources.ApplyResources(this.rbAchat, "rbAchat");
            this.rbAchat.Name = "rbAchat";
            this.rbAchat.TabStop = true;
            this.rbAchat.UseVisualStyleBackColor = true;
            // 
            // btnprint
            // 
            this.btnprint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            resources.ApplyResources(this.btnprint, "btnprint");
            this.btnprint.Name = "btnprint";
            this.btnprint.UseVisualStyleBackColor = false;
            this.btnprint.Click += new System.EventHandler(this.btnprint_Click);
            // 
            // btnCSV
            // 
            this.btnCSV.BackColor = System.Drawing.Color.Yellow;
            resources.ApplyResources(this.btnCSV, "btnCSV");
            this.btnCSV.Name = "btnCSV";
            this.btnCSV.UseVisualStyleBackColor = false;
            this.btnCSV.Click += new System.EventHandler(this.btnCSV_Click);
            // 
            // btnDiag
            // 
            this.btnDiag.BackColor = System.Drawing.Color.DarkTurquoise;
            resources.ApplyResources(this.btnDiag, "btnDiag");
            this.btnDiag.Name = "btnDiag";
            this.btnDiag.UseVisualStyleBackColor = false;
            this.btnDiag.Click += new System.EventHandler(this.btnDiag_Click);
            // 
            // btnDonnee
            // 
            this.btnDonnee.BackColor = System.Drawing.Color.Lime;
            resources.ApplyResources(this.btnDonnee, "btnDonnee");
            this.btnDonnee.Name = "btnDonnee";
            this.btnDonnee.UseVisualStyleBackColor = false;
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.Name = "label8";
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.panel8.Controls.Add(this.lblVente);
            resources.ApplyResources(this.panel8, "panel8");
            this.panel8.Name = "panel8";
            // 
            // lblVente
            // 
            resources.ApplyResources(this.lblVente, "lblVente");
            this.lblVente.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lblVente.Name = "lblVente";
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.panel7.Controls.Add(this.lblClient);
            resources.ApplyResources(this.panel7, "panel7");
            this.panel7.Name = "panel7";
            // 
            // lblClient
            // 
            resources.ApplyResources(this.lblClient, "lblClient");
            this.lblClient.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lblClient.Name = "lblClient";
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.panel6.Controls.Add(this.lblStock);
            resources.ApplyResources(this.panel6, "panel6");
            this.panel6.Name = "panel6";
            // 
            // lblStock
            // 
            resources.ApplyResources(this.lblStock, "lblStock");
            this.lblStock.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lblStock.Name = "lblStock";
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.panel5.Controls.Add(this.lblRecette);
            resources.ApplyResources(this.panel5, "panel5");
            this.panel5.Name = "panel5";
            // 
            // lblRecette
            // 
            resources.ApplyResources(this.lblRecette, "lblRecette");
            this.lblRecette.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lblRecette.Name = "lblRecette";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // chartVentes
            // 
            chartArea4.Name = "ChartArea1";
            this.chartVentes.ChartAreas.Add(chartArea4);
            this.chartVentes.DataSource = this.achatBindingSource;
            legend4.Name = "Legend1";
            this.chartVentes.Legends.Add(legend4);
            resources.ApplyResources(this.chartVentes, "chartVentes");
            this.chartVentes.Name = "chartVentes";
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            this.chartVentes.Series.Add(series4);
            // 
            // achatBindingSource
            // 
            this.achatBindingSource.DataMember = "Achat";
            this.achatBindingSource.DataSource = this.boutiquePOSDataSet1;
            // 
            // boutiquePOSDataSet1
            // 
            this.boutiquePOSDataSet1.DataSetName = "BoutiquePOSDataSet1";
            this.boutiquePOSDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // venteBindingSource
            // 
            this.venteBindingSource.DataMember = "Vente";
            this.venteBindingSource.DataSource = this.boutiquePOSDataSet;
            // 
            // boutiquePOSDataSet
            // 
            this.boutiquePOSDataSet.DataSetName = "BoutiquePOSDataSet";
            this.boutiquePOSDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // venteTableAdapter
            // 
            this.venteTableAdapter.ClearBeforeFill = true;
            // 
            // achatTableAdapter
            // 
            this.achatTableAdapter.ClearBeforeFill = true;
            // 
            // btnUser
            // 
            resources.ApplyResources(this.btnUser, "btnUser");
            this.btnUser.Name = "btnUser";
            this.btnUser.UseVisualStyleBackColor = true;
            this.btnUser.Click += new System.EventHandler(this.btnUser_Click);
            // 
            // btnAchat
            // 
            resources.ApplyResources(this.btnAchat, "btnAchat");
            this.btnAchat.Name = "btnAchat";
            this.btnAchat.UseVisualStyleBackColor = true;
            this.btnAchat.Click += new System.EventHandler(this.btnAchat_Click);
            // 
            // lbltitle
            // 
            resources.ApplyResources(this.lbltitle, "lbltitle");
            this.lbltitle.BackColor = System.Drawing.Color.AliceBlue;
            this.lbltitle.Name = "lbltitle";
            // 
            // Dashbord
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.panel1);
            this.Name = "Dashbord";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Dashbord_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel8.ResumeLayout(false);
            this.panel8.PerformLayout();
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartVentes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.achatBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.boutiquePOSDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.venteBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.boutiquePOSDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        internal System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnclient;
        private System.Windows.Forms.Button btnstock;
        private System.Windows.Forms.Button btnproduit;
        private System.Windows.Forms.Button btnvente;
        private System.Windows.Forms.Button btndash;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnparametre;
        private System.Windows.Forms.Button btnrapport;
        private System.Windows.Forms.Button btnfournisseur;
        private System.Windows.Forms.VScrollBar vScrollBar1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btndec;
        private System.Windows.Forms.Label lbluser;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartVentes;
        private BoutiquePOSDataSet boutiquePOSDataSet;
        private System.Windows.Forms.BindingSource venteBindingSource;
        private BoutiquePOSDataSetTableAdapters.VenteTableAdapter venteTableAdapter;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblVente;
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblRecette;
        private System.Windows.Forms.Button btnprint;
        private System.Windows.Forms.Button btnCSV;
        private System.Windows.Forms.Button btnDiag;
        private System.Windows.Forms.Button btnDonnee;
        private BoutiquePOSDataSet1 boutiquePOSDataSet1;
        private System.Windows.Forms.BindingSource achatBindingSource;
        private BoutiquePOSDataSet1TableAdapters.AchatTableAdapter achatTableAdapter;
        private System.Windows.Forms.RadioButton rbVente;
        private System.Windows.Forms.RadioButton rbAchat;
        private System.Windows.Forms.Button btnUser;
        private System.Windows.Forms.Button btnAchat;
        private System.Windows.Forms.Label lbltitle;
        private System.Drawing.Printing.PrintDocument printDocument1;
    }
}