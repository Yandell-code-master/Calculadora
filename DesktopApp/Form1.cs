using System.Drawing.Text;
using System.Media;
using System.Reflection;

namespace DesktopApp
{
    public partial class Form1 : Form
    {
        double primero;
        double segundo;
        double resultado;
        string operacion = "";
        string entradaActual = "";
        string expresionActual = "";

        PrivateFontCollection _fuenteNaruto = new();
        SoundPlayer? _sonidoJutsu;
        SoundPlayer? _sonidoNumero;
        SoundPlayer? _sonidoOperador;
        SoundPlayer? _sonidoFuncion;
        SoundPlayer? _sonidoClear;
        SoundPlayer? _sonidoRetroceso;
        bool _sonidoActivo = true;
        Label? lblTitulo;
        Panel? separador;
        Button? btnSonido;

        public Form1()
        {
            InitializeComponent();
            CargarRecursos();
            CargarIcono();
            CrearPanelDecorativo();
            CrearSeparador();
            AjustarLayout();
            AplicarTemaKonoha();
        }

        private void CargarIcono()
        {
            try
            {
                string resourceName = "DesktopApp.Resources.icon.ico";
                using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
                if (stream != null)
                    this.Icon = new Icon(stream);
            }
            catch { }
        }

        private string _rutaRecursos = "";

        private void CargarRecursos()
        {
            string local = Application.StartupPath;
            bool archivosEnDisco = File.Exists(Path.Combine(local, "Sounds", "numero.wav"));

            if (!archivosEnDisco)
            {
                _rutaRecursos = Path.Combine(Path.GetTempPath(), "KonohaCalculator");
                Directory.CreateDirectory(Path.Combine(_rutaRecursos, "Sounds"));
                Directory.CreateDirectory(Path.Combine(_rutaRecursos, "Fonts"));
                ExtraerRecurso("Sounds", "numero.wav");
                ExtraerRecurso("Sounds", "operador.wav");
                ExtraerRecurso("Sounds", "funcion.wav");
                ExtraerRecurso("Sounds", "clear.wav");
                ExtraerRecurso("Sounds", "retroceso.wav");
                ExtraerRecurso("Sounds", "jutsu.wav");
                ExtraerRecurso("Fonts", "njnaruto.ttf");
                local = _rutaRecursos;
            }

            try
            {
                string ruta = Path.Combine(local, "Fonts", "njnaruto.ttf");
                if (File.Exists(ruta))
                    _fuenteNaruto.AddFontFile(ruta);
            }
            catch { }

            _sonidoNumero = CargarSonido(local, "Sounds", "numero.wav");
            _sonidoOperador = CargarSonido(local, "Sounds", "operador.wav");
            _sonidoFuncion = CargarSonido(local, "Sounds", "funcion.wav");
            _sonidoClear = CargarSonido(local, "Sounds", "clear.wav");
            _sonidoRetroceso = CargarSonido(local, "Sounds", "retroceso.wav");
            _sonidoJutsu = CargarSonido(local, "Sounds", "jutsu.wav");
        }

        private void ExtraerRecurso(string carpeta, string nombre)
        {
            string destino = Path.Combine(_rutaRecursos, carpeta, nombre);
            if (File.Exists(destino)) return;
            try
            {
                string resourceName = $"DesktopApp.{carpeta}.{nombre}";
                using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
                if (stream != null)
                {
                    using var fs = new FileStream(destino, FileMode.Create);
                    stream.CopyTo(fs);
                }
            }
            catch { }
        }

        private SoundPlayer? CargarSonido(string basePath, string subcarpeta, string nombre)
        {
            try
            {
                string ruta = Path.Combine(basePath, subcarpeta, nombre);
                if (File.Exists(ruta))
                    return new SoundPlayer(ruta);
            }
            catch { }
            return null;
        }

        private Font? ObtenerFuenteNaruto(float size, FontStyle style)
        {
            try
            {
                if (_fuenteNaruto.Families.Length > 0)
                    return new Font(_fuenteNaruto.Families[0], size, style);
            }
            catch { }
            return null;
        }

