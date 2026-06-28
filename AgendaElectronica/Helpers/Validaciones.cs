using System.Text.RegularExpressions;

namespace AgendaElectronica.Helpers
{
    public static class Validaciones
    {
        public static bool EstaVacio(string texto)
        {
            return string.IsNullOrWhiteSpace(texto);
        }

        public static bool CorreoValido(string correo)
        {
            if (EstaVacio(correo))
            {
                return true;
            }

            string patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            return Regex.IsMatch(correo, patron);
        }
    }
}