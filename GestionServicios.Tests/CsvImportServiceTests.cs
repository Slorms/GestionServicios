using GestionServicios.Services.ImportExport;
using Xunit;

namespace GestionServicios.Tests
{
    public class CsvImportServiceTests
    {
        private static string CrearArchivoCsv(string contenido)
        {
            string ruta = Path.Combine(
                Path.GetTempPath(),
                $"{Guid.NewGuid()}.csv");

            File.WriteAllText(ruta, contenido);

            return ruta;
        }

        [Fact]
        public void AnalizarArchivo_CsvValido_ImportaRefaccion()
        {
            string ruta = CrearArchivoCsv(
                "Codigo,Nombre,Descripcion,Precio,Stock\n" +
                "REF001,Tornillo,Tornillo de acero,15.50,20");

            try
            {
                CsvImportService servicio = new();

                var resultado = servicio.AnalizarArchivo(ruta);

                Assert.Equal(1, resultado.TotalFilas);
                Assert.Equal(1, resultado.FilasValidas);
                Assert.Equal(0, resultado.FilasConError);

                Assert.Equal("REF001",
                    resultado.RefaccionesValidas[0].Codigo);

                Assert.Equal(15.50m,
                    resultado.RefaccionesValidas[0].Precio);
            }
            finally
            {
                File.Delete(ruta);
            }
        }

        [Fact]
        public void AnalizarArchivo_PrecioNegativo_RechazaFila()
        {
            string ruta = CrearArchivoCsv(
                "Codigo,Nombre,Descripcion,Precio,Stock\n" +
                "REF001,Tornillo,Tornillo de acero,-15,20");

            try
            {
                CsvImportService servicio = new();

                var resultado = servicio.AnalizarArchivo(ruta);

                Assert.Equal(1, resultado.TotalFilas);
                Assert.Equal(0, resultado.FilasValidas);
                Assert.Equal(1, resultado.FilasConError);
            }
            finally
            {
                File.Delete(ruta);
            }
        }

        [Fact]
        public void AnalizarArchivo_CodigoDuplicado_RechazaDuplicado()
        {
            string ruta = CrearArchivoCsv(
                "Codigo,Nombre,Descripcion,Precio,Stock\n" +
                "REF001,Tornillo,Acero,15,20\n" +
                "REF001,Tuerca,Acero,10,30");

            try
            {
                CsvImportService servicio = new();

                var resultado = servicio.AnalizarArchivo(ruta);

                Assert.Equal(2, resultado.TotalFilas);
                Assert.Equal(1, resultado.FilasValidas);
                Assert.Equal(1, resultado.FilasConError);
            }
            finally
            {
                File.Delete(ruta);
            }
        }

        [Fact]
        public void AnalizarArchivo_EncabezadosIncorrectos_RechazaArchivo()
        {
            string ruta = CrearArchivoCsv(
                "Codigo,Producto,Descripcion,Precio,Stock\n" +
                "REF001,Tornillo,Acero,15,20");

            try
            {
                CsvImportService servicio = new();

                var resultado = servicio.AnalizarArchivo(ruta);

                Assert.Equal(0, resultado.TotalFilas);
                Assert.Equal(0, resultado.FilasValidas);
                Assert.Single(resultado.Errores);
            }
            finally
            {
                File.Delete(ruta);
            }
        }

        [Fact]
        public void AnalizarArchivo_FilaInvalidaContinua_ImportaSiguienteFila()
        {
            string ruta = CrearArchivoCsv(
                "Codigo,Nombre,Descripcion,Precio,Stock\n" +
                "REF001,Tornillo,Acero,-15,20\n" +
                "REF002,Tuerca,Acero,10,30");

            try
            {
                CsvImportService servicio = new();

                var resultado = servicio.AnalizarArchivo(ruta);

                Assert.Equal(2, resultado.TotalFilas);
                Assert.Equal(1, resultado.FilasValidas);
                Assert.Equal(1, resultado.FilasConError);

                Assert.Equal("REF002",
                    resultado.RefaccionesValidas[0].Codigo);
            }
            finally
            {
                File.Delete(ruta);
            }
        }
    }
}
