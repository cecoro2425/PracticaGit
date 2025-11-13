namespace PracticaGit_cesar_cordero
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Persona persona = new Persona("Cesar",22);
            Salutador salutador = new Salutador();

            salutador.Saluda(persona);
        }
    }
}
