namespace PEM____PFX_Windows_forms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtPathCER = new TextBox();
            btnExamineCER = new Button();
            txtPathKEY = new TextBox();
            btnExamineKEY = new Button();
            txtPathDestinoPfx = new TextBox();
            btnExamineDestinoPfx = new Button();
            txtPassCrear = new TextBox();
            btnCrearPfx = new Button();
            txtPathPFX_Origen = new TextBox();
            btnExaminePFX_Origen = new Button();
            txtPassExtraer = new TextBox();
            txtFolderDestino = new TextBox();
            btnExamineFolder = new Button();
            btnExtraerPfx = new Button();
            labelTitulo1 = new Label();
            labelTitulo2 = new Label();
            SuspendLayout();
            // 
            // txtPathCER
            // 
            txtPathCER.Location = new Point(20, 35);
            txtPathCER.Name = "txtPathCER";
            txtPathCER.PlaceholderText = "Ruta del .CER";
            txtPathCER.Size = new Size(230, 23);
            txtPathCER.TabIndex = 1;
            // 
            // btnExamineCER
            // 
            btnExamineCER.Location = new Point(255, 35);
            btnExamineCER.Name = "btnExamineCER";
            btnExamineCER.Size = new Size(35, 23);
            btnExamineCER.TabIndex = 2;
            btnExamineCER.Text = "...";
            btnExamineCER.Click += btnExamineCER_Click;
            // 
            // txtPathKEY
            // 
            txtPathKEY.Location = new Point(20, 65);
            txtPathKEY.Name = "txtPathKEY";
            txtPathKEY.PlaceholderText = "Ruta de la .KEY";
            txtPathKEY.Size = new Size(230, 23);
            txtPathKEY.TabIndex = 3;
            // 
            // btnExamineKEY
            // 
            btnExamineKEY.Location = new Point(255, 65);
            btnExamineKEY.Name = "btnExamineKEY";
            btnExamineKEY.Size = new Size(35, 23);
            btnExamineKEY.TabIndex = 4;
            btnExamineKEY.Text = "...";
            btnExamineKEY.Click += btnExamineKEY_Click;
            // 
            // txtPathDestinoPfx
            // 
            txtPathDestinoPfx.Location = new Point(20, 95);
            txtPathDestinoPfx.Name = "txtPathDestinoPfx";
            txtPathDestinoPfx.PlaceholderText = "Guardar PFX como...";
            txtPathDestinoPfx.Size = new Size(230, 23);
            txtPathDestinoPfx.TabIndex = 5;
            // 
            // btnExamineDestinoPfx
            // 
            btnExamineDestinoPfx.Location = new Point(255, 95);
            btnExamineDestinoPfx.Name = "btnExamineDestinoPfx";
            btnExamineDestinoPfx.Size = new Size(35, 23);
            btnExamineDestinoPfx.TabIndex = 6;
            btnExamineDestinoPfx.Text = "...";
            btnExamineDestinoPfx.Click += btnExamineDestinoPfx_Click;
            // 
            // txtPassCrear
            // 
            txtPassCrear.Location = new Point(20, 125);
            txtPassCrear.Name = "txtPassCrear";
            txtPassCrear.PlaceholderText = "Contraseña nueva PFX";
            txtPassCrear.Size = new Size(270, 23);
            txtPassCrear.TabIndex = 7;
            txtPassCrear.UseSystemPasswordChar = true;
            // 
            // btnCrearPfx
            // 
            btnCrearPfx.Location = new Point(20, 155);
            btnCrearPfx.Name = "btnCrearPfx";
            btnCrearPfx.Size = new Size(270, 35);
            btnCrearPfx.TabIndex = 8;
            btnCrearPfx.Text = "GENERAR PFX";
            btnCrearPfx.Click += btnCrearPfx_Click;
            // 
            // txtPathPFX_Origen
            // 
            txtPathPFX_Origen.Location = new Point(20, 240);
            txtPathPFX_Origen.Name = "txtPathPFX_Origen";
            txtPathPFX_Origen.PlaceholderText = "RUTA del .PFX";
            txtPathPFX_Origen.Size = new Size(230, 23);
            txtPathPFX_Origen.TabIndex = 10;
            // 
            // btnExaminePFX_Origen
            // 
            btnExaminePFX_Origen.Location = new Point(255, 240);
            btnExaminePFX_Origen.Name = "btnExaminePFX_Origen";
            btnExaminePFX_Origen.Size = new Size(35, 23);
            btnExaminePFX_Origen.TabIndex = 11;
            btnExaminePFX_Origen.Text = "...";
            btnExaminePFX_Origen.Click += btnExaminePFX_Origen_Click;
            // 
            // txtPassExtraer
            // 
            txtPassExtraer.Location = new Point(20, 270);
            txtPassExtraer.Name = "txtPassExtraer";
            txtPassExtraer.PlaceholderText = "Contraseña del PFX";
            txtPassExtraer.Size = new Size(270, 23);
            txtPassExtraer.TabIndex = 12;
            txtPassExtraer.UseSystemPasswordChar = true;
            // 
            // txtFolderDestino
            // 
            txtFolderDestino.Location = new Point(20, 300);
            txtFolderDestino.Name = "txtFolderDestino";
            txtFolderDestino.PlaceholderText = "Guardar CER Y KEY en...";
            txtFolderDestino.Size = new Size(230, 23);
            txtFolderDestino.TabIndex = 13;
            // 
            // btnExamineFolder
            // 
            btnExamineFolder.Location = new Point(255, 300);
            btnExamineFolder.Name = "btnExamineFolder";
            btnExamineFolder.Size = new Size(35, 23);
            btnExamineFolder.TabIndex = 14;
            btnExamineFolder.Text = "...";
            btnExamineFolder.Click += btnExamineFolder_Click;
            // 
            // btnExtraerPfx
            // 
            btnExtraerPfx.Location = new Point(20, 330);
            btnExtraerPfx.Name = "btnExtraerPfx";
            btnExtraerPfx.Size = new Size(270, 35);
            btnExtraerPfx.TabIndex = 15;
            btnExtraerPfx.Text = "EXTRAER CONTENIDO";
            btnExtraerPfx.Click += btnExtraerPfx_Click;
            // 
            // labelTitulo1
            // 
            labelTitulo1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelTitulo1.Location = new Point(20, 10);
            labelTitulo1.Name = "labelTitulo1";
            labelTitulo1.Size = new Size(230, 23);
            labelTitulo1.TabIndex = 0;
            labelTitulo1.Text = "CREAR ARCHIVO PFX -- ( CER + KEY )";
            labelTitulo1.Click += labelTitulo1_Click;
            // 
            // labelTitulo2
            // 
            labelTitulo2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelTitulo2.Location = new Point(20, 215);
            labelTitulo2.Name = "labelTitulo2";
            labelTitulo2.Size = new Size(187, 23);
            labelTitulo2.TabIndex = 9;
            labelTitulo2.Text = "EXTRAER ( KEY y CER ) DE PFX";
            labelTitulo2.Click += labelTitulo2_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(310, 419);
            Controls.Add(labelTitulo1);
            Controls.Add(txtPathCER);
            Controls.Add(btnExamineCER);
            Controls.Add(txtPathKEY);
            Controls.Add(btnExamineKEY);
            Controls.Add(txtPathDestinoPfx);
            Controls.Add(btnExamineDestinoPfx);
            Controls.Add(txtPassCrear);
            Controls.Add(btnCrearPfx);
            Controls.Add(labelTitulo2);
            Controls.Add(txtPathPFX_Origen);
            Controls.Add(btnExaminePFX_Origen);
            Controls.Add(txtPassExtraer);
            Controls.Add(txtFolderDestino);
            Controls.Add(btnExamineFolder);
            Controls.Add(btnExtraerPfx);
            Name = "Form1";
            Text = "Gestor PFX - PEM";
            ResumeLayout(false);
            PerformLayout();
        }

        // DECLARACIONES DE CONTROLES
        private System.Windows.Forms.TextBox txtPathCER, txtPathKEY, txtPathDestinoPfx, txtPassCrear;
        private System.Windows.Forms.TextBox txtPathPFX_Origen, txtPassExtraer, txtFolderDestino;
        private System.Windows.Forms.Button btnCrearPfx, btnExtraerPfx, btnExamineCER, btnExamineKEY, btnExamineDestinoPfx;
        private System.Windows.Forms.Button btnExaminePFX_Origen, btnExamineFolder;
        private System.Windows.Forms.Label labelTitulo1, labelTitulo2;
    }
}