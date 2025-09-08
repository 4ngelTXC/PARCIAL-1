using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace SistemaReservaCine
{
    public partial class frmReservas : Form
    {
        // Diccionario para almacenar películas por categoría
        private Dictionary<string, List<string>> peliculasPorCategoria;
        private DataTable dtReservas;

        public frmReservas()
        {
            InitializeComponent();
            // Configurar máscara para DUI salvadoreño
            txtDUI.Mask = "00000000-0";
            txtDUI.MaskInputRejected += new MaskInputRejectedEventHandler(txtDUI_MaskInputRejected);
        }

        private void frmReservas_Load(object sender, EventArgs e)
        {
            // Inicializar diccionario de películas por categoría
            InicializarPeliculas();

            // Cargar categorías en el ComboBox
            CargarCategorias();

            // Limpiar controles
            LimpiarControles();

            // Configurar DataGridView
            ConfigurarDataGridView();

            // Validar controles inicialmente
            ValidarControles();
        }

        private void InicializarPeliculas()
        {
            peliculasPorCategoria = new Dictionary<string, List<string>>();

            peliculasPorCategoria["Acción"] = new List<string>
            {
                "Fast & Furious X",
                "John Wick 4",
                "Mission Impossible 7",
                "Top Gun: Maverick"
            };

            peliculasPorCategoria["Drama"] = new List<string>
            {
                "The Whale",
                "Elvis",
                "Tár",
                "The Fabelmans"
            };

            peliculasPorCategoria["Comedia"] = new List<string>
            {
                "Everything Everywhere All at Once",
                "The Menu",
                "Babylon",
                "Amsterdam"
            };

            peliculasPorCategoria["Terror"] = new List<string>
            {
                "Scream VI",
                "Evil Dead Rise",
                "M3GAN",
                "The Nun II"
            };

            peliculasPorCategoria["Ciencia Ficción"] = new List<string>
            {
                "Avatar: The Way of Water",
                "Black Panther: Wakanda Forever",
                "The Batman",
                "Doctor Strange 2"
            };
        }

        private void CargarCategorias()
        {
            cmbCategoria.Items.Clear();
            cmbCategoria.Items.Add("Seleccione una categoría...");

            foreach (string categoria in peliculasPorCategoria.Keys)
            {
                cmbCategoria.Items.Add(categoria);
            }

            cmbCategoria.SelectedIndex = 0;
        }

        private void LimpiarControles()
        {
            txtNombre.Clear();
            txtDUI.Clear();
            cmbCategoria.SelectedIndex = 0;
            cmbPelicula.Items.Clear();
            cmbPelicula.Text = "";
        }

        private void ConfigurarDataGridView()
        {
            dtReservas = new DataTable();
            dtReservas.Columns.Add("Nombre", typeof(string));
            dtReservas.Columns.Add("DUI", typeof(string));
            dtReservas.Columns.Add("Categoría", typeof(string));
            dtReservas.Columns.Add("Película", typeof(string));
            dtReservas.Columns.Add("Fecha Reserva", typeof(DateTime));

            dgvReservas.DataSource = dtReservas;
            dgvReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservas.ReadOnly = true;
        }

        private void cmbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbPelicula.Items.Clear();
            cmbPelicula.Text = "";

            if (cmbCategoria.SelectedIndex > 0)
            {
                string categoriaSeleccionada = cmbCategoria.SelectedItem.ToString();

                if (peliculasPorCategoria.ContainsKey(categoriaSeleccionada))
                {
                    cmbPelicula.Items.Add("Seleccione una película...");

                    foreach (string pelicula in peliculasPorCategoria[categoriaSeleccionada])
                    {
                        cmbPelicula.Items.Add(pelicula);
                    }

                    cmbPelicula.SelectedIndex = 0;
                }
            }

            ValidarControles();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Validar que todos los campos estén completos
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor, ingrese el nombre del cliente.", "Campo Requerido",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (!txtDUI.MaskCompleted)
            {
                MessageBox.Show("Por favor, complete el DUI del cliente.", "Campo Requerido",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDUI.Focus();
                return;
            }

            if (cmbCategoria.SelectedIndex <= 0)
            {
                MessageBox.Show("Por favor, seleccione una categoría.", "Campo Requerido",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategoria.Focus();
                return;
            }

            if (cmbPelicula.SelectedIndex <= 0)
            {
                MessageBox.Show("Por favor, seleccione una película.", "Campo Requerido",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbPelicula.Focus();
                return;
            }

            try
            {
                // Agregar nueva fila al DataTable
                DataRow nuevaFila = dtReservas.NewRow();
                nuevaFila["Nombre"] = txtNombre.Text.Trim();
                nuevaFila["DUI"] = txtDUI.Text;
                nuevaFila["Categoría"] = cmbCategoria.SelectedItem.ToString();
                nuevaFila["Película"] = cmbPelicula.SelectedItem.ToString();
                nuevaFila["Fecha Reserva"] = DateTime.Now;

                dtReservas.Rows.Add(nuevaFila);

                MessageBox.Show("Reserva agregada exitosamente.", "Éxito",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Limpiar controles después de agregar
                LimpiarControles();
                ValidarControles();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar la reserva: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo permitir letras, espacios y tecla de retroceso
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
                MessageBox.Show("Solo se permiten letras y espacios en el nombre.", "Entrada Inválida",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            ValidarControles();
        }

        private void txtDUI_TextChanged(object sender, EventArgs e)
        {
            ValidarControles();
        }

        private void txtDUI_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            MessageBox.Show("Formato de DUI inválido. Use el formato: 00000000-0", "Formato Incorrecto",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void cmbPelicula_SelectedIndexChanged(object sender, EventArgs e)
        {
            ValidarControles();
        }

        // Método para validar controles y habilitar/deshabilitar el botón Agregar (Bonus Extra)
        private void ValidarControles()
        {
            bool todosCompletos = !string.IsNullOrWhiteSpace(txtNombre.Text) &&
                                 txtDUI.MaskCompleted &&
                                 cmbCategoria.SelectedIndex > 0 &&
                                 cmbPelicula.SelectedIndex > 0;

            btnAgregar.Enabled = todosCompletos;
        }

        /*
         * INFORMACIÓN DEL DESARROLLADOR:
         * Nombre Completo: [TU NOMBRE COMPLETO AQUÍ]
         * Autoevaluación: [TU NOTA DEL 1-10 AQUÍ]
         * 
         * DESCRIPCIÓN DEL SISTEMA:
         * Este sistema permite gestionar reservas de boletos de cine.
         * Incluye validación de campos, máscara para DUI salvadoreño,
         * categorización de películas y almacenamiento en DataGridView.
         * 
         * FUNCIONALIDADES IMPLEMENTADAS:
         * ✓ Validación de nombre (solo letras y espacios)
         * ✓ Máscara de DUI salvadoreño (00000000-0)
         * ✓ ComboBox de categorías con películas dinámicas
         * ✓ Validación de campos completos
         * ✓ DataGridView para mostrar reservas
         * ✓ Eventos Load, Click, SelectedIndexChanged, KeyPress
         * ✓ Bonus: Botón deshabilitado hasta completar todos los campos
         */
    }
}

// Archivo Designer (frmReservas.Designer.cs)
namespace SistemaReservaCine
{
    partial class frmReservas
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblDUI;
        private System.Windows.Forms.MaskedTextBox txtDUI;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.Label lbPelicula;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.ComboBox cmbPelicula;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.DataGridView dgvReservas;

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
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblDUI = new System.Windows.Forms.Label();
            this.txtDUI = new System.Windows.Forms.MaskedTextBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.lbPelicula = new System.Windows.Forms.Label();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.cmbPelicula = new System.Windows.Forms.ComboBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.dgvReservas = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservas)).BeginInit();
            this.SuspendLayout();

            // lblNombre
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblNombre.Location = new System.Drawing.Point(30, 30);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(55, 15);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre:";

            // txtNombre
            this.txtNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtNombre.Location = new System.Drawing.Point(120, 27);
            this.txtNombre.MaxLength = 50;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(200, 21);
            this.txtNombre.TabIndex = 1;
            this.txtNombre.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNombre_KeyPress);
            this.txtNombre.TextChanged += new System.EventHandler(this.txtNombre_TextChanged);

            // lblDUI
            this.lblDUI.AutoSize = true;
            this.lblDUI.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDUI.Location = new System.Drawing.Point(30, 70);
            this.lblDUI.Name = "lblDUI";
            this.lblDUI.Size = new System.Drawing.Size(30, 15);
            this.lblDUI.TabIndex = 2;
            this.lblDUI.Text = "DUI:";

            // txtDUI
            this.txtDUI.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtDUI.Location = new System.Drawing.Point(120, 67);
            this.txtDUI.Mask = "00000000-0";
            this.txtDUI.Name = "txtDUI";
            this.txtDUI.Size = new System.Drawing.Size(150, 21);
            this.txtDUI.TabIndex = 3;
            this.txtDUI.TextChanged += new System.EventHandler(this.txtDUI_TextChanged);

            // lblCategoria
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCategoria.Location = new System.Drawing.Point(30, 110);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(64, 15);
            this.lblCategoria.TabIndex = 4;
            this.lblCategoria.Text = "Categoria:";

            // cmbCategoria
            this.cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoria.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmbCategoria.FormattingEnabled = true;
            this.cmbCategoria.Location = new System.Drawing.Point(120, 107);
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(200, 23);
            this.cmbCategoria.TabIndex = 5;
            this.cmbCategoria.SelectedIndexChanged += new System.EventHandler(this.cmbCategoria_SelectedIndexChanged);

            // lbPelicula
            this.lbPelicula.AutoSize = true;
            this.lbPelicula.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lbPelicula.Location = new System.Drawing.Point(30, 150);
            this.lbPelicula.Name = "lbPelicula";
            this.lbPelicula.Size = new System.Drawing.Size(54, 15);
            this.lbPelicula.TabIndex = 6;
            this.lbPelicula.Text = "Pelicula:";

            // cmbPelicula
            this.cmbPelicula.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPelicula.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmbPelicula.FormattingEnabled = true;
            this.cmbPelicula.Location = new System.Drawing.Point(120, 147);
            this.cmbPelicula.Name = "cmbPelicula";
            this.cmbPelicula.Size = new System.Drawing.Size(200, 23);
            this.cmbPelicula.TabIndex = 7;
            this.cmbPelicula.SelectedIndexChanged += new System.EventHandler(this.cmbPelicula_SelectedIndexChanged);

            // btnAgregar
            this.btnAgregar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnAgregar.FlatAppearance.BorderSize = 0;
            this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnAgregar.ForeColor = System.Drawing.Color.White;
            this.btnAgregar.Location = new System.Drawing.Point(245, 190);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(75, 30);
            this.btnAgregar.TabIndex = 8;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = false;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);

            // dgvReservas
            this.dgvReservas.AllowUserToAddRows = false;
            this.dgvReservas.AllowUserToDeleteRows = false;
            this.dgvReservas.BackgroundColor = System.Drawing.Color.White;
            this.dgvReservas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReservas.Location = new System.Drawing.Point(30, 240);
            this.dgvReservas.Name = "dgvReservas";
            this.dgvReservas.ReadOnly = true;
            this.dgvReservas.Size = new System.Drawing.Size(740, 200);
            this.dgvReservas.TabIndex = 9;

            // frmReservas
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(800, 470);
            this.Controls.Add(this.dgvReservas);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.cmbPelicula);
            this.Controls.Add(this.lbPelicula);
            this.Controls.Add(this.cmbCategoria);
            this.Controls.Add(this.lblCategoria);
            this.Controls.Add(this.txtDUI);
            this.Controls.Add(this.lblDUI);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblNombre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmReservas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Crear Reservas";
            this.Load += new System.EventHandler(this.frmReservas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}