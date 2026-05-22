using System;
using System.Collections.Generic;
using System.Drawing;
using System.Security.Policy;
using System.Text;
using System.Windows.Forms;

namespace examen3
{
    public partial class Form1 : Form
    {
        // Variable global del grafo
        Grafo campusGrafo;
        TablaHash registroVisitas;
        private List<string> caminoFinalAnimacion = new List<string>();

        public Form1()
        {
            InitializeComponent();
            campusGrafo = new Grafo();
            registroVisitas = new TablaHash();
            CargarLeyendaColores();
            CargarDatosDelCampus();

            // Vinculamos el evento Paint del panel para que se dibuje automáticamente
            pnlGrafo.Paint += PnlGrafo_Paint;

            // === LLENADO DE COMBOBOXES EN FORMATO: ID - Nombre del edificio ===
            foreach (Edificio nodo in campusGrafo.Nodos)
            {
                string textoCombo = $"{nodo.Id} - {nodo.NombreLargo}";
                cmbOrigen.Items.Add(textoCombo);
                cmbDestino.Items.Add(textoCombo);
            }

            // Dejar seleccionados por defecto el primero y el último para las pruebas
            if (cmbOrigen.Items.Count > 0) cmbOrigen.SelectedIndex = 0;   // Selecciona "A - Biblioteca Central"
            if (cmbDestino.Items.Count > 6) cmbDestino.SelectedIndex = 6;   // Selecciona "G - Estacionamiento"
        }

        private void CargarDatosDelCampus()
        {
            // Solo pasamos la clave; el nombre largo se asigna dentro del grafo
            campusGrafo.AgregarEdificio("A");
            campusGrafo.AgregarEdificio("B");
            campusGrafo.AgregarEdificio("C");
            campusGrafo.AgregarEdificio("D");
            campusGrafo.AgregarEdificio("E");
            campusGrafo.AgregarEdificio("F");
            campusGrafo.AgregarEdificio("G");

            // Los caminos se mantienen igual
            campusGrafo.AgregarCamino("A", "C", 200);
            campusGrafo.AgregarCamino("A", "B", 120);
            campusGrafo.AgregarCamino("B", "D", 150);
            campusGrafo.AgregarCamino("B", "E", 300);
            campusGrafo.AgregarCamino("C", "F", 100);
            campusGrafo.AgregarCamino("D", "F", 80);
            campusGrafo.AgregarCamino("E", "G", 250);
            campusGrafo.AgregarCamino("F", "G", 180);
        }

        // Función auxiliar de la interfaz con un margen elegante y equilibrado de las orillas
        private Point ObtenerPosicionFija(string idEdificio)
        {
            switch (idEdificio)
            {
                // Fila Superior (C y F)
                case "C": return new Point(77, 45);    // Margen izquierdo perfecto (45px)
                case "F": return new Point(505, 45);   // Centrado

                // Fila Central (A, B, D y G)
                case "A": return new Point(77, 225);   // Margen izquierdo perfecto (45px)
                case "B": return new Point(275, 225);  // Ajustado levemente a la izquierda
                case "D": return new Point(505, 225);  // Centrado
                case "G": return new Point(680, 285);  // Respira con espacio en la derecha

                // Fila Inferior (E)
                case "E": return new Point(275, 405);  // Sigue alineado verticalmente con B

                default: return Point.Empty;
            }
        }

        private void PnlGrafo_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Pen lapizCamino = new Pen(Color.SteelBlue, 2);
            Font fuenteId = new Font("Arial", 12, FontStyle.Bold); // Fuente para la letra de adentro

            // --- NUEVA FUENTE ---
            // Una fuente más pequeña y regular para el nombre de abajo
            Font fuenteNombre = new Font("Arial", 9, FontStyle.Regular);

            Font fuenteMetros = new Font("Arial", 9, FontStyle.Regular);
            int radioNodo = 20;

            StringFormat formatoCentrado = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            // === 1. DIBUJAR LOS CAMINOS ===
            HashSet<string> lineasDibujadas = new HashSet<string>();

