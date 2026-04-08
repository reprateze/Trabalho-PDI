using MetroFramework.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PDI
{
    public partial class Form1 : MetroForm
    {
        private string caminhoImagem = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void btnEscolherImagem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Imagens|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                caminhoImagem = ofd.FileName;
               

                LimparImagens();
                CarregarImagemNoPictureBox(picOriginal, caminhoImagem);
                tabControl1.SelectedTab = tabOriginal;
            }
        }

        private void btnProcessar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(caminhoImagem))
            {
                MessageBox.Show("Selecione uma imagem primeiro.");
                return;
            }

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = "python";
                psi.Arguments = $"detector_folha.py \"{caminhoImagem}\"";
                psi.WorkingDirectory = Application.StartupPath;
                psi.UseShellExecute = false;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.CreateNoWindow = true;

                Process processo = new Process();
                processo.StartInfo = psi;
                processo.Start();

                string saida = processo.StandardOutput.ReadToEnd();
                string erro = processo.StandardError.ReadToEnd();

                processo.WaitForExit();

                if (!string.IsNullOrWhiteSpace(erro))
                {
                    MessageBox.Show("Erro no Python:\n" + erro);
                    return;
                }

                CarregarResultados();

                lblResumoResultado.Text = saida;
                tabControl1.SelectedTab = tabPreProcessamento;

                MessageBox.Show("Processamento concluído com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao executar o processamento:\n" + ex.Message);
            }
        }


        private void CarregarResultados()
        {
            string pastaResultados = Path.Combine(Application.StartupPath, "resultados");

            CarregarImagemNoPictureBox(picOriginal, Path.Combine(pastaResultados, "1_original.jpg"));
            CarregarImagemNoPictureBox(picGaussiano, Path.Combine(pastaResultados, "2_gaussiano.jpg"));
            CarregarImagemNoPictureBox(picCinza, Path.Combine(pastaResultados, "3_cinza.jpg"));
            CarregarImagemNoPictureBox(picSobel, Path.Combine(pastaResultados, "4_sobel.jpg"));
            CarregarImagemNoPictureBox(picDiferenca, Path.Combine(pastaResultados, "5_diferenca.jpg"));
            CarregarImagemNoPictureBox(picMascara, Path.Combine(pastaResultados, "6_mascara.jpg"));
            CarregarImagemNoPictureBox(picDilatacao, Path.Combine(pastaResultados, "7_dilatacao.jpg"));
            CarregarImagemNoPictureBox(picFinal, Path.Combine(pastaResultados, "8_resultado_final.jpg"));
        }

        private void CarregarImagemNoPictureBox(PictureBox pb, string caminho)
        {
            if (!File.Exists(caminho))
                return;

            if (pb.Image != null)
            {
                pb.Image.Dispose();
                pb.Image = null;
            }

            using (FileStream fs = new FileStream(caminho, FileMode.Open, FileAccess.Read))
            {
                Image img = Image.FromStream(fs);
                pb.Image = new Bitmap(img);
            }
        }

        private void LimparImagens()
        {
            LimparPictureBox(picOriginal);
            LimparPictureBox(picGaussiano);
            LimparPictureBox(picCinza);
            LimparPictureBox(picSobel);
            LimparPictureBox(picDiferenca);
            LimparPictureBox(picMascara);
            LimparPictureBox(picDilatacao);
            LimparPictureBox(picFinal);

            lblResumoResultado.Text = "";
        }

        private void LimparPictureBox(PictureBox pb)
        {
            if (pb.Image != null)
            {
                pb.Image.Dispose();
                pb.Image = null;
            }
        }

        private void lblCaminhoImagem_Click(object sender, EventArgs e)
        {

        }

        private void lblDilatacao_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}



