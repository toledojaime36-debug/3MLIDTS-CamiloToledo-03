using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_CamiloToledo_03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            // Ajusta qué TextBox está editable según la opción seleccionada
            txtcelcius.Enabled = rbcelcius.Checked;
            txtfarenheith.Enabled = rbfarenheith.Checked;
            txtkelvin.Enabled = rbkelvin.Checked;

            NumberStyles styles = NumberStyles.Float | NumberStyles.AllowThousands;
            CultureInfo culture = CultureInfo.CurrentCulture;

            if (rbcelcius.Checked)
            {
                if (!float.TryParse(txtcelcius.Text, styles, culture, out float c))
                {
                    MessageBox.Show("Introduce un valor numérico válido para Celsius.", "Entrada no válida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                float f = (c * 9.0f / 5.0f) + 32.0f;
                float k = c + 273.15f;

                txtfarenheith.Text = f.ToString("F2", culture);
                txtkelvin.Text = k.ToString("F2", culture);
            }
            else if (rbfarenheith.Checked)
            {
                if (!float.TryParse(txtfarenheith.Text, styles, culture, out float f))
                {
                    MessageBox.Show("Introduce un valor numérico válido para Fahrenheit.", "Entrada no válida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                float c = (f - 32.0f) * 5.0f / 9.0f;
                float k = c + 273.15f;

                txtcelcius.Text = c.ToString("F2", culture);
                txtkelvin.Text = k.ToString("F2", culture);
            }
            else if (rbkelvin.Checked)
            {
                if (!float.TryParse(txtkelvin.Text, styles, culture, out float k))
                {
                    MessageBox.Show("Introduce un valor numérico válido para Kelvin.", "Entrada no válida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                float c = k - 273.15f;
                float f = (c * 9.0f / 5.0f) + 32.0f;

                txtcelcius.Text = c.ToString("F2", culture);
                txtfarenheith.Text = f.ToString("F2", culture);
            }
            else
            {
                MessageBox.Show("Selecciona una unidad de temperatura.", "Falta selección", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }



        private void btnborrar_Click(object sender, EventArgs e)
        {
            txtcelcius.Text = "";
            txtfarenheith.Clear();
            txtkelvin.Clear();
            txtcelcius.Enabled = true;
            txtkelvin.Enabled = true;
            txtfarenheith.Enabled = true;
        }
    }
}
