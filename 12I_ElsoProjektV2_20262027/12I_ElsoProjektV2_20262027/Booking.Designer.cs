namespace _12I_ElsoProjektV2_20262027
{
    partial class Booking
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnVisszaAFooldalra = new System.Windows.Forms.Button();
            this.btnFoglalasHozzaadas = new System.Windows.Forms.Button();
            this.btnFoglalasTorlese = new System.Windows.Forms.Button();
            this.btnFoglalasModositasa = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(905, 292);
            this.dataGridView1.TabIndex = 1;
            // 
            // btnVisszaAFooldalra
            // 
            this.btnVisszaAFooldalra.BackColor = System.Drawing.Color.Blue;
            this.btnVisszaAFooldalra.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnVisszaAFooldalra.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnVisszaAFooldalra.ForeColor = System.Drawing.Color.Yellow;
            this.btnVisszaAFooldalra.Location = new System.Drawing.Point(635, 432);
            this.btnVisszaAFooldalra.Name = "btnVisszaAFooldalra";
            this.btnVisszaAFooldalra.Size = new System.Drawing.Size(282, 35);
            this.btnVisszaAFooldalra.TabIndex = 26;
            this.btnVisszaAFooldalra.Text = "Vissza a Főoldalra";
            this.btnVisszaAFooldalra.UseVisualStyleBackColor = false;
            this.btnVisszaAFooldalra.Click += new System.EventHandler(this.btnVisszaAFooldalra_Click);
            // 
            // btnFoglalasHozzaadas
            // 
            this.btnFoglalasHozzaadas.BackColor = System.Drawing.Color.Green;
            this.btnFoglalasHozzaadas.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnFoglalasHozzaadas.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnFoglalasHozzaadas.ForeColor = System.Drawing.Color.White;
            this.btnFoglalasHozzaadas.Location = new System.Drawing.Point(635, 310);
            this.btnFoglalasHozzaadas.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnFoglalasHozzaadas.Name = "btnFoglalasHozzaadas";
            this.btnFoglalasHozzaadas.Size = new System.Drawing.Size(282, 35);
            this.btnFoglalasHozzaadas.TabIndex = 29;
            this.btnFoglalasHozzaadas.Text = "Foglalás Hozzáadása";
            this.btnFoglalasHozzaadas.UseVisualStyleBackColor = false;
            // 
            // btnFoglalasTorlese
            // 
            this.btnFoglalasTorlese.BackColor = System.Drawing.Color.Red;
            this.btnFoglalasTorlese.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnFoglalasTorlese.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnFoglalasTorlese.ForeColor = System.Drawing.Color.White;
            this.btnFoglalasTorlese.Location = new System.Drawing.Point(635, 391);
            this.btnFoglalasTorlese.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnFoglalasTorlese.Name = "btnFoglalasTorlese";
            this.btnFoglalasTorlese.Size = new System.Drawing.Size(282, 35);
            this.btnFoglalasTorlese.TabIndex = 28;
            this.btnFoglalasTorlese.Text = "Foglalás Törlése";
            this.btnFoglalasTorlese.UseVisualStyleBackColor = false;
            // 
            // btnFoglalasModositasa
            // 
            this.btnFoglalasModositasa.BackColor = System.Drawing.Color.Yellow;
            this.btnFoglalasModositasa.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnFoglalasModositasa.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnFoglalasModositasa.ForeColor = System.Drawing.Color.Red;
            this.btnFoglalasModositasa.Location = new System.Drawing.Point(635, 350);
            this.btnFoglalasModositasa.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnFoglalasModositasa.Name = "btnFoglalasModositasa";
            this.btnFoglalasModositasa.Size = new System.Drawing.Size(282, 35);
            this.btnFoglalasModositasa.TabIndex = 27;
            this.btnFoglalasModositasa.Text = "Foglalás Módosítása";
            this.btnFoglalasModositasa.UseVisualStyleBackColor = false;
            // 
            // Booking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Navy;
            this.ClientSize = new System.Drawing.Size(933, 485);
            this.Controls.Add(this.btnFoglalasHozzaadas);
            this.Controls.Add(this.btnFoglalasTorlese);
            this.Controls.Add(this.btnFoglalasModositasa);
            this.Controls.Add(this.btnVisszaAFooldalra);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Booking";
            this.Text = "Szállodai Foglaláskezelő : Foglalások";
            this.Load += new System.EventHandler(this.Booking_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnVisszaAFooldalra;
        private System.Windows.Forms.Button btnFoglalasHozzaadas;
        private System.Windows.Forms.Button btnFoglalasTorlese;
        private System.Windows.Forms.Button btnFoglalasModositasa;
    }
}