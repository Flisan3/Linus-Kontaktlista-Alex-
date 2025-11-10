namespace listbox_med_Linus12
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.NamnBox = new System.Windows.Forms.TextBox();
            this.Nummerbox = new System.Windows.Forms.TextBox();
            this.Läggtill = new System.Windows.Forms.Button();
            this.Redi = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Efternamnbox = new System.Windows.Forms.TextBox();
            this.AdressBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.Tabort = new System.Windows.Forms.Button();
            this.Clear = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 20;
            this.listBox1.Location = new System.Drawing.Point(523, 34);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(378, 364);
            this.listBox1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(662, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Kontakter";
            // 
            // NamnBox
            // 
            this.NamnBox.Location = new System.Drawing.Point(106, 243);
            this.NamnBox.Name = "NamnBox";
            this.NamnBox.Size = new System.Drawing.Size(128, 26);
            this.NamnBox.TabIndex = 2;
            // 
            // Nummerbox
            // 
            this.Nummerbox.Location = new System.Drawing.Point(106, 307);
            this.Nummerbox.Name = "Nummerbox";
            this.Nummerbox.Size = new System.Drawing.Size(132, 26);
            this.Nummerbox.TabIndex = 3;
            // 
            // Läggtill
            // 
            this.Läggtill.Location = new System.Drawing.Point(53, 34);
            this.Läggtill.Name = "Läggtill";
            this.Läggtill.Size = new System.Drawing.Size(112, 55);
            this.Läggtill.TabIndex = 4;
            this.Läggtill.Text = "Lägg till";
            this.Läggtill.UseVisualStyleBackColor = true;
            this.Läggtill.Click += new System.EventHandler(this.Läggtill_Click);
            // 
            // Redi
            // 
            this.Redi.Location = new System.Drawing.Point(171, 34);
            this.Redi.Name = "Redi";
            this.Redi.Size = new System.Drawing.Size(98, 55);
            this.Redi.TabIndex = 5;
            this.Redi.Text = "Redigera";
            this.Redi.UseVisualStyleBackColor = true;
            this.Redi.Click += new System.EventHandler(this.Redi_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 246);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 20);
            this.label2.TabIndex = 6;
            this.label2.Text = "Namn:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 307);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 20);
            this.label3.TabIndex = 7;
            this.label3.Text = "Nummer:";
            // 
            // Efternamnbox
            // 
            this.Efternamnbox.Location = new System.Drawing.Point(106, 275);
            this.Efternamnbox.Name = "Efternamnbox";
            this.Efternamnbox.Size = new System.Drawing.Size(128, 26);
            this.Efternamnbox.TabIndex = 8;
            // 
            // AdressBox
            // 
            this.AdressBox.Location = new System.Drawing.Point(106, 339);
            this.AdressBox.Name = "AdressBox";
            this.AdressBox.Size = new System.Drawing.Size(128, 26);
            this.AdressBox.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 278);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(88, 20);
            this.label4.TabIndex = 10;
            this.label4.Text = "Efternamn:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 339);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 20);
            this.label5.TabIndex = 11;
            this.label5.Text = "Adress:";
            // 
            // Tabort
            // 
            this.Tabort.Location = new System.Drawing.Point(275, 34);
            this.Tabort.Name = "Tabort";
            this.Tabort.Size = new System.Drawing.Size(99, 55);
            this.Tabort.TabIndex = 12;
            this.Tabort.Text = "Ta Bort";
            this.Tabort.UseVisualStyleBackColor = true;
            this.Tabort.Click += new System.EventHandler(this.Tabort_Click);
            // 
            // Clear
            // 
            this.Clear.Location = new System.Drawing.Point(318, 339);
            this.Clear.Name = "Clear";
            this.Clear.Size = new System.Drawing.Size(56, 59);
            this.Clear.TabIndex = 14;
            this.Clear.Text = "Clear List";
            this.Clear.UseVisualStyleBackColor = true;
            this.Clear.Click += new System.EventHandler(this.Clear_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(922, 450);
            this.Controls.Add(this.Clear);
            this.Controls.Add(this.Tabort);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.AdressBox);
            this.Controls.Add(this.Efternamnbox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Redi);
            this.Controls.Add(this.Läggtill);
            this.Controls.Add(this.Nummerbox);
            this.Controls.Add(this.NamnBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.listBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox NamnBox;
        private System.Windows.Forms.TextBox Nummerbox;
        private System.Windows.Forms.Button Läggtill;
        private System.Windows.Forms.Button Redi;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox Efternamnbox;
        private System.Windows.Forms.TextBox AdressBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button Tabort;
        private System.Windows.Forms.Button Clear;
    }
}

