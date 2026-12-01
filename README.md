# Visualizador de estructuras de datos y algoritmos (ISB-08)

Aplicacion Windows Forms en C# (.NET 8). Una sola ventana con 6 pestañas (TabControl), una por ejercicio.
No usa base de datos. Todo se programo con arreglos, nodos y ciclos basicos (sin Sort, BinarySearch, Stack, Queue ni List).

## Como ejecutarla
1. Abrir `VisualizadorEstructuras.csproj` en Visual Studio 2022.
2. Presionar F5.
3. Cada pestaña tiene un boton **Prueba obligatoria** que ejecuta el caso del examen.

## Ubicacion de cada ejercicio (archivo FrmVisualizador.cs)
| # | Ejercicio | Estructura | Metodos principales |
|---|-----------|------------|---------------------|
| 1 | Pilas | arreglo `pila[]` + indice `tope` | PilaPush, PilaPop, PilaVerTope, PilaEstaVacia, MostrarPila |
| 2 | Colas | arreglo `cola[]` + `cantidadCola` | ColaEncolar, ColaDesencolar, ColaVerFrente, ColaEstaVacia, MostrarCola |
| 3 | Listas | clase `Nodo` (Estructuras.cs), `cabeza` | ListaInsertar, ListaEliminar, ListaRecorrer, MostrarLista |
| 4 | Arboles | clase `NodoArbol`, `raiz` | InsertarNodo, Inorden (recursivo), DibujarNodo |
| 5 | Ordenamiento | burbuja | Ordenar |
| 6 | Busqueda | lineal y binaria | BusquedaLineal, BusquedaBinaria |

Duplicados en el arbol: se rechazan con un mensaje.
Validaciones: campos vacios, texto no numerico, pila/cola/lista vacia, valor inexistente en la lista, arreglo desordenado en la binaria.
