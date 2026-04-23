using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Numerics;

namespace RSA
{
    public partial class Form1 : Form
    {
        // Zwischenspeicher für Schlüsseldaten (e, n, d)
        public static long[] Keys = new long[3]; // e, n, d
        private bool AreKeyFound = false;
        public static long[] alphapet = new long[28];
        public Form1()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void n_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Initialisiert die dynamische Ausgabetabelle für den erweiterten Euklidischen Algorithmus.
            // Erstelle die TextBoxen
            // Setze initiale Positionen der oberen TextBoxen (basierend auf den angegebenen Koordinaten)
            eTextboxAusgabe.Location = new Point(245, 357);
            mTextboxAusgabe.Location = new Point(310, 357);
            eDivimTextboxAusgabe.Location = new Point(376, 357);
            eModmTextboxAusgabe.Location = new Point(442, 357);
            aTextboxAusgabe.Location = new Point(511, 357);
            bTextboxAusgabe.Location = new Point(577, 357);

            // Erstelle ein TableLayoutPanel für die 6 oberen TextBoxen
            TableLayoutPanel tablePanel = new TableLayoutPanel();
            tablePanel.ColumnCount = 6;
            tablePanel.RowCount = 1;
            tablePanel.AutoSize = true;
            tablePanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tablePanel.Dock = DockStyle.None; // Nicht docken, um manuelle Positionierung zu erlauben
            tablePanel.Location = new Point(180, 290); // Startposition des Layout-Panels für die Tabelle
            this.Controls.Add(tablePanel);

            // Füge die TextBoxen zum Panel hinzu
            tablePanel.Controls.Add(eTextboxAusgabe, 0, 0);
            tablePanel.Controls.Add(mTextboxAusgabe, 1, 0);
            tablePanel.Controls.Add(eDivimTextboxAusgabe, 2, 0);
            tablePanel.Controls.Add(eModmTextboxAusgabe, 3, 0);
            tablePanel.Controls.Add(aTextboxAusgabe, 4, 0);
            tablePanel.Controls.Add(bTextboxAusgabe, 5, 0);

            // Setze Multiline für alle oberen TextBoxen
            eTextboxAusgabe.Multiline = true;
            mTextboxAusgabe.Multiline = true;
            eDivimTextboxAusgabe.Multiline = true;
            eModmTextboxAusgabe.Multiline = true;
            aTextboxAusgabe.Multiline = true;
            bTextboxAusgabe.Multiline = true;

            // Untere TextBox (MinusFallTextBox) positionieren
            MinusFallTextBox.Multiline = true;
            MinusFallTextBox.Dock = DockStyle.None; // Nicht docken, um manuell zu positionieren
            MinusFallTextBox.Location = new Point(180, tablePanel.Bottom + 5); // 10 Pixel Abstand unter dem Panel, links ausgerichtet
            MinusFallTextBox.Width = tablePanel.Width; // Optional: Breite an Panel anpassen
            this.Controls.Add(MinusFallTextBox);

            // Event für dynamische Anpassung: Wenn Panel-Größe ändert, verschiebe untere TextBox
            tablePanel.SizeChanged += (s, args) =>
            {
                MinusFallTextBox.Top = tablePanel.Bottom + 5; // Automatisch anpassen
            };

        }
        void Cleaner()

