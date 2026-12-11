using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace GestionServicios.Services.Configuration
{
    /// <summary>
    /// Administra la lectura, validación y escritura de la configuración JSON.
    /// </summary>
    public class ConfiguracionService
    {
        private readonly string _rutaArchivo;

        /// <summary>
        /// Inicializa el servicio con la ruta del archivo JSON.
        /// </summary>
        /// <param name="rutaArchivo">Ruta del archivo appsettings.json.</param>
        public ConfiguracionService(string rutaArchivo)
        {
            _rutaArchivo = rutaArchivo;
        }

        /// <summary>
        /// Lee la configuración del archivo JSON.
        /// </summary>
        /// <returns>Configuración del negocio.</returns>
        public ConfiguracionNegocio CargarConfiguracion()
        {
            if (!File.Exists(_rutaArchivo))
            {
                throw new FileNotFoundException(
                    "No se encontró el archivo appsettings.json.",
                    _rutaArchivo);
            }

            string contenido = File.ReadAllText(_rutaArchivo);

            using JsonDocument documento = JsonDocument.Parse(contenido);

            if (!documento.RootElement.TryGetProperty(
                "Configuracion", out JsonElement elemento))
            {
                throw new InvalidDataException(
                    "No se encontró la sección Configuracion en el JSON.");
            }

            ConfiguracionNegocio? configuracion =
                elemento.Deserialize<ConfiguracionNegocio>(
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            if (configuracion == null)
            {
                throw new InvalidDataException(
                    "No fue posible interpretar la configuración.");
            }

            ValidarConfiguracion(configuracion);

            return configuracion;
        }

        /// <summary>
        /// Guarda los cambios de configuración sin modificar
        /// la cadena de conexión existente.
        /// </summary>
        /// <param name="configuracion">Nuevos parámetros del negocio.</param>
        public void GuardarConfiguracion(
            ConfiguracionNegocio configuracion)
        {
            if (configuracion == null)
            {
                throw new ArgumentNullException(nameof(configuracion));
            }

            ValidarConfiguracion(configuracion);

            string contenido = File.ReadAllText(_rutaArchivo);

            using JsonDocument documento = JsonDocument.Parse(contenido);

            JsonElement raiz = documento.RootElement;

            string connectionStrings =
                raiz.GetProperty("ConnectionStrings").GetRawText();

            var datos = new
            {
                ConnectionStrings =
                    JsonSerializer.Deserialize<object>(connectionStrings),

                Configuracion = configuracion
            };

            JsonSerializerOptions opciones = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string nuevoContenido =
                JsonSerializer.Serialize(datos, opciones);

            File.WriteAllText(_rutaArchivo, nuevoContenido);
        }

        /// <summary>
        /// Comprueba que los parámetros del negocio sean válidos.
        /// </summary>
        /// <param name="configuracion">Configuración que se validará.</param>
        private void ValidarConfiguracion(
            ConfiguracionNegocio configuracion)
        {
            if (string.IsNullOrWhiteSpace(configuracion.NombreComercial))
            {
                throw new ArgumentException(
                    "El nombre comercial es obligatorio.");
            }

            if (configuracion.TasaImpuesto < 0 ||
                configuracion.TasaImpuesto > 1)
            {
                throw new ArgumentException(
                    "La tasa de impuesto debe estar entre 0 y 1.");
            }

            if (!TimeSpan.TryParse(configuracion.HoraApertura, out TimeSpan apertura) ||
                !TimeSpan.TryParse(configuracion.HoraCierre, out TimeSpan cierre))
            {
                throw new ArgumentException(
                    "Las horas deben tener un formato válido HH:mm.");
            }

            if (apertura >= cierre)
            {
                throw new ArgumentException(
                    "La hora de apertura debe ser anterior a la hora de cierre.");
            }

            if (string.IsNullOrWhiteSpace(configuracion.Moneda))
            {
                throw new ArgumentException(
                    "La moneda es obligatoria.");
            }

            if (configuracion.IdiomaPredeterminado != "es" &&
                configuracion.IdiomaPredeterminado != "en")
            {
                throw new ArgumentException(
                    "El idioma debe ser es o en.");
            }
        }
    }
}