        private void ReproducirSonido(SoundPlayer? player)
        {
            if (!_sonidoActivo || player == null) return;
            try { player.Play(); } catch { }
        }

        private void CrearPanelDecorativo()
        {
            lblTitulo = new Label
            {
                Text = "🍃 ALDEA DE LA HOJA",
                Font = ObtenerFuenteNaruto(12, FontStyle.Bold) ?? new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 125, 50),
                BackColor = Color.FromArgb(255, 243, 224),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(330, 35),
                Location = new Point(0, 0),
                Name = "lblTitulo"
            };
            this.Controls.Add(lblTitulo);

            btnSonido = new Button
            {
                Text = "🔊",
                Font = ObtenerFuenteNaruto(10, FontStyle.Regular) ?? new Font("Segoe UI", 10),
                Size = new Size(28, 28),
                Location = new Point(294, 4),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(46, 125, 50),
                Cursor = Cursors.Hand,
                Name = "btnSonido",
                TabStop = false
            };
            btnSonido.FlatAppearance.BorderSize = 0;
            btnSonido.Click += btnSonido_Click;
            this.Controls.Add(btnSonido);
            btnSonido.BringToFront();
        }

        private void CrearSeparador()
        {
            separador = new Panel
            {
                Size = new Size(330, 4),
                Location = new Point(0, 156),
                BackColor = Color.FromArgb(255, 111, 0),
                Name = "separador"
            };
            this.Controls.Add(separador);
        }

        private void AjustarLayout()
        {
            panel1.Location = new Point(0, 35);
            panel1.Size = new Size(330, 121);
            txtPantalla.Size = new Size(330, 121);
            tableLayoutPanel1.Dock = DockStyle.None;
            tableLayoutPanel1.Location = new Point(0, 160);
            tableLayoutPanel1.Size = new Size(330, 360);
        }

        private void btnSonido_Click(object? sender, EventArgs e)
        {
            _sonidoActivo = !_sonidoActivo;
            if (btnSonido != null)
            {
                btnSonido.Text = _sonidoActivo ? "🔊" : "🔇";
                if (_sonidoActivo)
                    ReproducirSonido(_sonidoJutsu);
            }
        }

        private void Boton_Click(object sender, EventArgs e)
        {
            Button botonPresionado = (Button)sender;
            string textoBoton = botonPresionado.Text;

            if (textoBoton == "+" || textoBoton == "-" || textoBoton == "x" || textoBoton == "÷")
            {
                if (double.TryParse(entradaActual, out primero))
                {
                    operacion = textoBoton;
                    expresionActual = primero + " " + operacion;
                    entradaActual = "";
                    ReproducirSonido(_sonidoOperador);
                }
                return;
            }

            if (textoBoton == "." && entradaActual.Contains("."))
                return;

            if (entradaActual == "0" && textoBoton != ".")
                entradaActual = "";

            entradaActual += textoBoton;
            ActualizarPantalla(entradaActual);
            ReproducirSonido(_sonidoNumero);
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(entradaActual, out segundo))
                return;

            switch (operacion)
            {
                case "+":
                    resultado = primero + segundo;
                    break;
                case "-":
                    resultado = primero - segundo;
                    break;
                case "x":
                    resultado = primero * segundo;
                    break;
                case "÷":
                    if (segundo != 0)
                        resultado = primero / segundo;
                    else
                    {
                        ActualizarPantalla("Error");
                        entradaActual = "";
                        return;
                    }
                    break;
                default:
                    return;
            }

