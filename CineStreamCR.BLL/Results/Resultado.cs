namespace CineStreamCR.BLL.Results
{
    public class Resultado
    {
        public bool Exito { get; init; }

        public string Mensaje { get; init; } = "";

        public static Resultado Ok(string mensaje = "")
        {
            return new Resultado { Exito = true, Mensaje = mensaje };
        }

        public static Resultado Fallo(string mensaje)
        {
            return new Resultado { Exito = false, Mensaje = mensaje };
        }
    }

    public class Resultado<T> : Resultado
    {
        public T? Valor { get; init; }

        public static Resultado<T> Ok(T valor, string mensaje = "")
        {
            return new Resultado<T> { Exito = true, Valor = valor, Mensaje = mensaje };
        }

        public static new Resultado<T> Fallo(string mensaje)
        {
            return new Resultado<T> { Exito = false, Mensaje = mensaje };
        }
    }
}
