namespace examen3
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.pnlGrafo = new System.Windows.Forms.Panel();
            this.btnGrafo = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlConsola = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnBFS = new System.Windows.Forms.Button();
            this.btnDFS = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbOrigen = new System.Windows.Forms.ComboBox();
            this.cmbDestino = new System.Windows.Forms.ComboBox();
            this.pnlColors = new System.Windows.Forms.Panel();
            this.btnHash = new System.Windows.Forms.Button();
            this.btnHEAP = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // pnlGrafo
            // 
            this.pnlGrafo.BackColor = System.Drawing.Color.White;
            this.pnlGrafo.Location = new System.Drawing.Point(12, 65);
            this.pnlGrafo.Name = "pnlGrafo";
            this.pnlGrafo.Size = new System.Drawing.Size(740, 464);
            this.pnlGrafo.TabIndex = 0;
            // 
            // btnGrafo
            // 
            this.btnGrafo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnGrafo.Location = new System.Drawing.Point(775, 121);
            this.btnGrafo.Name = "btnGrafo";
            this.btnGrafo.Size = new System.Drawing.Size(168, 25);
            this.btnGrafo.TabIndex = 1;
            this.btnGrafo.Text = "Mostrar Grafo";
            this.btnGrafo.UseVisualStyleBackColor = true;
            this.btnGrafo.Click += new System.EventHandler(this.btnGrafo_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS Gothic", 20F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(11, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(609, 31);
            this.label1.TabIndex = 2;
            this.label1.Text = "Sistema de recorrido universitario ";
            // 
            // pnlConsola
            // 
            this.pnlConsola.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pnlConsola.Location = new System.Drawing.Point(772, 197);
            this.pnlConsola.Name = "pnlConsola";
            this.pnlConsola.Size = new System.Drawing.Size(711, 393);
            this.pnlConsola.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("MS Gothic", 10F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(773, 173);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Resultado :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label4.ForeColor = System.Drawing.Color.Green;
            this.label4.Location = new System.Drawing.Point(-11, 31);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(2581, 29);
            this.label4.TabIndex = 5;
            this.label4.Text = resources.GetString("label4.Text");
            // 
            // btnBFS
            // 
            this.btnBFS.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnBFS.Location = new System.Drawing.Point(956, 121);
            this.btnBFS.Name = "btnBFS";
            this.btnBFS.Size = new System.Drawing.Size(168, 25);
            this.btnBFS.TabIndex = 6;
            this.btnBFS.Text = "Recorrido BFS";
            this.btnBFS.UseVisualStyleBackColor = true;
            this.btnBFS.Click += new System.EventHandler(this.btnBFS_Click);
            // 
            // btnDFS
            // 
            this.btnDFS.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnDFS.Location = new System.Drawing.Point(1315, 73);
            this.btnDFS.Name = "btnDFS";
            this.btnDFS.Size = new System.Drawing.Size(168, 25);
            this.btnDFS.TabIndex = 7;
            this.btnDFS.Text = "Recorrido DFS";
            this.btnDFS.UseVisualStyleBackColor = true;
            this.btnDFS.Click += new System.EventHandler(this.btnDFS_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("MS Gothic", 10F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(772, 74);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 16);
            this.label5.TabIndex = 8;
            this.label5.Text = "De : ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("MS Gothic", 10F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(1044, 74);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(34, 16);
            this.label6.TabIndex = 9;
            this.label6.Text = "a :";
            // 
            // cmbOrigen
            // 
            this.cmbOrigen.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmbOrigen.FormattingEnabled = true;
            this.cmbOrigen.Location = new System.Drawing.Point(822, 71);
            this.cmbOrigen.Name = "cmbOrigen";
            this.cmbOrigen.Size = new System.Drawing.Size(204, 25);
            this.cmbOrigen.TabIndex = 10;
            // 
            // cmbDestino
            // 
            this.cmbDestino.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmbDestino.FormattingEnabled = true;
            this.cmbDestino.Location = new System.Drawing.Point(1090, 72);
            this.cmbDestino.Name = "cmbDestino";
            this.cmbDestino.Size = new System.Drawing.Size(204, 25);
            this.cmbDestino.TabIndex = 11;
            // 
            // pnlColors
            // 
            this.pnlColors.BackColor = System.Drawing.Color.Gainsboro;
            this.pnlColors.Location = new System.Drawing.Point(12, 519);
            this.pnlColors.Name = "pnlColors";
            this.pnlColors.Size = new System.Drawing.Size(740, 71);
            this.pnlColors.TabIndex = 1;
            // 
            // btnHash
            // 
            this.btnHash.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnHash.Location = new System.Drawing.Point(1132, 121);
            this.btnHash.Name = "btnHash";
            this.btnHash.Size = new System.Drawing.Size(168, 25);
            this.btnHash.TabIndex = 12;
            this.btnHash.Text = "Tabla Hash";
            this.btnHash.UseVisualStyleBackColor = true;
            this.btnHash.Click += new System.EventHandler(this.btnHash_Click);
            // 
            // btnHEAP
            // 
            this.btnHEAP.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnHEAP.Location = new System.Drawing.Point(1313, 120);
            this.btnHEAP.Name = "btnHEAP";
            this.btnHEAP.Size = new System.Drawing.Size(168, 25);
            this.btnHEAP.TabIndex = 13;
            this.btnHEAP.Text = "Min-Heap Rutas";
            this.btnHEAP.UseVisualStyleBackColor = true;
            this.btnHEAP.Click += new System.EventHandler(this.btnHEAP_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label3.ForeColor = System.Drawing.Color.Green;
            this.label3.Location = new System.Drawing.Point(-597, 593);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 29);
            this.label3.TabIndex = 14;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(1495, 598);
            this.Controls.Add(this.btnHEAP);
            this.Controls.Add(this.btnHash);
            this.Controls.Add(this.pnlColors);
            this.Controls.Add(this.cmbDestino);
            this.Controls.Add(this.cmbOrigen);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnDFS);
            this.Controls.Add(this.btnBFS);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pnlConsola);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnGrafo);
            this.Controls.Add(this.pnlGrafo);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlGrafo;
        private System.Windows.Forms.Button btnGrafo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlConsola;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnBFS;
        private System.Windows.Forms.Button btnDFS;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbOrigen;
        private System.Windows.Forms.ComboBox cmbDestino;
        private System.Windows.Forms.Panel pnlColors;
        private System.Windows.Forms.Button btnHash;
        private System.Windows.Forms.Button btnHEAP;
        private System.Windows.Forms.Label label3;
    }
}

