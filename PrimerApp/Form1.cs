using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrimerApp
{
    public partial class MiPrimerApp : Form
    {
        public MiPrimerApp()
        {
            InitializeComponent();
        }

        private void MiPrimerApp_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Bievenido a C#");
        }

        private void MiPrimerApp_FormClosing(object sender, FormClosingEventArgs e)
        {
            MessageBox.Show("Chau Chau...");
        }

        //PRACTICA 2
        private void btnBoton_Click(object sender, EventArgs e)
        {
            // MessageBox.Show("Se disparo el  evento click", "Atencion!");
            // this.BackColor = Color.Blue;

            MouseEventArgs click = (MouseEventArgs)e;

            if (click.Button == MouseButtons.Right)
            {
                MessageBox.Show("Presiono el boton derecho", "Atención!");
            }
            else if (click.Button == MouseButtons.Left)
            {
                MessageBox.Show("Presiono el boton izquierdo", "Atención!");
            }
            else if (click.Button == MouseButtons.Middle)
            {
                MessageBox.Show("Presiono el boton del medio", "Atención!");
            }

            //PRACTICA 4
            //punto 6
            //if (txtApellido.Text == "")
            //    txtApellido.BackColor = Color.Red;
            //else
            //    txtApellido.BackColor = System.Drawing.SystemColors.Control;
        }

            //PRACTICA 3
            private void lblFormulario_MouseMove(object sender, MouseEventArgs e)
             {
                lblFormulario.BackColor = Color.LightGray;
                lblFormulario.Cursor = Cursors.Hand;
             }
            private void lblEtiqueta_MouseLeave(object sender, EventArgs e)
             {
                 lblFormulario.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
                 lblFormulario.Cursor = Cursors.SizeAll;
             }

        //PRACTICA 4 punto 7
        private void txtApellido_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar < 48 || e.KeyChar > 59) && e.KeyChar != 8)
                e.Handled = true;
        }

        private void txtNuevo_Leave(object sender, EventArgs e)
        {
            MessageBox.Show("Tiene " + txtNuevo.Text.Length + " caracteres");
        }

        //PRACTICA 4 PUNTO 11


        //private void btnBoton_MouseMove(object sender, MouseEventArgs e)
        //{
        //   btnBoton.BackColor = Color.Yellow;
        //   btnBoton.BackColor = System.Drawing.SystemColors.Control;
        //}

        //PRACTICA 4




    }
}
