using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace EwidencjaPojazdow.WinForms
{
    public partial class RaportForm : Form
    {
        private readonly ReportViewer reportViewer = new ReportViewer();
        private readonly Button btnEksportPdf = new Button();

        public RaportForm(BindingList<Pojazd> pojazdy)
        {
            InitializeComponent();

            // Ustawienia okna
            Text = "Raport – przeglądy w bieżącym miesiącu";
            Width = 1000;
            Height = 700;

            // ReportViewer
            reportViewer.Dock = DockStyle.Fill;
            reportViewer.ProcessingMode = ProcessingMode.Local;
            Controls.Add(reportViewer);

            // Przycisk eksportu PDF
            btnEksportPdf.Text = "Eksportuj do PDF";
            btnEksportPdf.Dock = DockStyle.Top;
            btnEksportPdf.Height = 40;
            btnEksportPdf.Click += BtnEksportPdf_Click;
            Controls.Add(btnEksportPdf);

            // Przycisk nad viewerem
            Controls.SetChildIndex(btnEksportPdf, 0);

            // Załaduj raport
            ZaladujRaport(pojazdy);
        }

        private void ZaladujRaport(BindingList<Pojazd> pojazdy)
        {
            var dzis = DateTime.Today;

            // Dane tylko z bieżącego miesiąca
            var dane = pojazdy
                .Where(p =>
                    p.DataPrzegladu.Month == dzis.Month &&
                    p.DataPrzegladu.Year == dzis.Year)
                .Select(p => new
                {
                    NrRejestracyjny = p.NrRejestracyjny,
                    Marka = p.Marka,
                    Wlasciciel = p.Wlasciciel,
                    DataPrzegladu = p.DataPrzegladu
                })
                .ToList();

            reportViewer.LocalReport.DataSources.Clear();

            reportViewer.LocalReport.ReportPath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "RaportPrzeglady.rdlc"
            );

            reportViewer.LocalReport.DataSources.Add(
                new ReportDataSource("Pojazdy", dane)
            );

            reportViewer.RefreshReport();
        }

        private void BtnEksportPdf_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "PDF (*.pdf)|*.pdf";
                dialog.FileName = "Raport_przeglady.pdf";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                // upewniamy się, że raport jest "przetworzony"
                reportViewer.RefreshReport();

                byte[] pdfBytes = reportViewer.LocalReport.Render(
                    "PDF",
                    null,
                    out _,
                    out _,
                    out _,
                    out _,
                    out _
                );

                System.IO.File.WriteAllBytes(dialog.FileName, pdfBytes);

                MessageBox.Show(
                    "Raport zapisany do PDF.",
                    "Sukces",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
    }
}