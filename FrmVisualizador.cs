using System;
using System.Drawing;
using System.Windows.Forms;

namespace VisualizadorEstructuras
{
    public class FrmVisualizador : Form
    {
        // ===================== DATOS DE LAS ESTRUCTURAS =====================

        // 1. Pila: arreglo y posicion del tope
        string[] pila = new string[50];
        int tope = -1;

        // 2. Cola: arreglo y cantidad de elementos (el frente es la posicion 0)
        string[] cola = new string[50];
        int cantidadCola = 0;

        // 3. Lista enlazada: solo se guarda la cabeza
        Nodo cabeza = null;

        // 4. Arbol: solo se guarda la raiz
        NodoArbol raiz = null;
        string recorrido = "";

        // ===================== CONTROLES =====================
        TabControl tabs = new TabControl();

        TextBox txtPila, txtCola, txtLista, txtArbol, txtOrden, txtArreglo, txtBuscar;
        ListBox lstPila, lstCola, lstLista, lstOrden, lstBusqueda;
        Label lblPila, lblCola, lblLista, lblArbol, lblOrden, lblBusqueda;
        Panel pnlArbol;

        public FrmVisualizador()
        {
            Text = "Visualizador de estructuras de datos - ISB-08";
            Size = new Size(900, 640);
            StartPosition = FormStartPosition.CenterScreen;

            tabs.Dock = DockStyle.Fill;
            Controls.Add(tabs);

            CrearTabPila();
            CrearTabCola();
            CrearTabLista();
            CrearTabArbol();
            CrearTabOrdenamiento();
            CrearTabBusqueda();

            MostrarPila();
            MostrarCola();
            MostrarLista();
        }

        // ===================== METODOS PARA CREAR CONTROLES =====================

        TabPage NuevaTab(string titulo)
        {
            TabPage t = new TabPage(titulo);
            tabs.TabPages.Add(t);
            return t;
        }

        TextBox NuevoTextBox(TabPage t, int x, int y, int ancho)
        {
            TextBox tb = new TextBox();
            tb.Location = new Point(x, y);
            tb.Width = ancho;
            t.Controls.Add(tb);
            return tb;
        }

        Button NuevoBoton(TabPage t, string texto, int x, int y, int ancho, EventHandler accion)
        {
            Button b = new Button();
            b.Text = texto;
            b.Location = new Point(x, y);
            b.Size = new Size(ancho, 28);
            b.Click += accion;
            t.Controls.Add(b);
            return b;
        }

        ListBox NuevaLista(TabPage t, int x, int y, int ancho, int alto)
        {
            ListBox l = new ListBox();
            l.Location = new Point(x, y);
            l.Size = new Size(ancho, alto);
            l.Font = new Font("Consolas", 11);
            t.Controls.Add(l);
            return l;
        }

        Label NuevaEtiqueta(TabPage t, string texto, int x, int y, int ancho, bool grande)
        {
            Label l = new Label();
            l.Text = texto;
            l.Location = new Point(x, y);
            l.Size = new Size(ancho, grande ? 40 : 22);
            if (grande)
            {
                l.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            }
            t.Controls.Add(l);
            return l;
        }

        // Muestra un mensaje de estado: verde si todo bien, rojo si hay error
        void Estado(Label lbl, string mensaje, bool error)
        {
            lbl.Text = mensaje;
            if (error)
            {
                lbl.ForeColor = Color.Firebrick;
            }
            else
            {
                lbl.ForeColor = Color.DarkGreen;
            }
        }

        // ===================== 1. PILA =====================

        void CrearTabPila()
        {
            TabPage t = NuevaTab("1. Pilas");
            NuevaEtiqueta(t, "Pila (LIFO): el ultimo en entrar es el primero en salir", 15, 10, 600, false);
            txtPila = NuevoTextBox(t, 15, 40, 150);
            NuevoBoton(t, "Push (insertar)", 175, 38, 110, delegate { PilaPush(); });
            NuevoBoton(t, "Pop (retirar)", 290, 38, 100, delegate { PilaPop(); });
            NuevoBoton(t, "Ver tope", 395, 38, 80, delegate { PilaVerTope(); });
            NuevoBoton(t, "¿Esta vacia?", 480, 38, 100, delegate { PilaEstaVacia(); });
            NuevoBoton(t, "Limpiar", 585, 38, 70, delegate { PilaLimpiar(); });
            Button prueba = NuevoBoton(t, "Prueba obligatoria", 665, 38, 150, delegate { PilaPrueba(); });
            prueba.BackColor = Color.LightSteelBlue;
            lstPila = NuevaLista(t, 15, 80, 840, 380);
            lblPila = NuevaEtiqueta(t, "", 15, 470, 840, true);
        }

