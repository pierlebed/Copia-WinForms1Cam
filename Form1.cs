using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;


namespace Copia_WinForms1Cam
{
  public partial class Form1 : Form
  {
    public Form1 ( )
    {
      InitializeComponent ( );
    }

    private void Form1_Load ( object sender, EventArgs e )
    {


    }

    private void button1_Click ( object sender, EventArgs e )
    {

      int num1 = 0, num2 = 0;

      if(!int.TryParse (num1txt.Text, out num1) || !int.TryParse (num2txt.Text, out num2))
      {


        MessageBox.Show ("Errore: Inserire un numero valido in entrambi i campi!");
        num1txt.Clear ( );
        num2txt.Clear ( );
        num1txt.Focus ( );

        //return;
      }
      else
        risultatotxt.Text = Convert.ToString (num1 + num2);
    }
  }
}



