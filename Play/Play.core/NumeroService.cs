namespace Play.core;

public class NumeroService
{
    public string ParOImpar(int numero)
    {
        if (numero % 2 == 0)
        {
            return "El número es par.";
        }

        return "El número es impar.";
    }

    public bool MayorEdad(int edad)
    {
        return edad >= 18;
    }
    public bool EsPrimo(int numero)
    {
        if (numero <= 1)
        {
            return false;
        }
        for (int i = 2; i <= Math.Sqrt(numero); i++)
        {
            if (numero % i == 0)
            {
                return false;
            }
        }
        return true;
    }

    public string PositivoNegativo(int numero)
    {
        if (numero > 0)
        {
            return "Positivo";
        }
        else if (numero < 0)
        {
            return "Negativo";
        }
        else
        {
            return "Cero";
        }
    }

    public string TablaMultiplicar(int numero)
    {
        string resultado = "";
        for (int i = 1; i <= 10; i++)
        {
            resultado += $"{numero} x {i} = {numero * i}\n";
        }
        return resultado;
    }

    public int SumaPares(int numero)
    {
        int suma = 0;
        for (int i = 2; i <= numero; i += 2)
        {
            suma += i;
        }
        return suma;
    }
    public int ContarImpares(int numero)
    {
        int contador = 0;
        for (int i = 1; i <= numero; i += 2)
        {
            contador++;
        }
        return contador;
    }

    public string MostrarImpares(int numero)
    {
        string resultado = "";
        for (int i = 1; i <= numero; i += 2)
        {
            resultado += $"{i} ";
        }
        return resultado.Trim();
    }
    public int Factorial(int numero)
    {
        if (numero < 0)
        {
            throw new ArgumentException("El número debe ser mayor o igual a cero.");
        }
        int resultado = 1;
        for (int i = 2; i <= numero; i++)
        {
            resultado *= i;
        }
        return resultado;
    }
    public int SumaDigitos(int numero)
    {
        int suma = 0;
        while (numero != 0)
        {
            suma += numero % 10;
            numero /= 10;
        }
        return suma;
    }
    public int InvertirNum(int numero)
    {
        int invertido = 0;
        while (numero != 0)
        {
            invertido = invertido * 10 + numero % 10;
            numero /= 10;
        }
        return invertido;
    }
    public int ContarDigitos(int numero)
    {
        if (numero == 0)
        {
            return 1;
        }
        int contador = 0;
        while (numero != 0)
        {
            contador++;
            numero /= 10;
        }
        return contador;
    }
    public int NumeroMayor(int numero)
    {
        if (numero == 0)
        {
            return 0;
        }

        int mayor = 0;

        while (numero != 0)
        {
            int digito = numero % 10;

            if (digito > mayor)
            {
                mayor = digito;
            }

            numero /= 10;
        }

        return mayor;
    }
    public int FrecuenciaDigito(int numero, int digitoBuscado)
    {
        if (digitoBuscado < 0 || digitoBuscado > 9)
        {
            throw new ArgumentException("El dígito buscado debe estar entre 0 y 9.");
        }
        int frecuencia = 0;
        while (numero != 0)
        {
            int digitoActual = numero % 10;
            if (digitoActual == digitoBuscado)
            {
                frecuencia++;
            }
            numero /= 10;
        }
        return frecuencia;
    }
    public int SegundoMayor(int numero)
    {
        if (numero < 10)
        {
            throw new ArgumentException("El número debe tener al menos dos dígitos.");
        }
        int mayor = -1;
        int segundoMayor = -1;
        while (numero != 0)
        {
            int digito = numero % 10;
            if (digito > mayor)
            {
                segundoMayor = mayor;
                mayor = digito;
            }
            else if (digito > segundoMayor && digito != mayor)
            {
                segundoMayor = digito;
            }
            numero /= 10;
        }
        if (segundoMayor == -1)
        {
            throw new InvalidOperationException("No hay un segundo dígito mayor distinto del dígito mayor.");
        }
        return segundoMayor;
    }


}