        void PilaPush()
        {
            string valor = txtPila.Text.Trim();
            if (valor == "")
            {
                Estado(lblPila, "Error: escriba un elemento para insertar.", true);
                return;
            }
            if (tope == pila.Length - 1)
            {
                Estado(lblPila, "Error: la pila esta llena.", true);
                return;
            }
            tope++;
            pila[tope] = valor;
            txtPila.Clear();
            MostrarPila();
            Estado(lblPila, "Se inserto \"" + valor + "\". El tope es \"" + pila[tope] + "\".", false);
        }

        void PilaPop()
        {
            if (tope == -1)
            {
                Estado(lblPila, "Error: la pila esta vacia, no hay nada que retirar.", true);
                return;
            }
            string sale = pila[tope];
            pila[tope] = null;
            tope--;
            MostrarPila();
            if (tope == -1)
            {
                Estado(lblPila, "Salio \"" + sale + "\". La pila quedo vacia.", false);
            }
            else
            {
                Estado(lblPila, "Salio \"" + sale + "\". Ahora el tope es \"" + pila[tope] + "\".", false);
            }
        }

        void PilaVerTope()
        {
            if (tope == -1)
            {
                Estado(lblPila, "La pila esta vacia, no hay tope.", true);
            }
            else
            {
                Estado(lblPila, "El tope es \"" + pila[tope] + "\".", false);
            }
        }

        void PilaEstaVacia()
        {
            if (tope == -1)
                Estado(lblPila, "Si, la pila esta vacia.", false);
            else
                Estado(lblPila, "No, la pila tiene " + (tope + 1) + " elemento(s).", false);
        }

        void PilaLimpiar()
        {
            pila = new string[50];
            tope = -1;
            MostrarPila();
            lblPila.Text = "";
        }

        void MostrarPila()
        {
            lstPila.Items.Clear();
            if (tope == -1)
            {
                lstPila.Items.Add("(pila vacia)");
                return;
            }
            // se muestra de arriba (tope) hacia abajo (base)
            for (int i = tope; i >= 0; i--)
            {
                if (i == tope)
                    lstPila.Items.Add("| " + pila[i] + " |   <-- TOPE");
                else
                    lstPila.Items.Add("| " + pila[i] + " |");
            }
            lstPila.Items.Add("+---+  BASE");
        }

        void PilaPrueba()
        {
            PilaLimpiar();
            string[] datos = { "A", "B", "C" };
            for (int i = 0; i < datos.Length; i++)
            {
                txtPila.Text = datos[i];
                PilaPush();
            }
            PilaPop();
            Estado(lblPila, "Prueba: se inserto A, B, C y se retiro un elemento. Salio C y B quedo en el tope.", false);
        }

        // ===================== 2. COLA =====================

        void CrearTabCola()
        {
            TabPage t = NuevaTab("2. Colas");
            NuevaEtiqueta(t, "Cola (FIFO): el primero en entrar es el primero en salir", 15, 10, 600, false);
            txtCola = NuevoTextBox(t, 15, 40, 150);
            NuevoBoton(t, "Encolar", 175, 38, 80, delegate { ColaEncolar(); });
            NuevoBoton(t, "Desencolar", 260, 38, 95, delegate { ColaDesencolar(); });
            NuevoBoton(t, "Ver frente", 360, 38, 90, delegate { ColaVerFrente(); });
            NuevoBoton(t, "¿Esta vacia?", 455, 38, 100, delegate { ColaEstaVacia(); });
            NuevoBoton(t, "Limpiar", 560, 38, 70, delegate { ColaLimpiar(); });
            Button prueba = NuevoBoton(t, "Prueba obligatoria", 665, 38, 150, delegate { ColaPrueba(); });
            prueba.BackColor = Color.LightSteelBlue;
            lstCola = NuevaLista(t, 15, 80, 840, 380);
            lblCola = NuevaEtiqueta(t, "", 15, 470, 840, true);
        }

