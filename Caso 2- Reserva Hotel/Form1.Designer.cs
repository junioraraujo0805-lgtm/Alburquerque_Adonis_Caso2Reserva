namespace Caso_2__Reserva_Hotel
{
    partial class frmReservas

    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            txtHuesped = new TextBox();
            label1 = new Label();
            txtTelefono = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtHabitacion = new TextBox();
            label4 = new Label();
            label5 = new Label();
            cboTipo = new ComboBox();
            txtNoches = new TextBox();
            label6 = new Label();
            lblResultado = new Label();
            lblAcumulado = new Label();
            btnRegistrar = new Button();
            btnNuevaReserva = new Button();
            btnSalir = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // txtHuesped
            // 
            txtHuesped.Location = new Point(105, 33);
            txtHuesped.Name = "txtHuesped";
            txtHuesped.Size = new Size(220, 23);
            txtHuesped.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 36);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 1;
            label1.Text = "Huésped:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(404, 28);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(166, 23);
            txtTelefono.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(342, 36);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 3;
            label2.Text = "Telefono:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(42, 93);
            label3.Name = "label3";
            label3.Size = new Size(68, 15);
            label3.TabIndex = 4;
            label3.Text = "Habitación:";
            // 
            // txtHabitacion
            // 
            txtHabitacion.Location = new Point(126, 90);
            txtHabitacion.Name = "txtHabitacion";
            txtHabitacion.Size = new Size(55, 23);
            txtHabitacion.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(206, 96);
            label4.Name = "label4";
            label4.Size = new Size(34, 15);
            label4.TabIndex = 6;
            label4.Text = "Tipo:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(391, 103);
            label5.Name = "label5";
            label5.Size = new Size(0, 15);
            label5.TabIndex = 8;
            // 
            // cboTipo
            // 
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.FormattingEnabled = true;
            cboTipo.Items.AddRange(new object[] { "Sencilla", "Doble", "Suite" });
            cboTipo.Location = new Point(246, 90);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(121, 23);
            cboTipo.TabIndex = 9;
            // 
            // txtNoches
            // 
            txtNoches.Location = new Point(447, 90);
            txtNoches.Name = "txtNoches";
            txtNoches.Size = new Size(78, 23);
            txtNoches.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(391, 93);
            label6.Name = "label6";
            label6.Size = new Size(50, 15);
            label6.TabIndex = 11;
            label6.Text = "Noches:";
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultado.Location = new Point(55, 145);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(299, 15);
            lblResultado.TabIndex = 12;
            lblResultado.Text = "Importe: RD$ 0.00   ITBIS: RD$ 0.00   Total: RD$ 0.00";
            // 
            // lblAcumulado
            // 
            lblAcumulado.AutoSize = true;
            lblAcumulado.Location = new Point(57, 180);
            lblAcumulado.Name = "lblAcumulado";
            lblAcumulado.Size = new Size(168, 15);
            lblAcumulado.TabIndex = 13;
            lblAcumulado.Text = "Reservas: 0   Ingresos: RD$ 0.00";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(55, 222);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(75, 25);
            btnRegistrar.TabIndex = 14;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnNuevaReserva
            // 
            btnNuevaReserva.Location = new Point(136, 222);
            btnNuevaReserva.Name = "btnNuevaReserva";
            btnNuevaReserva.Size = new Size(104, 25);
            btnNuevaReserva.TabIndex = 15;
            btnNuevaReserva.Text = "Nueva Reserva";
            btnNuevaReserva.UseVisualStyleBackColor = true;
            btnNuevaReserva.Click += btnNuevaReserva_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(429, 224);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 16;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmReservas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 292);
            Controls.Add(btnSalir);
            Controls.Add(btnNuevaReserva);
            Controls.Add(btnRegistrar);
            Controls.Add(lblAcumulado);
            Controls.Add(lblResultado);
            Controls.Add(label6);
            Controls.Add(txtNoches);
            Controls.Add(cboTipo);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtHabitacion);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtTelefono);
            Controls.Add(label1);
            Controls.Add(txtHuesped);
            Name = "frmReservas";
            Text = "Hotel Brisas del Este - Reservas";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtHuesped;
        private Label label1;
        private TextBox txtTelefono;
        private Label label2;
        private Label label3;
        private TextBox txtHabitacion;
        private Label label4;
        private Label label5;
        private ComboBox cboTipo;
        private TextBox txtNoches;
        private Label label6;
        private Label lblResultado;
        private Label lblAcumulado;
        private Button btnRegistrar;
        private Button btnNuevaReserva;
        private Button btnSalir;
        private ErrorProvider errorProvider1;
    }
}
