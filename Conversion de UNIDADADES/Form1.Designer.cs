namespace Conversion_de_UNIDADADES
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtCelsius = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnConvertirTemp = new System.Windows.Forms.Button();
            this.txtFahrenheit = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtPesos = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnConvertirMoneda = new System.Windows.Forms.Button();
            this.txtDolares = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtCelsius);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.btnConvertirTemp);
            this.groupBox1.Controls.Add(this.txtFahrenheit);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(13, 13);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(271, 249);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // txtCelsius
            // 
            this.txtCelsius.BackColor = System.Drawing.Color.Yellow;
            this.txtCelsius.Location = new System.Drawing.Point(18, 211);
            this.txtCelsius.Name = "txtCelsius";
            this.txtCelsius.Size = new System.Drawing.Size(100, 20);
            this.txtCelsius.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 160);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Celsius";
            // 
            // btnConvertirTemp
            // 
            this.btnConvertirTemp.Location = new System.Drawing.Point(18, 112);
            this.btnConvertirTemp.Name = "btnConvertirTemp";
            this.btnConvertirTemp.Size = new System.Drawing.Size(75, 23);
            this.btnConvertirTemp.TabIndex = 2;
            this.btnConvertirTemp.Text = "button1";
            this.btnConvertirTemp.UseVisualStyleBackColor = true;
            this.btnConvertirTemp.Click += new System.EventHandler(this.btnConvertirTemp_Click);
            // 
            // txtFahrenheit
            // 
            this.txtFahrenheit.BackColor = System.Drawing.Color.Yellow;
            this.txtFahrenheit.Location = new System.Drawing.Point(18, 63);
            this.txtFahrenheit.Name = "txtFahrenheit";
            this.txtFahrenheit.Size = new System.Drawing.Size(100, 20);
            this.txtFahrenheit.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Fahrenheit";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtPesos);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.btnConvertirMoneda);
            this.groupBox2.Controls.Add(this.txtDolares);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Location = new System.Drawing.Point(432, 17);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(265, 244);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "groupBox2";
            // 
            // txtPesos
            // 
            this.txtPesos.BackColor = System.Drawing.Color.Yellow;
            this.txtPesos.Location = new System.Drawing.Point(41, 207);
            this.txtPesos.Name = "txtPesos";
            this.txtPesos.Size = new System.Drawing.Size(100, 20);
            this.txtPesos.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(38, 156);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(36, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Pesos";
            // 
            // btnConvertirMoneda
            // 
            this.btnConvertirMoneda.Location = new System.Drawing.Point(41, 97);
            this.btnConvertirMoneda.Name = "btnConvertirMoneda";
            this.btnConvertirMoneda.Size = new System.Drawing.Size(75, 23);
            this.btnConvertirMoneda.TabIndex = 2;
            this.btnConvertirMoneda.Text = "button1";
            this.btnConvertirMoneda.UseVisualStyleBackColor = true;
            this.btnConvertirMoneda.Click += new System.EventHandler(this.btnConvertirMoneda_Click);
            // 
            // txtDolares
            // 
            this.txtDolares.BackColor = System.Drawing.Color.Yellow;
            this.txtDolares.Location = new System.Drawing.Point(41, 59);
            this.txtDolares.Name = "txtDolares";
            this.txtDolares.Size = new System.Drawing.Size(100, 20);
            this.txtDolares.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(38, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(43, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Dolares";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtCelsius;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnConvertirTemp;
        private System.Windows.Forms.TextBox txtFahrenheit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtPesos;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnConvertirMoneda;
        private System.Windows.Forms.TextBox txtDolares;
        private System.Windows.Forms.Label label3;
    }
}