        void ColaEncolar()
        {
            string valor = txtCola.Text.Trim();
            if (valor == "")
            {
                Estado(lblCola, "Error: escriba un elemento para encolar.", true);
                return;
            }
            if (cantidadCola == cola.Length)
            {
                Estado(lblCola, "Error: la cola esta llena.", true);
                return;
            }
            cola[cantidadCola] = valor;
            cantidadCola++;
            txtCola.Clear();
            MostrarCola();
            Estado(lblCola, "Se encolo \"" + valor + "\". El frente es \"" + cola[0] + "\".", false);
        }

        void ColaDesencolar()
        {
            if (cantidadCola == 0)
            {
                Estado(lblCola, "Error: la cola esta vacia, no hay a quien atender.", true);
                return;
            }
            string sale = cola[0];
            // se corren todos los elementos una posicion hacia el frente
            for (int i = 0; i < cantidadCola - 1; i++)
            {
                cola[i] = cola[i + 1];
            }
            cola[cantidadCola - 1] = null;
            cantidadCola--;
            MostrarCola();
            if (cantidadCola == 0)
                Estado(lblCola, "Se atendio \"" + sale + "\". La cola quedo vacia.", false);
            else
                Estado(lblCola, "Se atendio \"" + sale + "\". Ahora el frente es \"" + cola[0] + "\".", false);
        }

        void ColaVerFrente()
        {
            if (cantidadCola == 0)
                Estado(lblCola, "La cola esta vacia, no hay frente.", true);
            else
                Estado(lblCola, "El frente es \"" + cola[0] + "\".", false);
        }

        void ColaEstaVacia()
        {
            if (cantidadCola == 0)
                Estado(lblCola, "Si, la cola esta vacia.", false);
            else
                Estado(lblCola, "No, la cola tiene " + cantidadCola + " elemento(s).", false);
        }

        void ColaLimpiar()
        {
            cola = new string[50];
            cantidadCola = 0;
            MostrarCola();
            lblCola.Text = "";
        }

        void MostrarCola()
        {
            lstCola.Items.Clear();
            if (cantidadCola == 0)
            {
                lstCola.Items.Add("(cola vacia)");
                return;
            }
            // linea horizontal con toda la cola
            string linea = "SALE <- ";
            for (int i = 0; i < cantidadCola; i++)
            {
                linea = linea + "[" + cola[i] + "] ";
            }
            linea = linea + "<- ENTRA";
            lstCola.Items.Add(linea);
            lstCola.Items.Add("");
            // detalle de cada posicion
            for (int i = 0; i < cantidadCola; i++)
            {
                string nota = "";
                if (i == 0) nota = "   <-- FRENTE";
                if (i == cantidadCola - 1) nota = nota + "   <-- FINAL";
                lstCola.Items.Add("Posicion " + (i + 1) + ": " + cola[i] + nota);
            }
        }

        void ColaPrueba()
        {
            ColaLimpiar();
            string[] datos = { "A", "B", "C" };
            for (int i = 0; i < datos.Length; i++)
            {
                txtCola.Text = datos[i];
                ColaEncolar();
            }
            ColaDesencolar();
            Estado(lblCola, "Prueba: se encolo A, B, C y se atendio uno. Salio A y B quedo en el frente.", false);
        }

        // ===================== 3. LISTA ENLAZADA =====================

        void CrearTabLista()
        {
            TabPage t = NuevaTab("3. Listas");
            NuevaEtiqueta(t, "Lista simplemente enlazada: cada nodo guarda un valor y la referencia al siguiente", 15, 10, 700, false);
            txtLista = NuevoTextBox(t, 15, 40, 150);
            NuevoBoton(t, "Insertar", 175, 38, 80, delegate { ListaInsertar(); });
            NuevoBoton(t, "Eliminar por valor", 260, 38, 130, delegate { ListaEliminar(); });
            NuevoBoton(t, "Recorrer", 395, 38, 80, delegate { ListaRecorrer(); });
            NuevoBoton(t, "Limpiar", 480, 38, 70, delegate { ListaLimpiar(); });
            Button prueba = NuevoBoton(t, "Prueba obligatoria", 665, 38, 150, delegate { ListaPrueba(); });
            prueba.BackColor = Color.LightSteelBlue;
            lstLista = NuevaLista(t, 15, 80, 840, 380);
            lblLista = NuevaEtiqueta(t, "", 15, 470, 840, true);
        }

