namespace CalculadoraSimples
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txbn1 = new System.Windows.Forms.TextBox();
            this.txbn2 = new System.Windows.Forms.TextBox();
            this.cmboperacao = new System.Windows.Forms.ComboBox();
            this.lbloperacao = new System.Windows.Forms.Label();
            this.lblresultado = new System.Windows.Forms.Label();
            this.lblcalculo = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(137, 121);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "numero1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(136, 162);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "numero2";
            // 
            // txbn1
            // 
            this.txbn1.Location = new System.Drawing.Point(191, 121);
            this.txbn1.Name = "txbn1";
            this.txbn1.Size = new System.Drawing.Size(100, 20);
            this.txbn1.TabIndex = 2;
            // 
            // txbn2
            // 
            this.txbn2.Location = new System.Drawing.Point(190, 162);
            this.txbn2.Name = "txbn2";
            this.txbn2.Size = new System.Drawing.Size(100, 20);
            this.txbn2.TabIndex = 4;
            // 
            // cmboperacao
            // 
            this.cmboperacao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmboperacao.FormattingEnabled = true;
            this.cmboperacao.Items.AddRange(new object[] {
            "Adição",
            "subtraçao",
            "multiplicaçao",
            "divisão"});
            this.cmboperacao.Location = new System.Drawing.Point(191, 222);
            this.cmboperacao.Name = "cmboperacao";
            this.cmboperacao.Size = new System.Drawing.Size(121, 21);
            this.cmboperacao.TabIndex = 6;
            // 
            // lbloperacao
            // 
            this.lbloperacao.AutoSize = true;
            this.lbloperacao.Location = new System.Drawing.Point(125, 222);
            this.lbloperacao.Name = "lbloperacao";
            this.lbloperacao.Size = new System.Drawing.Size(54, 13);
            this.lbloperacao.TabIndex = 8;
            this.lbloperacao.Text = "Operacao";
            // 
            // lblresultado
            // 
            this.lblresultado.AutoSize = true;
            this.lblresultado.Location = new System.Drawing.Point(209, 355);
            this.lblresultado.Name = "lblresultado";
            this.lblresultado.Size = new System.Drawing.Size(58, 13);
            this.lblresultado.TabIndex = 9;
            this.lblresultado.Text = "Resultado:";
            // 
            // lblcalculo
            // 
            this.lblcalculo.Location = new System.Drawing.Point(212, 282);
            this.lblcalculo.Name = "lblcalculo";
            this.lblcalculo.Size = new System.Drawing.Size(75, 23);
            this.lblcalculo.TabIndex = 10;
            this.lblcalculo.Text = "Calcular";
            this.lblcalculo.UseVisualStyleBackColor = true;
            this.lblcalculo.Click += new System.EventHandler(this.lblcalculo_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 481);
            this.Controls.Add(this.lblcalculo);
            this.Controls.Add(this.lblresultado);
            this.Controls.Add(this.lbloperacao);
            this.Controls.Add(this.cmboperacao);
            this.Controls.Add(this.txbn2);
            this.Controls.Add(this.txbn1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "calculadora";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txbn1;
        private System.Windows.Forms.TextBox txbn2;
        private System.Windows.Forms.ComboBox cmboperacao;
        private System.Windows.Forms.Label lbloperacao;
        private System.Windows.Forms.Label lblresultado;
        private System.Windows.Forms.Button lblcalculo;
    }
}

