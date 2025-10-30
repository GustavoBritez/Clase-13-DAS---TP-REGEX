namespace PIMP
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
            textBox1 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            button13 = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(160, 37);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(404, 23);
            textBox1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(12, 84);
            button1.Name = "button1";
            button1.Size = new Size(776, 23);
            button1.TabIndex = 1;
            button1.Text = "Que sea un número de teléfono de la forma ####-####";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(12, 113);
            button2.Name = "button2";
            button2.Size = new Size(776, 23);
            button2.TabIndex = 2;
            button2.Text = "Que sea un correo electrónico Nombre@Dominio.Actividad.pais";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(214, 142);
            button3.Name = "button3";
            button3.Size = new Size(266, 23);
            button3.TabIndex = 3;
            button3.Text = "Que sea solo números";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(214, 171);
            button4.Name = "button4";
            button4.Size = new Size(266, 23);
            button4.TabIndex = 4;
            button4.Text = "Que sean solo letras";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(214, 200);
            button5.Name = "button5";
            button5.Size = new Size(266, 23);
            button5.TabIndex = 5;
            button5.Text = "Que sean letras y número";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Location = new Point(214, 229);
            button6.Name = "button6";
            button6.Size = new Size(280, 23);
            button6.TabIndex = 6;
            button6.Text = "Qué sean letras, números y caracteres especiales";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.Location = new Point(214, 258);
            button7.Name = "button7";
            button7.Size = new Size(266, 23);
            button7.TabIndex = 7;
            button7.Text = "Que sea solo vocales";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button8
            // 
            button8.Location = new Point(107, 287);
            button8.Name = "button8";
            button8.Size = new Size(529, 23);
            button8.TabIndex = 8;
            button8.Text = "Que sean solo caracteres especiales";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // button9
            // 
            button9.Location = new Point(160, 316);
            button9.Name = "button9";
            button9.Size = new Size(399, 23);
            button9.TabIndex = 9;
            button9.Text = "9-  Todo menos caracteres especiales";
            button9.UseVisualStyleBackColor = true;
            button9.Click += button9_Click;
            // 
            // button10
            // 
            button10.Location = new Point(90, 345);
            button10.Name = "button10";
            button10.Size = new Size(546, 23);
            button10.TabIndex = 10;
            button10.Text = "Que sea un código postal";
            button10.UseVisualStyleBackColor = true;
            button10.Click += button10_Click;
            // 
            // button11
            // 
            button11.Location = new Point(214, 374);
            button11.Name = "button11";
            button11.Size = new Size(266, 23);
            button11.TabIndex = 11;
            button11.Text = "11- Que sea un teléfono de larga distancia";
            button11.UseVisualStyleBackColor = true;
            button11.Click += button11_Click;
            // 
            // button12
            // 
            button12.Location = new Point(107, 403);
            button12.Name = "button12";
            button12.Size = new Size(543, 23);
            button12.TabIndex = 12;
            button12.Text = "11- Que sea un teléfono de larga distancia";
            button12.UseVisualStyleBackColor = true;
            button12.Click += button12_Click;
            // 
            // button13
            // 
            button13.Location = new Point(702, 403);
            button13.Name = "button13";
            button13.Size = new Size(168, 63);
            button13.TabIndex = 13;
            button13.Text = "Punto_3";
            button13.UseVisualStyleBackColor = true;
            button13.Click += button13_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 474);
            Controls.Add(button13);
            Controls.Add(button12);
            Controls.Add(button11);
            Controls.Add(button10);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "EJERCICIO 1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button13;
    }
}
