using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PrimWinForms
{
    public partial class Form1 : Form
    {
        Dictionary<string, List<(string destino, int peso)>> grafo;

        Dictionary<string, Point> posiciones;  

        List<(string u, string v, int peso)> mst;  

        public Form1()
        {
            InitializeComponent();
            InicializarGrafo();
        }
     
        private void InicializarGrafo()
        {
            posiciones = new Dictionary<string, Point>()
            {
                {"A", new Point(500, 50)},
                {"F", new Point(650, 120)},
                {"H", new Point(400, 140)},
                {"C", new Point(250, 170)},
                {"G", new Point(350, 230)},
                {"B", new Point(550, 200)},
                {"D", new Point(500, 300)},
                {"E", new Point(300, 320)},
                {"J", new Point(180, 330)},
                {"L", new Point(150, 430)},
                {"K", new Point(280, 430)},
                {"I", new Point(450, 380)},
                {"M", new Point(650, 330)},
                {"N", new Point(520, 450)},
            };

            grafo = new Dictionary<string, List<(string, int)>>()
            {
                { "A", new List<(string,int)>{ ("H",3), ("F",4) } },
                { "H", new List<(string,int)>{ ("A",3), ("F",2), ("G",9), ("C",10) } },
                { "F", new List<(string,int)>{ ("A",4), ("H",2), ("B",1) } },

                { "B", new List<(string,int)>{ ("F",1), ("D",6), ("G",9) } },
                { "G", new List<(string,int)>{ ("H",9), ("B",9), ("D",11), ("E",12) } },

                { "C", new List<(string,int)>{ ("H",10), ("E",7) } },

                { "D", new List<(string,int)>{ ("B",6), ("G",11), ("E",15), ("I",5), ("M",3) } },

                { "E", new List<(string,int)>{ ("C",7), ("G",12), ("D",15), ("J",9), ("K",4), ("I",10) } },

                { "J", new List<(string,int)>{ ("E",9), ("L",9) } },
                { "L", new List<(string,int)>{ ("J",9), ("K",6) } },
                { "K", new List<(string,int)>{ ("L",6), ("E",4), ("N",7) } },

                { "I", new List<(string,int)>{ ("D",3), ("E",10), ("N",18) } },

                { "M", new List<(string,int)>{ ("D",5), ("N",2) } },
                { "N", new List<(string,int)>{ ("M",2), ("I",18), ("K",7) } },
            };
        }

        private List<(string, string, int)> Prim(string start)
        {
            var visitados = new HashSet<string>();
            var resultado = new List<(string, string, int)>();

            visitados.Add(start);

            while (visitados.Count < grafo.Count)
            {
                string origenSel = null;
                string destinoSel = null;
                int mejorPeso = int.MaxValue;

                foreach (var u in visitados)
                {
                    foreach (var (v, peso) in grafo[u])
                    {
                        if (!visitados.Contains(v) && peso < mejorPeso)
                        {
                            mejorPeso = peso;
                            origenSel = u;
                            destinoSel = v;
                        }
                    }
                }

                if (origenSel == null) break;

                resultado.Add((origenSel, destinoSel, mejorPeso));
                visitados.Add(destinoSel);
            }

            return resultado;
        }

        private void btnPrim_Click(object sender, EventArgs e)
        {
            mst = Prim("A");
            DibujarGrafo();
            MostrarResultado();
        }

        // MOSTRAR RESULTADO EN EL TEXTBOX
        private void MostrarResultado()
        {
            txtResultado.Clear();

            txtResultado.AppendText("Árbol de Expansión Mínima (Prim)\r\n");
            txtResultado.AppendText("------------------------------------\r\n");

            int total = 0;
            foreach (var (u, v, peso) in mst)
            {
                txtResultado.AppendText($"{u} — {v}   (peso {peso})\r\n");
                total += peso;
            }

            txtResultado.AppendText($"\r\nPeso total = {total}");
        }

        // DIBUJAR EL GRAFO EN EL PICTUREBOX
        private void DibujarGrafo()
        {
            Bitmap bmp = new Bitmap(picGrafo.Width, picGrafo.Height);
            Graphics g = Graphics.FromImage(bmp);

            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Pen penNormal = new Pen(Color.Gray, 2);        // aristas normales
            Pen penMST = new Pen(Color.Red, 4);            // aristas del MST
            Pen penVisitada = new Pen(Color.Green, 2);     // aristas pasadas por Prim

            Font fnt = new Font("Arial", 12);

            var visitadas = new HashSet<(string, string)>();

            if (mst != null)
            {
                foreach (var (u, v, peso) in mst)
                {
                    visitadas.Add((u, v));
                    visitadas.Add((v, u));
                }
            }
            foreach (var u in grafo.Keys)
            {
                foreach (var (v, peso) in grafo[u])
                {
                    if (string.Compare(u, v) < 0) // evitar duplicados
                    {
                        Point p1 = posiciones[u];
                        Point p2 = posiciones[v];

                        Pen lapiz = penNormal;

                        bool esMST = mst?.Any(m =>
                            (m.u == u && m.v == v) ||
                            (m.u == v && m.v == u)
                        ) ?? false;

                        if (esMST)
                            lapiz = penMST;
                        else if (visitadas.Contains((u, v)))
                            lapiz = penVisitada;

                        g.DrawLine(lapiz, p1, p2);

                        int mx = (p1.X + p2.X) / 2;
                        int my = (p1.Y + p2.Y) / 2;
                        g.DrawString(peso.ToString(), fnt, Brushes.Black, mx, my);
                    }
                }
            }

            foreach (var kv in posiciones)
            {
                string nodo = kv.Key;
                Point p = kv.Value;

                g.FillEllipse(Brushes.LightSkyBlue, p.X - 20, p.Y - 20, 40, 40);
                g.DrawEllipse(Pens.Black, p.X - 20, p.Y - 20, 40, 40);

                g.DrawString(nodo, fnt, Brushes.Black, p.X - 7, p.Y - 10);
            }

            picGrafo.Image = bmp;
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
