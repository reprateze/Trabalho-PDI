namespace PDI
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.btnEscolherImagem = new System.Windows.Forms.Button();
            this.btnProcessar = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabOriginal = new System.Windows.Forms.TabPage();
            this.picOriginal = new System.Windows.Forms.PictureBox();
            this.tabPreProcessamento = new System.Windows.Forms.TabPage();
            this.lblSobel = new System.Windows.Forms.Label();
            this.lblCinza = new System.Windows.Forms.Label();
            this.lblGaussiano = new System.Windows.Forms.Label();
            this.picSobel = new System.Windows.Forms.PictureBox();
            this.picCinza = new System.Windows.Forms.PictureBox();
            this.picGaussiano = new System.Windows.Forms.PictureBox();
            this.tabSegmentacao = new System.Windows.Forms.TabPage();
            this.lblDilatacao = new System.Windows.Forms.Label();
            this.lblMascara = new System.Windows.Forms.Label();
            this.lblDiferenca = new System.Windows.Forms.Label();
            this.picDilatacao = new System.Windows.Forms.PictureBox();
            this.picMascara = new System.Windows.Forms.PictureBox();
            this.picDiferenca = new System.Windows.Forms.PictureBox();
            this.tabResultado = new System.Windows.Forms.TabPage();
            this.lblResumoResultado = new System.Windows.Forms.Label();
            this.lblFinal = new System.Windows.Forms.Label();
            this.picFinal = new System.Windows.Forms.PictureBox();
            this.lblCaminhoImagem = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabOriginal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOriginal)).BeginInit();
            this.tabPreProcessamento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSobel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCinza)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGaussiano)).BeginInit();
            this.tabSegmentacao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDilatacao)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMascara)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDiferenca)).BeginInit();
            this.tabResultado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFinal)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(189, 66);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(0, 13);
            this.lblTitulo.TabIndex = 0;
            // 
            // btnEscolherImagem
            // 
            this.btnEscolherImagem.Location = new System.Drawing.Point(187, 141);
            this.btnEscolherImagem.Name = "btnEscolherImagem";
            this.btnEscolherImagem.Size = new System.Drawing.Size(75, 23);
            this.btnEscolherImagem.TabIndex = 1;
            this.btnEscolherImagem.Text = "Escolher imagem";
            this.btnEscolherImagem.UseVisualStyleBackColor = true;
            this.btnEscolherImagem.Click += new System.EventHandler(this.btnEscolherImagem_Click);
            // 
            // btnProcessar
            // 
            this.btnProcessar.Location = new System.Drawing.Point(268, 141);
            this.btnProcessar.Name = "btnProcessar";
            this.btnProcessar.Size = new System.Drawing.Size(75, 23);
            this.btnProcessar.TabIndex = 2;
            this.btnProcessar.Text = "Processar";
            this.btnProcessar.UseVisualStyleBackColor = true;
            this.btnProcessar.Click += new System.EventHandler(this.btnProcessar_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabOriginal);
            this.tabControl1.Controls.Add(this.tabPreProcessamento);
            this.tabControl1.Controls.Add(this.tabSegmentacao);
            this.tabControl1.Controls.Add(this.tabResultado);
            this.tabControl1.Location = new System.Drawing.Point(505, 13);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(826, 738);
            this.tabControl1.TabIndex = 3;
            // 
            // tabOriginal
            // 
            this.tabOriginal.Controls.Add(this.picOriginal);
            this.tabOriginal.Location = new System.Drawing.Point(4, 22);
            this.tabOriginal.Name = "tabOriginal";
            this.tabOriginal.Padding = new System.Windows.Forms.Padding(3);
            this.tabOriginal.Size = new System.Drawing.Size(818, 712);
            this.tabOriginal.TabIndex = 0;
            this.tabOriginal.Text = "Original";
            this.tabOriginal.UseVisualStyleBackColor = true;
            // 
            // picOriginal
            // 
            this.picOriginal.Location = new System.Drawing.Point(86, 62);
            this.picOriginal.Name = "picOriginal";
            this.picOriginal.Size = new System.Drawing.Size(666, 585);
            this.picOriginal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOriginal.TabIndex = 0;
            this.picOriginal.TabStop = false;
            // 
            // tabPreProcessamento
            // 
            this.tabPreProcessamento.Controls.Add(this.lblSobel);
            this.tabPreProcessamento.Controls.Add(this.lblCinza);
            this.tabPreProcessamento.Controls.Add(this.lblGaussiano);
            this.tabPreProcessamento.Controls.Add(this.picSobel);
            this.tabPreProcessamento.Controls.Add(this.picCinza);
            this.tabPreProcessamento.Controls.Add(this.picGaussiano);
            this.tabPreProcessamento.Location = new System.Drawing.Point(4, 22);
            this.tabPreProcessamento.Name = "tabPreProcessamento";
            this.tabPreProcessamento.Padding = new System.Windows.Forms.Padding(3);
            this.tabPreProcessamento.Size = new System.Drawing.Size(818, 712);
            this.tabPreProcessamento.TabIndex = 1;
            this.tabPreProcessamento.Text = "PreProcessamento";
            this.tabPreProcessamento.UseVisualStyleBackColor = true;
            // 
            // lblSobel
            // 
            this.lblSobel.AutoSize = true;
            this.lblSobel.Location = new System.Drawing.Point(383, 313);
            this.lblSobel.Name = "lblSobel";
            this.lblSobel.Size = new System.Drawing.Size(34, 13);
            this.lblSobel.TabIndex = 5;
            this.lblSobel.Text = "Sobel";
            // 
            // lblCinza
            // 
            this.lblCinza.AutoSize = true;
            this.lblCinza.Location = new System.Drawing.Point(643, 15);
            this.lblCinza.Name = "lblCinza";
            this.lblCinza.Size = new System.Drawing.Size(33, 13);
            this.lblCinza.TabIndex = 4;
            this.lblCinza.Text = "Cinza";
            // 
            // lblGaussiano
            // 
            this.lblGaussiano.AutoSize = true;
            this.lblGaussiano.Location = new System.Drawing.Point(137, 15);
            this.lblGaussiano.Name = "lblGaussiano";
            this.lblGaussiano.Size = new System.Drawing.Size(57, 13);
            this.lblGaussiano.TabIndex = 3;
            this.lblGaussiano.Text = "Gaussiano";
            // 
            // picSobel
            // 
            this.picSobel.Location = new System.Drawing.Point(280, 332);
            this.picSobel.Name = "picSobel";
            this.picSobel.Size = new System.Drawing.Size(250, 250);
            this.picSobel.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSobel.TabIndex = 2;
            this.picSobel.TabStop = false;
            // 
            // picCinza
            // 
            this.picCinza.Location = new System.Drawing.Point(532, 31);
            this.picCinza.Name = "picCinza";
            this.picCinza.Size = new System.Drawing.Size(250, 250);
            this.picCinza.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCinza.TabIndex = 1;
            this.picCinza.TabStop = false;
            // 
            // picGaussiano
            // 
            this.picGaussiano.Location = new System.Drawing.Point(37, 31);
            this.picGaussiano.Name = "picGaussiano";
            this.picGaussiano.Size = new System.Drawing.Size(250, 250);
            this.picGaussiano.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picGaussiano.TabIndex = 0;
            this.picGaussiano.TabStop = false;
            // 
            // tabSegmentacao
            // 
            this.tabSegmentacao.Controls.Add(this.lblDilatacao);
            this.tabSegmentacao.Controls.Add(this.lblMascara);
            this.tabSegmentacao.Controls.Add(this.lblDiferenca);
            this.tabSegmentacao.Controls.Add(this.picDilatacao);
            this.tabSegmentacao.Controls.Add(this.picMascara);
            this.tabSegmentacao.Controls.Add(this.picDiferenca);
            this.tabSegmentacao.Location = new System.Drawing.Point(4, 22);
            this.tabSegmentacao.Name = "tabSegmentacao";
            this.tabSegmentacao.Size = new System.Drawing.Size(818, 712);
            this.tabSegmentacao.TabIndex = 2;
            this.tabSegmentacao.Text = "Segmentacao";
            this.tabSegmentacao.UseVisualStyleBackColor = true;
            // 
            // lblDilatacao
            // 
            this.lblDilatacao.AutoSize = true;
            this.lblDilatacao.Location = new System.Drawing.Point(399, 281);
            this.lblDilatacao.Name = "lblDilatacao";
            this.lblDilatacao.Size = new System.Drawing.Size(52, 13);
            this.lblDilatacao.TabIndex = 5;
            this.lblDilatacao.Text = "Dilatacao";
            this.lblDilatacao.Click += new System.EventHandler(this.lblDilatacao_Click);
            // 
            // lblMascara
            // 
            this.lblMascara.AutoSize = true;
            this.lblMascara.Location = new System.Drawing.Point(646, 15);
            this.lblMascara.Name = "lblMascara";
            this.lblMascara.Size = new System.Drawing.Size(48, 13);
            this.lblMascara.TabIndex = 4;
            this.lblMascara.Text = "Mascara";
            // 
            // lblDiferenca
            // 
            this.lblDiferenca.AutoSize = true;
            this.lblDiferenca.Location = new System.Drawing.Point(125, 15);
            this.lblDiferenca.Name = "lblDiferenca";
            this.lblDiferenca.Size = new System.Drawing.Size(53, 13);
            this.lblDiferenca.TabIndex = 3;
            this.lblDiferenca.Text = "Diferenca";
            // 
            // picDilatacao
            // 
            this.picDilatacao.Location = new System.Drawing.Point(283, 300);
            this.picDilatacao.Name = "picDilatacao";
            this.picDilatacao.Size = new System.Drawing.Size(250, 250);
            this.picDilatacao.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picDilatacao.TabIndex = 2;
            this.picDilatacao.TabStop = false;
            // 
            // picMascara
            // 
            this.picMascara.Location = new System.Drawing.Point(535, 31);
            this.picMascara.Name = "picMascara";
            this.picMascara.Size = new System.Drawing.Size(250, 250);
            this.picMascara.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMascara.TabIndex = 1;
            this.picMascara.TabStop = false;
            // 
            // picDiferenca
            // 
            this.picDiferenca.Location = new System.Drawing.Point(29, 31);
            this.picDiferenca.Name = "picDiferenca";
            this.picDiferenca.Size = new System.Drawing.Size(250, 250);
            this.picDiferenca.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picDiferenca.TabIndex = 0;
            this.picDiferenca.TabStop = false;
            // 
            // tabResultado
            // 
            this.tabResultado.Controls.Add(this.lblResumoResultado);
            this.tabResultado.Controls.Add(this.lblFinal);
            this.tabResultado.Controls.Add(this.picFinal);
            this.tabResultado.Location = new System.Drawing.Point(4, 22);
            this.tabResultado.Name = "tabResultado";
            this.tabResultado.Size = new System.Drawing.Size(818, 712);
            this.tabResultado.TabIndex = 3;
            this.tabResultado.Text = "Resultado";
            this.tabResultado.UseVisualStyleBackColor = true;
            // 
            // lblResumoResultado
            // 
            this.lblResumoResultado.AutoSize = true;
            this.lblResumoResultado.Location = new System.Drawing.Point(91, 30);
            this.lblResumoResultado.Name = "lblResumoResultado";
            this.lblResumoResultado.Size = new System.Drawing.Size(35, 13);
            this.lblResumoResultado.TabIndex = 2;
            this.lblResumoResultado.Text = "label1";
            // 
            // lblFinal
            // 
            this.lblFinal.AutoSize = true;
            this.lblFinal.Location = new System.Drawing.Point(378, 31);
            this.lblFinal.Name = "lblFinal";
            this.lblFinal.Size = new System.Drawing.Size(0, 13);
            this.lblFinal.TabIndex = 1;
            // 
            // picFinal
            // 
            this.picFinal.Location = new System.Drawing.Point(81, 66);
            this.picFinal.Name = "picFinal";
            this.picFinal.Size = new System.Drawing.Size(666, 585);
            this.picFinal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFinal.TabIndex = 0;
            this.picFinal.TabStop = false;
            // 
            // lblCaminhoImagem
            // 
            this.lblCaminhoImagem.AutoSize = true;
            this.lblCaminhoImagem.Location = new System.Drawing.Point(265, 66);
            this.lblCaminhoImagem.Name = "lblCaminhoImagem";
            this.lblCaminhoImagem.Size = new System.Drawing.Size(0, 13);
            this.lblCaminhoImagem.TabIndex = 4;
            this.lblCaminhoImagem.Click += new System.EventHandler(this.lblCaminhoImagem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1393, 827);
            this.Controls.Add(this.lblCaminhoImagem);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnProcessar);
            this.Controls.Add(this.btnEscolherImagem);
            this.Controls.Add(this.lblTitulo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabOriginal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picOriginal)).EndInit();
            this.tabPreProcessamento.ResumeLayout(false);
            this.tabPreProcessamento.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSobel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCinza)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGaussiano)).EndInit();
            this.tabSegmentacao.ResumeLayout(false);
            this.tabSegmentacao.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDilatacao)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMascara)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDiferenca)).EndInit();
            this.tabResultado.ResumeLayout(false);
            this.tabResultado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFinal)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnEscolherImagem;
        private System.Windows.Forms.Button btnProcessar;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabOriginal;
        private System.Windows.Forms.TabPage tabPreProcessamento;
        private System.Windows.Forms.TabPage tabSegmentacao;
        private System.Windows.Forms.TabPage tabResultado;
        private System.Windows.Forms.PictureBox picOriginal;
        private System.Windows.Forms.Label lblSobel;
        private System.Windows.Forms.Label lblCinza;
        private System.Windows.Forms.Label lblGaussiano;
        private System.Windows.Forms.PictureBox picSobel;
        private System.Windows.Forms.PictureBox picCinza;
        private System.Windows.Forms.PictureBox picGaussiano;
        private System.Windows.Forms.Label lblDilatacao;
        private System.Windows.Forms.Label lblMascara;
        private System.Windows.Forms.Label lblDiferenca;
        private System.Windows.Forms.PictureBox picDilatacao;
        private System.Windows.Forms.PictureBox picMascara;
        private System.Windows.Forms.PictureBox picDiferenca;
        private System.Windows.Forms.Label lblFinal;
        private System.Windows.Forms.PictureBox picFinal;
        private System.Windows.Forms.Label lblCaminhoImagem;
        private System.Windows.Forms.Label lblResumoResultado;
    }
}

