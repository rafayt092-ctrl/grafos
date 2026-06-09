namespace grafos
{
    internal class Arista
    {
        public string Destino;
        public int Peso;
        public Arista Siguiente;

        public Arista(string destino, int peso)
        {
            this.Destino = destino;
            this.Peso = peso;
            this.Siguiente = null;
        }
    }
}
