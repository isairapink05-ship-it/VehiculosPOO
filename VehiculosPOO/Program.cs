using System;

namespace POO
{
    public class Vehiculos
    {
        public string marca;
        public string modelo;
        public int anioFabricacion;
        public string color;
        public string matricula;
        public string tipo;
        public int maxVelocity;
        public bool esElectrico;
        public string placa;

        protected bool estado;
        protected bool tieneLuces;

        public Vehiculos()
        {
            estado = false;
            tieneLuces = false;
        }

        public bool Encender()
        {
            estado = true;
            return estado;
        }

        public bool Apagar()
        {
            estado = false;
            return estado;
        }

        public string GetEstado()
        {
            return estado ? "Encendido" : "Apagado";
        }

        public void EncenderLuces()
        {
            tieneLuces = true;
            Console.WriteLine("Las luces están encendidas.");
        }

        public void ApagarLuces()
        {
            tieneLuces = false;
            Console.WriteLine("Las luces están apagadas.");
        }
    }

    public class Automovil : Vehiculos
    {
        private int cantRuedas;
        private int kilometraje;
        private int velocidadActual;

        public int cantPuertas;
        public string uso;
        public string segmento;
        public string motor;
        public string tipoCombustible;
        public bool tieneEspejos;
        public int pasajeros;
        public string nombre;

        public Automovil(string nombre)
        {
            this.nombre = nombre;
            cantRuedas = 4;
            kilometraje = 0;
            velocidadActual = 0;
        }

        public void Acelerar(int aumento)
        {
            if (estado)
            {
                velocidadActual += aumento;

                if (velocidadActual > maxVelocity)
                    velocidadActual = maxVelocity;

                Console.WriteLine($"Velocidad actual: {velocidadActual} km/h");
            }
            else
            {
                Console.WriteLine("No se puede acelerar. El automóvil está apagado.");
            }
        }

        public void Frenar(int disminucion)
        {
            velocidadActual -= disminucion;

            if (velocidadActual < 0)
                velocidadActual = 0;

            Console.WriteLine($"Velocidad actual: {velocidadActual} km/h");
        }

        public void Mover(int tiempo)
        {
            if (estado && velocidadActual > 0)
            {
                kilometraje += (velocidadActual * tiempo) / 60;

                Console.WriteLine(
                    $"El automóvil se movió durante {tiempo} minutos a {velocidadActual} km/h.");
            }
            else
            {
                Console.WriteLine("El automóvil está detenido.");
            }
        }

        public int GetKilometraje()
        {
            return kilometraje;
        }

        public int GetVelocidadActual()
        {
            return velocidadActual;
        }

        public void MostrarInformacion()
        {
            Console.WriteLine("\n=== DATOS DEL AUTOMÓVIL ===");
            Console.WriteLine($"Nombre: {nombre}");
            Console.WriteLine($"Marca: {marca}");
            Console.WriteLine($"Modelo: {modelo}");
            Console.WriteLine($"Color: {color}");
            Console.WriteLine($"Año: {anioFabricacion}");
            Console.WriteLine($"Puertas: {cantPuertas}");
            Console.WriteLine($"Pasajeros: {pasajeros}");
            Console.WriteLine($"Combustible: {tipoCombustible}");
            Console.WriteLine($"Estado: {GetEstado()}");
            Console.WriteLine($"Kilometraje: {kilometraje} km");
            Console.WriteLine($"Velocidad Actual: {velocidadActual} km/h");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Automovil auto = new Automovil("Mi Auto");

            auto.marca = "Toyota";
            auto.modelo = "Corolla";
            auto.color = "Blanco";
            auto.anioFabricacion = 2024;
            auto.cantPuertas = 4;
            auto.pasajeros = 5;
            auto.tipoCombustible = "Gasolina";
            auto.maxVelocity = 180;

            auto.Encender();
            auto.EncenderLuces();

            auto.Acelerar(60);
            auto.Mover(30);

            auto.Acelerar(20);
            auto.Mover(15);

            auto.Frenar(30);

            Console.WriteLine($"Kilometraje recorrido: {auto.GetKilometraje()} km");

            auto.ApagarLuces();
            auto.Apagar();

            auto.MostrarInformacion();

            Console.ReadKey();
        }
    }
}