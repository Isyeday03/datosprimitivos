namespace FigurasGeometricas
{
    // Clase Circulo: encapsula el radio y calcula área y perímetro
    public class Circulo
    {
        // Campo privado para el radio del círculo
        private double radio;

        // Propiedad Radio: permite acceder y modificar el radio con validación
        public double Radio
        {
            get { return radio; }
            set { radio = value > 0 ? value : throw new ArgumentException("El radio debe ser positivo"); }
        }

        // Constructor: inicializa el círculo con un radio
        public Circulo(double radio)
        {
            Radio = radio;
        }

        // CalcularArea: devuelve el área usando la fórmula π * r²
        public double CalcularArea()
        {
            return Math.PI * radio * radio;
        }

        // CalcularPerimetro: devuelve el perímetro usando la fórmula 2 * π * r
        public double CalcularPerimetro()
        {
            return 2 * Math.PI * radio;
        }
    }

    // Clase Rectangulo: encapsula base y altura, calcula área y perímetro
    public class Rectangulo
    {
        // Campos privados para base y altura
        private double baseR;
        private double altura;

        // Propiedad Base: permite acceder y modificar la base con validación
        public double Base
        {
            get { return baseR; }
            set { baseR = value > 0 ? value : throw new ArgumentException("La base debe ser positiva"); }
        }

        // Propiedad Altura: permite acceder y modificar la altura con validación
        public double Altura
        {
            get { return altura; }
            set { altura = value > 0 ? value : throw new ArgumentException("La altura debe ser positiva"); }
        }

        // Constructor: inicializa el rectángulo con base y altura
        public Rectangulo(double baseR, double altura)
        {
            Base = baseR;
            Altura = altura;
        }

        // CalcularArea: devuelve el área usando la fórmula base * altura
        public double CalcularArea()
        {
            return baseR * altura;
        }

        // CalcularPerimetro: devuelve el perímetro usando la fórmula 2 * (base + altura)
        public double CalcularPerimetro()
        {
            return 2 * (baseR + altura);
        }
    }

    // Programa principal
    class Program
    {
        static void Main(string[] args)
        {
            // Crear un círculo con radio 5
            Circulo circulo = new Circulo(5.0);
            Console.WriteLine("=== CÍRCULO ===");
            Console.WriteLine($"Radio: {circulo.Radio}");
            Console.WriteLine($"Área: {circulo.CalcularArea():F2}");
            Console.WriteLine($"Perímetro: {circulo.CalcularPerimetro():F2}\n");

            // Crear un rectángulo con base 8 y altura 4
            Rectangulo rectangulo = new Rectangulo(8.0, 4.0);
            Console.WriteLine("=== RECTÁNGULO ===");
            Console.WriteLine($"Base: {rectangulo.Base}");
            Console.WriteLine($"Altura: {rectangulo.Altura}");
            Console.WriteLine($"Área: {rectangulo.CalcularArea():F2}");
            Console.WriteLine($"Perímetro: {rectangulo.CalcularPerimetro():F2}");

            Console.ReadKey();
        }
    }
}
