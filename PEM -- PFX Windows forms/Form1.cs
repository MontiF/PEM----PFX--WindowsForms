using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;

namespace PEM____PFX_Windows_forms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //CREAR PFX
        private void btnCrearPfx_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(txtPathCER.Text) || !File.Exists(txtPathKEY.Text))
                {
                    MessageBox.Show("Por favor, seleccione archivos .CER y .KEY válidos.", "Error de archivos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                byte[] cerBytes = File.ReadAllBytes(txtPathCER.Text);
                using var certificadoBase = new X509Certificate2(cerBytes);

                using var rsa = RSA.Create();
                rsa.ImportFromPem(File.ReadAllText(txtPathKEY.Text));

                if (string.IsNullOrEmpty(txtPassCrear.Text))
                {
                    MessageBox.Show("El archivo debe de tener contraseña");
                    return;
                }

                using var certificadoConLlave = certificadoBase.CopyWithPrivateKey(rsa);
                byte[] pfxBytes = certificadoConLlave.Export(X509ContentType.Pfx, txtPassCrear.Text);

                File.WriteAllBytes(txtPathDestinoPfx.Text, pfxBytes);
                MessageBox.Show("Archivo PFX creado con éxito.", "Operación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarControlesCreacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear el PFX: {ex.Message}", "Error Criptográfico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //EXTRAER DE PFX
        private void btnExtraerPfx_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(txtPathPFX_Origen.Text))
                {
                    MessageBox.Show("Seleccione un archivo PFX de origen.", "Archivo no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(txtPassExtraer.Text))
                {
                    MessageBox.Show("Rellena el campo contraseña");
                    return;
                }

                var cer = new X509Certificate2(txtPathPFX_Origen.Text, txtPassExtraer.Text, X509KeyStorageFlags.Exportable | X509KeyStorageFlags.MachineKeySet);

                if (!Directory.Exists(txtFolderDestino.Text))
                {
                    Directory.CreateDirectory(txtFolderDestino.Text);
                }

                string nombreBase = Path.GetFileNameWithoutExtension(txtPathPFX_Origen.Text);

                // Exportar Certificado
                File.WriteAllText(Path.Combine(txtFolderDestino.Text, $"{nombreBase}_extraido.cer"), cer.ExportCertificatePem());

                // Exportar Llave Privada
                using RSA rsa = cer.GetRSAPrivateKey();
                if (rsa != null)
                {
                    File.WriteAllText(Path.Combine(txtFolderDestino.Text, $"{nombreBase}_extraida.key"), rsa.ExportPkcs8PrivateKeyPem());
                }

                MessageBox.Show("Certificado y Llave extraídos correctamente.", "Extracción Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarControlesExtraccion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en la extracción: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //MÉTODOS DE BÚSQUEDA
        private void btnExamineCER_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog { Filter = "Certificado (*.cer)|*.cer|Todos|*.*" };
            if (ofd.ShowDialog() == DialogResult.OK) txtPathCER.Text = ofd.FileName;
        }

        private void btnExamineKEY_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog { Filter = "Llave Privada (*.key)|*.key|Todos|*.*" };
            if (ofd.ShowDialog() == DialogResult.OK) txtPathKEY.Text = ofd.FileName;
        }

        private void btnExamineDestinoPfx_Click(object sender, EventArgs e)
        {
            using SaveFileDialog sfd = new SaveFileDialog { Filter = "Archivo PFX (*.pfx)|*.pfx" };
            if (sfd.ShowDialog() == DialogResult.OK) txtPathDestinoPfx.Text = sfd.FileName;
        }

        private void btnExaminePFX_Origen_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog { Filter = "Archivo PFX (*.pfx)|*.pfx" };
            if (ofd.ShowDialog() == DialogResult.OK) txtPathPFX_Origen.Text = ofd.FileName;
        }

        private void btnExamineFolder_Click(object sender, EventArgs e)
        {
            using FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK) txtFolderDestino.Text = fbd.SelectedPath;
        }


        //LIMPIAR CONTROLES

        private void LimpiarControlesCreacion()
        {
            txtPathCER.Clear();
            txtPathKEY.Clear();
            txtPathDestinoPfx.Clear();
            txtPassCrear.Clear();
        }
        private void LimpiarControlesExtraccion()
        {
            txtPathPFX_Origen.Clear();
            txtPassExtraer.Clear();
            txtFolderDestino.Clear();
        }

        private void labelTitulo1_Click(object sender, EventArgs e)
        {

        }

        private void labelTitulo2_Click(object sender, EventArgs e)
        {

        }
    }
}