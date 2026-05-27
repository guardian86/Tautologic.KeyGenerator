using System.Security.Cryptography;
using System.Text;

namespace Tautologic.KeyGenerator
{

    // Clase principal que dibuja la ventana y contiene la lógica
    public partial class MainForm : Form
    {

        // LA MISMA CLAVE SECRETA QUE LE DISTE AL POS (¡Deben ser idénticas!)
        private const string SECRET_KEY = "Tautologic_Offline_SaaS_Key_99X!";

        private TextBox txtLicenciaId;
        private ComboBox cmbMes;
        private NumericUpDown numAnio;
        private TextBox txtToken;

        public MainForm()
        {
            // Configuración de la ventana
            Text = "Tautologic - Generador de Licencias";
            Size = new Size(380, 350);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            // 1. Licencia ID (Cliente)
            Controls.Add(new Label { Text = "ID de Licencia (Ej. CLIENTE-001):", Top = 20, Left = 20, Width = 300 });
            txtLicenciaId = new TextBox { Top = 45, Left = 20, Width = 320, CharacterCasing = CharacterCasing.Upper };
            Controls.Add(txtLicenciaId);

            // 2. Mes y Año a renovar
            Controls.Add(new Label { Text = "Válido hasta (Año y Mes):", Top = 85, Left = 20, Width = 300 });

            numAnio = new NumericUpDown { Top = 110, Left = 20, Width = 100, Minimum = 2024, Maximum = 2050, Value = DateTime.Now.Year };
            Controls.Add(numAnio);

            cmbMes = new ComboBox { Top = 110, Left = 130, Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
            for (int i = 1; i <= 12; i++) cmbMes.Items.Add(i.ToString("D2")); // Agrega 01, 02, ..., 12
            cmbMes.SelectedItem = DateTime.Now.AddMonths(1).Month.ToString("D2"); // Selecciona el mes siguiente por defecto
            Controls.Add(cmbMes);

            // 3. Botón Generar
            Button btnGenerar = new Button { Text = "Generar Token", Top = 160, Left = 20, Width = 320, Height = 40, BackColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnGenerar.Click += GenerarToken_Click;
            Controls.Add(btnGenerar);

            // 4. Resultado (Token)
            Controls.Add(new Label { Text = "Token de Activación:", Top = 220, Left = 20, Width = 300 });
            txtToken = new TextBox { Top = 245, Left = 20, Width = 230, ReadOnly = true, Font = new Font("Consolas", 12, FontStyle.Bold) };
            Controls.Add(txtToken);

            // 5. Botón Copiar
            Button btnCopiar = new Button { Text = "Copiar", Top = 244, Left = 260, Width = 80, Height = 28 };
            btnCopiar.Click += (s, e) => {
                if (!string.IsNullOrEmpty(txtToken.Text))
                {
                    Clipboard.SetText(txtToken.Text);
                    MessageBox.Show("¡Token copiado al portapapeles!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            Controls.Add(btnCopiar);
        }

        private void GenerarToken_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLicenciaId.Text))
            {
                MessageBox.Show("Por favor ingresa el ID de la Licencia.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string licenciaId = txtLicenciaId.Text.Trim();
            string anio = numAnio.Value.ToString();
            string mes = cmbMes.SelectedItem.ToString();

            // LA FÓRMULA MÁGICA: Exactamente igual a la del prompt del POS
            string cadenaAEncriptar = $"{licenciaId}{anio}-{mes}{SECRET_KEY}";

            // Calcular el Hash SHA-256
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(cadenaAEncriptar));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }

                // Tomamos los primeros 8 caracteres y los pasamos a mayúsculas
                string tokenGenerado = builder.ToString().Substring(0, 8).ToUpper();

                // Mostrar en la pantalla
                txtToken.Text = tokenGenerado;
            }
        }
    }
}
