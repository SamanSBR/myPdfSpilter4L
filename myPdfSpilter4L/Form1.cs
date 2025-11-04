using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System;
using System.Reflection.PortableExecutable;
using System.Windows.Forms;

namespace myPdfSpilter4L
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "PDF files (*.pdf)|*.pdf";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtInput.Text = ofd.FileName;
            }
        }

        private void btnExtract_Click(object sender, EventArgs e)
        {
            try
            {
                string inputPath = txtInput.Text;
                int startPage = int.Parse(txtStart.Text);
                int endPage = int.Parse(txtEnd.Text);

                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "PDF files (*.pdf)|*.pdf";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                string outputPath = sfd.FileName;
                ExtractPages(inputPath, outputPath, startPage, endPage);
                MessageBox.Show($"✅ Pages {startPage}–{endPage} extracted successfully!", "Success");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error");
            }
        }

        private void ExtractPages(string sourceFile, string outputFile, int startPage, int endPage)
        {
            using (PdfDocument inputDoc = PdfReader.Open(sourceFile, PdfDocumentOpenMode.Import))
            using (PdfDocument outputDoc = new PdfDocument())
            {
                if (startPage < 1 || endPage > inputDoc.PageCount || startPage > endPage)
                    throw new ArgumentException("Invalid page range.");

                for (int i = startPage - 1; i < endPage; i++)
                {
                    outputDoc.AddPage(inputDoc.Pages[i]);
                }

                outputDoc.Save(outputFile);
            }
        }
    }
}
