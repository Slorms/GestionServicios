using GestionServicios.Domain.Entities;
using GestionServicios.Services.Configuration;
using Microsoft.VisualBasic.FileIO;
using System.Globalization;
using System.Text;

namespace GestionServicios.Services.ImportExport
{
    public class CsvImportService
    {
        private readonly IdiomaService _idiomaService = new();

        private string T(string clave, params object[] argumentos)
        {
            string mensaje = _idiomaService.ObtenerTexto(clave, _idioma);

            return string.Format(mensaje, argumentos);
        }

        private string _idioma = "es";

        public ImportacionCsvResultado AnalizarArchivo(
            string rutaArchivo,
            string idioma = "es")
        {
            _idioma = idioma;

            ImportacionCsvResultado resultado = new();

            HashSet<string> codigosEncontrados =
                new(StringComparer.OrdinalIgnoreCase);

            using TextFieldParser parser =
                new(rutaArchivo, Encoding.UTF8);

            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");
            parser.HasFieldsEnclosedInQuotes = true;
            parser.TrimWhiteSpace = false;

            string[]? encabezados = parser.ReadFields();

            string[] encabezadosEsperados =
            {
                "Codigo", "Nombre", "Descripcion", "Precio", "Stock"
            };

            if (encabezados == null ||
                !encabezados.Select(x => Limpiar(x))
                    .SequenceEqual(encabezadosEsperados,
                        StringComparer.OrdinalIgnoreCase))
            {
                resultado.Errores.Add(T("CsvEstructuraInvalida"));
                return resultado;
            }

            while (!parser.EndOfData)
            {
                long numeroLinea = parser.LineNumber;

                try
                {
                    string[]? campos = parser.ReadFields();

                    if (campos == null)
                        continue;

                    resultado.TotalFilas++;

                    if (campos.Length != 5)
                    {
                        resultado.Errores.Add(
                            T("CsvColumnasIncorrectas", numeroLinea));
                        continue;
                    }

                    string codigo = Limpiar(campos[0]);
                    string nombre = Limpiar(campos[1]);
                    string descripcion = Limpiar(campos[2]);
                    string precioTexto = Limpiar(campos[3]);
                    string stockTexto = Limpiar(campos[4]);

                    if (string.IsNullOrWhiteSpace(codigo) ||
                        codigo.Length > 50)
                    {
                        resultado.Errores.Add(
                            T("CsvCodigoInvalido", numeroLinea));
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(nombre) ||
                        nombre.Length > 100)
                    {
                        resultado.Errores.Add(
                            T("CsvNombreInvalido", numeroLinea));
                        continue;
                    }

                    if (descripcion.Length > 250)
                    {
                        resultado.Errores.Add(
                            T("CsvDescripcionInvalida", numeroLinea));
                        continue;
                    }

                    if (!decimal.TryParse(
                        precioTexto,
                        NumberStyles.Number,
                        CultureInfo.InvariantCulture,
                        out decimal precio) || precio < 0)
                    {
                        resultado.Errores.Add(
                            T("CsvPrecioInvalido", numeroLinea));
                        continue;
                    }

                    if (!int.TryParse(
                        stockTexto,
                        out int stock) || stock < 0)
                    {
                        resultado.Errores.Add(
                            T("CsvStockInvalido", numeroLinea));
                        continue;
                    }

                    if (!codigosEncontrados.Add(codigo))
                    {
                        resultado.Errores.Add(
                            T("CsvCodigoDuplicado", numeroLinea, codigo));
                        continue;
                    }

                    resultado.RefaccionesValidas.Add(new Refaccion
                    {
                        Codigo = codigo,
                        Nombre = nombre,
                        Descripcion = descripcion,
                        Precio = precio,
                        Stock = stock,
                        Activo = true
                    });
                }
                catch (MalformedLineException)
                {
                    resultado.Errores.Add(
                        T("CsvFormatoIncorrecto", numeroLinea));
                }
            }

            return resultado;
        }

        private static string Limpiar(string valor)
        {
            return new string(
                valor.Where(c => !char.IsControl(c)).ToArray()
            ).Trim();
        }
    }
}


public class ImportacionCsvResultado{
        public List<Refaccion> RefaccionesValidas { get; set; } = new();

        public List<string> Errores { get; set; } = new();

        public int TotalFilas { get; set; }

        public int FilasValidas => RefaccionesValidas.Count;

        public int FilasConError => Errores.Count;
}