            foreach (Edificio nodo in campusGrafo.Nodos)
            {
                Point pOrigen = ObtenerPosicionFija(nodo.Id);

                foreach (Camino camino in nodo.ListaAdyacencia)
                {
                    Point pDestino = ObtenerPosicionFija(camino.Destino.Id);

                    string idArista = string.Compare(nodo.Id, camino.Destino.Id) < 0
                        ? $"{nodo.Id}-{camino.Destino.Id}"
                        : $"{camino.Destino.Id}-{nodo.Id}";

                    if (!lineasDibujadas.Contains(idArista))
                    {
                        g.DrawLine(lapizCamino, pOrigen, pDestino);

                        int posXMetros = (pOrigen.X + pDestino.X) / 2;
                        int posYMetros = (pOrigen.Y + pDestino.Y) / 2;
                        g.DrawString($"{camino.Distancia}m", fuenteMetros, Brushes.DarkSlateGray, posXMetros - 10, posYMetros - 15);

                        lineasDibujadas.Add(idArista);
                    }
                }
            }

            // === 2. DIBUJAR LOS EDIFICIOS Y SUS NOMBRES ===
            foreach (Edificio nodo in campusGrafo.Nodos)
            {
                Point p = ObtenerPosicionFija(nodo.Id);
                Rectangle areaNodo = new Rectangle(p.X - radioNodo, p.Y - radioNodo, radioNodo * 2, radioNodo * 2);

                // --- COLOR SEGÚN PRIORIDAD ---
                Brush colorFondoNodo = Brushes.DodgerBlue; // No visitado

                if (nodo.Id == nodoInicioAnimacion)
                {
                    colorFondoNodo = Brushes.OrangeRed; // Inicio
                }
                else if (nodo.Id == nodoFinAnimacion)
                {
                    colorFondoNodo = Brushes.Purple; // Destino
                }
                else if (caminoFinalAnimacion.Contains(nodo.Id))
                {
                    colorFondoNodo = Brushes.Orange; // Nodo en el camino solución
                }
                else if (nodosVisitadosAnimacion.Contains(nodo.Id))
                {
                    colorFondoNodo = Brushes.ForestGreen; // Visitado pero no en el camino
                }

                // Dibujar el círculo
                g.FillEllipse(colorFondoNodo, areaNodo);
                g.DrawEllipse(Pens.Black, areaNodo);

                // Dibujar el ID ("A") adentro centrado
                g.DrawString(nodo.Id, fuenteId, Brushes.White, p, formatoCentrado);

                // --- NUEVO DIBUJO DEL NOMBRE ABAJO ---
                // Calculamos la posición y para el texto: el centro del nodo + el radio + un pequeño margen
                float posYTexto = p.Y + radioNodo + 5;
                // Usamos formato centrado horizontalmente pero alineado arriba verticalmente (Near)
                StringFormat formatoNombre = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near };

                // Dibujamos el NombreLargo ("Biblioteca Central")
                g.DrawString(nodo.NombreLargo, fuenteNombre, Brushes.Black, new PointF(p.X, posYTexto), formatoNombre);
            }

