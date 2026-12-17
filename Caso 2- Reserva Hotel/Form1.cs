using System;
using System.Globalization;
using System.Windows.Forms;

namespace Caso_2__Reserva_Hotel
{
    public partial class frmReservas : Form
    {
        // Contador de reservas y acumulador de ingresos
        private int contadorReservas = 0;
        private decimal ingresosAcumulados = 0m;

        public frmReservas()
        {
            InitializeComponent();
        }

        private void frmReservas_Load(object sender, EventArgs e)
        {
            // Cargar opciones si aún no se agregaron en el diseñador
            if (cboTipo.Items.Count == 0)
            {
                cboTipo.Items.Add("Sencilla");
                cboTipo.Items.Add("Doble");
                cboTipo.Items.Add("Suite");
            }

            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.SelectedIndex = -1;

            lblResultado.Text = "Importe: RD$ 0.00   ITBIS: RD$ 0.00   Total: RD$ 0.00";
            lblAcumulado.Text = "Reservas: 0   Ingresos: RD$ 0.00";
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool valido = true;

            // 1. Validar huésped (no vacío, sin números ni símbolos)
            string huesped = txtHuesped.Text.Trim();
            if (string.IsNullOrWhiteSpace(huesped) || !EsSoloLetras(huesped))
            {
                errorProvider1.SetError(txtHuesped, "Ingrese un nombre válido (solo letras y espacios).");
                valido = false;
            }

            // 2. Validar teléfono (exactamente 10 dígitos, se permiten guiones)
            string telefono = txtTelefono.Text.Trim();
            if (!EsTelefonoValido(telefono))
            {
                errorProvider1.SetError(txtTelefono, "Debe tener 10 dígitos (se permiten guiones).");
                valido = false;
            }

            // 3. Validar habitación (entero entre 101 y 120)
            if (!int.TryParse(txtHabitacion.Text.Trim(), out int habitacion) || habitacion < 101 || habitacion > 120)
            {
                errorProvider1.SetError(txtHabitacion, "Ingrese una habitación entre 101 y 120.");
                valido = false;
            }

            // 4. Validar tipo de habitación (opción seleccionada)
            if (cboTipo.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboTipo, "Seleccione un tipo de habitación.");
                valido = false;
            }

            // 5. Validar noches (entero entre 1 y 30)
            if (!int.TryParse(txtNoches.Text.Trim(), out int noches) || noches < 1 || noches > 30)
            {
                errorProvider1.SetError(txtNoches, "Ingrese un número entero entre 1 y 30.");
                valido = false;
            }

            // Mensaje de Error si algún campo es inválido
            if (!valido)
            {
                MessageBox.Show(
                    "Hay campos inválidos. Revise los errores indicados.",
                    "Error de validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            // Mensaje Warning si la estadía supera las 15 noches
            if (noches > 15)
            {
                DialogResult aprobacion = MessageBox.Show(
                    "Esta estadía supera las 15 noches y requiere confirmación de gerencia.\n¿Desea continuar?",
                    "Advertencia - Estadía prolongada",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (aprobacion == DialogResult.No)
                {
                    return;
                }
            }

            // Determinar tarifa por noche
            string tipo = cboTipo.SelectedItem.ToString();
            decimal tarifa = 0m;

            switch (tipo)
            {
                case "Sencilla":
                    tarifa = 2000m;
                    break;
                case "Doble":
                    tarifa = 3200m;
                    break;
                case "Suite":
                    tarifa = 5500m;
                    break;
            }

            // Calcular importe, descuento (desde 5 noches), ITBIS y total
            decimal importe = tarifa * noches;
            if (noches >= 5)
            {
                importe = importe * 0.90m; // 10 % de descuento
            }

            decimal itbis = importe * 0.18m;
            decimal total = importe + itbis;

            // Mensaje Question (Sí/No) para confirmar la reserva
            DialogResult confirmar = MessageBox.Show(
                $"¿Desea confirmar la reserva de la habitación {habitacion} ({tipo}) por {noches} noche(s)?\nTotal: RD$ {FormatearMonto(total)}",
                "Confirmar reserva",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmar == DialogResult.No)
            {
                return;
            }

            // Mostrar resultados de la reserva
            lblResultado.Text = $"Importe: RD$ {FormatearMonto(importe)}   ITBIS: RD$ {FormatearMonto(itbis)}   Total: RD$ {FormatearMonto(total)}";

            // Actualizar contador y acumulador
            contadorReservas++;
            ingresosAcumulados += total;
            lblAcumulado.Text = $"Reservas: {contadorReservas}   Ingresos: RD$ {FormatearMonto(ingresosAcumulados)}";

            // Desactivar el botón Registrar hasta presionar Nueva reserva
            btnRegistrar.Enabled = false;

            // Mensaje Information con habitación y total
            MessageBox.Show(
                $"Reserva registrada correctamente.\nHabitación: {habitacion}\nTotal: RD$ {FormatearMonto(total)}",
                "Reserva registrada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnNuevaReserva_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            txtHuesped.Clear();
            txtTelefono.Clear();
            txtHabitacion.Clear();
            cboTipo.SelectedIndex = -1;
            txtNoches.Clear();

            lblResultado.Text = "Importe: RD$ 0.00   ITBIS: RD$ 0.00   Total: RD$ 0.00";
            btnRegistrar.Enabled = true;

            txtHuesped.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult salir = MessageBox.Show(
                "¿Está seguro de que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (salir == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // Métodos auxiliares de validación y formato
        private bool EsSoloLetras(string texto)
        {
            foreach (char c in texto)
            {
                if (!char.IsLetter(c) && c != ' ')
                {
                    return false;
                }
            }
            return true;
        }

        private bool EsTelefonoValido(string texto)
        {
            int digitos = 0;

            foreach (char c in texto)
            {
                if (char.IsDigit(c))
                {
                    digitos++;
                }
                else if (c != '-')
                {
                    return false;
                }
            }

            return digitos == 10;
        }

        private string FormatearMonto(decimal monto)
        {
            return monto.ToString("N2", CultureInfo.InvariantCulture);
        }
    }
}
