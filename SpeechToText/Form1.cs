using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Speech.Recognition;
using System.Globalization;
using System.Speech.AudioFormat; 

namespace SpeechToText
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private SpeechRecognitionEngine sRE;

        private void Form1_Load(object sender, EventArgs e) 
            {
            try
            {
                // Motoru SpeechRecognitionEngine ile başlatıyoruz
                sRE = new SpeechRecognitionEngine();

                // Grammar (Dil Kuralları) eklememiz gerekiyor! Bu, eksik olan kısımdı.
                // Basit bir "Anything" (Her şey) kuralı ekleyelim.

                Choices choices = new Choices();
                choices.ToGrammarBuilder(); // Herhangi bir kelimeyi kabul etmesi için
                GrammarBuilder gb = new GrammarBuilder(choices);

                Grammar grammar = new Grammar(gb);
                sRE.LoadGrammar(grammar);

                // Olayları bağlama
                sRE.SpeechRecognized += SRE_SpeechRecognized;

                lblProcess.Text = "Hazır. Başlat'a basın.";
                btnStop.Enabled = false;
            }
            catch (Exception ex)
            {
                lblProcess.Text = "Başlatma Hatası: " + ex.Message;
                MessageBox.Show("Engine başlatılamadı. Mikrofon ayarlarınızı kontrol edin.", "Hata");
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                // Engine için async dinleme başlatma
                sRE.RecognizeAsync(RecognizeMode.Multiple); // Veya sadece sRE.RecognizeAsync()

                lblProcess.Text = "Dinleniyor... Lütfen Konuşun";
                btnStart.Enabled = false;
                btnStop.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            sRE.RecognizeAsyncStop();

            
            lblProcess.Text = "Durdu. Başlat'a basarak tekrar dinleyebilirsiniz.";
            btnStart.Enabled = true;
            btnStop.Enabled = false;
        }
        private void SRE_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            string sonucMetni = e.Result.Text;
            txtShow.AppendText(sonucMetni + Environment.NewLine);
            lblProcess.Text = "Metin algılandı : " + sonucMetni;
        }
    }
}
