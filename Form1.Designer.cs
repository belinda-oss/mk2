namespace tiket_bioskop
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
            gbfilm = new GroupBox();
            cbjam = new ComboBox();
            cbfilm = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            gbstudio = new GroupBox();
            rbpremium = new RadioButton();
            rbreguler = new RadioButton();
            gbkursi = new GroupBox();
            btnb5 = new Button();
            btnb4 = new Button();
            btnb3 = new Button();
            btnb2 = new Button();
            btnb1 = new Button();
            btna5 = new Button();
            btna4 = new Button();
            btna3 = new Button();
            btna2 = new Button();
            btna1 = new Button();
            gbtotal = new GroupBox();
            rtxttotal = new RichTextBox();
            txttotal = new TextBox();
            label4 = new Label();
            btnhitung = new Button();
            btnreset = new Button();
            label1 = new Label();
            gbfilm.SuspendLayout();
            gbstudio.SuspendLayout();
            gbkursi.SuspendLayout();
            gbtotal.SuspendLayout();
            SuspendLayout();
            // 
            // gbfilm
            // 
            gbfilm.Controls.Add(cbjam);
            gbfilm.Controls.Add(cbfilm);
            gbfilm.Controls.Add(label3);
            gbfilm.Controls.Add(label2);
            gbfilm.Location = new Point(42, 95);
            gbfilm.Name = "gbfilm";
            gbfilm.Size = new Size(449, 199);
            gbfilm.TabIndex = 0;
            gbfilm.TabStop = false;
            gbfilm.Text = "Informasi film";
            // 
            // cbjam
            // 
            cbjam.FormattingEnabled = true;
            cbjam.Items.AddRange(new object[] { "10.00", "13.00", "19.00" });
            cbjam.Location = new Point(147, 114);
            cbjam.Name = "cbjam";
            cbjam.Size = new Size(182, 33);
            cbjam.TabIndex = 3;
            // 
            // cbfilm
            // 
            cbfilm.FormattingEnabled = true;
            cbfilm.Items.AddRange(new object[] { "Demon Slayer: Kimetsu no Yaiba – Infinity Castle", "Pencarian Terakhir", "Grave of the Fireflies", "Princess Mononoke", "Panji Tengkorak" });
            cbfilm.Location = new Point(147, 58);
            cbfilm.Name = "cbfilm";
            cbfilm.Size = new Size(182, 33);
            cbfilm.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 114);
            label3.Name = "label3";
            label3.Size = new Size(103, 25);
            label3.TabIndex = 1;
            label3.Text = "Jam Tayang";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 66);
            label2.Name = "label2";
            label2.Size = new Size(79, 25);
            label2.TabIndex = 0;
            label2.Text = "Pilih film";
            // 
            // gbstudio
            // 
            gbstudio.Controls.Add(rbpremium);
            gbstudio.Controls.Add(rbreguler);
            gbstudio.Location = new Point(530, 95);
            gbstudio.Name = "gbstudio";
            gbstudio.Size = new Size(329, 159);
            gbstudio.TabIndex = 1;
            gbstudio.TabStop = false;
            gbstudio.Text = "Tipe studio";
            // 
            // rbpremium
            // 
            rbpremium.AutoSize = true;
            rbpremium.Location = new Point(46, 93);
            rbpremium.Name = "rbpremium";
            rbpremium.Size = new Size(109, 29);
            rbpremium.TabIndex = 1;
            rbpremium.TabStop = true;
            rbpremium.Text = "premium";
            rbpremium.UseVisualStyleBackColor = true;
            // 
            // rbreguler
            // 
            rbreguler.AutoSize = true;
            rbreguler.Location = new Point(46, 58);
            rbreguler.Name = "rbreguler";
            rbreguler.Size = new Size(92, 29);
            rbreguler.TabIndex = 0;
            rbreguler.TabStop = true;
            rbreguler.Text = "reguler";
            rbreguler.UseVisualStyleBackColor = true;
            // 
            // gbkursi
            // 
            gbkursi.Controls.Add(btnb5);
            gbkursi.Controls.Add(btnb4);
            gbkursi.Controls.Add(btnb3);
            gbkursi.Controls.Add(btnb2);
            gbkursi.Controls.Add(btnb1);
            gbkursi.Controls.Add(btna5);
            gbkursi.Controls.Add(btna4);
            gbkursi.Controls.Add(btna3);
            gbkursi.Controls.Add(btna2);
            gbkursi.Controls.Add(btna1);
            gbkursi.Location = new Point(42, 312);
            gbkursi.Name = "gbkursi";
            gbkursi.Size = new Size(449, 172);
            gbkursi.TabIndex = 2;
            gbkursi.TabStop = false;
            gbkursi.Text = "Pilih kursi";
            // 
            // btnb5
            // 
            btnb5.Location = new Point(328, 100);
            btnb5.Name = "btnb5";
            btnb5.Size = new Size(59, 41);
            btnb5.TabIndex = 9;
            btnb5.Text = "B5";
            btnb5.UseVisualStyleBackColor = true;
            // 
            // btnb4
            // 
            btnb4.Location = new Point(248, 100);
            btnb4.Name = "btnb4";
            btnb4.Size = new Size(59, 41);
            btnb4.TabIndex = 8;
            btnb4.Text = "B4";
            btnb4.UseVisualStyleBackColor = true;
            // 
            // btnb3
            // 
            btnb3.Location = new Point(171, 100);
            btnb3.Name = "btnb3";
            btnb3.Size = new Size(59, 41);
            btnb3.TabIndex = 7;
            btnb3.Text = "B3";
            btnb3.UseVisualStyleBackColor = true;
            // 
            // btnb2
            // 
            btnb2.Location = new Point(93, 100);
            btnb2.Name = "btnb2";
            btnb2.Size = new Size(59, 41);
            btnb2.TabIndex = 6;
            btnb2.Text = "B2";
            btnb2.UseVisualStyleBackColor = true;
            // 
            // btnb1
            // 
            btnb1.Location = new Point(18, 100);
            btnb1.Name = "btnb1";
            btnb1.Size = new Size(59, 41);
            btnb1.TabIndex = 5;
            btnb1.Text = "B1";
            btnb1.UseVisualStyleBackColor = true;
            // 
            // btna5
            // 
            btna5.Location = new Point(328, 44);
            btna5.Name = "btna5";
            btna5.Size = new Size(59, 41);
            btna5.TabIndex = 4;
            btna5.Text = "A5";
            btna5.UseVisualStyleBackColor = true;
            // 
            // btna4
            // 
            btna4.Location = new Point(248, 44);
            btna4.Name = "btna4";
            btna4.Size = new Size(59, 41);
            btna4.TabIndex = 3;
            btna4.Text = "A4";
            btna4.UseVisualStyleBackColor = true;
            // 
            // btna3
            // 
            btna3.Location = new Point(171, 44);
            btna3.Name = "btna3";
            btna3.Size = new Size(59, 41);
            btna3.TabIndex = 2;
            btna3.Text = "A3";
            btna3.UseVisualStyleBackColor = true;
            // 
            // btna2
            // 
            btna2.Location = new Point(93, 44);
            btna2.Name = "btna2";
            btna2.Size = new Size(59, 41);
            btna2.TabIndex = 1;
            btna2.Text = "A2";
            btna2.UseVisualStyleBackColor = true;
            // 
            // btna1
            // 
            btna1.Location = new Point(18, 44);
            btna1.Name = "btna1";
            btna1.Size = new Size(59, 41);
            btna1.TabIndex = 0;
            btna1.Text = "A1";
            btna1.UseVisualStyleBackColor = true;
            // 
            // gbtotal
            // 
            gbtotal.Controls.Add(rtxttotal);
            gbtotal.Controls.Add(txttotal);
            gbtotal.Controls.Add(label4);
            gbtotal.Location = new Point(530, 273);
            gbtotal.Name = "gbtotal";
            gbtotal.Size = new Size(349, 303);
            gbtotal.TabIndex = 3;
            gbtotal.TabStop = false;
            gbtotal.Text = "Ringkasan";
            // 
            // rtxttotal
            // 
            rtxttotal.Location = new Point(30, 70);
            rtxttotal.Name = "rtxttotal";
            rtxttotal.Size = new Size(276, 204);
            rtxttotal.TabIndex = 2;
            rtxttotal.Text = "";
            // 
            // txttotal
            // 
            txttotal.Location = new Point(156, 33);
            txttotal.Name = "txttotal";
            txttotal.Size = new Size(150, 31);
            txttotal.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 39);
            label4.Name = "label4";
            label4.Size = new Size(99, 25);
            label4.TabIndex = 0;
            label4.Text = "Total harga";
            // 
            // btnhitung
            // 
            btnhitung.Location = new Point(260, 507);
            btnhitung.Name = "btnhitung";
            btnhitung.Size = new Size(201, 40);
            btnhitung.TabIndex = 4;
            btnhitung.Text = "hitung harga";
            btnhitung.UseVisualStyleBackColor = true;
            btnhitung.Click += btnhitung_Click;
            // 
            // btnreset
            // 
            btnreset.Location = new Point(114, 507);
            btnreset.Name = "btnreset";
            btnreset.Size = new Size(117, 40);
            btnreset.TabIndex = 5;
            btnreset.Text = "reset";
            btnreset.UseVisualStyleBackColor = true;
            btnreset.Click += btnreset_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(260, 29);
            label1.Name = "label1";
            label1.Size = new Size(341, 38);
            label1.TabIndex = 6;
            label1.Text = "Pemesanan Tiket Bioskop";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(931, 605);
            Controls.Add(label1);
            Controls.Add(btnreset);
            Controls.Add(btnhitung);
            Controls.Add(gbtotal);
            Controls.Add(gbkursi);
            Controls.Add(gbstudio);
            Controls.Add(gbfilm);
            Name = "Form1";
            Text = "Form1";
            gbfilm.ResumeLayout(false);
            gbfilm.PerformLayout();
            gbstudio.ResumeLayout(false);
            gbstudio.PerformLayout();
            gbkursi.ResumeLayout(false);
            gbtotal.ResumeLayout(false);
            gbtotal.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gbfilm;
        private GroupBox gbstudio;
        private GroupBox gbkursi;
        private GroupBox gbtotal;
        private Button btnhitung;
        private Button btnreset;
        private Label label1;
        private Label label3;
        private Label label2;
        private ComboBox cbjam;
        private ComboBox cbfilm;
        private RadioButton rbpremium;
        private RadioButton rbreguler;
        private Button btnb2;
        private Button btnb1;
        private Button btna5;
        private Button btna4;
        private Button btna3;
        private Button btna2;
        private Button btna1;
        private Button btnb3;
        private Button btnb5;
        private Button btnb4;
        private RichTextBox rtxttotal;
        private TextBox txttotal;
        private Label label4;
    }
}