        void ListaInsertar()
        {
            int valor;
            if (!int.TryParse(txtLista.Text.Trim(), out valor))
            {
                Estado(lblLista, "Error: escriba un numero entero valido.", true);
                return;
            }
            Nodo nuevo = new Nodo(valor);
            if (cabeza == null)
            {
                cabeza = nuevo;
            }
            else
            {
                Nodo actual = cabeza;
                while (actual.Siguiente != null)
                {
                    actual = actual.Siguiente;
                }
                actual.Siguiente = nuevo;   // se agrega al final
            }
            txtLista.Clear();
            MostrarLista();
            Estado(lblLista, "Se inserto " + valor + " al final de la lista.", false);
        }

        void ListaEliminar()
        {
            int valor;
            if (!int.TryParse(txtLista.Text.Trim(), out valor))
            {
                Estado(lblLista, "Error: escriba el numero que desea eliminar.", true);
                return;
            }
            if (cabeza == null)
            {
                Estado(lblLista, "Error: la lista esta vacia.", true);
                return;
            }
            // caso 1: el valor esta en la cabeza
            if (cabeza.Valor == valor)
            {
                cabeza = cabeza.Siguiente;
                txtLista.Clear();
                MostrarLista();
                Estado(lblLista, "Se elimino " + valor + " (era la cabeza). La cabeza se movio al siguiente nodo.", false);
                return;
            }
            // caso 2: buscar el nodo anterior al que se quiere eliminar
            Nodo anterior = cabeza;
            while (anterior.Siguiente != null && anterior.Siguiente.Valor != valor)
            {
                anterior = anterior.Siguiente;
            }
            if (anterior.Siguiente == null)
            {
                Estado(lblLista, "Error: el valor " + valor + " no existe en la lista.", true);
                return;
            }
            anterior.Siguiente = anterior.Siguiente.Siguiente;   // el anterior salta al nodo eliminado
            txtLista.Clear();
            MostrarLista();
            string destino = "null";
            if (anterior.Siguiente != null) destino = anterior.Siguiente.Valor.ToString();
            Estado(lblLista, "Se elimino " + valor + ". Ahora " + anterior.Valor + ".Siguiente apunta a " + destino + ".", false);
        }

        void ListaRecorrer()
        {
            if (cabeza == null)
            {
                Estado(lblLista, "La lista esta vacia.", true);
                return;
            }
            string texto = "";
            Nodo actual = cabeza;
            while (actual != null)
            {
                texto = texto + actual.Valor + " -> ";
                actual = actual.Siguiente;
            }
            texto = texto + "null";
            Estado(lblLista, "Recorrido: " + texto, false);
        }

        void ListaLimpiar()
        {
            cabeza = null;
            MostrarLista();
            lblLista.Text = "";
        }

        void MostrarLista()
        {
            lstLista.Items.Clear();
            if (cabeza == null)
            {
                lstLista.Items.Add("CABEZA -> null   (lista vacia)");
                return;
            }
            string linea = "CABEZA -> ";
            Nodo actual = cabeza;
            while (actual != null)
            {
                linea = linea + "[" + actual.Valor + "] -> ";
                actual = actual.Siguiente;
            }
            linea = linea + "null";
            lstLista.Items.Add(linea);
            lstLista.Items.Add("");
            // enlace de cada nodo
            actual = cabeza;
            while (actual != null)
            {
                string sig = "null";
                if (actual.Siguiente != null) sig = actual.Siguiente.Valor.ToString();
                string nota = "";
                if (actual.Siguiente == null) nota = "   (FINAL DE LA LISTA)";
                lstLista.Items.Add("Nodo " + actual.Valor + "  -->  Siguiente = " + sig + nota);
                actual = actual.Siguiente;
            }
        }

        void ListaPrueba()
        {
            ListaLimpiar();
            int[] datos = { 10, 20, 30 };
            for (int i = 0; i < datos.Length; i++)
            {
                txtLista.Text = datos[i].ToString();
                ListaInsertar();
            }
            txtLista.Text = "20";
            ListaEliminar();
            Estado(lblLista, "Prueba: se elimino 20. El nodo 10 ahora enlaza con 30 y 30 es el final (null).", false);
        }

        // ===================== 4. ARBOL BINARIO DE BUSQUEDA =====================

