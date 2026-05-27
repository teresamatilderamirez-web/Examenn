using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Examenn
{
    public partial class Form2 : Form
    {
        public Form2()

        {
            InitializeComponent();
        }

        private void Calcular_Click(object sender, EventArgs e)
        {
            byte nota1 = byte.Parse(Textnota1.Text); //aqui estamos guardando una variable utilizando nuestr
            byte nota2 = byte.Parse(Textnota2.Text); //aqui estamos guardando una variable utilizando nuestr
            byte nota3 = byte.Parse(Textnota3.Text); //aqui estamos guardando una variable utilizando nuestr
            byte nota4 = byte.Parse(Textnota4.Text); //aqui estamos guardando una variable utilizando nuestr
            float Promedio = ((nota1 + nota2 + nota3 + nota4) / 4); // esta es la formula de nuetro promedio 
            MessageBox.Show("El resultado es " + Promedio); // Muestra el mensaje en pantalla
                                                            


        }
    }
}
