using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_IvanMar_02cAI
{
    public partial class Form1 : Form
    {
        private Label lblTitulo;
        private Label lblNombre;
        private Label lblGrado;
        private Label lblGrupo;
        private Label lblPass;

        private TextBox txtNombre;
        private ComboBox cmbGrado;
        private ComboBox cmbGrupo;
        private TextBox txtPass;

        private Button btnRegistrar;
        private Button btnLimpiar;

        public Form1()
        {
            Text = "Registro Escolar";
            Width = 420;
            Height = 330;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            // Controles
            lblTitulo = new Label { Text = "Registro de Alumno", AutoSize = true, Left = 20, Top = 15, Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold) };

            lblNombre = new Label { Text = "Nombre:", AutoSize = true, Left = 20, Top = 60 };
            txtNombre = new TextBox { Left = 120, Top = 56, Width = 250 };

            lblGrado = new Label { Text = "Grado:", AutoSize = true, Left = 20, Top = 95 };
            cmbGrado = new ComboBox { Left = 120, Top = 91, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            // Ejemplos de grados (ajústalo a tu escuela)
            cmbGrado.Items.AddRange(new object[] { "1°", "2°", "3°", "4°", "5°", "6°", "7°", "8°", "9°" });

            lblGrupo = new Label { Text = "Grupo:", AutoSize = true, Left = 20, Top = 130 };
            cmbGrupo = new ComboBox { Left = 120, Top = 126, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbGrupo.Items.AddRange(new object[] { "M", "N", "O"});

            lblPass = new Label { Text = "Contraseña:", AutoSize = true, Left = 20, Top = 165 };
            txtPass = new TextBox { Left = 120, Top = 161, Width = 150, UseSystemPasswordChar = true };

            btnRegistrar = new Button { Text = "Registrar", Left = 120, Top = 210, Width = 110 };
            btnRegistrar.Click += BtnRegistrar_Click;

            btnLimpiar = new Button { Text = "Limpiar", Left = 240, Top = 210, Width = 110 };
            btnLimpiar.Click += BtnLimpiar_Click;

            // Tecla Enter activa Registrar
            AcceptButton = btnRegistrar;

            Controls.AddRange(new Control[] {
                lblTitulo, lblNombre, txtNombre, lblGrado, cmbGrado,
                lblGrupo, cmbGrupo, lblPass, txtPass, btnRegistrar, btnLimpiar
            });
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            // Validaciones simples
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor, ingresa el nombre.", "Falta información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }
            if (cmbGrado.SelectedIndex < 0)
            {
                MessageBox.Show("Selecciona el grado.", "Falta información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbGrado.DroppedDown = true;
                return;
            }
            if (cmbGrupo.SelectedIndex < 0)
            {
                MessageBox.Show("Selecciona el grupo.", "Falta información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbGrupo.DroppedDown = true;
                return;
            }

            // Validación de contraseña
            if (txtPass.Text != "12345")
            {
                MessageBox.Show("Contraseña incorrecta.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPass.SelectAll();
                txtPass.Focus();
                return;
            }

            // Éxito
            string nombre = txtNombre.Text.Trim();
            string grado = cmbGrado.SelectedItem?.ToString() ?? "";
            string grupo = cmbGrupo.SelectedItem?.ToString() ?? "";

            MessageBox.Show(
                $"Registro exitoso:\n\nNombre: {nombre}\nGrado: {grado}\nGrupo: {grupo}",
                "Éxito",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // Opcional: aquí podrías guardar en archivo o base de datos
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            cmbGrado.SelectedIndex = -1;
            cmbGrupo.SelectedIndex = -1;
            txtPass.Clear();
            txtNombre.Focus();
        }
    }
}