            // Limpieza de recursos
            lapizCamino.Dispose();
            fuenteId.Dispose();
            fuenteNombre.Dispose(); // Importante limpiar la nueva fuente
            fuenteMetros.Dispose();
        }


        private void btnGrafo_Click(object sender, EventArgs e)
        {
            // Limpiar animación anterior
            caminoFinalAnimacion.Clear();
            nodosVisitadosAnimacion.Clear();
            nodoInicioAnimacion = "";
            nodoFinAnimacion = "";

            // 1. Obtener el texto original del grafo
            string textoOriginal = campusGrafo.MostrarGrafo();

            // 2. Reemplazar cada salto de línea simple por un salto de línea doble (\r\n\r\n)
            string textoConEspaciado = textoOriginal.Replace("\r\n", "\n").Replace("\n", Environment.NewLine + Environment.NewLine);

            // 3. Mostrar el texto formateado en el panel de consola
            MostrarTextoEnConsola(textoConEspaciado);

            pnlGrafo.Invalidate();
        }


        // Variables globales para animaciones
        private HashSet<string> nodosVisitadosAnimacion = new HashSet<string>();
        private string nodoInicioAnimacion = "";
        private string nodoFinAnimacion = "";


        private void btnBFS_Click(object sender, EventArgs e)
        {
            // Limpiar animación anterior
            caminoFinalAnimacion.Clear();
            nodosVisitadosAnimacion.Clear();
            nodoInicioAnimacion = "A";
            nodoFinAnimacion = "";

            // 1. Obtener resultado del grafo
            string resultadoBFS = campusGrafo.RecorridoBFS("A");

            // 2. Extraer los nodos visitados para pintarlos
            nodosVisitadosAnimacion = ExtraerNodosVisitadosDeBFS(resultadoBFS);

            // --- REGISTRAR CADA VISITA EN LA TABLA HASH (En segundo plano) ---
            foreach (string idNodo in nodosVisitadosAnimacion)
            {
                registroVisitas.RegistrarVisita(idNodo);
            }

            // 3. Mostrar en consola SOLO el recorrido BFS
            MostrarTextoEnConsola(resultadoBFS);

            pnlGrafo.Invalidate();
        }

        private void btnDFS_Click(object sender, EventArgs e)
        {
            // Validar selección...
            if (cmbOrigen.SelectedItem == null || cmbDestino.SelectedItem == null)
            {
                MessageBox.Show("Seleccione origen y destino.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string idInicio = cmbOrigen.SelectedItem.ToString().Split(' ')[0];
            string idDestino = cmbDestino.SelectedItem.ToString().Split(' ')[0];

            // Limpiar animación anterior...
            caminoFinalAnimacion.Clear();
            nodosVisitadosAnimacion.Clear();
            nodoInicioAnimacion = idInicio;
            nodoFinAnimacion = idDestino;

            // 1. Obtener resultado del grafo
            string resultadoDFS = campusGrafo.RecorridoDFS(idInicio, idDestino);

            // 2. Extraer camino final y nodos visitados
            caminoFinalAnimacion = ExtraerCaminoDFS(resultadoDFS);
            nodosVisitadosAnimacion = ExtraerNodosVisitadosDeDFS(resultadoDFS);

            // --- REGISTRAR CADA VISITA EN LA TABLA HASH (En segundo plano) ---
            foreach (string idNodo in nodosVisitadosAnimacion)
            {
                registroVisitas.RegistrarVisita(idNodo);
            }

            // 3. Mostrar en consola SOLO el recorrido DFS
            MostrarTextoEnConsola(resultadoDFS);

            pnlGrafo.Invalidate();
        }


        private void CargarLeyendaColores()
        {
            pnlColors.Controls.Clear();

            var leyendas = new (Color color, string texto)[]
            {
                (Color.DodgerBlue,   "No visitado"),
                (Color.OrangeRed,    "Inicio"),
                (Color.Purple,       "Destino"),
                (Color.Orange,       "Camino solución (DFS)"),
                (Color.ForestGreen,  "Visitado (BFS/DFS)")
            };

            int margenIzquierdo = 15;
            int espacioEntreColumnas = 190;
            int espacioEntreFilas = 35;
            int tamanioCuadro = 16;
            int elementosPorFila = 3;

            for (int i = 0; i < leyendas.Length; i++)
            {
                int fila = i / elementosPorFila;
                int columna = i % elementosPorFila;

                int x = margenIzquierdo + columna * espacioEntreColumnas;
                int y = 10 + fila * espacioEntreFilas;

                Label lbl = new Label
                {
                    Text = leyendas[i].texto,
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9, FontStyle.Regular),
                    ForeColor = Color.Black
                };

                lbl.Location = new Point(x + tamanioCuadro + 8, y - 1);

                Panel colorBox = new Panel
                {
                    Size = new Size(tamanioCuadro, tamanioCuadro),
                    Location = new Point(x, y),
                    BackColor = leyendas[i].color,
                    BorderStyle = BorderStyle.FixedSingle
                };

                pnlColors.Controls.Add(colorBox);
                pnlColors.Controls.Add(lbl);
            }
        }


        private void MostrarTextoEnConsola(string texto)
        {
            RichTextBox txtInterno = pnlConsola.Controls["txtConsolaInterna"] as RichTextBox;
            if (txtInterno == null)
            {
                txtInterno = new RichTextBox
                {
                    Name = "txtConsolaInterna",
                    Dock = DockStyle.Fill,
                    BorderStyle = BorderStyle.None,
                    BackColor = Color.Black,
                    ForeColor = Color.Lime,
                    Font = new Font("Consolas", 10, FontStyle.Regular),
                    ReadOnly = true,
                    Multiline = true,
                    ScrollBars = RichTextBoxScrollBars.Vertical
                };
                pnlConsola.Controls.Add(txtInterno);
            }
            txtInterno.Text = texto;
            txtInterno.SelectionStart = 0;
            txtInterno.ScrollToCaret();
        }

        private HashSet<string> ExtraerNodosVisitadosDeBFS(string salidaBFS)
        {
            HashSet<string> visitados = new HashSet<string>();
            foreach (string linea in salidaBFS.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (linea.StartsWith("Nivel"))
                {
                    int idx = linea.IndexOf(':');
                    if (idx > 0)
                    {
                        string parteEdificios = linea.Substring(idx + 1).Trim();
                        string[] edificios = parteEdificios.Split('|');
                        foreach (string ed in edificios)
                        {
                            string id = ExtraerIdDeTexto(ed.Trim());
                            if (!string.IsNullOrEmpty(id))
                                visitados.Add(id);
                        }
                    }
                }
            }
            return visitados;
        }

        private HashSet<string> ExtraerNodosVisitadosDeDFS(string salidaDFS)
        {
            HashSet<string> visitados = new HashSet<string>();
            foreach (string linea in salidaDFS.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (linea.StartsWith("Visitando:"))
                {
                    string id = ExtraerIdDeTexto(linea);
                    if (!string.IsNullOrEmpty(id))
                        visitados.Add(id);
                }
            }
            return visitados;
        }

        private List<string> ExtraerCaminoDFS(string salidaDFS)
        {
            foreach (string linea in salidaDFS.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (linea.Contains("✔ Camino encontrado:"))
                {
                    int idx = linea.IndexOf(':');
                    if (idx >= 0)
                    {
                        string ruta = linea.Substring(idx + 1).Trim();
                        return new List<string>(ruta.Split(new[] { " -> " }, StringSplitOptions.None));
                    }
                }
            }
            return new List<string>();
        }

        private string ExtraerIdDeTexto(string texto)
        {
            int ini = texto.LastIndexOf('(');
            int fin = texto.LastIndexOf(')');
            if (ini >= 0 && fin > ini)
            {
                return texto.Substring(ini + 1, fin - ini - 1);
            }
            return "";
        }

        private void btnHash_Click(object sender, EventArgs e)
        {
            // 1. Validar si existen visitas registradas
            if (!registroVisitas.HayVisitas())
            {
                // Puedes dejar esto vacío si literalmente no quieres que haga NADA,
                // pero es buena práctica avisar en la consola:
                MostrarTextoEnConsola("No hay visitas registradas aún. Ejecuta un recorrido BFS o DFS primero.");

                return; // Detiene la ejecución del método aquí
            }

            // 2. Mostrar las estadísticas globales si pasó la validación
            string reporte = registroVisitas.MostrarEstadisticas() +
                             Environment.NewLine + "Edificio más visitado: " +
                             registroVisitas.EdificioMasVisitado();

            MostrarTextoEnConsola(reporte);
        }

        private void btnHEAP_Click(object sender, EventArgs e)
        {
            MinHeap heap = new MinHeap();

            // Utilizamos un HashSet para evitar agregar la misma ruta dos veces (ej. A->B y B->A)
            HashSet<string> aristasProcesadas = new HashSet<string>();

            // Recorremos todos los edificios del campus
            foreach (Edificio nodo in campusGrafo.Nodos)
            {
                foreach (Camino camino in nodo.ListaAdyacencia)
                {
                    // Creamos un ID único para la arista ordenando alfabéticamente los IDs
                    string idArista = string.Compare(nodo.Id, camino.Destino.Id) < 0
                        ? $"{nodo.Id}-{camino.Destino.Id}"
                        : $"{camino.Destino.Id}-{nodo.Id}";

                    // Si esta ruta no se ha agregado al Heap, la insertamos
                    if (!aristasProcesadas.Contains(idArista))
                    {
                        // Formateamos el texto para que muestre "Origen -> Destino"
                        string nombreRuta = $"{nodo.NombreLargo} -> {camino.Destino.NombreLargo}";

                        // Insertamos en el Heap mínimo
                        heap.Insertar(nombreRuta, camino.Distancia);

                        // Marcamos la arista como procesada
                        aristasProcesadas.Add(idArista);
                    }
                }
            }

            // Extraemos y mostramos todo ordenado en la consola usando el método que ya preparamos
            MostrarTextoEnConsola(heap.MostrarRutasOrdenadas());
        }



    }
}