        {
            // das nicht irgendwas drinnen steht
            errorTextbox.Clear();
            eTextboxAusgabe.Clear();
            mTextboxAusgabe.Clear();
            eDivimTextboxAusgabe.Clear();
            eModmTextboxAusgabe.Clear();
            aTextboxAusgabe.Clear();
            bTextboxAusgabe.Clear();
            nTextbox.Clear() ;
            mAusgabeTextbox.Clear();
            dAusgabeTextbox.Clear();
            PrimfaktorTextbox1.Clear();
            PrimfaktorTextbox2.Clear();
            Lines.Clear();
            MinusFallTextBox.Clear();



        }
        // schaut ob ein Fehler in der Eingabe ist
        bool handleError(long p, long q, long e)
        {
           
            bool hasError = false;
            //wenn p dann...
            if (p == 0)
            {
                errorTextbox.AppendText("fehler bei p" + Environment.NewLine);
                errorTextbox.AppendText("Vorrausetzung:" + Environment.NewLine);
                errorTextbox.AppendText("Primzahl(2,3,5,7...)" + Environment.NewLine);
                errorTextbox.AppendText(Environment.NewLine);
                errorTextbox.AppendText(Environment.NewLine);
                hasError = true;


            }
                //wenn q = 0 dann...
            if (q == 0)
            {
                errorTextbox.AppendText("fehler bei q" + Environment.NewLine);
                errorTextbox.AppendText("Vorrausetzung:" + Environment.NewLine);
                errorTextbox.AppendText("Primzahl(2,3,5,7...)" + Environment.NewLine);
                errorTextbox.AppendText(Environment.NewLine);
                errorTextbox.AppendText(Environment.NewLine);
                hasError = true;

            }
            // Q is invalid

            
            // e ist falsch::
            if (e == 0)
            {
                errorTextbox.AppendText("fehler bei e" + Environment.NewLine);
                errorTextbox.AppendText("Vorrausetzung:" + Environment.NewLine);
                errorTextbox.AppendText("Zahl >1, teilerfremd zu m, e < m" + Environment.NewLine);
                errorTextbox.AppendText("Primzahl(2,3,5,7...)" + Environment.NewLine);


                // E is invalid
            }
            long m = (p - 1) * (q - 1); // Correct φ(n)
            // wenn man zu inkompetent ist um e zu wählen 
            if (!CheckPrimfaktoren(e, m))
            {
                errorTextbox.AppendText("Fehler: e ist ein Primfaktor von m" + Environment.NewLine);
                hasError = true;
            }
            if (e >= m)
            {
                errorTextbox.AppendText("Fehler bei e: e muss kleiner als m sein" + Environment.NewLine);
                errorTextbox.AppendText(Environment.NewLine);
                errorTextbox.AppendText(Environment.NewLine);
                hasError = true;
            }
            // wenn die anderen werte passen aber e nicht

            if ((p != 0 && q != 0))
            {

               // long m = (p - 1) * (q - 1); // Correct φ(n)
                long n = (p) * (q); // Correct φ(n)
                mAusgabeTextbox.Text = m.ToString();
                nTextbox.Text = n.ToString();
                
                 if (Gcd(e, m) != 1)
                {
                    errorTextbox.AppendText("Fehler bei e: Nicht teilerfremd zu m" + Environment.NewLine);
                    // Vorschlag generieren
                    errorTextbox.AppendText("Vorschlag: z.B. " + RandomE(q, p) + Environment.NewLine);
                    errorTextbox.AppendText(Environment.NewLine);
                    errorTextbox.AppendText(Environment.NewLine);
                    hasError = true;
                }
               
            }
            

                return !hasError; // Return true if no errors
        }

