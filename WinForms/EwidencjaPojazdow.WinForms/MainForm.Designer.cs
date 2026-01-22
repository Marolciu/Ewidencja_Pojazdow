namespace EwidencjaPojazdow.WinForms
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtNrRej = new TextBox();
            txtMarka = new TextBox();
            txtModel = new TextBox();
            txtWlasciciel = new TextBox();
            dtpPrzeglad = new DateTimePicker();
            numRok = new NumericUpDown();
            btnDodaj = new Button();
            dgvPojazdy = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            btnRaport = new Button();
            ((System.ComponentModel.ISupportInitialize)numRok).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPojazdy).BeginInit();
            SuspendLayout();
            // 
            // txtNrRej
            // 
            txtNrRej.Location = new Point(31, 254);
            txtNrRej.Name = "txtNrRej";
            txtNrRej.Size = new Size(100, 23);
            txtNrRej.TabIndex = 0;
            // 
            // txtMarka
            // 
            txtMarka.Location = new Point(152, 254);
            txtMarka.Name = "txtMarka";
            txtMarka.Size = new Size(100, 23);
            txtMarka.TabIndex = 1;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(276, 254);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(100, 23);
            txtModel.TabIndex = 2;
            // 
            // txtWlasciciel
            // 
            txtWlasciciel.Location = new Point(396, 254);
            txtWlasciciel.Name = "txtWlasciciel";
            txtWlasciciel.Size = new Size(100, 23);
            txtWlasciciel.TabIndex = 3;
            // 
            // dtpPrzeglad
            // 
            dtpPrzeglad.Location = new Point(533, 319);
            dtpPrzeglad.Name = "dtpPrzeglad";
            dtpPrzeglad.Size = new Size(200, 23);
            dtpPrzeglad.TabIndex = 4;
            // 
            // numRok
            // 
            numRok.Location = new Point(578, 254);
            numRok.Maximum = new decimal(new int[] { 2026, 0, 0, 0 });
            numRok.Minimum = new decimal(new int[] { 1950, 0, 0, 0 });
            numRok.Name = "numRok";
            numRok.Size = new Size(120, 23);
            numRok.TabIndex = 5;
            numRok.Value = new decimal(new int[] { 2020, 0, 0, 0 });
            // 
            // btnDodaj
            // 
            btnDodaj.Location = new Point(342, 340);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(117, 23);
            btnDodaj.TabIndex = 6;
            btnDodaj.Text = "Dodaj pojazd";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // dgvPojazdy
            // 
            dgvPojazdy.AllowUserToAddRows = false;
            dgvPojazdy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPojazdy.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPojazdy.Location = new Point(31, 36);
            dgvPojazdy.MultiSelect = false;
            dgvPojazdy.Name = "dgvPojazdy";
            dgvPojazdy.ReadOnly = true;
            dgvPojazdy.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPojazdy.Size = new Size(721, 150);
            dgvPojazdy.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 220);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 8;
            label1.Text = "Nr rej.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(197, 225);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 9;
            label2.Text = "Marka";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(313, 224);
            label3.Name = "label3";
            label3.Size = new Size(41, 15);
            label3.TabIndex = 10;
            label3.Text = "Model";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(427, 229);
            label4.Name = "label4";
            label4.Size = new Size(59, 15);
            label4.TabIndex = 11;
            label4.Text = "Właściciel";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(626, 229);
            label5.Name = "label5";
            label5.Size = new Size(48, 15);
            label5.TabIndex = 12;
            label5.Text = "Rocznik";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(619, 297);
            label6.Name = "label6";
            label6.Size = new Size(86, 15);
            label6.TabIndex = 13;
            label6.Text = "Data przeglądu";
            // 
            // btnRaport
            // 
            btnRaport.Location = new Point(79, 379);
            btnRaport.Name = "btnRaport";
            btnRaport.Size = new Size(173, 23);
            btnRaport.TabIndex = 14;
            btnRaport.Text = "Raport (ten miesiąc)";
            btnRaport.UseVisualStyleBackColor = true;
            btnRaport.Click += btnRaport_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRaport);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvPojazdy);
            Controls.Add(btnDodaj);
            Controls.Add(numRok);
            Controls.Add(dtpPrzeglad);
            Controls.Add(txtWlasciciel);
            Controls.Add(txtModel);
            Controls.Add(txtMarka);
            Controls.Add(txtNrRej);
            Name = "MainForm";
            Text = "Ewidencja pojazdów";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)numRok).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPojazdy).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNrRej;
        private TextBox txtMarka;
        private TextBox txtModel;
        private TextBox txtWlasciciel;
        private DateTimePicker dtpPrzeglad;
        private NumericUpDown numRok;
        private Button btnDodaj;
        private DataGridView dgvPojazdy;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btnRaport;
    }
}