        void CrearTabArbol()
        {
            TabPage t = NuevaTab("4. Arboles");
            NuevaEtiqueta(t, "Arbol binario de busqueda (menores a la izquierda, mayores a la derecha). Duplicados: se rechazan.", 15, 10, 800, false);
            txtArbol = NuevoTextBox(t, 15, 40, 150);
            NuevoBoton(t, "Insertar", 175, 38, 80, delegate { ArbolInsertar(); });
            NuevoBoton(t, "Recorrido inorden", 260, 38, 130, delegate { ArbolInorden(); });
            NuevoBoton(t, "Limpiar", 395, 38, 70, delegate { ArbolLimpiar(); });
            Button prueba = NuevoBoton(t, "Prueba obligatoria", 665, 38, 150, delegate { ArbolPrueba(); });
            prueba.BackColor = Color.LightSteelBlue;

            pnlArbol = new Panel();
            pnlArbol.Location = new Point(15, 80);
            pnlArbol.Size = new Size(840, 380);
            pnlArbol.BackColor = Color.White;
            pnlArbol.BorderStyle = BorderStyle.FixedSingle;
            pnlArbol.Paint += PnlArbol_Paint;
            t.Controls.Add(pnlArbol);

            lblArbol = NuevaEtiqueta(t, "", 15, 470, 840, true);
        }

        // Inserta de forma recursiva. Los duplicados se detectan antes (ver ArbolInsertar)
        NodoArbol InsertarNodo(NodoArbol nodo, int valor)
        {
            if (nodo == null)
            {
                return new NodoArbol(valor);
            }
            if (valor < nodo.Valor)
            {
                nodo.Izquierdo = InsertarNodo(nodo.Izquierdo, valor);
            }
            else
            {
                nodo.Derecho = InsertarNodo(nodo.Derecho, valor);
            }
            return nodo;
        }

        bool ExisteEnArbol(NodoArbol nodo, int valor)
        {
            if (nodo == null) return false;          // caso base: no se encontro
            if (valor == nodo.Valor) return true;
            if (valor < nodo.Valor) return ExisteEnArbol(nodo.Izquierdo, valor);
            return ExisteEnArbol(nodo.Derecho, valor);
        }

        // Recorrido inorden recursivo: izquierdo, raiz, derecho
        void Inorden(NodoArbol nodo)
        {
            if (nodo == null)
            {
                return;                              // caso base: nodo vacio
            }
            Inorden(nodo.Izquierdo);
            if (recorrido != "") recorrido = recorrido + ", ";
            recorrido = recorrido + nodo.Valor;
            Inorden(nodo.Derecho);
        }

        void ArbolInsertar()
        {
            int valor;
            if (!int.TryParse(txtArbol.Text.Trim(), out valor))
            {
                Estado(lblArbol, "Error: escriba un numero entero valido.", true);
                return;
            }
            if (ExisteEnArbol(raiz, valor))
            {
                Estado(lblArbol, "Error: el valor " + valor + " ya existe. No se permiten duplicados.", true);
                return;
            }
            raiz = InsertarNodo(raiz, valor);
            txtArbol.Clear();
            pnlArbol.Invalidate();
            Estado(lblArbol, "Se inserto " + valor + " en el arbol.", false);
        }

        void ArbolInorden()
        {
            if (raiz == null)
            {
                Estado(lblArbol, "Error: el arbol esta vacio.", true);
                return;
            }
            recorrido = "";
            Inorden(raiz);
            Estado(lblArbol, "Recorrido inorden: " + recorrido, false);
        }

        void ArbolLimpiar()
        {
            raiz = null;
            pnlArbol.Invalidate();
            lblArbol.Text = "";
        }

        void ArbolPrueba()
        {
            ArbolLimpiar();
            int[] datos = { 50, 30, 70, 20, 40 };
            for (int i = 0; i < datos.Length; i++)
            {
                txtArbol.Text = datos[i].ToString();
                ArbolInsertar();
            }
            ArbolInorden();
        }

        void PnlArbol_Paint(object sender, PaintEventArgs e)
        {
            if (raiz == null)
            {
                e.Graphics.DrawString("(arbol vacio)", Font, Brushes.Gray, 10, 10);
                return;
            }
            DibujarNodo(e.Graphics, raiz, pnlArbol.Width / 2, 35, pnlArbol.Width / 4);
        }

