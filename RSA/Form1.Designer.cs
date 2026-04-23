namespace RSA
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
            this.pTextbox = new System.Windows.Forms.TextBox();
            this.qTextbox = new System.Windows.Forms.TextBox();
            this.eTextboxEingabe = new System.Windows.Forms.TextBox();
            this.encryptTexbox = new System.Windows.Forms.TextBox();
            this.nTextbox = new System.Windows.Forms.TextBox();
            this.mAusgabeTextbox = new System.Windows.Forms.TextBox();
            this.dAusgabeTextbox = new System.Windows.Forms.TextBox();
            this.cryptTexbox = new System.Windows.Forms.TextBox();
            this.berechnungButton1 = new System.Windows.Forms.Button();
            this.Verschlüsseln = new System.Windows.Forms.Button();
            this.PrimfaktorTextbox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.errorTextbox = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.eDivimTextboxAusgabe = new System.Windows.Forms.TextBox();
            this.aTextboxAusgabe = new System.Windows.Forms.TextBox();
            this.eModmTextboxAusgabe = new System.Windows.Forms.TextBox();
            this.mTextboxAusgabe = new System.Windows.Forms.TextBox();
            this.eTextboxAusgabe = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.bTextboxAusgabe = new System.Windows.Forms.TextBox();
            this.PrimfaktorTextbox2 = new System.Windows.Forms.TextBox();
            this.Lines = new System.Windows.Forms.TextBox();
            this.MinusFallTextBox = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.upTextbox = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.cryptRadio = new System.Windows.Forms.RadioButton();
            this.encryptRadio = new System.Windows.Forms.RadioButton();
            this.label22 = new System.Windows.Forms.Label();
            this.downTextbox = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.Zeichen_textbox = new System.Windows.Forms.TextBox();
            this.Zeichen2Textbox = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // pTextbox
            // 
            this.pTextbox.Location = new System.Drawing.Point(16, 46);
            this.pTextbox.Name = "pTextbox";
            this.pTextbox.Size = new System.Drawing.Size(177, 22);
            this.pTextbox.TabIndex = 0;
            // 
            // qTextbox
            // 
            this.qTextbox.Location = new System.Drawing.Point(16, 106);
            this.qTextbox.Name = "qTextbox";
            this.qTextbox.Size = new System.Drawing.Size(177, 22);
            this.qTextbox.TabIndex = 1;
            // 
            // eTextboxEingabe
            // 
            this.eTextboxEingabe.Location = new System.Drawing.Point(30, 218);
            this.eTextboxEingabe.Name = "eTextboxEingabe";
            this.eTextboxEingabe.Size = new System.Drawing.Size(80, 22);
            this.eTextboxEingabe.TabIndex = 2;
            // 
            // encryptTexbox
            // 
            this.encryptTexbox.Location = new System.Drawing.Point(660, 159);
            this.encryptTexbox.Multiline = true;
            this.encryptTexbox.Name = "encryptTexbox";
            this.encryptTexbox.Size = new System.Drawing.Size(253, 75);
            this.encryptTexbox.TabIndex = 3;
            // 
            // nTextbox
            // 
            this.nTextbox.Location = new System.Drawing.Point(224, 178);
            this.nTextbox.Name = "nTextbox";
            this.nTextbox.ReadOnly = true;
            this.nTextbox.Size = new System.Drawing.Size(81, 22);
            this.nTextbox.TabIndex = 4;
            this.nTextbox.TextChanged += new System.EventHandler(this.n_TextChanged);
            // 
            // mAusgabeTextbox
            // 
            this.mAusgabeTextbox.Location = new System.Drawing.Point(234, 82);
            this.mAusgabeTextbox.Name = "mAusgabeTextbox";
            this.mAusgabeTextbox.ReadOnly = true;
            this.mAusgabeTextbox.Size = new System.Drawing.Size(83, 22);
            this.mAusgabeTextbox.TabIndex = 5;
            // 
            // dAusgabeTextbox
            // 
            this.dAusgabeTextbox.Location = new System.Drawing.Point(224, 221);
            this.dAusgabeTextbox.Name = "dAusgabeTextbox";
            this.dAusgabeTextbox.ReadOnly = true;
            this.dAusgabeTextbox.Size = new System.Drawing.Size(83, 22);
            this.dAusgabeTextbox.TabIndex = 6;
            // 
            // cryptTexbox
            // 
            this.cryptTexbox.Location = new System.Drawing.Point(660, 325);
            this.cryptTexbox.Multiline = true;
            this.cryptTexbox.Name = "cryptTexbox";
            this.cryptTexbox.Size = new System.Drawing.Size(253, 82);
            this.cryptTexbox.TabIndex = 7;
            // 
            // berechnungButton1
            // 
            this.berechnungButton1.Location = new System.Drawing.Point(2, 250);
            this.berechnungButton1.Name = "berechnungButton1";
            this.berechnungButton1.Size = new System.Drawing.Size(315, 77);
            this.berechnungButton1.TabIndex = 9;
            this.berechnungButton1.Text = "Berechnen";
            this.berechnungButton1.UseVisualStyleBackColor = true;
            this.berechnungButton1.Click += new System.EventHandler(this.berechnungButton1_Click);
            // 
            // Verschlüsseln
            // 
            this.Verschlüsseln.Location = new System.Drawing.Point(660, 240);
            this.Verschlüsseln.Name = "Verschlüsseln";
            this.Verschlüsseln.Size = new System.Drawing.Size(253, 76);
            this.Verschlüsseln.TabIndex = 10;
            this.Verschlüsseln.Text = "ver-/entschlüsseln";
            this.Verschlüsseln.UseVisualStyleBackColor = true;
            this.Verschlüsseln.Click += new System.EventHandler(this.Verschlüsseln_Click);
            // 
            // PrimfaktorTextbox1
            // 
            this.PrimfaktorTextbox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.PrimfaktorTextbox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F);
            this.PrimfaktorTextbox1.Location = new System.Drawing.Point(12, 357);
            this.PrimfaktorTextbox1.Multiline = true;
            this.PrimfaktorTextbox1.Name = "PrimfaktorTextbox1";
            this.PrimfaktorTextbox1.ReadOnly = true;
            this.PrimfaktorTextbox1.Size = new System.Drawing.Size(71, 223);
            this.PrimfaktorTextbox1.TabIndex = 13;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 175);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(14, 16);
            this.label1.TabIndex = 14;
            this.label1.Text = "n";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(210, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(18, 16);
            this.label2.TabIndex = 15;
            this.label2.Text = "m";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(15, 16);
            this.label3.TabIndex = 16;
            this.label3.Text = "p";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 88);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(15, 16);
            this.label4.TabIndex = 17;
            this.label4.Text = "q";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(9, 218);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(15, 16);
            this.label5.TabIndex = 18;
            this.label5.Text = "e";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(657, 140);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(33, 16);
            this.label6.TabIndex = 19;
            this.label6.Text = "Text";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(204, 224);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(15, 16);
            this.label7.TabIndex = 20;
            this.label7.Text = "d";
            // 
            // errorTextbox
            // 
            this.errorTextbox.BackColor = System.Drawing.Color.Black;
            this.errorTextbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errorTextbox.ForeColor = System.Drawing.Color.Red;
            this.errorTextbox.Location = new System.Drawing.Point(364, 21);
            this.errorTextbox.Multiline = true;
            this.errorTextbox.Name = "errorTextbox";
            this.errorTextbox.ReadOnly = true;
            this.errorTextbox.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.errorTextbox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.errorTextbox.Size = new System.Drawing.Size(275, 272);
            this.errorTextbox.TabIndex = 22;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(323, 311);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(225, 16);
            this.label8.TabIndex = 23;
            this.label8.Text = "Erweiterten Euklidischen Algorithmus";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(26, 331);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(141, 16);
            this.label9.TabIndex = 24;
            this.label9.Text = "Primfaktorenzerlegung";
            // 
            // eDivimTextboxAusgabe
            // 
            this.eDivimTextboxAusgabe.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eDivimTextboxAusgabe.Location = new System.Drawing.Point(442, 357);
            this.eDivimTextboxAusgabe.Multiline = true;
            this.eDivimTextboxAusgabe.Name = "eDivimTextboxAusgabe";
            this.eDivimTextboxAusgabe.ReadOnly = true;
            this.eDivimTextboxAusgabe.Size = new System.Drawing.Size(60, 223);
            this.eDivimTextboxAusgabe.TabIndex = 27;
            this.eDivimTextboxAusgabe.TextChanged += new System.EventHandler(this.eDivimTextboxAusgabe_TextChanged);
            // 
            // aTextboxAusgabe
            // 
            this.aTextboxAusgabe.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.aTextboxAusgabe.Location = new System.Drawing.Point(511, 357);
            this.aTextboxAusgabe.Multiline = true;
            this.aTextboxAusgabe.Name = "aTextboxAusgabe";
            this.aTextboxAusgabe.ReadOnly = true;
            this.aTextboxAusgabe.Size = new System.Drawing.Size(60, 223);
            this.aTextboxAusgabe.TabIndex = 28;
            this.aTextboxAusgabe.TextChanged += new System.EventHandler(this.aTextboxAusgabe_TextChanged);
            // 
            // eModmTextboxAusgabe
            // 
            this.eModmTextboxAusgabe.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eModmTextboxAusgabe.Location = new System.Drawing.Point(376, 357);
            this.eModmTextboxAusgabe.Multiline = true;
            this.eModmTextboxAusgabe.Name = "eModmTextboxAusgabe";
            this.eModmTextboxAusgabe.ReadOnly = true;
            this.eModmTextboxAusgabe.Size = new System.Drawing.Size(60, 223);
            this.eModmTextboxAusgabe.TabIndex = 29;
            this.eModmTextboxAusgabe.TextChanged += new System.EventHandler(this.eModmTextboxAusgabe_TextChanged);
            // 
            // mTextboxAusgabe
            // 
            this.mTextboxAusgabe.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mTextboxAusgabe.Location = new System.Drawing.Point(310, 357);
            this.mTextboxAusgabe.Multiline = true;
            this.mTextboxAusgabe.Name = "mTextboxAusgabe";
            this.mTextboxAusgabe.ReadOnly = true;
            this.mTextboxAusgabe.Size = new System.Drawing.Size(60, 223);
            this.mTextboxAusgabe.TabIndex = 30;
            this.mTextboxAusgabe.TextChanged += new System.EventHandler(this.mTextboxAusgabe_TextChanged);
            // 
            // eTextboxAusgabe
            // 
            this.eTextboxAusgabe.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.eTextboxAusgabe.Location = new System.Drawing.Point(245, 357);
            this.eTextboxAusgabe.Multiline = true;
            this.eTextboxAusgabe.Name = "eTextboxAusgabe";
            this.eTextboxAusgabe.ReadOnly = true;
            this.eTextboxAusgabe.Size = new System.Drawing.Size(60, 223);
            this.eTextboxAusgabe.TabIndex = 31;
            this.eTextboxAusgabe.TextChanged += new System.EventHandler(this.eTextboxAusgabe_TextChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(271, 338);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(15, 16);
            this.label10.TabIndex = 32;
            this.label10.Text = "e";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(328, 338);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(18, 16);
            this.label11.TabIndex = 33;
            this.label11.Text = "m";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(389, 338);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(30, 16);
            this.label12.TabIndex = 34;
            this.label12.Text = "e/m";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(452, 338);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(38, 16);
            this.label13.TabIndex = 35;
            this.label13.Text = "e%m";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(533, 338);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(15, 16);
            this.label14.TabIndex = 36;
            this.label14.Text = "a";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(601, 338);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(15, 16);
            this.label15.TabIndex = 38;
            this.label15.Text = "b";
            // 
            // bTextboxAusgabe
            // 
            this.bTextboxAusgabe.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bTextboxAusgabe.Location = new System.Drawing.Point(577, 357);
            this.bTextboxAusgabe.Multiline = true;
            this.bTextboxAusgabe.Name = "bTextboxAusgabe";
            this.bTextboxAusgabe.ReadOnly = true;
            this.bTextboxAusgabe.Size = new System.Drawing.Size(60, 223);
            this.bTextboxAusgabe.TabIndex = 37;
            this.bTextboxAusgabe.TextChanged += new System.EventHandler(this.bTextboxAusgabe_TextChanged);
            // 
            // PrimfaktorTextbox2
            // 
            this.PrimfaktorTextbox2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.PrimfaktorTextbox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F);
            this.PrimfaktorTextbox2.Location = new System.Drawing.Point(137, 357);
            this.PrimfaktorTextbox2.Multiline = true;
            this.PrimfaktorTextbox2.Name = "PrimfaktorTextbox2";
            this.PrimfaktorTextbox2.ReadOnly = true;
            this.PrimfaktorTextbox2.Size = new System.Drawing.Size(57, 223);
            this.PrimfaktorTextbox2.TabIndex = 40;
            this.PrimfaktorTextbox2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // Lines
            // 
            this.Lines.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Lines.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F);
            this.Lines.Location = new System.Drawing.Point(89, 357);
            this.Lines.Multiline = true;
            this.Lines.Name = "Lines";
            this.Lines.ReadOnly = true;
            this.Lines.Size = new System.Drawing.Size(42, 223);
            this.Lines.TabIndex = 41;
            this.Lines.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // MinusFallTextBox
            // 
            this.MinusFallTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinusFallTextBox.Location = new System.Drawing.Point(244, 586);
            this.MinusFallTextBox.Multiline = true;
            this.MinusFallTextBox.Name = "MinusFallTextBox";
            this.MinusFallTextBox.ReadOnly = true;
            this.MinusFallTextBox.Size = new System.Drawing.Size(393, 34);
            this.MinusFallTextBox.TabIndex = 42;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(949, 18);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(61, 624);
            this.label16.TabIndex = 44;
            this.label16.Text = "A -->\r\nB -->\r\nC -->\r\nD -->\r\nE -->\r\nF -->\r\nG -->\r\nH -->\r\n I -->\r\nJ -->\r\nK -->\r\nL -" +
    "->\r\nM -->\r\nN -->\r\nO -->\r\nP -->\r\nQ -->\r\nR -->\r\nS -->\r\nT -->\r\nU -->\r\nV -->\r\nW -->\r" +
    "\nX -->\r\nY -->\r\nZ -->";
            // 
            // upTextbox
            // 
            this.upTextbox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.upTextbox.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.upTextbox.Location = new System.Drawing.Point(1005, 18);
            this.upTextbox.Multiline = true;
            this.upTextbox.Name = "upTextbox";
            this.upTextbox.ReadOnly = true;
            this.upTextbox.Size = new System.Drawing.Size(57, 624);
            this.upTextbox.TabIndex = 45;
            this.upTextbox.TextChanged += new System.EventHandler(this.upTextbox_TextChanged);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(204, 178);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(14, 16);
            this.label19.TabIndex = 51;
            this.label19.Text = "n";
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(29, 178);
            this.textBox5.Name = "textBox5";
            this.textBox5.ReadOnly = true;
            this.textBox5.Size = new System.Drawing.Size(81, 22);
            this.textBox5.TabIndex = 50;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(9, 146);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(135, 16);
            this.label20.TabIndex = 52;
            this.label20.Text = "öffentlicher Schlüssel:";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(201, 146);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(116, 16);
            this.label21.TabIndex = 53;
            this.label21.Text = "privater Schlüssel:";
            // 
            // cryptRadio
            // 
            this.cryptRadio.AutoSize = true;
            this.cryptRadio.Location = new System.Drawing.Point(660, 413);
            this.cryptRadio.Name = "cryptRadio";
            this.cryptRadio.Size = new System.Drawing.Size(127, 20);
            this.cryptRadio.TabIndex = 55;
            this.cryptRadio.TabStop = true;
            this.cryptRadio.Text = "Verschlüsselung";
            this.cryptRadio.UseVisualStyleBackColor = true;
            this.cryptRadio.CheckedChanged += new System.EventHandler(this.cryptRadio_CheckedChanged);
            // 
            // encryptRadio
            // 
            this.encryptRadio.AutoSize = true;
            this.encryptRadio.Location = new System.Drawing.Point(793, 413);
            this.encryptRadio.Name = "encryptRadio";
            this.encryptRadio.Size = new System.Drawing.Size(125, 20);
            this.encryptRadio.TabIndex = 56;
            this.encryptRadio.TabStop = true;
            this.encryptRadio.Text = "Entschlüsselung";
            this.encryptRadio.UseVisualStyleBackColor = true;
            this.encryptRadio.CheckedChanged += new System.EventHandler(this.encryptRadio_CheckedChanged);
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(1068, 21);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(59, 624);
            this.label22.TabIndex = 57;
            this.label22.Text = "a -->\r\nb -->\r\nc -->\r\nd -->\r\ne -->\r\nf -->\r\ng -->\r\nh -->\r\n i -->\r\nj -->\r\nk -->\r\nl -" +
    "->\r\nm -->\r\nn -->\r\no -->\r\np -->\r\nq -->\r\nr -->\r\ns -->\r\nt -->\r\nu -->\r\nv -->\r\nw -->\r" +
    "\nx -->\r\ny -->\r\nz -->";
            // 
            // downTextbox
            // 
            this.downTextbox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.downTextbox.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.downTextbox.Location = new System.Drawing.Point(1133, 27);
            this.downTextbox.Multiline = true;
            this.downTextbox.Name = "downTextbox";
            this.downTextbox.ReadOnly = true;
            this.downTextbox.Size = new System.Drawing.Size(57, 621);
            this.downTextbox.TabIndex = 58;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(1198, 18);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(59, 624);
            this.label17.TabIndex = 59;
            this.label17.Text = "  → \r\n! → \r\n\" → \r\n# → \r\n$ → \r\n% → \r\n& → \r\n\' → \r\n( → \r\n) → \r\n* → \r\n+ → \r\n, → \r\n- →" +
    " \r\n. → \r\n/ → \r\n0 → \r\n1 → \r\n2 → \r\n3 → \r\n4 → \r\n5 → \r\n6 → \r\n7 → \r\n8 → \r\n9 → \r\n";
            // 
            // Zeichen_textbox
            // 
            this.Zeichen_textbox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Zeichen_textbox.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.Zeichen_textbox.Location = new System.Drawing.Point(1263, 27);
            this.Zeichen_textbox.Multiline = true;
            this.Zeichen_textbox.Name = "Zeichen_textbox";
            this.Zeichen_textbox.ReadOnly = true;
            this.Zeichen_textbox.Size = new System.Drawing.Size(57, 621);
            this.Zeichen_textbox.TabIndex = 60;
            // 
            // Zeichen2Textbox
            // 
            this.Zeichen2Textbox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Zeichen2Textbox.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.Zeichen2Textbox.Location = new System.Drawing.Point(1394, 25);
            this.Zeichen2Textbox.Multiline = true;
            this.Zeichen2Textbox.Name = "Zeichen2Textbox";
            this.Zeichen2Textbox.ReadOnly = true;
            this.Zeichen2Textbox.Size = new System.Drawing.Size(57, 408);
            this.Zeichen2Textbox.TabIndex = 62;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(1326, 27);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(62, 408);
            this.label18.TabIndex = 61;
            this.label18.Text = ": → \r\n; → \r\n< → \r\n= → \r\n> → \r\n? → \r\n@ → \r\n[ → \r\n\\ → \r\n] → \r\n^ → \r\n_ → \r\n` → \r\n{ →" +
    " \r\n| → \r\n} → \r\n~ → ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1199, 721);
            this.Controls.Add(this.Zeichen2Textbox);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.Zeichen_textbox);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.downTextbox);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.encryptRadio);
            this.Controls.Add(this.cryptRadio);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.upTextbox);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.MinusFallTextBox);
            this.Controls.Add(this.Lines);
            this.Controls.Add(this.PrimfaktorTextbox2);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.bTextboxAusgabe);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.eTextboxAusgabe);
            this.Controls.Add(this.mTextboxAusgabe);
            this.Controls.Add(this.eModmTextboxAusgabe);
            this.Controls.Add(this.aTextboxAusgabe);
            this.Controls.Add(this.eDivimTextboxAusgabe);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.errorTextbox);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.PrimfaktorTextbox1);
            this.Controls.Add(this.Verschlüsseln);
            this.Controls.Add(this.berechnungButton1);
            this.Controls.Add(this.cryptTexbox);
            this.Controls.Add(this.dAusgabeTextbox);
            this.Controls.Add(this.mAusgabeTextbox);
            this.Controls.Add(this.nTextbox);
            this.Controls.Add(this.encryptTexbox);
            this.Controls.Add(this.eTextboxEingabe);
            this.Controls.Add(this.qTextbox);
            this.Controls.Add(this.pTextbox);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox pTextbox;
        private System.Windows.Forms.TextBox qTextbox;
        private System.Windows.Forms.TextBox eTextboxEingabe;
        private System.Windows.Forms.TextBox encryptTexbox;
        private System.Windows.Forms.TextBox nTextbox;
        private System.Windows.Forms.TextBox mAusgabeTextbox;
        private System.Windows.Forms.TextBox dAusgabeTextbox;
        private System.Windows.Forms.TextBox cryptTexbox;
        private System.Windows.Forms.Button berechnungButton1;
        private System.Windows.Forms.Button Verschlüsseln;
        private System.Windows.Forms.TextBox PrimfaktorTextbox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox errorTextbox;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox eDivimTextboxAusgabe;
        private System.Windows.Forms.TextBox aTextboxAusgabe;
        private System.Windows.Forms.TextBox eModmTextboxAusgabe;
        private System.Windows.Forms.TextBox mTextboxAusgabe;
        private System.Windows.Forms.TextBox eTextboxAusgabe;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox bTextboxAusgabe;
        private System.Windows.Forms.TextBox PrimfaktorTextbox2;
        private System.Windows.Forms.TextBox Lines;
        private System.Windows.Forms.TextBox MinusFallTextBox;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox upTextbox;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.RadioButton cryptRadio;
        private System.Windows.Forms.RadioButton encryptRadio;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox downTextbox;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox Zeichen_textbox;
        private System.Windows.Forms.TextBox Zeichen2Textbox;
        private System.Windows.Forms.Label label18;
    }
}

