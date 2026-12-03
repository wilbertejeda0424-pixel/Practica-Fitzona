using System;
using System.Windows.Forms;

namespace Controles_avanzados
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Estado inicial requerido
            nudEdad.Minimum = 14;
            nudEdad.Maximum = 80;
            nudEdad.Value = 18;

            grpServicios.Enabled = false;
            pnlResumen.Visible = false;
        }

        // Habilita grpServicios en cuanto se seleccione cualquiera de los 3 planes
        private void Plan_CheckedChanged(object sender, EventArgs e)
        {
            if (rbBasico.Checked || rbEstandar.Checked || rbPremium.Checked)
            {
                grpServicios.Enabled = true;
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // 1. Validaciones
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor, ingrese el nombre completo del cliente.",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Por favor, ingrese el teléfono del cliente.",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return;
            }

            if (!rbBasico.Checked && !rbEstandar.Checked && !rbPremium.Checked)
            {
                MessageBox.Show("Debe seleccionar un plan mensual.",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!rbEfectivo.Checked && !rbTarjeta.Checked && !rbTransferencia.Checked)
            {
                MessageBox.Show("Debe seleccionar una forma de pago.",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Cálculo del Plan
            decimal costoPlan = 0m;
            if (rbBasico.Checked) costoPlan = 1200m;
            else if (rbEstandar.Checked) costoPlan = 1800m;
            else if (rbPremium.Checked) costoPlan = 2500m;

            // 3. Cálculo de Servicios Adicionales
            decimal costoServicios = 0m;
            if (chkEntrenador.Checked) costoServicios += 1000m;
            if (chkCasillero.Checked) costoServicios += 300m;
            if (chkSpinning.Checked) costoServicios += 500m;

            decimal subtotal = costoPlan + costoServicios;

            // 4. Descuento o Recargo según forma de pago
            decimal descuento = 0m;
            decimal recargo = 0m;

            if (rbEfectivo.Checked)
            {
                descuento = subtotal * 0.05m; // 5% de descuento
            }
            else if (rbTarjeta.Checked)
            {
                recargo = subtotal * 0.03m;   // 3% de recargo
            }
            // Transferencia: sin cambio (0%)

            decimal total = subtotal - descuento + recargo;

            // 5. Mostrar resultados con dos decimales
            lblSubtotal.Text = $"RD$ {subtotal:N2}";
            lblDescuento.Text = $"RD$ {descuento:N2}";
            lblRecargo.Text = $"RD$ {recargo:N2}";
            lblTotal.Text = $"RD$ {total:N2}";

            pnlResumen.Visible = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Limpiar datos del cliente
            txtNombre.Clear();
            txtTelefono.Clear();
            nudEdad.Value = 14;

            // Desmarcar planes
            rbBasico.Checked = false;
            rbEstandar.Checked = false;
            rbPremium.Checked = false;

            // Desmarcar y deshabilitar servicios
            chkEntrenador.Checked = false;
            chkCasillero.Checked = false;
            chkSpinning.Checked = false;
            grpServicios.Enabled = false;

            // Desmarcar forma de pago
            rbEfectivo.Checked = false;
            rbTarjeta.Checked = false;
            rbTransferencia.Checked = false;

            // Ocultar resumen
            pnlResumen.Visible = false;
            txtNombre.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro que desea salir de la aplicación?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}