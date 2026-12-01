namespace VisualizadorEstructuras
{
    // Nodo de la lista simplemente enlazada
    public class Nodo
    {
        public int Valor;
        public Nodo Siguiente;

        public Nodo(int valor)
        {
            Valor = valor;
            Siguiente = null;
        }
    }

    // Nodo del arbol binario de busqueda
    public class NodoArbol
    {
        public int Valor;
        public NodoArbol Izquierdo;
        public NodoArbol Derecho;

        public NodoArbol(int valor)
        {
            Valor = valor;
            Izquierdo = null;
            Derecho = null;
        }
    }
}
