using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ParchisMexicano
{
    public partial class Parchís : Form
    {
        private Random random = new Random();
        private int resultadoDado = 0;
        private bool animacionActiva = false;
        private int contadorAnimacion = 0;
        private Image[] imagenesDado;

        // Variables para el tablero
        private const int TAMAÑO_CASILLA = 35;
        private const int NUM_CASILLAS_LADO = 15;
        private Bitmap tableroImagen;
        private List<Ficha> fichas = new List<Ficha>();
        private int jugadorActual = 1; // 1=Rojo, 2=Azul, 3=Amarillo, 4=Verde
        private int[] posicionesFichas = new int[16]; // 4 fichas por jugador
        private Point[] rutaCasillas;

        public Parchís()
        {
            InitializeComponent();
            InicializarDado();
            InicializarTablero();
            InicializarFichas();
            DibujarTablero();
        }

        private void InicializarDado()
        {
            imagenesDado = new Image[6];
            for (int i = 0; i < 6; i++)
            {
                imagenesDado[i] = CrearImagenDado(i + 1);
            }
            picDado.Image = imagenesDado[0];
            lblNumeroDado.Text = "0";
        }

        private Image CrearImagenDado(int numero)
        {
            Bitmap bmp = new Bitmap(100, 100);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                System.Drawing.Drawing2D.LinearGradientBrush brushFondo =
                    new System.Drawing.Drawing2D.LinearGradientBrush(
                        new Point(0, 0),
                        new Point(100, 100),
                        Color.White,
                        Color.LightGray);

                Rectangle caraFrontal = new Rectangle(10, 10, 80, 80);
                g.FillRectangle(brushFondo, caraFrontal);

                Pen penBordeClaro = new Pen(Color.White, 3);
                g.DrawLine(penBordeClaro, 10, 10, 90, 10);
                g.DrawLine(penBordeClaro, 10, 10, 10, 90);

                Pen penBordeOscuro = new Pen(Color.Gray, 3);
                g.DrawLine(penBordeOscuro, 90, 10, 90, 90);
                g.DrawLine(penBordeOscuro, 10, 90, 90, 90);

                g.DrawArc(penBordeClaro, 5, 5, 10, 10, 180, 90);
                g.DrawArc(penBordeClaro, 5, 85, 10, 10, 90, 90);
                g.DrawArc(penBordeOscuro, 85, 5, 10, 10, 270, 90);
                g.DrawArc(penBordeOscuro, 85, 85, 10, 10, 0, 90);

                for (int i = 0; i < 5; i++)
                {
                    int alpha = 30 - (i * 6);
                    using (Pen penSombra = new Pen(Color.FromArgb(alpha, Color.Black), 1))
                    {
                        Rectangle sombra = new Rectangle(8 - i, 8 - i, 84 + (i * 2), 84 + (i * 2));
                        g.DrawRectangle(penSombra, sombra);
                    }
                }

                DibujarPuntos3D(g, numero, caraFrontal);

                System.Drawing.Drawing2D.LinearGradientBrush brushReflejo =
                    new System.Drawing.Drawing2D.LinearGradientBrush(
                        new Point(10, 10),
                        new Point(40, 40),
                        Color.FromArgb(100, Color.White),
                        Color.FromArgb(0, Color.White));

                g.FillRectangle(brushReflejo, 15, 15, 25, 25);
            }
            return bmp;
        }

        private void DibujarPuntos3D(Graphics g, int numero, Rectangle areaDado)
        {
            int tamañoPunto = 12;
            int margen = 15;

            Point[,] posiciones = {
                {
                    new Point(areaDado.Left + margen, areaDado.Top + margen),
                    new Point(areaDado.Left + areaDado.Width / 2 - tamañoPunto/2, areaDado.Top + margen),
                    new Point(areaDado.Right - margen - tamañoPunto, areaDado.Top + margen)
                },
                {
                    new Point(areaDado.Left + margen, areaDado.Top + areaDado.Height / 2 - tamañoPunto/2),
                    new Point(areaDado.Left + areaDado.Width / 2 - tamañoPunto/2, areaDado.Top + areaDado.Height / 2 - tamañoPunto/2),
                    new Point(areaDado.Right - margen - tamañoPunto, areaDado.Top + areaDado.Height / 2 - tamañoPunto/2)
                },
                {
                    new Point(areaDado.Left + margen, areaDado.Bottom - margen - tamañoPunto),
                    new Point(areaDado.Left + areaDado.Width / 2 - tamañoPunto/2, areaDado.Bottom - margen - tamañoPunto),
                    new Point(areaDado.Right - margen - tamañoPunto, areaDado.Bottom - margen - tamañoPunto)
                }
            };

            switch (numero)
            {
                case 1:
                    DibujarPunto3D(g, posiciones[1, 1], tamañoPunto, Color.Red);
                    break;
                case 2:
                    DibujarPunto3D(g, posiciones[0, 0], tamañoPunto, Color.Black);
                    DibujarPunto3D(g, posiciones[2, 2], tamañoPunto, Color.Black);
                    break;
                case 3:
                    DibujarPunto3D(g, posiciones[0, 0], tamañoPunto, Color.Blue);
                    DibujarPunto3D(g, posiciones[1, 1], tamañoPunto, Color.Blue);
                    DibujarPunto3D(g, posiciones[2, 2], tamañoPunto, Color.Blue);
                    break;
                case 4:
                    DibujarPunto3D(g, posiciones[0, 0], tamañoPunto, Color.Green);
                    DibujarPunto3D(g, posiciones[0, 2], tamañoPunto, Color.Green);
                    DibujarPunto3D(g, posiciones[2, 0], tamañoPunto, Color.Green);
                    DibujarPunto3D(g, posiciones[2, 2], tamañoPunto, Color.Green);
                    break;
                case 5:
                    DibujarPunto3D(g, posiciones[0, 0], tamañoPunto, Color.Purple);
                    DibujarPunto3D(g, posiciones[0, 2], tamañoPunto, Color.Purple);
                    DibujarPunto3D(g, posiciones[1, 1], tamañoPunto, Color.Purple);
                    DibujarPunto3D(g, posiciones[2, 0], tamañoPunto, Color.Purple);
                    DibujarPunto3D(g, posiciones[2, 2], tamañoPunto, Color.Purple);
                    break;
                case 6:
                    DibujarPunto3D(g, posiciones[0, 0], tamañoPunto, Color.Orange);
                    DibujarPunto3D(g, posiciones[0, 1], tamañoPunto, Color.Orange);
                    DibujarPunto3D(g, posiciones[0, 2], tamañoPunto, Color.Orange);
                    DibujarPunto3D(g, posiciones[2, 0], tamañoPunto, Color.Orange);
                    DibujarPunto3D(g, posiciones[2, 1], tamañoPunto, Color.Orange);
                    DibujarPunto3D(g, posiciones[2, 2], tamañoPunto, Color.Orange);
                    break;
            }
        }

        private void DibujarPunto3D(Graphics g, Point posicion, int tamaño, Color colorBase)
        {
            Rectangle rectPunto = new Rectangle(posicion.X, posicion.Y, tamaño, tamaño);

            System.Drawing.Drawing2D.PathGradientBrush brushPunto =
                new System.Drawing.Drawing2D.PathGradientBrush(
                    new Point[] {
                        new Point(posicion.X, posicion.Y),
                        new Point(posicion.X + tamaño, posicion.Y),
                        new Point(posicion.X + tamaño, posicion.Y + tamaño),
                        new Point(posicion.X, posicion.Y + tamaño)
                    });

            brushPunto.CenterColor = Color.White;
            brushPunto.SurroundColors = new Color[] { colorBase, colorBase, colorBase, colorBase };
            brushPunto.CenterPoint = new PointF(posicion.X + tamaño / 3, posicion.Y + tamaño / 3);

            g.FillEllipse(brushPunto, rectPunto);

            using (Pen penBorde = new Pen(Color.FromArgb(150, Color.Black), 1))
            {
                g.DrawEllipse(penBorde, rectPunto);
            }

            Rectangle reflejo = new Rectangle(posicion.X + 2, posicion.Y + 2, tamaño / 3, tamaño / 3);
            using (SolidBrush brushReflejo = new SolidBrush(Color.FromArgb(100, Color.White)))
            {
                g.FillEllipse(brushReflejo, reflejo);
            }
        }

        private void IniciarAnimacionDado()
        {
            animacionActiva = true;
            contadorAnimacion = 0;
            btnLanzarDado.Enabled = false;
            timerAnimacion.Start();
        }

        private void FinalizarAnimacionDado()
        {
            timerAnimacion.Stop();
            animacionActiva = false;

            resultadoDado = random.Next(1, 7);
            picDado.Image = imagenesDado[resultadoDado - 1];
            lblNumeroDado.Text = resultadoDado.ToString();

            btnLanzarDado.Enabled = true;

            MessageBox.Show($"¡Sacaste un {resultadoDado}!", "Resultado del Dado");
            ProcesarResultadoDado(resultadoDado);
        }

        private void ProcesarResultadoDado(int resultado)
        {
            string mensaje = "";

            switch (resultado)
            {
                case 5:
                    mensaje = "¡Puedes sacar una ficha!";
                    SacarFichaDeCasa();
                    break;
                case 6:
                    mensaje = "¡Tienes turno extra!";
                    MoverFicha(resultado);
                    break;
                default:
                    mensaje = $"Avanzas {resultado} casillas";
                    MoverFicha(resultado);
                    break;
            }

            ActualizarEstadoJuego(resultado, mensaje);

            if (resultado != 6)
            {
                CambiarTurno();
            }

            DibujarTablero();
        }

        private void SacarFichaDeCasa()
        {
            Ficha fichaEnCasa = fichas.FirstOrDefault(f => f.Jugador == jugadorActual && f.Posicion == -1);

            if (fichaEnCasa != null)
            {
                int casillaSalida = (jugadorActual - 1) * 17;
                fichaEnCasa.Posicion = casillaSalida;
                fichaEnCasa.PosicionActual = rutaCasillas[casillaSalida];

                MessageBox.Show($"¡Jugador {jugadorActual} sacó una ficha!", "Ficha en juego");
            }
            else
            {
                MessageBox.Show("No tienes fichas en casa para sacar", "Info");
            }
        }

        private void MoverFicha(int casillas)
        {
            Ficha fichaEnTablero = fichas.FirstOrDefault(f => f.Jugador == jugadorActual && f.Posicion >= 0 && f.Posicion < 68);

            if (fichaEnTablero != null)
            {
                fichaEnTablero.Posicion += casillas;

                if (fichaEnTablero.Posicion < rutaCasillas.Length)
                {
                    fichaEnTablero.PosicionActual = rutaCasillas[fichaEnTablero.Posicion];
                }
                else
                {
                    MessageBox.Show($"¡Jugador {jugadorActual} llegó a la meta!", "¡Ganador!");
                }
            }
            else
            {
                MessageBox.Show("Necesitas sacar un 5 para sacar una ficha de casa", "Info");
            }
        }

        private void CambiarTurno()
        {
            jugadorActual++;
            if (jugadorActual > 4)
            {
                jugadorActual = 1;
            }

            string[] nombreJugador = { "", "Rojo", "Azul", "Amarillo", "Verde" };
            lblTurnoActual.Text = $"Turno: Jugador {nombreJugador[jugadorActual]}";
            lblMensajeJuego.Text = "";
        }

        private void ActualizarEstadoJuego(int dado, string mensaje)
        {
            Console.WriteLine($"Dado: {dado} - {mensaje}");
            lblMensajeJuego.Text = mensaje;
        }

        private void Parchís_Load(object sender, EventArgs e)
        {

        }

        private void btnLanzarDado_Click(object sender, EventArgs e)
        {
            if (!animacionActiva)
            {
                IniciarAnimacionDado();
            }
        }

        private void timerAnimacion_Tick(object sender, EventArgs e)
        {
            contadorAnimacion++;

            int numeroAleatorio = random.Next(1, 7);
            picDado.Image = imagenesDado[numeroAleatorio - 1];
            lblNumeroDado.Text = numeroAleatorio.ToString();

            if (contadorAnimacion >= 10)
            {
                FinalizarAnimacionDado();
            }
        }

        // MÉTODOS DEL TABLERO
        private void InicializarTablero()
        {
            tableroImagen = new Bitmap(600, 600);
            GenerarRutaCasillas();
        }

        private void GenerarRutaCasillas()
        {
            rutaCasillas = new Point[68];
            int casilla = 0;
            int x, y;

            for (int i = 0; i < 8; i++)
            {
                x = 6 * TAMAÑO_CASILLA + i * TAMAÑO_CASILLA;
                y = 14 * TAMAÑO_CASILLA;
                rutaCasillas[casilla++] = new Point(x, y);
            }

            for (int i = 13; i >= 9; i--)
            {
                x = 14 * TAMAÑO_CASILLA;
                y = i * TAMAÑO_CASILLA;
                rutaCasillas[casilla++] = new Point(x, y);
            }

            for (int i = 13; i >= 6; i--)
            {
                x = 14 * TAMAÑO_CASILLA;
                y = i * TAMAÑO_CASILLA;
                rutaCasillas[casilla++] = new Point(x, y);
            }

            for (int i = 13; i >= 9; i--)
            {
                x = i * TAMAÑO_CASILLA;
                y = 0;
                rutaCasillas[casilla++] = new Point(x, y);
            }

            for (int i = 8; i >= 0; i--)
            {
                x = i * TAMAÑO_CASILLA;
                y = 0;
                rutaCasillas[casilla++] = new Point(x, y);
            }

            for (int i = 1; i <= 5; i++)
            {
                x = 0;
                y = i * TAMAÑO_CASILLA;
                rutaCasillas[casilla++] = new Point(x, y);
            }

            for (int i = 6; i <= 13; i++)
            {
                x = 0;
                y = i * TAMAÑO_CASILLA;
                rutaCasillas[casilla++] = new Point(x, y);
            }

            for (int i = 1; i <= 5; i++)
            {
                x = i * TAMAÑO_CASILLA;
                y = 14 * TAMAÑO_CASILLA;
                rutaCasillas[casilla++] = new Point(x, y);
            }
        }

        private void InicializarFichas()
        {
            for (int jugador = 1; jugador <= 4; jugador++)
            {
                for (int numFicha = 0; numFicha < 4; numFicha++)
                {
                    Ficha ficha = new Ficha(jugador, numFicha);
                    fichas.Add(ficha);
                    ficha.PosicionActual = ObtenerPosicionCasa(jugador, numFicha);
                }
            }
        }

        private Point ObtenerPosicionCasa(int jugador, int numeroFicha)
        {
            int baseX = 0, baseY = 0;

            switch (jugador)
            {
                case 1:
                    baseX = 1 * TAMAÑO_CASILLA;
                    baseY = 9 * TAMAÑO_CASILLA;
                    break;
                case 2:
                    baseX = 9 * TAMAÑO_CASILLA;
                    baseY = 9 * TAMAÑO_CASILLA;
                    break;
                case 3:
                    baseX = 9 * TAMAÑO_CASILLA;
                    baseY = 1 * TAMAÑO_CASILLA;
                    break;
                case 4:
                    baseX = 1 * TAMAÑO_CASILLA;
                    baseY = 1 * TAMAÑO_CASILLA;
                    break;
            }

            int offsetX = (numeroFicha % 2) * TAMAÑO_CASILLA * 2;
            int offsetY = (numeroFicha / 2) * TAMAÑO_CASILLA * 2;

            return new Point(baseX + offsetX, baseY + offsetY);
        }

        private void DibujarTablero()
        {
            using (Graphics g = Graphics.FromImage(tableroImagen))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                DibujarCuadricula(g);
                DibujarCasas(g);
                DibujarRecorrido(g);
                DibujarZonaCentral(g);
                DibujarFichas(g);
            }

            picTablero.Image = tableroImagen;
        }

        private void DibujarCuadricula(Graphics g)
        {
            using (Pen penGrid = new Pen(Color.LightGray, 1))
            {
                for (int i = 0; i <= NUM_CASILLAS_LADO; i++)
                {
                    g.DrawLine(penGrid, i * TAMAÑO_CASILLA, 0, i * TAMAÑO_CASILLA, 600);
                    g.DrawLine(penGrid, 0, i * TAMAÑO_CASILLA, 600, i * TAMAÑO_CASILLA);
                }
            }
        }

        private void DibujarCasas(Graphics g)
        {
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(100, Color.Red)))
            {
                g.FillRectangle(brush, 0, 9 * TAMAÑO_CASILLA, 6 * TAMAÑO_CASILLA, 6 * TAMAÑO_CASILLA);
            }

            using (SolidBrush brush = new SolidBrush(Color.FromArgb(100, Color.Blue)))
            {
                g.FillRectangle(brush, 9 * TAMAÑO_CASILLA, 9 * TAMAÑO_CASILLA, 6 * TAMAÑO_CASILLA, 6 * TAMAÑO_CASILLA);
            }

            using (SolidBrush brush = new SolidBrush(Color.FromArgb(100, Color.Yellow)))
            {
                g.FillRectangle(brush, 9 * TAMAÑO_CASILLA, 0, 6 * TAMAÑO_CASILLA, 6 * TAMAÑO_CASILLA);
            }

            using (SolidBrush brush = new SolidBrush(Color.FromArgb(100, Color.Green)))
            {
                g.FillRectangle(brush, 0, 0, 6 * TAMAÑO_CASILLA, 6 * TAMAÑO_CASILLA);
            }
        }

        private void DibujarRecorrido(Graphics g)
        {
            using (Pen penCasilla = new Pen(Color.Black, 2))
            {
                foreach (Point pos in rutaCasillas)
                {
                    Rectangle rect = new Rectangle(pos.X, pos.Y, TAMAÑO_CASILLA, TAMAÑO_CASILLA);
                    g.DrawRectangle(penCasilla, rect);
                }
            }

            DibujarCasillaSalida(g, rutaCasillas[0], Color.Red);
            DibujarCasillaSalida(g, rutaCasillas[17], Color.Blue);
            DibujarCasillaSalida(g, rutaCasillas[34], Color.Yellow);
            DibujarCasillaSalida(g, rutaCasillas[51], Color.Green);
        }

        private void DibujarCasillaSalida(Graphics g, Point pos, Color color)
        {
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(150, color)))
            {
                g.FillRectangle(brush, pos.X, pos.Y, TAMAÑO_CASILLA, TAMAÑO_CASILLA);
            }
        }

        private void DibujarZonaCentral(Graphics g)
        {
            int centroX = 6 * TAMAÑO_CASILLA;
            int centroY = 6 * TAMAÑO_CASILLA;
            int tamañoCentro = 3 * TAMAÑO_CASILLA;

            Point[] triangulo;

            triangulo = new Point[] {
                new Point(centroX + tamañoCentro/2, centroY + tamañoCentro),
                new Point(centroX, centroY + tamañoCentro),
                new Point(centroX + tamañoCentro/2, centroY + tamañoCentro/2)
            };
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(100, Color.Red)))
            {
                g.FillPolygon(brush, triangulo);
            }

            triangulo = new Point[] {
                new Point(centroX + tamañoCentro, centroY + tamañoCentro/2),
                new Point(centroX + tamañoCentro, centroY + tamañoCentro),
                new Point(centroX + tamañoCentro/2, centroY + tamañoCentro/2)
            };
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(100, Color.Blue)))
            {
                g.FillPolygon(brush, triangulo);
            }

            triangulo = new Point[] {
                new Point(centroX + tamañoCentro/2, centroY),
                new Point(centroX + tamañoCentro, centroY),
                new Point(centroX + tamañoCentro/2, centroY + tamañoCentro/2)
            };
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(100, Color.Yellow)))
            {
                g.FillPolygon(brush, triangulo);
            }

            triangulo = new Point[] {
                new Point(centroX, centroY + tamañoCentro/2),
                new Point(centroX, centroY),
                new Point(centroX + tamañoCentro/2, centroY + tamañoCentro/2)
            };
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(100, Color.Green)))
            {
                g.FillPolygon(brush, triangulo);
            }

            using (SolidBrush brush = new SolidBrush(Color.Gold))
            {
                int radio = 20;
                g.FillEllipse(brush, centroX + tamañoCentro / 2 - radio,
                                    centroY + tamañoCentro / 2 - radio,
                                    radio * 2, radio * 2);
            }
        }

        private void DibujarFichas(Graphics g)
        {
            foreach (Ficha ficha in fichas)
            {
                int radio = TAMAÑO_CASILLA / 3;
                int x = ficha.PosicionActual.X + TAMAÑO_CASILLA / 2 - radio;
                int y = ficha.PosicionActual.Y + TAMAÑO_CASILLA / 2 - radio;

                using (SolidBrush brushSombra = new SolidBrush(Color.FromArgb(100, Color.Black)))
                {
                    g.FillEllipse(brushSombra, x + 2, y + 2, radio * 2, radio * 2);
                }

                using (SolidBrush brush = new SolidBrush(ficha.Color))
                {
                    g.FillEllipse(brush, x, y, radio * 2, radio * 2);
                }

                using (Pen pen = new Pen(Color.Black, 2))
                {
                    g.DrawEllipse(pen, x, y, radio * 2, radio * 2);
                }

                using (Font font = new Font("Arial", 8, FontStyle.Bold))
                using (SolidBrush brushTexto = new SolidBrush(Color.White))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;

                    g.DrawString((ficha.NumeroFicha + 1).ToString(), font, brushTexto,
                                x + radio, y + radio, sf);
                }
            }
        }

        // CLASE FICHA
        public class Ficha
        {
            public int Jugador { get; set; }
            public int Posicion { get; set; }
            public Point PosicionActual { get; set; }
            public Color Color { get; set; }
            public int NumeroFicha { get; set; }

            public Ficha(int jugador, int numeroFicha)
            {
                Jugador = jugador;
                NumeroFicha = numeroFicha;
                Posicion = -1;

                switch (jugador)
                {
                    case 1: Color = Color.Red; break;
                    case 2: Color = Color.Blue; break;
                    case 3: Color = Color.Yellow; break;
                    case 4: Color = Color.Green; break;
                }
            }
        }
    }
}