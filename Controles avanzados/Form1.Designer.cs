namespace Controles_avanzados
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox grpCliente;
        private System.Windows.Forms.NumericUpDown nudEdad;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.GroupBox grpPlan;
        private System.Windows.Forms.RadioButton rbPremium;
        private System.Windows.Forms.RadioButton rbEstandar;
        private System.Windows.Forms.RadioButton rbBasico;
        private System.Windows.Forms.GroupBox grpServicios;
        private System.Windows.Forms.CheckBox chkSpinning;
        private System.Windows.Forms.CheckBox chkCasillero;
        private System.Windows.Forms.CheckBox chkEntrenador;
        private System.Windows.Forms.GroupBox grpPago;
        private System.Windows.Forms.RadioButton rbTransferencia;
        private System.Windows.Forms.RadioButton rbTarjeta;
        private System.Windows.Forms.RadioButton rbEfectivo;
        private System.Windows.Forms.Panel pnlResumen;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblTotalTexto;
        private System.Windows.Forms.Label lblRecargo;
        private System.Windows.Forms.Label lblRecargoTexto;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.Label lblDescuentoTexto;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblSubtotalTexto;
        private System.Windows.Forms.Panel pnlBotones;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnCalcular;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.grpCliente = new System.Windows.Forms.GroupBox();
            this.nudEdad = new System.Windows.Forms.NumericUpDown();
            this.lblEdad = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.grpPlan = new System.Windows.Forms.GroupBox();
            this.rbPremium = new System.Windows.Forms.RadioButton();
            this.rbEstandar = new System.Windows.Forms.RadioButton();
            this.rbBasico = new System.Windows.Forms.RadioButton();
            this.grpServicios = new System.Windows.Forms.GroupBox();
            this.chkSpinning = new System.Windows.Forms.CheckBox();
            this.chkCasillero = new System.Windows.Forms.CheckBox();
            this.chkEntrenador = new System.Windows.Forms.CheckBox();
            this.grpPago = new System.Windows.Forms.GroupBox();
            this.rbTransferencia = new System.Windows.Forms.RadioButton();
            this.rbTarjeta = new System.Windows.Forms.RadioButton();
            this.rbEfectivo = new System.Windows.Forms.RadioButton();
            this.pnlResumen = new System.Windows.Forms.Panel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTotalTexto = new System.Windows.Forms.Label();
            this.lblRecargo = new System.Windows.Forms.Label();
            this.lblRecargoTexto = new System.Windows.Forms.Label();
            this.lblDescuento = new System.Windows.Forms.Label();
            this.lblDescuentoTexto = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblSubtotalTexto = new System.Windows.Forms.Label();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnCalcular = new System.Windows.Forms.Button();

            this.pnlEncabezado.SuspendLayout();
            this.grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEdad)).BeginInit();
            this.grpPlan.SuspendLayout();
            this.grpServicios.SuspendLayout();
            this.grpPago.SuspendLayout();
            this.pnlResumen.SuspendLayout();
            this.pnlBotones.SuspendLayout();
            this.SuspendLayout();

            // pnlEncabezado
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(15, 58, 86);
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Location = new System.Drawing.Point(16, 14);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(650, 74);
            this.pnlEncabezado.TabIndex = 0;

            // lblTitulo
            this.lblTitulo.AutoSize = false;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(0, 10);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(650, 32);
            this.lblTitulo.Text = "GIMNASIO FITZONA";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblSubtitulo
            this.lblSubtitulo.AutoSize = false;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblSubtitulo.Location = new System.Drawing.Point(0, 42);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(650, 22);
            this.lblSubtitulo.Text = "Formulario de inscripción mensual";
            this.lblSubtitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // grpCliente
            this.grpCliente.Controls.Add(this.nudEdad);
            this.grpCliente.Controls.Add(this.lblEdad);
            this.grpCliente.Controls.Add(this.txtTelefono);
            this.grpCliente.Controls.Add(this.lblTelefono);
            this.grpCliente.Controls.Add(this.txtNombre);
            this.grpCliente.Controls.Add(this.lblNombre);
            this.grpCliente.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpCliente.ForeColor = System.Drawing.Color.FromArgb(15, 58, 86);
            this.grpCliente.Location = new System.Drawing.Point(16, 98);
            this.grpCliente.Name = "grpCliente";
            this.grpCliente.Size = new System.Drawing.Size(650, 105);
            this.grpCliente.TabIndex = 1;
            this.grpCliente.TabStop = false;
            this.grpCliente.Text = "Datos del cliente";

            // lblNombre
            this.lblNombre.AutoSize = true;
            this.lblNombre.ForeColor = System.Drawing.Color.Black;
            this.lblNombre.Location = new System.Drawing.Point(18, 30);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(113, 17);
            this.lblNombre.Text = "Nombre completo:";

            // txtNombre
            this.txtNombre.Location = new System.Drawing.Point(145, 27);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(480, 24);
            this.txtNombre.TabIndex = 0;

            // lblTelefono
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.ForeColor = System.Drawing.Color.Black;
            this.lblTelefono.Location = new System.Drawing.Point(18, 68);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(61, 17);
            this.lblTelefono.Text = "Teléfono:";

            // txtTelefono
            this.txtTelefono.Location = new System.Drawing.Point(145, 65);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(220, 24);
            this.txtTelefono.TabIndex = 1;

            // lblEdad
            this.lblEdad.AutoSize = true;
            this.lblEdad.ForeColor = System.Drawing.Color.Black;
            this.lblEdad.Location = new System.Drawing.Point(400, 68);
            this.lblEdad.Name = "lblEdad";
            this.lblEdad.Size = new System.Drawing.Size(41, 17);
            this.lblEdad.Text = "Edad:";

            // nudEdad
            this.nudEdad.Location = new System.Drawing.Point(455, 65);
            this.nudEdad.Maximum = new decimal(new int[] { 80, 0, 0, 0 });
            this.nudEdad.Minimum = new decimal(new int[] { 14, 0, 0, 0 });
            this.nudEdad.Name = "nudEdad";
            this.nudEdad.Size = new System.Drawing.Size(80, 24);
            this.nudEdad.TabIndex = 2;
            this.nudEdad.Value = new decimal(new int[] { 14, 0, 0, 0 });

            // grpPlan
            this.grpPlan.Controls.Add(this.rbPremium);
            this.grpPlan.Controls.Add(this.rbEstandar);
            this.grpPlan.Controls.Add(this.rbBasico);
            this.grpPlan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpPlan.ForeColor = System.Drawing.Color.FromArgb(15, 58, 86);
            this.grpPlan.Location = new System.Drawing.Point(16, 213);
            this.grpPlan.Name = "grpPlan";
            this.grpPlan.Size = new System.Drawing.Size(200, 140);
            this.grpPlan.TabIndex = 2;
            this.grpPlan.TabStop = false;
            this.grpPlan.Text = "Plan";

            // rbBasico
            this.rbBasico.AutoSize = true;
            this.rbBasico.ForeColor = System.Drawing.Color.Black;
            this.rbBasico.Location = new System.Drawing.Point(18, 32);
            this.rbBasico.Name = "rbBasico";
            this.rbBasico.Size = new System.Drawing.Size(65, 21);
            this.rbBasico.TabIndex = 0;
            this.rbBasico.Text = "Básico";
            this.rbBasico.CheckedChanged += new System.EventHandler(this.Plan_CheckedChanged);

            // rbEstandar
            this.rbEstandar.AutoSize = true;
            this.rbEstandar.ForeColor = System.Drawing.Color.Black;
            this.rbEstandar.Location = new System.Drawing.Point(18, 66);
            this.rbEstandar.Name = "rbEstandar";
            this.rbEstandar.Size = new System.Drawing.Size(79, 21);
            this.rbEstandar.TabIndex = 1;
            this.rbEstandar.Text = "Estándar";
            this.rbEstandar.CheckedChanged += new System.EventHandler(this.Plan_CheckedChanged);

            // rbPremium
            this.rbPremium.AutoSize = true;
            this.rbPremium.ForeColor = System.Drawing.Color.Black;
            this.rbPremium.Location = new System.Drawing.Point(18, 100);
            this.rbPremium.Name = "rbPremium";
            this.rbPremium.Size = new System.Drawing.Size(81, 21);
            this.rbPremium.TabIndex = 2;
            this.rbPremium.Text = "Premium";
            this.rbPremium.CheckedChanged += new System.EventHandler(this.Plan_CheckedChanged);

            // grpServicios
            this.grpServicios.Controls.Add(this.chkSpinning);
            this.grpServicios.Controls.Add(this.chkCasillero);
            this.grpServicios.Controls.Add(this.chkEntrenador);
            this.grpServicios.Enabled = false;
            this.grpServicios.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpServicios.ForeColor = System.Drawing.Color.FromArgb(15, 58, 86);
            this.grpServicios.Location = new System.Drawing.Point(228, 213);
            this.grpServicios.Name = "grpServicios";
            this.grpServicios.Size = new System.Drawing.Size(226, 140);
            this.grpServicios.TabIndex = 3;
            this.grpServicios.TabStop = false;
            this.grpServicios.Text = "Servicios";

            // chkEntrenador
            this.chkEntrenador.AutoSize = true;
            this.chkEntrenador.ForeColor = System.Drawing.Color.Black;
            this.chkEntrenador.Location = new System.Drawing.Point(18, 32);
            this.chkEntrenador.Name = "chkEntrenador";
            this.chkEntrenador.Size = new System.Drawing.Size(148, 21);
            this.chkEntrenador.TabIndex = 0;
            this.chkEntrenador.Text = "Entrenador personal";

            // chkCasillero
            this.chkCasillero.AutoSize = true;
            this.chkCasillero.ForeColor = System.Drawing.Color.Black;
            this.chkCasillero.Location = new System.Drawing.Point(18, 66);
            this.chkCasillero.Name = "chkCasillero";
            this.chkCasillero.Size = new System.Drawing.Size(81, 21);
            this.chkCasillero.TabIndex = 1;
            this.chkCasillero.Text = "Casillero";

            // chkSpinning
            this.chkSpinning.AutoSize = true;
            this.chkSpinning.ForeColor = System.Drawing.Color.Black;
            this.chkSpinning.Location = new System.Drawing.Point(18, 100);
            this.chkSpinning.Name = "chkSpinning";
            this.chkSpinning.Size = new System.Drawing.Size(137, 21);
            this.chkSpinning.TabIndex = 2;
            this.chkSpinning.Text = "Clases de spinning";

            // grpPago
            this.grpPago.Controls.Add(this.rbTransferencia);
            this.grpPago.Controls.Add(this.rbTarjeta);
            this.grpPago.Controls.Add(this.rbEfectivo);
            this.grpPago.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpPago.ForeColor = System.Drawing.Color.FromArgb(15, 58, 86);
            this.grpPago.Location = new System.Drawing.Point(466, 213);
            this.grpPago.Name = "grpPago";
            this.grpPago.Size = new System.Drawing.Size(200, 140);
            this.grpPago.TabIndex = 4;
            this.grpPago.TabStop = false;
            this.grpPago.Text = "Forma de pago";

            // rbEfectivo
            this.rbEfectivo.AutoSize = true;
            this.rbEfectivo.ForeColor = System.Drawing.Color.Black;
            this.rbEfectivo.Location = new System.Drawing.Point(18, 32);
            this.rbEfectivo.Name = "rbEfectivo";
            this.rbEfectivo.Size = new System.Drawing.Size(73, 21);
            this.rbEfectivo.TabIndex = 0;
            this.rbEfectivo.Text = "Efectivo";

            // rbTarjeta
            this.rbTarjeta.AutoSize = true;
            this.rbTarjeta.ForeColor = System.Drawing.Color.Black;
            this.rbTarjeta.Location = new System.Drawing.Point(18, 66);
            this.rbTarjeta.Name = "rbTarjeta";
            this.rbTarjeta.Size = new System.Drawing.Size(67, 21);
            this.rbTarjeta.TabIndex = 1;
            this.rbTarjeta.Text = "Tarjeta";

            // rbTransferencia
            this.rbTransferencia.AutoSize = true;
            this.rbTransferencia.ForeColor = System.Drawing.Color.Black;
            this.rbTransferencia.Location = new System.Drawing.Point(18, 100);
            this.rbTransferencia.Name = "rbTransferencia";
            this.rbTransferencia.Size = new System.Drawing.Size(107, 21);
            this.rbTransferencia.TabIndex = 2;
            this.rbTransferencia.Text = "Transferencia";

            // pnlResumen
            this.pnlResumen.BackColor = System.Drawing.Color.FromArgb(228, 241, 248);
            this.pnlResumen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResumen.Controls.Add(this.lblTotal);
            this.pnlResumen.Controls.Add(this.lblTotalTexto);
            this.pnlResumen.Controls.Add(this.lblRecargo);
            this.pnlResumen.Controls.Add(this.lblRecargoTexto);
            this.pnlResumen.Controls.Add(this.lblDescuento);
            this.pnlResumen.Controls.Add(this.lblDescuentoTexto);
            this.pnlResumen.Controls.Add(this.lblSubtotal);
            this.pnlResumen.Controls.Add(this.lblSubtotalTexto);
            this.pnlResumen.Location = new System.Drawing.Point(16, 365);
            this.pnlResumen.Name = "pnlResumen";
            this.pnlResumen.Size = new System.Drawing.Size(650, 125);
            this.pnlResumen.TabIndex = 5;
            this.pnlResumen.Visible = false;

            // Labels de Resumen
            this.lblSubtotalTexto.AutoSize = true;
            this.lblSubtotalTexto.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtotalTexto.Location = new System.Drawing.Point(18, 12);
            this.lblSubtotalTexto.Name = "lblSubtotalTexto";
            this.lblSubtotalTexto.Text = "Subtotal:";

            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtotal.Location = new System.Drawing.Point(145, 12);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Text = "RD$ 0.00";

            this.lblDescuentoTexto.AutoSize = true;
            this.lblDescuentoTexto.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDescuentoTexto.Location = new System.Drawing.Point(18, 37);
            this.lblDescuentoTexto.Name = "lblDescuentoTexto";
            this.lblDescuentoTexto.Text = "Descuento:";

            this.lblDescuento.AutoSize = true;
            this.lblDescuento.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDescuento.Location = new System.Drawing.Point(145, 37);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.Text = "RD$ 0.00";

            this.lblRecargoTexto.AutoSize = true;
            this.lblRecargoTexto.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRecargoTexto.Location = new System.Drawing.Point(18, 62);
            this.lblRecargoTexto.Name = "lblRecargoTexto";
            this.lblRecargoTexto.Text = "Recargo:";

            this.lblRecargo.AutoSize = true;
            this.lblRecargo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRecargo.Location = new System.Drawing.Point(145, 62);
            this.lblRecargo.Name = "lblRecargo";
            this.lblRecargo.Text = "RD$ 0.00";

            this.lblTotalTexto.AutoSize = true;
            this.lblTotalTexto.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalTexto.ForeColor = System.Drawing.Color.FromArgb(15, 58, 86);
            this.lblTotalTexto.Location = new System.Drawing.Point(18, 88);
            this.lblTotalTexto.Name = "lblTotalTexto";
            this.lblTotalTexto.Text = "TOTAL A PAGAR:";

            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(15, 58, 86);
            this.lblTotal.Location = new System.Drawing.Point(175, 88);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Text = "RD$ 0.00";

            // pnlBotones
            this.pnlBotones.Controls.Add(this.btnSalir);
            this.pnlBotones.Controls.Add(this.btnLimpiar);
            this.pnlBotones.Controls.Add(this.btnCalcular);
            this.pnlBotones.Location = new System.Drawing.Point(16, 500);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Size = new System.Drawing.Size(650, 48);
            this.pnlBotones.TabIndex = 6;

            // btnCalcular
            this.btnCalcular.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnCalcular.Location = new System.Drawing.Point(65, 8);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(150, 32);
            this.btnCalcular.TabIndex = 0;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);

            // btnLimpiar
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLimpiar.Location = new System.Drawing.Point(250, 8);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(150, 32);
            this.btnLimpiar.TabIndex = 1;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            // btnSalir
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnSalir.Location = new System.Drawing.Point(435, 8);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(150, 32);
            this.btnSalir.TabIndex = 2;
            this.btnSalir.Text = "Salir";
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(682, 560);
            this.Controls.Add(this.pnlBotones);
            this.Controls.Add(this.pnlResumen);
            this.Controls.Add(this.grpPago);
            this.Controls.Add(this.grpServicios);
            this.Controls.Add(this.grpPlan);
            this.Controls.Add(this.grpCliente);
            this.Controls.Add(this.pnlEncabezado);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FitZona - Inscripción";
            this.Load += new System.EventHandler(this.Form1_Load);

            this.pnlEncabezado.ResumeLayout(false);
            this.grpCliente.ResumeLayout(false);
            this.grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEdad)).EndInit();
            this.grpPlan.ResumeLayout(false);
            this.grpPlan.PerformLayout();
            this.grpServicios.ResumeLayout(false);
            this.grpServicios.PerformLayout();
            this.grpPago.ResumeLayout(false);
            this.grpPago.PerformLayout();
            this.pnlResumen.ResumeLayout(false);
            this.pnlResumen.PerformLayout();
            this.pnlBotones.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}