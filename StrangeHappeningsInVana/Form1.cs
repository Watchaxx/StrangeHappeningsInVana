using System;
using System.Windows.Forms;

namespace StrangeHappeningsInVana
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            dateTimePicker1.CustomFormat = "H:mm";
            dateTimePicker2.CustomFormat = "H:mm";
            dateTimePicker3.CustomFormat = "H:mm";
        }

        private void Button1_Click( object sender, EventArgs e )
        {
            const double itr = 55d;

            if( dateTimePicker1.Checked is true ) {
                Times.DtFaf = Adjust( dateTimePicker1.Value ).AddMinutes( itr );
            } else {
                ResetTimer( 0 );
            }
            if( dateTimePicker2.Checked is true ) {
                Times.DtKir = Adjust( dateTimePicker2.Value ).AddMinutes( itr );
            } else {
                ResetTimer( 1 );
            }
            if( dateTimePicker3.Checked is true ) {
                Times.DtAle = Adjust( dateTimePicker3.Value ).AddMinutes( itr );
            } else {
                ResetTimer( 2 );
            }
            timer1.Enabled = true;
            return;

            DateTime Adjust( DateTime val )
            {
                return new DateTime( val.Year, val.Month, val.Day, val.Hour, val.Minute, 0, 0 );
            }
        }

        private void Timer1_Tick( object sender, EventArgs e )
        {
            const int y = 2026;
            DateTime now = DateTime.Now;

            if( y <= Times.DtFaf.Year ) {
                TimeSpan ts = Times.DtFaf - now;

                if( 0d <= ts.TotalMilliseconds ) {
                    label7.Text = $"{ts:mm\\:ss}";
                } else {
                    ResetTimer( 0 );
                }
            }
            if( y <= Times.DtKir.Year ) {
                TimeSpan ts = Times.DtKir - now;

                if( 0d <= ts.TotalMilliseconds ) {
                    label8.Text = $"{ts:mm\\:ss}";
                } else {
                    ResetTimer( 1 );
                }
            }
            if( y <= Times.DtAle.Year ) {
                TimeSpan ts = Times.DtAle - now;

                if( 0d <= ts.TotalMilliseconds ) {
                    label9.Text = $"{ts:mm\\:ss}";
                } else {
                    ResetTimer( 2 );
                }
            }
            return;
        }

        private void ResetTimer( byte kind )
        {
            const string z = "--:--";

            switch( kind ) {
            case 0:
                Times.DtFaf = Times.DtDef;
                label7.Text = z;
                break;
            case 1:
                Times.DtKir = Times.DtDef;
                label8.Text = z;
                break;
            case 2:
                Times.DtAle = Times.DtDef;
                label9.Text = z;
                break;
            }
        }
    }

    static class Times
    {
        internal static readonly DateTime DtDef = new DateTime( 2000, 1, 1 );
        internal static DateTime DtAle { get; set; } = DtDef;
        internal static DateTime DtFaf { get; set; } = DtDef;
        internal static DateTime DtKir { get; set; } = DtDef;
    }
}
