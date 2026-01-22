using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace EwidencjaPojazdow.WinForms
{
    public partial class MainForm : Form
    {
        private BindingList<Pojazd> pojazdy = new BindingList<Pojazd>();

        public MainForm()
        {
            InitializeComponent();
            dgvPojazdy.DataSource = pojazdy;

            dgvPojazdy.Columns[nameof(Pojazd.NrRejestracyjny)].HeaderText = "Nr rejestracyjny";
            dgvPojazdy.Columns[nameof(Pojazd.Marka)].HeaderText = "Marka";
            dgvPojazdy.Columns[nameof(Pojazd.Model)].HeaderText = "Model";
            dgvPojazdy.Columns[nameof(Pojazd.RokProdukcji)].HeaderText = "Rok";
            dgvPojazdy.Columns[nameof(Pojazd.DataPrzegladu)].HeaderText = "Data przegl¹du";
            dgvPojazdy.Columns[nameof(Pojazd.Wlasciciel)].HeaderText = "W³aœciciel";

            dgvPojazdy.Columns[nameof(Pojazd.DataPrzegladu)]
                .DefaultCellStyle.Format = "dd.MM.yyyy";
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNrRej.Text) ||
                string.IsNullOrWhiteSpace(txtMarka.Text) ||
                string.IsNullOrWhiteSpace(txtWlasciciel.Text))
            {
                MessageBox.Show(
                    "Uzupe³nij numer rejestracyjny, markê i w³aœciciela.",
                    "B³¹d",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            var pojazd = new Pojazd
            {
                NrRejestracyjny = txtNrRej.Text.Trim(),
                Marka = txtMarka.Text.Trim(),
                Model = txtModel.Text.Trim(),
                RokProdukcji = (int)numRok.Value,
                DataPrzegladu = dtpPrzeglad.Value.Date,
                Wlasciciel = txtWlasciciel.Text.Trim()
            };

            pojazdy.Add(pojazd);

            txtNrRej.Clear();
            txtMarka.Clear();
            txtModel.Clear();
            txtWlasciciel.Clear();
            numRok.Value = 2020;
            dtpPrzeglad.Value = DateTime.Today;
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            // nic na razie
        }

        private void btnRaport_Click(object sender, EventArgs e)
        {
            var f = new RaportForm(pojazdy);
            f.ShowDialog();
        }
    }
}
