namespace EXAMEN
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double sueldo;

            //VALIDAR QUE EL SUELDO SEA UN NUMERO Y MAYOR A 0
            try
            {
                sueldo = double.Parse(txtSueldo.Text);

                if (sueldo < 0)
                {
                    MessageBox.Show("el sueldo debe ser mayor a 0");
                    return;
                }

            }
            catch
            {
                MessageBox.Show("Ingrese solo numeros");
                return;
            }

            double isr = 0;

            //CALCULAR EL ISR SEGUN LA TABLA 
            if (sueldo >= 0.01 && sueldo <= 746.04)
            {
                isr = 0 + (sueldo - 0.01) * 0.0192;
            }
            else if (sueldo <= 6332.05)
            {
                isr = 14.32 + (sueldo - 746.05) * 0.0640;
            }
            else if (sueldo <= 11128.01)
            {
                isr = 371.83 + (sueldo - 6332.06) * 0.1088;
            }
            else if (sueldo <= 12935.82)
            {
                isr = 893.63 + (sueldo - 11128.02) * 0.16;
            }
            else if (sueldo <= 15487.71)
            {
                isr = 1318.26 + (sueldo - 12935.83) * 0.1792;
            }
            else if (sueldo <= 31236.49)
            {
                isr = 1972.12 + (sueldo - 15487.72) * 0.2136;
            }
            else if (sueldo <= 49233.00)
            {
                isr = 5850.76 + (sueldo - 31236.50) * 0.2352;
            }
            else if (sueldo <= 93993.90)
            {
                isr = 10837.02 + (sueldo - 49233.01) * 0.30;
            }
            else if (sueldo <= 125325.20)
            {
                isr = 26177.04 + (sueldo - 93993.91) * 0.32;
            }
            else if (sueldo <= 375975.61)
            {
                isr = 38243.68 + (sueldo - 125325.21) * 0.34;
            }
            else
            {
                isr = 142119.38 + (sueldo - 375975.62) * 0.35;
            }

            //CALCULAR EL SUELDO NETO
            double sueldoNeto = sueldo - isr;

            //MOSTRAR LOS RESULTADOS EN LOS LABELS
            lblISR.Text = isr.ToString("C2");
            lblSueldoNeto.Text = sueldoNeto.ToString("C2");





        }







    }
}