            string expr = $"{primero} {operacion} {segundo} =";
            entradaActual = resultado.ToString();
            ActualizarPantalla(entradaActual, expr);
            ReproducirSonido(_sonidoJutsu);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            primero = 0;
            segundo = 0;
            resultado = 0;
            operacion = "";
            expresionActual = "";
            entradaActual = "0";
            ActualizarPantalla(entradaActual);
            ReproducirSonido(_sonidoClear);
        }

        private void btnLimpiarEntrada_Click(object sender, EventArgs e)
        {
            entradaActual = "0";
            ActualizarPantalla(entradaActual);
            ReproducirSonido(_sonidoClear);
        }

        private void btnRetroceso_Click(object sender, EventArgs e)
        {
            if (entradaActual.Length <= 0) return;
            entradaActual = entradaActual[..^1];
            if (entradaActual == "")
                entradaActual = "0";
            ActualizarPantalla(entradaActual);
            ReproducirSonido(_sonidoRetroceso);
        }

        private void btnMasMenos_Click(object sender, EventArgs e)
        {
            if (double.TryParse(entradaActual, out double valorTemporal))
            {
                valorTemporal *= -1;
                entradaActual = valorTemporal.ToString();
                ActualizarPantalla(entradaActual);
                ReproducirSonido(_sonidoFuncion);
            }
        }

        private void btnInverso_Click(object sender, EventArgs e)
        {
            if (double.TryParse(entradaActual, out double valorTemporal))
            {
                if (valorTemporal != 0)
                {
                    valorTemporal = 1 / valorTemporal;
                    entradaActual = valorTemporal.ToString();
                    ActualizarPantalla(entradaActual);
                }
                else
                {
                    ActualizarPantalla("Error");
                    entradaActual = "0";
                }
                ReproducirSonido(_sonidoFuncion);
            }
        }

        private void btnCuadrado_Click(object sender, EventArgs e)
        {
            if (double.TryParse(entradaActual, out double valorTemporal))
            {
                valorTemporal = Math.Pow(valorTemporal, 2);
                entradaActual = valorTemporal.ToString();
                ActualizarPantalla(entradaActual);
                ReproducirSonido(_sonidoFuncion);
            }
        }

        private void btnRaiz_Click(object sender, EventArgs e)
        {
            if (double.TryParse(entradaActual, out double valorTemporal))
            {
                if (valorTemporal >= 0)
                {
                    valorTemporal = Math.Sqrt(valorTemporal);
                    entradaActual = valorTemporal.ToString();
                    ActualizarPantalla(entradaActual);
                }
                else
                {
                    ActualizarPantalla("Error");
                    entradaActual = "0";
                }
                ReproducirSonido(_sonidoFuncion);
            }
        }

        private void btnPorcentaje_Click(object sender, EventArgs e)
        {
            if (double.TryParse(entradaActual, out double valorTemporal))
            {
                if (operacion == "+" || operacion == "-")
                    valorTemporal = primero * (valorTemporal / 100);
                else if (operacion == "x" || operacion == "÷")
                    valorTemporal /= 100;
                else
                    valorTemporal /= 100;

                entradaActual = valorTemporal.ToString();

                if (operacion != "")
                    ActualizarPantalla(entradaActual, $"{primero} {operacion} {entradaActual}");
                else
                    ActualizarPantalla(entradaActual);
                ReproducirSonido(_sonidoFuncion);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            entradaActual = "0";
            ActualizarPantalla(entradaActual);
        }

        private void ActualizarPantalla(string texto, string? expresion = null)
        {
            txtPantalla.Clear();
            txtPantalla.AppendText(Environment.NewLine);
            if (!string.IsNullOrEmpty(expresion ?? expresionActual))
            {
                txtPantalla.AppendText((expresion ?? expresionActual) + Environment.NewLine);
                txtPantalla.AppendText(Environment.NewLine);
            }
            else
            {
                txtPantalla.AppendText(Environment.NewLine);
                txtPantalla.AppendText(Environment.NewLine);
            }
            txtPantalla.AppendText(texto);
        }

        private void AplicarTemaKonoha()
        {
            Color verdeHoja = Color.FromArgb(46, 125, 50);
            Color verdeBosque = Color.FromArgb(27, 58, 45);
            Color azulChakra = Color.FromArgb(21, 101, 192);
            Color naranjaNaruto = Color.FromArgb(255, 111, 0);
            Color rojoSello = Color.FromArgb(198, 40, 40);
            Color cremaKonoha = Color.FromArgb(255, 248, 225);
            Color marronTierra = Color.FromArgb(62, 39, 35);

            this.BackColor = Color.FromArgb(255, 243, 224);
            this.Font = new Font("Segoe UI", 9, FontStyle.Regular);

            txtPantalla.BackColor = verdeBosque;
            txtPantalla.ForeColor = Color.White;
            txtPantalla.Font = ObtenerFuenteNaruto(18, FontStyle.Bold) ?? new Font("Segoe UI", 18, FontStyle.Bold);
            txtPantalla.BorderStyle = BorderStyle.None;

            tableLayoutPanel1.BackColor = Color.FromArgb(255, 224, 178);
            panel1.BackColor = verdeBosque;

            if (separador != null) separador.BackColor = naranjaNaruto;

            if (lblTitulo != null)
            {
                lblTitulo.Font = ObtenerFuenteNaruto(12, FontStyle.Bold) ?? new Font("Segoe UI", 12, FontStyle.Bold);
                lblTitulo.BackColor = Color.FromArgb(255, 243, 224);
                lblTitulo.ForeColor = verdeHoja;
            }

            if (btnSonido != null)
            {
                btnSonido.Font = ObtenerFuenteNaruto(10, FontStyle.Regular) ?? new Font("Segoe UI", 10);
                btnSonido.FlatAppearance.BorderSize = 0;
                btnSonido.BackColor = Color.Transparent;
                btnSonido.ForeColor = verdeHoja;
            }

            this.Size = new Size(346, 559);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            foreach (Control ctrl in tableLayoutPanel1.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.Font = ObtenerFuenteNaruto(11, FontStyle.Bold) ?? new Font("Segoe UI", 11, FontStyle.Bold);
                    btn.UseVisualStyleBackColor = false;

                    switch (btn.Text)
                    {
                        case "=":
                            btn.BackColor = naranjaNaruto;
                            btn.ForeColor = Color.White;
                            btn.FlatAppearance.BorderColor = Color.FromArgb(230, 81, 0);
                            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 152, 0);
                            break;

                        case "+":
                        case "-":
                        case "x":
                        case "÷":
                            btn.BackColor = azulChakra;
                            btn.ForeColor = Color.White;
                            btn.FlatAppearance.BorderColor = Color.FromArgb(13, 71, 161);
                            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(66, 165, 245);
                            break;

                        case "←":
                            btn.BackColor = rojoSello;
                            btn.ForeColor = Color.White;
                            btn.FlatAppearance.BorderColor = Color.FromArgb(183, 28, 28);
                            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 83, 80);
                            break;

                        case "%":
                        case "CE":
                        case "C":
                        case "¹/x":
                        case "x²":
                        case "√x":
                        case "+/-":
                            btn.BackColor = verdeHoja;
                            btn.ForeColor = Color.White;
                            btn.FlatAppearance.BorderColor = Color.FromArgb(27, 94, 32);
                            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(102, 187, 106);
                            break;

                        default:
                            btn.BackColor = cremaKonoha;
                            btn.ForeColor = marronTierra;
                            btn.FlatAppearance.BorderColor = Color.FromArgb(255, 204, 128);
                            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 224, 178);
                            break;
                    }

                    var originalColor = btn.BackColor;
                    btn.MouseDown += (s, me) =>
                    {
                        if (me.Button == MouseButtons.Left && s is Button b)
                            b.BackColor = ControlPaint.Light(originalColor, 0.3f);
                    };
                    btn.MouseUp += (s, me) =>
                    {
                        if (s is Button b) b.BackColor = originalColor;
                    };
                    btn.MouseLeave += (s, _) =>
                    {
                        if (s is Button b) b.BackColor = originalColor;
                    };
                }
            }
        }
    }
}
