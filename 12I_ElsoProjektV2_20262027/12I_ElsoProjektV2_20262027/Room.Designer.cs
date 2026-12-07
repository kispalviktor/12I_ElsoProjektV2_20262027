namespace _12I_ElsoProjektV2_20262027
{
    partial class Room
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtbxSzobaszam = new System.Windows.Forms.TextBox();
            this.txtbxTipus = new System.Windows.Forms.TextBox();
            this.txtbxFerohely = new System.Windows.Forms.TextBox();
            this.txtbxAr = new System.Windows.Forms.TextBox();
            this.txtbxFelszereltseg = new System.Windows.Forms.TextBox();
            this.txtbxSzobaszamKereses = new System.Windows.Forms.TextBox();
            this.txtbxTipusKereses = new System.Windows.Forms.TextBox();
            this.txtbxFerohelyKereses = new System.Windows.Forms.TextBox();
            this.chkAktiv = new System.Windows.Forms.CheckBox();
            this.btnHozzaad = new System.Windows.Forms.Button();
            this.btnKereses = new System.Windows.Forms.Button();
            this.btnListazas = new System.Windows.Forms.Button();
            this.btnSzobaTorlese = new System.Windows.Forms.Button();
            this.btnSzobaModositasa = new System.Windows.Forms.Button();
            this.btnVisszaAFooldalra = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblSzobaHozzaadasa = new System.Windows.Forms.Label();
            this.lblSzobaKeresese = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.Location = new System.Drawing.Point(14, 13);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(905, 292);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // txtbxSzobaszam
            // 
            this.txtbxSzobaszam.Location = new System.Drawing.Point(115, 355);
            this.txtbxSzobaszam.Name = "txtbxSzobaszam";
            this.txtbxSzobaszam.Size = new System.Drawing.Size(170, 20);
            this.txtbxSzobaszam.TabIndex = 1;
            // 
            // txtbxTipus
            // 
            this.txtbxTipus.Location = new System.Drawing.Point(115, 383);
            this.txtbxTipus.Name = "txtbxTipus";
            this.txtbxTipus.Size = new System.Drawing.Size(170, 20);
            this.txtbxTipus.TabIndex = 2;
            // 
            // txtbxFerohely
            // 
            this.txtbxFerohely.Location = new System.Drawing.Point(115, 411);
            this.txtbxFerohely.Name = "txtbxFerohely";
            this.txtbxFerohely.Size = new System.Drawing.Size(170, 20);
            this.txtbxFerohely.TabIndex = 3;
            // 
            // txtbxAr
            // 
            this.txtbxAr.Location = new System.Drawing.Point(115, 439);
            this.txtbxAr.Name = "txtbxAr";
            this.txtbxAr.Size = new System.Drawing.Size(170, 20);
            this.txtbxAr.TabIndex = 4;
            // 
            // txtbxFelszereltseg
            // 
            this.txtbxFelszereltseg.Location = new System.Drawing.Point(115, 467);
            this.txtbxFelszereltseg.Name = "txtbxFelszereltseg";
            this.txtbxFelszereltseg.Size = new System.Drawing.Size(170, 20);
            this.txtbxFelszereltseg.TabIndex = 5;
            // 
            // txtbxSzobaszamKereses
            // 
            this.txtbxSzobaszamKereses.Location = new System.Drawing.Point(426, 355);
            this.txtbxSzobaszamKereses.Name = "txtbxSzobaszamKereses";
            this.txtbxSzobaszamKereses.Size = new System.Drawing.Size(173, 20);
            this.txtbxSzobaszamKereses.TabIndex = 6;
            // 
            // txtbxTipusKereses
            // 
            this.txtbxTipusKereses.Location = new System.Drawing.Point(426, 383);
            this.txtbxTipusKereses.Name = "txtbxTipusKereses";
            this.txtbxTipusKereses.Size = new System.Drawing.Size(173, 20);
            this.txtbxTipusKereses.TabIndex = 7;
            // 
            // txtbxFerohelyKereses
            // 
            this.txtbxFerohelyKereses.Location = new System.Drawing.Point(426, 411);
            this.txtbxFerohelyKereses.Name = "txtbxFerohelyKereses";
            this.txtbxFerohelyKereses.Size = new System.Drawing.Size(173, 20);
            this.txtbxFerohelyKereses.TabIndex = 8;
            // 
            // chkAktiv
            // 
            this.chkAktiv.AutoSize = true;
            this.chkAktiv.Checked = true;
            this.chkAktiv.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAktiv.ForeColor = System.Drawing.Color.White;
            this.chkAktiv.Location = new System.Drawing.Point(115, 495);
            this.chkAktiv.Name = "chkAktiv";
            this.chkAktiv.Size = new System.Drawing.Size(90, 18);
            this.chkAktiv.TabIndex = 9;
            this.chkAktiv.Text = "Aktív szoba";
            // 
            // btnHozzaad
            // 
            this.btnHozzaad.BackColor = System.Drawing.Color.White;
            this.btnHozzaad.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnHozzaad.ForeColor = System.Drawing.Color.Red;
            this.btnHozzaad.Location = new System.Drawing.Point(100, 525);
            this.btnHozzaad.Name = "btnHozzaad";
            this.btnHozzaad.Size = new System.Drawing.Size(100, 25);
            this.btnHozzaad.TabIndex = 20;
            this.btnHozzaad.Text = "Hozzáadás";
            this.btnHozzaad.UseVisualStyleBackColor = false;
            this.btnHozzaad.Click += new System.EventHandler(this.btnHozzaad_Click);
            // 
            // btnKereses
            // 
            this.btnKereses.BackColor = System.Drawing.Color.White;
            this.btnKereses.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnKereses.ForeColor = System.Drawing.Color.Red;
            this.btnKereses.Location = new System.Drawing.Point(415, 450);
            this.btnKereses.Name = "btnKereses";
            this.btnKereses.Size = new System.Drawing.Size(100, 25);
            this.btnKereses.TabIndex = 21;
            this.btnKereses.Text = "Keresés";
            this.btnKereses.UseVisualStyleBackColor = false;
            this.btnKereses.Click += new System.EventHandler(this.btnKereses_Click);
            // 
            // btnListazas
            // 
            this.btnListazas.BackColor = System.Drawing.Color.White;
            this.btnListazas.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnListazas.ForeColor = System.Drawing.Color.Red;
            this.btnListazas.Location = new System.Drawing.Point(415, 490);
            this.btnListazas.Name = "btnListazas";
            this.btnListazas.Size = new System.Drawing.Size(100, 25);
            this.btnListazas.TabIndex = 22;
            this.btnListazas.Text = "Összes szoba";
            this.btnListazas.UseVisualStyleBackColor = false;
            this.btnListazas.Click += new System.EventHandler(this.btnListazas_Click);
            // 
            // btnSzobaTorlese
            // 
            this.btnSzobaTorlese.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnSzobaTorlese.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSzobaTorlese.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnSzobaTorlese.ForeColor = System.Drawing.Color.Yellow;
            this.btnSzobaTorlese.Location = new System.Drawing.Point(637, 318);
            this.btnSzobaTorlese.Name = "btnSzobaTorlese";
            this.btnSzobaTorlese.Size = new System.Drawing.Size(282, 35);
            this.btnSzobaTorlese.TabIndex = 23;
            this.btnSzobaTorlese.Text = "Szoba Törlése";
            this.btnSzobaTorlese.UseVisualStyleBackColor = false;
            this.btnSzobaTorlese.Click += new System.EventHandler(this.btnSzobaTorlese_Click);
            // 
            // btnSzobaModositasa
            // 
            this.btnSzobaModositasa.BackColor = System.Drawing.Color.Yellow;
            this.btnSzobaModositasa.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSzobaModositasa.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnSzobaModositasa.ForeColor = System.Drawing.Color.Red;
            this.btnSzobaModositasa.Location = new System.Drawing.Point(637, 362);
            this.btnSzobaModositasa.Name = "btnSzobaModositasa";
            this.btnSzobaModositasa.Size = new System.Drawing.Size(282, 35);
            this.btnSzobaModositasa.TabIndex = 24;
            this.btnSzobaModositasa.Text = "Szoba Módosítása";
            this.btnSzobaModositasa.UseVisualStyleBackColor = false;
            this.btnSzobaModositasa.Click += new System.EventHandler(this.btnSzobaModositasa_Click);
            // 
            // btnVisszaAFooldalra
            // 
            this.btnVisszaAFooldalra.BackColor = System.Drawing.Color.Blue;
            this.btnVisszaAFooldalra.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnVisszaAFooldalra.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnVisszaAFooldalra.ForeColor = System.Drawing.Color.Yellow;
            this.btnVisszaAFooldalra.Location = new System.Drawing.Point(637, 525);
            this.btnVisszaAFooldalra.Name = "btnVisszaAFooldalra";
            this.btnVisszaAFooldalra.Size = new System.Drawing.Size(282, 35);
            this.btnVisszaAFooldalra.TabIndex = 25;
            this.btnVisszaAFooldalra.Text = "Vissza a Főoldalra";
            this.btnVisszaAFooldalra.UseVisualStyleBackColor = false;
            this.btnVisszaAFooldalra.Click += new System.EventHandler(this.btnVisszaAFooldalra_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(10, 359);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 14);
            this.label1.TabIndex = 10;
            this.label1.Text = "Szobaszám:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(10, 387);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 14);
            this.label2.TabIndex = 11;
            this.label2.Text = "Típus:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(10, 415);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 14);
            this.label3.TabIndex = 12;
            this.label3.Text = "Férőhely:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(10, 443);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 14);
            this.label4.TabIndex = 13;
            this.label4.Text = "Ár/éjszaka:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(10, 471);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(86, 14);
            this.label5.TabIndex = 14;
            this.label5.Text = "Felszereltség:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(334, 359);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(73, 14);
            this.label6.TabIndex = 15;
            this.label6.Text = "Szobaszám:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(334, 387);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 14);
            this.label7.TabIndex = 16;
            this.label7.Text = "Típus:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(334, 415);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(58, 14);
            this.label8.TabIndex = 17;
            this.label8.Text = "Férőhely:";
            // 
            // lblSzobaHozzaadasa
            // 
            this.lblSzobaHozzaadasa.AutoSize = true;
            this.lblSzobaHozzaadasa.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblSzobaHozzaadasa.ForeColor = System.Drawing.Color.White;
            this.lblSzobaHozzaadasa.Location = new System.Drawing.Point(10, 318);
            this.lblSzobaHozzaadasa.Name = "lblSzobaHozzaadasa";
            this.lblSzobaHozzaadasa.Size = new System.Drawing.Size(230, 24);
            this.lblSzobaHozzaadasa.TabIndex = 18;
            this.lblSzobaHozzaadasa.Text = "SZOBA HOZZÁADÁSA";
            // 
            // lblSzobaKeresese
            // 
            this.lblSzobaKeresese.AutoSize = true;
            this.lblSzobaKeresese.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblSzobaKeresese.ForeColor = System.Drawing.Color.White;
            this.lblSzobaKeresese.Location = new System.Drawing.Point(332, 318);
            this.lblSzobaKeresese.Name = "lblSzobaKeresese";
            this.lblSzobaKeresese.Size = new System.Drawing.Size(201, 24);
            this.lblSzobaKeresese.TabIndex = 19;
            this.lblSzobaKeresese.Text = "SZOBA KERESÉSE";
            // 
            // Room
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Red;
            this.ClientSize = new System.Drawing.Size(933, 575);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.txtbxSzobaszam);
            this.Controls.Add(this.txtbxTipus);
            this.Controls.Add(this.txtbxFerohely);
            this.Controls.Add(this.txtbxAr);
            this.Controls.Add(this.txtbxFelszereltseg);
            this.Controls.Add(this.txtbxSzobaszamKereses);
            this.Controls.Add(this.txtbxTipusKereses);
            this.Controls.Add(this.txtbxFerohelyKereses);
            this.Controls.Add(this.chkAktiv);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblSzobaHozzaadasa);
            this.Controls.Add(this.lblSzobaKeresese);
            this.Controls.Add(this.btnHozzaad);
            this.Controls.Add(this.btnKereses);
            this.Controls.Add(this.btnListazas);
            this.Controls.Add(this.btnSzobaTorlese);
            this.Controls.Add(this.btnSzobaModositasa);
            this.Controls.Add(this.btnVisszaAFooldalra);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold);
            this.Name = "Room";
            this.Text = "Szállodai Foglaláskezelő : Szobák";
            this.Load += new System.EventHandler(this.Room_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;

        private System.Windows.Forms.TextBox txtbxSzobaszam;
        private System.Windows.Forms.TextBox txtbxTipus;
        private System.Windows.Forms.TextBox txtbxFerohely;
        private System.Windows.Forms.TextBox txtbxAr;
        private System.Windows.Forms.TextBox txtbxFelszereltseg;

        private System.Windows.Forms.TextBox txtbxSzobaszamKereses;
        private System.Windows.Forms.TextBox txtbxTipusKereses;
        private System.Windows.Forms.TextBox txtbxFerohelyKereses;

        private System.Windows.Forms.CheckBox chkAktiv;

        private System.Windows.Forms.Button btnHozzaad;
        private System.Windows.Forms.Button btnKereses;
        private System.Windows.Forms.Button btnListazas;
        private System.Windows.Forms.Button btnSzobaTorlese;
        private System.Windows.Forms.Button btnSzobaModositasa;
        private System.Windows.Forms.Button btnVisszaAFooldalra;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;

        private System.Windows.Forms.Label lblSzobaHozzaadasa;
        private System.Windows.Forms.Label lblSzobaKeresese;
    }
}