        // Dibuja el nodo y, de forma recursiva, sus hijos con las lineas (ramas)
        void DibujarNodo(Graphics g, NodoArbol nodo, int x, int y, int separacion)
        {
            if (nodo == null) return;
            if (nodo.Izquierdo != null)
            {
                g.DrawLine(Pens.Gray, x, y, x - separacion, y + 70);
                DibujarNodo(g, nodo.Izquierdo, x - separacion, y + 70, separacion / 2);
            }
            if (nodo.Derecho != null)
            {
                g.DrawLine(Pens.Gray, x, y, x + separacion, y + 70);
                DibujarNodo(g, nodo.Derecho, x + separacion, y + 70, separacion / 2);
            }
            g.FillEllipse(Brushes.LightGreen, x - 20, y - 20, 40, 40);
            g.DrawEllipse(Pens.DarkGreen, x - 20, y - 20, 40, 40);
            g.DrawString(nodo.Valor.ToString(), Font, Brushes.Black, x - 9, y - 8);
        }

        // ===================== 5. ORDENAMIENTO (BURBUJA) =====================

        void CrearTabOrdenamiento()
        {
            TabPage t = NuevaTab("5. Ordenamiento");
            NuevaEtiqueta(t, "Ordenamiento burbuja. Escriba los numeros separados por coma (ej: 8,3,5,1,9)", 15, 10, 700, false);
            txtOrden = NuevoTextBox(t, 15, 40, 300);
            NuevoBoton(t, "Ordenar", 325, 38, 90, delegate { Ordenar(); });
            Button prueba = NuevoBoton(t, "Prueba obligatoria", 665, 38, 150, delegate { OrdenPrueba(); });
            prueba.BackColor = Color.LightSteelBlue;
            lstOrden = NuevaLista(t, 15, 80, 840, 380);
            lblOrden = NuevaEtiqueta(t, "", 15, 470, 840, true);
        }

        // Convierte el texto "8,3,5" en un arreglo de enteros. Devuelve null si hay error.
        int[] LeerArreglo(string texto, Label lbl)
        {
            if (texto.Trim() == "")
            {
                Estado(lbl, "Error: escriba al menos un numero.", true);
                return null;
            }
            string[] partes = texto.Split(',');
            int[] numeros = new int[partes.Length];
            for (int i = 0; i < partes.Length; i++)
            {
                if (!int.TryParse(partes[i].Trim(), out numeros[i]))
                {
                    Estado(lbl, "Error: \"" + partes[i].Trim() + "\" no es un numero valido.", true);
                    return null;
                }
            }
            return numeros;
        }

        string ArregloATexto(int[] a)
        {
            string s = "";
            for (int i = 0; i < a.Length; i++)
            {
                s = s + a[i] + "  ";
            }
            return s;
        }

