using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Collections.Generic;

namespace Pwiz_lab7.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public void seq(object sender, RoutedEventArgs args)
        {
            int acount=0, ccount=0, gcount=0, tcount = 0;
            string DNA = "";
            DNA = wejscie.Text;
            for (int i = 0; i < DNA.Length; i++)
            {
                char curr = DNA[i];
                if(curr == 'A')
                    acount++;
                if(curr == 'C')
                    ccount++;
                if(curr=='G')
                    gcount++;
                if(curr=='T')
                    tcount++;
            }

            a.Text = acount.ToString();
            c.Text = ccount.ToString();
            g.Text = gcount.ToString();
            t.Text = tcount.ToString();
        }
    }
}