using System.Timers;
using System.Windows.Forms;

namespace Cronometro
{
    public partial class Form1 : Form
    {
        int segundo = 0;
        int minutos = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            tmrCronometro.Start();

        }
        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            minutos = 0;
            segundo = 0;
            lblCronometro.Text = "00:00";

        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            tmrCronometro.Stop();
        }

        private void tmrCronometro_Tick(object sender, EventArgs e)
        {

            segundo++;

            if (segundo == 60)
            {

                tmrCronometro.Start();
                minutos++;

            }
            lblCronometro.Text = $"{minutos:00}:{segundo:00}";

        }

        private void btnDetener_Click_1(object sender, EventArgs e)
        {
            tmrCronometro.Stop();
        }
    }
}
