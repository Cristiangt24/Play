using Play.core;
NumeroService numeroService = new NumeroService();
var option = string.Empty;

do
{
    Console.WriteLine("Bienvenidos Al Sistema De Guty!");
    Console.WriteLine("Ingrese un Numero para Elegir una Opcion");
    option = Menu();
    switch (option)
    {
        case "1":
            {
                Console.Write("Ingrese un número: ");
                int numero = int.Parse(Console.ReadLine() ?? "0");
                string resultado = numeroService.ParOImpar(numero);
                Console.WriteLine(resultado);
                break;
            }
        case "2":
            {
                Console.Write("Ingrese su edad: ");
                int edad = int.Parse(Console.ReadLine() ?? "0");
                bool mayorEdad = numeroService.MayorEdad(edad);
                if (mayorEdad)
                {
                    Console.WriteLine("Usted es mayor de edad.");
                }
                else
                {
                    Console.WriteLine("Usted es menor de edad.");
                }
                break;
            }
            case "3":
            {
                Console.Write("Ingrese un número: ");
                int num = int.Parse(Console.ReadLine() ?? "0");
                bool esPrimo = numeroService.EsPrimo(num);
                if (esPrimo)
                {
                    Console.WriteLine($"El {num} es primo.");
                }
                else
                {
                    Console.WriteLine($"El {num} no es primo.");
                }
                break;
                }
        case "4":
            {
                Console.Write("Ingrese un Numero: ");
                int numero = int.Parse(Console.ReadLine() ?? "0");
                string resultados = numeroService.PositivoNegativo(numero);
                Console.WriteLine($"El {numero} es {resultados}.");
                break;
            }
            case "5":
            {
                Console.Write("Ingrese un número: ");
                int numero = int.Parse(Console.ReadLine() ?? "0");
                string tabla = numeroService.TablaMultiplicar(numero);
                Console.WriteLine($"Tabla de multiplicar del {numero}:\n{tabla}");
                break;
            }
            case "6":
            {
                Console.Write("Ingrese un número: ");
                int numero = int.Parse(Console.ReadLine() ?? "0");
                int sumaPares = numeroService.SumaPares(numero);
                Console.WriteLine($"La suma de los números pares hasta {numero} es: {sumaPares}");
                break;
            }
        case "7":
            {
                Console.Write("Ingrese un número: ");
                int numero = int.Parse(Console.ReadLine() ?? "0");
                int contadorImpares = numeroService.ContarImpares(numero);
                Console.WriteLine($"Los números impares hasta el {numero} es:{contadorImpares}");
                break;
            }
            case "8":
            {
                Console.Write("Ingrese un número: ");
                int numero = int.Parse(Console.ReadLine() ?? "0");
                string MostrarImpares = numeroService.MostrarImpares(numero);
                Console.WriteLine($"Los números impares hasta el {numero} son: \n {MostrarImpares}");
                break;
            }
        case "9":
            {
                Console.Write("Ingrese un numero: ");
                int numero = int.Parse(Console.ReadLine() ?? "0");
                int Factorial = numeroService.Factorial(numero);
                Console.WriteLine($"El factorial de {numero} es: {Factorial}");
                break;
            }
         case "10":
            {
                Console.Write("Ingrese un numero: ");
                int numero = int.Parse(Console.ReadLine() ?? "0");
                int SumaDigitos = numeroService.SumaDigitos(numero);
                Console.WriteLine($"La suma de los dígitos del {numero} es: {SumaDigitos}");
                break;
            }
            case "11":
            {
                Console.Write("Ingrese un numero: ");
                int numero = int.Parse(Console.ReadLine() ?? "0");
                int InvertirNum = numeroService.InvertirNum(numero);
                Console.WriteLine($"El Numero Ingresado es:{numero}\nEl Numero invertido es: {InvertirNum}");
                break;
            }
            case "12":
            {
                Console.Write("Ingrese un numero: ");
                int numero = int.Parse(Console.ReadLine() ?? "0");
                int ContarDigitos = numeroService.ContarDigitos(numero);
                Console.WriteLine($"El número {numero} tiene {ContarDigitos} dígitos.");
                break;
            }
        case "13":
            {
                Console.Write("Ingrese el número: ");
                int numero = int.Parse(Console.ReadLine() ?? "0");

                Console.Write("Ingrese el dígito a buscar: ");
                int digitoBuscado = int.Parse(Console.ReadLine() ?? "0");

                int frecuencia = numeroService.FrecuenciaDigito(numero, digitoBuscado);

                Console.WriteLine($"El dígito {digitoBuscado} aparece {frecuencia} veces en el número {numero}.");

                break;
            }
            case "14":
            {
                Console.Write("Ingrese un número: ");
                int numero = int.Parse(Console.ReadLine() ?? "0");
                int SegundoMayor = numeroService.SegundoMayor(numero);
                Console.WriteLine($"El segundo dígito mayor del {numero} es: {SegundoMayor}");
                break;
            }
        case "0":
            Console.WriteLine("==========================\r\nGracias por usar\r\nSistema de Guty\r\n\r\nHasta pronto.\r\n==========================");
            break;
        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }
} while (option != "0");

string Menu()
{
    Console.WriteLine("1. Numero Par o Impar");
    Console.WriteLine("2. Mayor de Edad");
    Console.WriteLine("3. Numero Primo");
    Console.WriteLine("4. Positivo Negativo o Cero");
    Console.WriteLine("5. Tabla de Multiplicar");
    Console.WriteLine("6. Suma de Numeros Pares");
    Console.WriteLine("7. Suma numeros Impares");
    Console.WriteLine("8. Mostrar Numeros Impares");
    Console.WriteLine("9. Factorial");
    Console.WriteLine("10. Suma de Digitos");
    Console.WriteLine("11. Invertir Numero");
    Console.WriteLine("12. Contar Digitos");
    Console.WriteLine("13. Frecuencia de un Digito");
    Console.WriteLine("14. Segundo Digito Mayor");
    Console.WriteLine("0. Exit");
    Console.Write("Enter your option: ");
    return Console.ReadLine() ?? string.Empty;
}
