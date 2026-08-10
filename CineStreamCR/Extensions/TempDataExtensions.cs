using CineStreamCR.Models;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Text.Json;

namespace CineStreamCR.Extensions
{
    public static class TempDataExtensions
    {
        private const string ClaveToasts = "Toasts";

        public static void ToastExito(this ITempDataDictionary tempData, string mensaje)
        {
            AgregarToast(tempData, mensaje, TipoToast.Exito);
        }

        public static void ToastError(this ITempDataDictionary tempData, string mensaje)
        {
            AgregarToast(tempData, mensaje, TipoToast.Error);
        }

        public static void ToastAdvertencia(this ITempDataDictionary tempData, string mensaje)
        {
            AgregarToast(tempData, mensaje, TipoToast.Advertencia);
        }

        public static void ToastInformacion(this ITempDataDictionary tempData, string mensaje)
        {
            AgregarToast(tempData, mensaje, TipoToast.Informacion);
        }

        public static void AgregarToast(this ITempDataDictionary tempData, string mensaje, TipoToast tipo)
        {
            if (string.IsNullOrWhiteSpace(mensaje))
            {
                return;
            }

            List<Toast> toasts = Deserializar(tempData.Peek(ClaveToasts) as string);

            toasts.Add(new Toast
            {
                Mensaje = mensaje,
                Tipo = tipo
            });

            tempData[ClaveToasts] = JsonSerializer.Serialize(toasts);
        }

        public static List<Toast> ObtenerToasts(this ITempDataDictionary tempData)
        {
            return Deserializar(tempData[ClaveToasts] as string);
        }

        private static List<Toast> Deserializar(string? contenido)
        {
            if (string.IsNullOrWhiteSpace(contenido))
            {
                return new List<Toast>();
            }

            try
            {
                return JsonSerializer.Deserialize<List<Toast>>(contenido) ?? new List<Toast>();
            }
            catch (JsonException)
            {
                return new List<Toast>();
            }
        }
    }
}