        //um sich die Primzahlzerlegung zu sparen
        private long Gcd(long a, long b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                long t = b;
                b = a % t;
                a = t;
            }
            return a;
        }
        // Vorschlag für ein geeignetes e
        long RandomE(long q, long p)
        {
            if (p <= 1 || q <= 1) return 3; // Fallback for invalid

            long m = (p - 1) * (q - 1);
            Random rnd = new Random();
            long eCandidate = rnd.Next(2, (int)m);

            while (!CheckPrimeNumbers(eCandidate) || Gcd(eCandidate, m) != 1)
            {
                eCandidate = rnd.Next(2, (int)m);//random
            }

            return eCandidate;
        }
        private void berechnungButton1_Click(object sender, EventArgs e)
        {
            
            Cleaner();
            
            long intP = CheckInput(pTextbox.Text);//zu erst wird p geprüft
            long intQ = 0;
            long intE = 0;
            if (intP!=0)
            {// und wenn p passt wird q geprüft
                intQ = CheckInput(qTextbox.Text);
                if(intQ != 0)
                {
                    // und wenn q passt wird e geprüft
                    intE = CheckInput(eTextboxEingabe.Text);
                }
                
            }
            
            long intN, intM;

            if (handleError(intP, intQ, intE))// wenn alles passt
            {
                
                intN = intP * intQ;//n = p*q
                intM = (intP - 1) * (intQ - 1);//m = (p-1)*(q-1)
                mAusgabeTextbox.Text = intM.ToString();//m in Textbox ausgeben
                nTextbox.Text = intN.ToString();
                
                    long d = erwtEuklidischenAlgmorithmus(intE, intM);// d wird berechnet
                    if (d != 0)//wenn d kein fehler hat
                {
                        dAusgabeTextbox.Text = d.ToString();  // Asugabe von d
                       //Speicherung der Schlüssel
                    Keys[0] = intE; // e
                        Keys[1] = intN; // n
                        Keys[2] = d;    // d
                        AreKeyFound = true;
                    }
                    else
                    {
                    //wenn immer noch was falsch ist
                        errorTextbox.Text = "Fehler bei e: (Nicht teilerfremd zu m)";
                    }
                

            }
            //break;
            else
            {
                AreKeyFound = false;
                // wenn keine Keys gefunden wurden
            }



            //break;
        }

        // Ausgabe der Tabelle für beide Phasen des erweiterten Euklidischen Algorithmus
        void AusgabeEuklidTabelle(long eODa, long mODb, double eDivim, long eModm, bool erste, bool Phase)
        {
            if (!Phase)// wenn es die erste Phase des Euklidischen Algorithmus ist
            {

                if (!erste)
                {
                    eTextboxAusgabe.AppendText(Environment.NewLine + "------" + Environment.NewLine);
                    mTextboxAusgabe.AppendText(Environment.NewLine + "------" + Environment.NewLine);
                    eDivimTextboxAusgabe.AppendText(Environment.NewLine + "------" + Environment.NewLine);
                    eModmTextboxAusgabe.AppendText(Environment.NewLine + "------" + Environment.NewLine);
                }

                eTextboxAusgabe.AppendText(eODa.ToString());
                // eTextboxAusgabe.AppendText("------");
                mTextboxAusgabe.AppendText(mODb.ToString());
                //mTextboxAusgabe.AppendText("------");
                eDivimTextboxAusgabe.AppendText(eDivim.ToString());
                //eDivimTextboxAusgabe.AppendText("------");
                eModmTextboxAusgabe.AppendText(eModm.ToString());
                // eModmTextboxAusgabe.AppendText("------");
            }
            else
            {
                if (!erste)
                {
                    aTextboxAusgabe.AppendText(Environment.NewLine + "------" + Environment.NewLine);
                    bTextboxAusgabe.AppendText(Environment.NewLine + "------" + Environment.NewLine);
                }

                aTextboxAusgabe.AppendText(eODa.ToString());
                //aTextboxAusgabe.AppendText("------");
                bTextboxAusgabe.AppendText(mODb.ToString());
                //bTextboxAusgabe.AppendText("------");

            }
        }
        long erwtEuklidischenAlgmorithmus(long e, long m)
        {
            eTextboxAusgabe.Clear();
            mTextboxAusgabe.Clear();
            eDivimTextboxAusgabe.Clear();
            eModmTextboxAusgabe.Clear();
            aTextboxAusgabe.Clear();
            bTextboxAusgabe.Clear();


            //Stack für die Divisionen von e und m ( LIFO Prinzip( zeimlich praktisch hier))
            Stack<long> EmDivision = new Stack<long>();
            long tempE = 0, tempB = 0, a = 0, b = 1, originalM = m, division, rest;// a ist immer 0 und b immer 1 am Anfang

            //dblDivision = Math.Floor(dblDivision);
            bool first = true, zweitePhase = false;
            while (e % m != 0)
            {
                // AusgabeEuklidTabelle(e, m,dblDivision, e % m,first,false);

                division = e / m;
                rest = e % m;
                AusgabeEuklidTabelle(e, m, division, rest, first, false);
                first = false;
                EmDivision.Push(division);
                tempE = m;
                m = rest;// das nächste m ist das alte e % m
                e = tempE;// das nächste e ist das alte m
                //dblrDivision = Math.Floor(dblDivision);

            }
            if (m != 1) // Wenn m != 1 existiert kein multiplikatives Inverses
            {
                MessageBox.Show("e und m sind nicht teilerfremd!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0; // Kein multiplikatives Inverses existiert
            }
            b = m;
            first = true;
            while (EmDivision.Count > 0)
            {
                AusgabeEuklidTabelle(a, b, 0, 0, first, true);
                first = false;
                tempB = b;
                b = a - (EmDivision.Pop() * b);
                a = tempB;

            }

            
            if (a < 0)// wenns minus ist dann wird m dazu addiert
            {
                MinusFallTextBox.AppendText("d = (- a) + m = "+ a.ToString()+" + " + originalM.ToString()+" = ");
                a += originalM;
                MinusFallTextBox.AppendText(a.ToString());

            }
            // dAusgabeTextbox.Text = a.ToString();
            return a;
        }
        void AusgabePrim(long x,long Faktor)// Primfaktorenzerlegung
        {
            PrimfaktorTextbox1.AppendText(x + Environment.NewLine);
            PrimfaktorTextbox2.AppendText(Faktor + Environment.NewLine);
        }
        bool CheckPrimfaktoren(long e, long m)// schaut ob e ein Primfaktor von m ist
        {
            PrimfaktorTextbox1.Clear();
            PrimfaktorTextbox2.Clear();
            Lines.Clear();
            long originalM = m;
            if (e == m || e > m)//e darf nicht gleich m sein
            {
                MessageBox.Show("erm e darf nicht größer oder gleich wie m sein!?", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            // List<int> primfaktoren = new List<int>();//Liste der Primfaktoren von m
            long i = 2;//erster Primzahl
            long counter = 0;
            while (i * i <= m) //Math.Sqrt(m))//bis √e zu suchen, daweil jeder größe Faktor durch einen kleineren Faktor ergänzt werden müsste (der bereits gefunden wurde)
            {
                while (m % i == 0)//solange i ein Faktor von m ist
                {
                    AusgabePrim(m, i);
                    counter++;
                    if (i == e)// e ein Primfaktor von m is
                    {
                        MessageBox.Show("Leider ist " + e + " (e) ein Primfaktor von " + originalM + " (m)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                        //m /= i;
                    }
                        m /= i;//nächster Faktor
                    
                    //primfaktoren.Add(i);//Faktor zu Liste hinzufügen

                }
                i++;//nächste Zahl
            }
            //wenn m selbst eine Primzahl ist und diese Primzahl e ist
            for(int j = 0;j <= counter;j++)
            {
                Lines.AppendText(" | "+Environment.NewLine);
            }
            if (m > 1)
            {
                //asugabe:
                PrimfaktorTextbox1.AppendText(m + Environment.NewLine);
                PrimfaktorTextbox2.AppendText(1 + Environment.NewLine);
            }
            return true; // Kein verbotener Primfaktor gefunden
        }
        long CheckInput(string input)
        {

            // Validierung der numerischen Eingabe
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Bitte gib einen Wert ein!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorTextbox.AppendText("Leere Texboxen...und leere Ausgabe... " + Environment.NewLine);
                return 0;
            }

            if (!Int32.TryParse(input, out int x))
            {
                MessageBox.Show($"\"{input}\" ... bitte eine ZAHL eingeben!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorTextbox.AppendText("Keine Zahl eingeben!" + Environment.NewLine);
                return 0;
            }

            if (x < 2)
            {
                MessageBox.Show($"{x} ist keine gültige Zahl >= 2!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorTextbox.AppendText("Keine gültige Zahl eingeben!" + Environment.NewLine);
                return 0;
            }

            if (!CheckPrimeNumbers(x))
            {
                MessageBox.Show($"{x} ist KEINE PRIMZAHL!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorTextbox.AppendText("Auf Primzahl achten?!" + Environment.NewLine);
                return 0;
            }

            return x;
        }
        bool CheckPrimeNumbers(long x)
        {
            // wenns keine Primzahl ist
            /*
             * 
                Wenn eine Zahl x einen Teiler hat, muss mindestens einer der Teiler ≤ √x sein.
                Beispiel: Bei 100 ist 10 die Quadratwurzel. Alle Teilerpaare (2,50), (4,25), (5,20), (10,10) enthalten mindestens einen Teiler ≤ 10.
                Daher müssen wir nur bis √x prüfen, was die Effizienz erheblich steigert.
             */
            if (x < 2) return false;
            if (x == 2 || x == 3) return true;
            if (x % 2 == 0 || x % 3 == 0) return false;
            for (long i = 5; i * i <= x; i += 6)
            {
                if (x % i == 0 || x % (i + 2) == 0) return false;
            }
            return true;
        }
        void alphabetCreater(long e, long n)
        {
            // ausgabe von der Legende oder so
            for (char c = 'A'; c <= 'Z'; c++)
            {
                long val = (long)c - 38;
                if (val == 52)
                {
                    upTextbox.AppendText((ModPow(val, e, n)).ToString());
                }
                else
                {
                    upTextbox.AppendText((ModPow(val, e, n)).ToString() + Environment.NewLine);

                }
                //upTextbox.AppendText((ModPow(val, e, n)).ToString() + Environment.NewLine);
            }
            for (char c = 'a'; c <= 'z'; c++)
            {
                long val = (long)c - 96;
                if(val == 26)
                {
                    downTextbox.AppendText((ModPow(val, e, n)).ToString());
                }
                else
                    {
                    downTextbox.AppendText((ModPow(val, e, n)).ToString() + Environment.NewLine);

                }
                
            }
            for (char c = (char)32; c <= (char)126; c++)
            {
                if (c >= 'A' && c <= 'Z') continue; // Skip uppercase
                if (c >= 'a' && c <= 'z') continue;
               // long m = Demetrification(c);
               
                    long val = 0;
                // Abbildung von ASCII-Zeichen auf den internen Wertebereich
                if (c == 32)
                    {
                        val = 53;//Leerzeichen

                    }
                    else if (c >= 48 && c <= 57)
                    {
                        val += 6;//54-63

                    }
                    else if (c >= 33 && c <= 47)
                    {
                        val += 31;//64-78
                    }
                    else if (c >= 58 && c <= 64)
                    {

                        val += 21;//79-85
                    }
                    else if (c >= 91 && c <= 96)
                    {

                        val -= 5;//86-91
                    }
                    else
                    {

                        val -=31;
                    }
                    //long val = (long)c - 96;
                    long enc = ModPow(val, e, n);
                    if(c <= 57)
                    {
                        if(c == 57)
                        {
                           Zeichen_textbox.AppendText(enc.ToString());
                        }
                        else
                        {
                            Zeichen_textbox.AppendText(enc + Environment.NewLine);
                        }
                        
                    }
                    else
                    {
                        if(c == 126)
                        {
                            Zeichen2Textbox.AppendText(enc.ToString());
                        }
                        else
                        {
                            Zeichen2Textbox.AppendText(enc + Environment.NewLine);
                        }
                            
                    }
                   // Zeichen_textbox.AppendText( enc + Environment.NewLine);
                    //Zeichen_textbox.AppendText(c + " → " + Environment.NewLine);
                    //long enc = ModPow(m, e, n);

                    //label17.Text += c + " → " + Environment.NewLine;
                
            }
        }
        // Modulare Exponentiation (Square-and-Multiply) für stabile Berechnung
        private long ModPow(long @base, long exp, long mod)
        {
            if (mod == 1) return 0;  // Jede Zahl mod 1 ist 0

            @base %= mod;
            long result = 1;

            while (exp > 0)
            {
                // Wenn exp ungerade ist
                if ((exp & 1) == 1)
                {
                    result = (result * @base) % mod;
                }

                exp >>= 1;  // exp durch 2 teilen
                @base = (@base * @base) % mod;
            }

            return result;
        }
        private void Verschlüsseln_Click(object sender, EventArgs e)
        {
            
            long intE = Keys[0];
            long intN = Keys[1];
            long intD = Keys[2];
            upTextbox.Clear();
             downTextbox.Clear();
            //bool ok = true;
            if (!AreKeyFound)// sind schon key da
            {
                errorTextbox.AppendText("Keine gültigen Schlüssel vorhanden" + Environment.NewLine);
                MessageBox.Show("Zuerst müssen gültige Schlüssel generiert werden!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            bool ok = true;
            if (cryptRadio.Checked)
            {
                cryptTexbox.Clear();
                string strText = encryptTexbox.Text;
                if (string.IsNullOrWhiteSpace(strText))// wenn nichts drinnen steht dann soll Fehler kommen
                {
                    MessageBox.Show("Gib etwas zum Verschlüsseln ein!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    
                    return;
                }

                foreach (char c in strText)
                {
                    if (!handleError((long)c))// wird  alles geprüft
                    {
                        ok = false;
                    }// false für Text-Validierung
                }
                long nlaengeT = strText.Length;//lengthWithoutSpaces(strKey);
                long[] text = Metrification(strText, nlaengeT);
                //string[] Code = new string[nlaengeT];
                if (ok && text.Length > 0)
                {
                    for (int i = 0; i < nlaengeT; i++)
                    {
                        long v = 0;
                        v = ModPow(text[i], intE, intN);
                        //if()
                        //v = (((long)Math.Pow(text[i], intE)) % intN);

                        cryptTexbox.AppendText(v.ToString() + " ");
                    }
                    alphabetCreater(intE, intN);
                }
            }


            else if (encryptRadio.Checked)
            {
                
                string strText = encryptTexbox.Text;
                
                if (string.IsNullOrWhiteSpace(strText))
                {
                    MessageBox.Show("Gib etwas zum Entschlüsseln ein!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string[] codes = strText.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
                // Verschlüsselung: c = (m^e) mod n
                // long v = 1;
                foreach (string s in codes)
                {
                    if (string.IsNullOrWhiteSpace(s)) continue;
                    long c;
                    if (!long.TryParse(s, out c))
                    {
                        MessageBox.Show("Ungültiger Code: " + s, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        ok = false;
                        break;
                    }
                    long v = ModPow(c, intD, intN);
                    char ch = Demetrification(v);// entcoden
                    if (ch == '?')
                    {
                        MessageBox.Show("Ungültiger Wert nach Entschlüsselung: " + v, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        ok = false;
                        break;
                    }
                    cryptTexbox.AppendText(ch.ToString());
                }
                if (ok)
                {
                    alphabetCreater(intE, intN);
                }

            }
            else
            {
                // Kein Modus ausgewählt
                errorTextbox.Text = "Fehler: Wähle Anwendungsmethode";
            }


        }
        
                        
        // Kodiert Zeichen in den internen Zahlenraum
        private long[] Metrification(string input, long length)
        {
            long[] output = new long[length];

            for (int i = 0; i < length; i++)
            {
                // while( output.Length != )

                output[i] = input[i];


                if (handleError(output[i]))

                {

                    // Abbildung auf den definierten Wertebereich
                    if (output[i] >= 97 && output[i] <= 122)
                    {
                        output[i]-= 96;// 1-26
                    }
                    else if (output[i] >= 65 && output[i] <= 90)
                    {
                        output[i] -= 38; //27 - 52


                    }
                    else if (output[i] == 32)
                    {
                        output[i] = 53;//Leerzeichen

                    }
                    else if (output[i] >= 48 && output[i] <= 57)
                    {
                        output[i] += 6;//54-63

                    }
                    else if (output[i] >= 33 && output[i] <= 47)
                    {
                        output[i] += 31;//64-78
                    }
                    else if (output[i] >= 58 && output[i] <= 64)
                    {

                        output[i] += 21;//79-85
                    }
                    else if (output[i] >= 91 && output[i] <= 96)
                    {

                        output[i] -= 5;//86-91
                    }
                    else
                    {

                        output[i] -= 31;
                    }
                }
                else
                {

                    return new long[0];// leerer Array beim zurückgeben
                }


            }
            return output;


        }
        // Inverse Abbildung in Zeichen
        private char Demetrification(long num)
        {
            if (num >= 1 && num <= 26) return (char)(num + 96);
            if (num >= 27 && num <= 52) return (char)(num + 38);
            if (num == 53) return ' ';
            if (num >= 54 && num <= 63) return (char)(num - 6);
            if (num >= 64 && num <= 78) return (char)(num - 31);
            if (num >= 79 && num <= 85) return (char)(num - 21);
            if (num >= 86 && num <= 91) return (char)(num + 5);
            return '?'; // Ungültig
        }
        bool handleError(long buchstabe)
        {
            // Validierung der Eingabezeichen
            try
            {
                
                if (!AreKeyFound)
                {
                    errorTextbox.Text = "Zuerst muss eine Tabelle gezeichnet werden!!!";
                    return false; // Beende die Methode, wenn die Tabelle nicht initialisiert ist
                }
                else
                {
                    // ASCII-Bereich 32..127 wird akzeptiert
                    if ((buchstabe >= 32 && buchstabe <= 127)) //|| buchstabe == 45 || buchstabe == 46 || buchstabe == 32)
                    {
                        // Gültige Zeichen für Text: Großbuchstaben A-Z, -, ., Leerzeichen
                       // error_textbox.Text = "";
                        return true;
                    }
                   // else if ((buchstabe >= 97 && buchstabe <= 122)) //|| buchstabe == 45 || buchstabe == 46 || buchstabe == 32)
                    //{
                        // Gültige Zeichen für Schlüssel: Zahlen 0-9
                       // error_textbox.Text = "";
                   //    KleinerBuchstabe = true;
                  ///      return true;
                  //  }
                    else
                    {
                        throw new ArgumentException("Ungültige Sonderzeichen sind nicht erlaubt");
                        //return false;

                    }
                }

            }
            catch (ArgumentException ex)
            {

                errorTextbox.Text = "Fehler: " + ex.Message;
                return false;

            }
        }
        private void EuklidTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        // DAS SICH DIE TEXTBOXEN DYNAMISCH ANPASSEN
        private void eTextboxAusgabe_TextChanged(object sender, EventArgs e)
        {

            // Use fully qualified name to resolve ambiguity
            System.Windows.Forms.TextBox tb = sender as System.Windows.Forms.TextBox;
            if (tb == null) return;

            // Berechne die benötigte Höhe
            using (Graphics g = tb.CreateGraphics())
            {
                int width = tb.ClientSize.Width;
                SizeF size = g.MeasureString(tb.Text + " ", tb.Font);

                int newHeight = (int)size.Height + tb.Margin.Vertical + 20;
                tb.Height = Math.Max(newHeight, 30);
            }

        }

        private void mTextboxAusgabe_TextChanged(object sender, EventArgs e)
        {
            // Use fully qualified name to resolve ambiguity
            System.Windows.Forms.TextBox tb = sender as System.Windows.Forms.TextBox;
            if (tb == null) return;

            // Berechne die benötigte Höhe
            using (Graphics g = tb.CreateGraphics())
            {
                int width = tb.ClientSize.Width;
                SizeF size = g.MeasureString(tb.Text + " ", tb.Font);

                int newHeight = (int)size.Height + tb.Margin.Vertical + 20;
                tb.Height = Math.Max(newHeight, 30);
            }
        }

        private void eModmTextboxAusgabe_TextChanged(object sender, EventArgs e)
        {
            // Use fully qualified name to resolve ambiguity
            System.Windows.Forms.TextBox tb = sender as System.Windows.Forms.TextBox;
            if (tb == null) return;

            // Berechne die benötigte Höhe
            using (Graphics g = tb.CreateGraphics())
            {
                int width = tb.ClientSize.Width;
                SizeF size = g.MeasureString(tb.Text + " ", tb.Font);

                int newHeight = (int)size.Height + tb.Margin.Vertical + 20;
                tb.Height = Math.Max(newHeight, 30);
            }
        }

        private void eDivimTextboxAusgabe_TextChanged(object sender, EventArgs e)
        {
            // Use fully qualified name to resolve ambiguity
            System.Windows.Forms.TextBox tb = sender as System.Windows.Forms.TextBox;
            if (tb == null) return;

            // Berechne die benötigte Höhe
            using (Graphics g = tb.CreateGraphics())
            {
                int width = tb.ClientSize.Width;
                SizeF size = g.MeasureString(tb.Text + " ", tb.Font);

                int newHeight = (int)size.Height + tb.Margin.Vertical + 20;
                tb.Height = Math.Max(newHeight, 30);
            }
        }

        private void aTextboxAusgabe_TextChanged(object sender, EventArgs e)
        {
            // Use fully qualified name to resolve ambiguity
            System.Windows.Forms.TextBox tb = sender as System.Windows.Forms.TextBox;
            if (tb == null) return;

            // Berechne die benötigte Höhe
            using (Graphics g = tb.CreateGraphics())
            {
                int width = tb.ClientSize.Width;
                SizeF size = g.MeasureString(tb.Text + " ", tb.Font);

                int newHeight = (int)size.Height + tb.Margin.Vertical + 20;
                tb.Height = Math.Max(newHeight, 30);
            }
        }

        private void bTextboxAusgabe_TextChanged(object sender, EventArgs e)
        {
            // Use fully qualified name to resolve ambiguity
            System.Windows.Forms.TextBox tb = sender as System.Windows.Forms.TextBox;
            if (tb == null) return;

            // Berechne die benötigte Höhe
            using (Graphics g = tb.CreateGraphics())
            {
                int width = tb.ClientSize.Width;
                SizeF size = g.MeasureString(tb.Text + " ", tb.Font);

                int newHeight = (int)size.Height + tb.Margin.Vertical + 20;
                tb.Height = Math.Max(newHeight, 30);
            }
        }
        // Schaltet zwischen Ver- und Entschlüsselungsmodus
        private void cryptRadio_CheckedChanged(object sender, EventArgs e)
        {
            if (cryptRadio.Checked)
            {
                encryptRadio.Checked = false;
                Verschlüsseln.Text = "verschlüsseln";
              // string tempTextBox = cryptTexbox.Text;
               // cryptTexbox.Text = encryptTexbox.Text;
               // encryptTexbox.Text = tempTextBox;
            }
        }

        private void encryptRadio_CheckedChanged(object sender, EventArgs e)
        {
            if (encryptRadio.Checked)
            {
                cryptRadio.Checked = false;
                Verschlüsseln.Text = "entschlüsseln";
                if (string.IsNullOrWhiteSpace(encryptTexbox.Text))
                {
                    encryptTexbox.Clear();
                }
                else
                {
                    encryptTexbox.Text = cryptTexbox.Text;
                    cryptTexbox.Clear();

                }

                // string tempTextbox = encryptTexbox.Text;
                //encryptTexbox.Text = cryptTexbox.Text;
                //cryptTexbox.Text = "";
            }
        }

        private void upTextbox_TextChanged(object sender, EventArgs e)
        {

        }
        // Projektzeit: ca. 9+ Stunden
    }



}
