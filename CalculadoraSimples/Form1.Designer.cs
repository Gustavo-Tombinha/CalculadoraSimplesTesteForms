namespace CalculadoraSimples
{
    partial class Form1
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
            lbltitulo = new Label();
            txtValor1 = new TextBox();
            txtValor2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            lblResultado = new Label();
            btnSoma = new Button();
            Btn2 = new Button();
            Btn3 = new Button();
            Bnt4 = new Button();
            SuspendLayout();
            // 
            // lbltitulo
            // 
            lbltitulo.AutoSize = true;
            lbltitulo.Font = new Font("Segoe UI Black", 26.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lbltitulo.Location = new Point(215, 54);
            lbltitulo.Name = "lbltitulo";
            lbltitulo.Size = new Size(381, 47);
            lbltitulo.TabIndex = 0;
            lbltitulo.Text = "Calculadora de soma";
            lbltitulo.Click += lbltitulo_Click;
            // 
            // txtValor1
            // 
            txtValor1.Location = new Point(238, 132);
            txtValor1.Name = "txtValor1";
            txtValor1.Size = new Size(100, 23);
            txtValor1.TabIndex = 1;
            // 
            // txtValor2
            // 
            txtValor2.Location = new Point(238, 181);
            txtValor2.Name = "txtValor2";
            txtValor2.Size = new Size(100, 23);
            txtValor2.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Symbol", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(181, 133);
            label1.Name = "label1";
            label1.Size = new Size(52, 17);
            label1.TabIndex = 3;
            label1.Text = "Valor1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Symbol", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(180, 182);
            label2.Name = "label2";
            label2.Size = new Size(52, 17);
            label2.TabIndex = 4;
            label2.Text = "Valor2";
            // 
            // lblResultado
            // 
            lblResultado.BackColor = SystemColors.Control;
            lblResultado.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResultado.Location = new Point(226, 321);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(203, 92);
            lblResultado.TabIndex = 5;
            lblResultado.Click += label3_Click;
            // 
            // btnSoma
            // 
            btnSoma.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSoma.Location = new Point(226, 232);
            btnSoma.Name = "btnSoma";
            btnSoma.Size = new Size(123, 34);
            btnSoma.TabIndex = 6;
            btnSoma.Text = "Somar";
            btnSoma.UseVisualStyleBackColor = true;
            btnSoma.Click += btnSoma_Click;
            // 
            // Btn2
            // 
            Btn2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Btn2.ForeColor = Color.Black;
            Btn2.Location = new Point(366, 232);
            Btn2.Name = "Btn2";
            Btn2.Size = new Size(123, 34);
            Btn2.TabIndex = 7;
            Btn2.Text = "Subtrair";
            Btn2.UseVisualStyleBackColor = true;
            Btn2.Click += btnSubtrair_Click;
            // 
            // Btn3
            // 
            Btn3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Btn3.Location = new Point(226, 284);
            Btn3.Name = "Btn3";
            Btn3.Size = new Size(123, 34);
            Btn3.TabIndex = 8;
            Btn3.Text = "Dividir";
            Btn3.UseVisualStyleBackColor = true;
            Btn3.Click += BtnDividir_Click;
            // 
            // Bnt4
            // 
            Bnt4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Bnt4.Location = new Point(366, 284);
            Bnt4.Name = "Bnt4";
            Bnt4.Size = new Size(123, 34);
            Bnt4.TabIndex = 9;
            Bnt4.Text = "Multiplicacao";
            Bnt4.UseVisualStyleBackColor = true;
            Bnt4.Click += Bnt4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(Bnt4);
            Controls.Add(Btn3);
            Controls.Add(Btn2);
            Controls.Add(btnSoma);
            Controls.Add(lblResultado);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtValor2);
            Controls.Add(txtValor1);
            Controls.Add(lbltitulo);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbltitulo;
        private TextBox txtValor1;
        private TextBox txtValor2;
        private Label label1;
        private Label label2;
        private Label lblResultado;
        private Button btnSoma;
        private Button Btn2;
        private Button Btn3;
        private Button Bnt4;
    }
}
