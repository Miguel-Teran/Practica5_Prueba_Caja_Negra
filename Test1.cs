using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PruebaBoxBlack
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void ValidarLongitud_ContrasenaCorta_RetornaFalse()
        {
            // Arrange (Preparar) - Datos de entrada
            string passwordInvalido = "abc";
            var validador = new ValidadorSeguridad(); // Clase que vamos a probar
                                                      // Act (Actuar) - Ejecutar la funcionalidad
            bool resultado = validador.EsValida(passwordInvalido);
            // Assert (Afirmar) - Verificar si el resultado es el esperado
            Assert.IsFalse(resultado, "Una contraseña de 3 caracteres no debería ser válida.");
}
        [TestMethod]
        public void ValidarLongitud_ContrasenaOk_RetornaTrue()
        {
            // Arrange
            string passwordValido = "Estructura123";
            var validador = new ValidadorSeguridad();
            // Act
            bool resultado = validador.EsValida(passwordValido);
            // Assert
            Assert.IsTrue(resultado);
        }

        public class ValidadorSeguridad
        {
            /// <summary>
            /// Valida si una contraseña cumple con los requisitos mínimos de
            /// Requisito de Caja Negra: Mínimo 8 caracteres.
            /// </summary>
            /// <param name="password">La cadena a validar.</param>
            /// <returns>True si es válida, False en caso contrario.</returns>
                public bool EsValida(string password)
            {
                // Verificamos primero que no sea nula para evitar excepciones
                if (string.IsNullOrEmpty(password))
                {
                    return false;
                }
                // Aplicamos la regla de negocio: Longitud mínima de 8
                if (password.Length >= 8)
                {
                    return true;
                }
                return false;
            }
        }
    }
}
