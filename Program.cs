namespace Funciones
{
    public class Program
    {
        static void Main(string[] args)
        {
            #region Ejercicio 1
            Console.WriteLine("Ejercicio 1");
            double totalSuma = Sumar(5.50, 3.25);
            double totalResta = Restar(20, 5.26);
            double totalMultiplicacion = Multiplicar(7, 3.41);
            double totalDivision = Dividir(6, 3);

            Console.WriteLine($"El resultado de la suma es: {totalSuma}");
            Console.WriteLine($"El resultado de la resta es: {totalResta}");
            Console.WriteLine($"El resultado de la multiplicación es: {totalMultiplicacion}");
            Console.WriteLine($"El resultado de la división es: {totalDivision}");
            #endregion

            #region Ejercicio 2
            Console.WriteLine("\nEjercicio 2");
            ValidarEdad(17);
            ValidarEdad(45);
            #endregion

            #region Ejercicio 3
            Console.WriteLine("\nEjercicio 3");
            CrearPerfil("Solanlly Cabral", "Ver series");
            CrearPerfil("Moisés Perez");
            #endregion
        }

        #region Ejercicio 1
        public static double Sumar(double num1, double num2)
        {
            double resultado = num1 + num2;
            return resultado;
        }

        public static double Restar(double num1, double num2)
        {
            double resultado = num1 - num2;
            return resultado;
        }

        public static double Multiplicar(double num1, double num2)
        {
            double resultado = num1 * num2;
            return resultado;
        }

        public static double Dividir(double num1, double num2)
        {
            double resultado = num1 / num2;
            return resultado;
        }
        #endregion

        #region Ejercicio 2
        public static void ValidarEdad(int edad)
        {
            if (edad < 18)
            {
                Console.WriteLine("Acceso Denegado");
            }
            else
            {
                Console.WriteLine("Bienvenido");
            }
        }
        #endregion

        #region Ejercicio 3
        public static void CrearPerfil(string nombre, string hobby = "Dormir")
        {
            Console.WriteLine($"Mi nombre es {nombre} y me gusta {hobby}.");
        }
        #endregion
    }
}