        void Ordenar()
        {
            int[] a = LeerArreglo(txtOrden.Text, lblOrden);
            if (a == null) return;

            lstOrden.Items.Clear();
            lstOrden.Items.Add("Original:  " + ArregloATexto(a));
            lstOrden.Items.Add("");

            int n = a.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int cambios = 0;
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (a[j] > a[j + 1])
                    {
                        int aux = a[j];
                        a[j] = a[j + 1];
                        a[j + 1] = aux;
                        cambios++;
                    }
                }
                lstOrden.Items.Add("Pasada " + (i + 1) + ":  " + ArregloATexto(a) + "  (" + cambios + " intercambios)");
                if (cambios == 0) break;   // ya esta ordenado
            }
            lstOrden.Items.Add("");
            lstOrden.Items.Add("RESULTADO: " + ArregloATexto(a));
            Estado(lblOrden, "Arreglo ordenado de forma ascendente: " + ArregloATexto(a), false);
        }

        void OrdenPrueba()
        {
            txtOrden.Text = "8,3,5,1,9";
            Ordenar();
        }

        // ===================== 6. BUSQUEDA =====================

        void CrearTabBusqueda()
        {
            TabPage t = NuevaTab("6. Busqueda");
            NuevaEtiqueta(t, "Arreglo (numeros separados por coma):", 15, 10, 300, false);
            NuevaEtiqueta(t, "Valor a buscar:", 330, 10, 150, false);
            txtArreglo = NuevoTextBox(t, 15, 35, 300);
            txtBuscar = NuevoTextBox(t, 330, 35, 100);
            NuevoBoton(t, "Busqueda lineal", 445, 33, 120, delegate { BusquedaLineal(true); });
            NuevoBoton(t, "Busqueda binaria", 570, 33, 120, delegate { BusquedaBinaria(true); });
            Button prueba = NuevoBoton(t, "Prueba obligatoria", 705, 33, 150, delegate { BusquedaPrueba(); });
            prueba.BackColor = Color.LightSteelBlue;
            lstBusqueda = NuevaLista(t, 15, 80, 840, 380);
            lblBusqueda = NuevaEtiqueta(t, "", 15, 470, 840, true);
        }

        void BusquedaLineal(bool limpiar)
        {
            int[] a = LeerArreglo(txtArreglo.Text, lblBusqueda);
            if (a == null) return;
            int buscado;
            if (!int.TryParse(txtBuscar.Text.Trim(), out buscado))
            {
                Estado(lblBusqueda, "Error: escriba el valor a buscar (numero entero).", true);
                return;
            }
            if (limpiar) lstBusqueda.Items.Clear();
            lstBusqueda.Items.Add("--- LINEAL: buscar " + buscado + " en " + ArregloATexto(a));

            int posicion = -1;
            for (int i = 0; i < a.Length; i++)
            {
                lstBusqueda.Items.Add("   Examina posicion " + i + " (valor " + a[i] + ")");
                if (a[i] == buscado)
                {
                    posicion = i;
                    break;
                }
            }
            if (posicion >= 0)
            {
                lstBusqueda.Items.Add("   RESULTADO: encontrado en la posicion " + posicion);
                Estado(lblBusqueda, "Lineal: el " + buscado + " esta en la posicion " + posicion + ".", false);
            }
            else
            {
                lstBusqueda.Items.Add("   RESULTADO: no encontrado");
                Estado(lblBusqueda, "Lineal: el " + buscado + " NO se encontro.", true);
            }
        }

        void BusquedaBinaria(bool limpiar)
        {
            int[] a = LeerArreglo(txtArreglo.Text, lblBusqueda);
            if (a == null) return;
            int buscado;
            if (!int.TryParse(txtBuscar.Text.Trim(), out buscado))
            {
                Estado(lblBusqueda, "Error: escriba el valor a buscar (numero entero).", true);
                return;
            }
            // la binaria necesita el arreglo ordenado
            for (int i = 1; i < a.Length; i++)
            {
                if (a[i - 1] > a[i])
                {
                    Estado(lblBusqueda, "Error: la busqueda binaria requiere el arreglo ordenado de menor a mayor.", true);
                    return;
                }
            }
            if (limpiar) lstBusqueda.Items.Clear();
            lstBusqueda.Items.Add("--- BINARIA: buscar " + buscado + " en " + ArregloATexto(a));

            int inicio = 0;
            int fin = a.Length - 1;
            int posicion = -1;
            int paso = 1;
            while (inicio <= fin)
            {
                int medio = (inicio + fin) / 2;
                lstBusqueda.Items.Add("   Paso " + paso + ": inicio=" + inicio + ", fin=" + fin + ", medio=" + medio + " (valor " + a[medio] + ")");
                if (a[medio] == buscado)
                {
                    posicion = medio;
                    break;
                }
                if (a[medio] < buscado)
                    inicio = medio + 1;    // buscar en la mitad derecha
                else
                    fin = medio - 1;       // buscar en la mitad izquierda
                paso++;
            }
            if (posicion >= 0)
            {
                lstBusqueda.Items.Add("   RESULTADO: encontrado en la posicion " + posicion);
                Estado(lblBusqueda, "Binaria: el " + buscado + " esta en la posicion " + posicion + ".", false);
            }
            else
            {
                lstBusqueda.Items.Add("   RESULTADO: no encontrado");
                Estado(lblBusqueda, "Binaria: el " + buscado + " NO se encontro.", true);
            }
        }

        void BusquedaPrueba()
        {
            txtArreglo.Text = "1,3,5,8,9";
            lstBusqueda.Items.Clear();
            txtBuscar.Text = "8";
            BusquedaLineal(false);
            BusquedaBinaria(false);
            lstBusqueda.Items.Add("");
            txtBuscar.Text = "7";
            BusquedaLineal(false);
            BusquedaBinaria(false);
            Estado(lblBusqueda, "Prueba: el 8 esta en la posicion 3 (ambos metodos). El 7 no se encuentra (ambos metodos).", false);
        }
    }
}
