namespace ParchisMexicano
{
    partial class Parchís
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Parchís));
            picDado = new PictureBox();
            btnLanzarDado = new Button();
            lblNumeroDado = new Label();
            timerAnimacion = new System.Windows.Forms.Timer(components);
            panel1 = new Panel();
            picTablero = new PictureBox();
            lblTurnoActual = new Label();
            lblMensajeJuego = new Label();
            ((System.ComponentModel.ISupportInitialize)picDado).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picTablero).BeginInit();
            SuspendLayout();
            // 
            // picDado
            // 
            picDado.BorderStyle = BorderStyle.FixedSingle;
            picDado.Location = new Point(726, 113);
            picDado.Name = "picDado";
            picDado.Size = new Size(100, 100);
            picDado.TabIndex = 0;
            picDado.TabStop = false;
            // 
            // btnLanzarDado
            // 
            btnLanzarDado.Location = new Point(726, 252);
            btnLanzarDado.Name = "btnLanzarDado";
            btnLanzarDado.Size = new Size(100, 30);
            btnLanzarDado.TabIndex = 1;
            btnLanzarDado.Text = "Lanzar Dado";
            btnLanzarDado.UseVisualStyleBackColor = true;
            btnLanzarDado.Click += btnLanzarDado_Click;
            // 
            // lblNumeroDado
            // 
            lblNumeroDado.AutoSize = true;
            lblNumeroDado.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNumeroDado.Location = new Point(770, 228);
            lblNumeroDado.Name = "lblNumeroDado";
            lblNumeroDado.Size = new Size(19, 21);
            lblNumeroDado.TabIndex = 2;
            lblNumeroDado.Text = "0";
            lblNumeroDado.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timerAnimacion
            // 
            timerAnimacion.Tick += timerAnimacion_Tick;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(picTablero);
            panel1.Location = new Point(20, 20);
            panel1.Name = "panel1";
            panel1.Size = new Size(600, 600);
            panel1.TabIndex = 3;
            // 
            // picTablero
            // 
            picTablero.Dock = DockStyle.Fill;
            picTablero.ImageLocation = "0,0";
            picTablero.InitialImage = (Image)resources.GetObject("picTablero.InitialImage");
            picTablero.Location = new Point(0, 0);
            picTablero.Name = "picTablero";
            picTablero.Size = new Size(600, 600);
            picTablero.SizeMode = PictureBoxSizeMode.StretchImage;
            picTablero.TabIndex = 0;
            picTablero.TabStop = false;
            // 
            // lblTurnoActual
            // 
            lblTurnoActual.Location = new Point(656, 20);
            lblTurnoActual.Name = "lblTurnoActual";
            lblTurnoActual.Size = new Size(200, 30);
            lblTurnoActual.TabIndex = 4;
            lblTurnoActual.Text = "Turno: Jugador 1";
            // 
            // lblMensajeJuego
            // 
            lblMensajeJuego.Location = new Point(656, 50);
            lblMensajeJuego.Name = "lblMensajeJuego";
            lblMensajeJuego.Size = new Size(200, 30);
            lblMensajeJuego.TabIndex = 5;
            lblMensajeJuego.Text = "Turno: Jugador 1";
            // 
            // Parchís
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightBlue;
            ClientSize = new Size(984, 661);
            Controls.Add(lblMensajeJuego);
            Controls.Add(lblTurnoActual);
            Controls.Add(panel1);
            Controls.Add(lblNumeroDado);
            Controls.Add(btnLanzarDado);
            Controls.Add(picDado);
            Name = "Parchís";
            Text = "Parchís Mexicano";
            Load += Parchís_Load;
            ((System.ComponentModel.ISupportInitialize)picDado).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picTablero).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picDado;
        private Button btnLanzarDado;
        private Label lblNumeroDado;
        private System.Windows.Forms.Timer timerAnimacion;
        private Panel panel1;
        private Label lblTurnoActual;
        private PictureBox picTablero;
        private Label lblMensajeJuego;
    }
}
