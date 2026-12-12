using System.Text.Json;
using Microsoft.Data.SqlClient;
using GestionServicios.Data.Connection;
using GestionServicios.Data.Repositories;
using GestionServicios.Domain.Entities;

namespace GestionServicios.Tests.Integration
{
    public class RefaccionRepositoryTests
    {
        private string ObtenerCadenaConexion()
        {
            string rutaConfiguracion = Path.Combine(
                AppContext.BaseDirectory,
                "appsettings.Test.json"
            );

            using JsonDocument configuracion = JsonDocument.Parse(
                File.ReadAllText(rutaConfiguracion)
            );

            return configuracion.RootElement
                .GetProperty("ConnectionStrings")
                .GetProperty("DefaultConnection")
                .GetString()!;
        }

        private RefaccionRepository CrearRepositorio()
        {
            return new RefaccionRepository(
                new DatabaseConnection(ObtenerCadenaConexion())
            );
        }

        // Elimina únicamente la refacción creada por la prueba.
        // No elimina registros que tengan relaciones con otras tablas.
        private void EliminarRefaccionPrueba(string codigo)
        {
            using SqlConnection conexion =
                new SqlConnection(ObtenerCadenaConexion());

            conexion.Open();

            string consulta = @"
                DELETE FROM dbo.Refacciones
                WHERE Codigo = @Codigo
                  AND NOT EXISTS (
                      SELECT 1
                      FROM dbo.DetallesOrdenServicio d
                      WHERE d.IdRefaccion = Refacciones.IdRefaccion
                  )
                  AND NOT EXISTS (
                      SELECT 1
                      FROM dbo.MovimientosInventario m
                      WHERE m.IdRefaccion = Refacciones.IdRefaccion
                  );";

            using SqlCommand comando = new SqlCommand(consulta, conexion);

            comando.Parameters.AddWithValue("@Codigo", codigo);

            comando.ExecuteNonQuery();
        }

        [Fact]
        public void ObtenerTodos_DebeRetornarRefaccionesDeLaBaseDeDatos()
        {
            var repositorio = CrearRepositorio();

            var refacciones = repositorio.ObtenerTodos();

            Assert.NotNull(refacciones);
            Assert.NotEmpty(refacciones);
            Assert.Contains(refacciones, r => r.Codigo == "TEST-001");
        }

        [Fact]
        public void Buscar_DebeEncontrarRefaccionPorCodigo()
        {
            var repositorio = CrearRepositorio();

            var resultado = repositorio.Buscar("TEST-001");

            Assert.Contains(resultado, r => r.Codigo == "TEST-001");
        }

        [Fact]
        public void ObtenerPorId_DebeRetornarRefaccionExistente()
        {
            var repositorio = CrearRepositorio();

            var refacciones = repositorio.ObtenerTodos();
            var esperada = refacciones.First(r => r.Codigo == "TEST-001");

            var resultado = repositorio.ObtenerPorId(esperada.IdRefaccion);

            Assert.NotNull(resultado);
            Assert.Equal("TEST-001", resultado.Codigo);
        }

        [Fact]
        public void Agregar_DebeRegistrarNuevaRefaccion()
        {
            var repositorio = CrearRepositorio();

            string codigo = "IT-" + Guid.NewGuid().ToString("N")[..12];

            try
            {
                var nueva = new Refaccion
                {
                    Codigo = codigo,
                    Nombre = "Refaccion de integracion",
                    Descripcion = "Registro generado por prueba automatizada",
                    Precio = 350,
                    Stock = 5,
                    Activo = true
                };

                repositorio.Agregar(nueva);

                var resultado = repositorio.Buscar(codigo);

                Assert.Contains(resultado, r => r.Codigo == codigo);
            }
            finally
            {
                EliminarRefaccionPrueba(codigo);
            }
        }

        [Fact]
        public void Actualizar_DebeModificarPrecioDeRefaccion()
        {
            var repositorio = CrearRepositorio();

            string codigo = "IT-" + Guid.NewGuid().ToString("N")[..12];

            try
            {
                var nueva = new Refaccion
                {
                    Codigo = codigo,
                    Nombre = "Refaccion para actualizar",
                    Descripcion = "Prueba de actualizacion",
                    Precio = 100,
                    Stock = 3,
                    Activo = true
                };

                repositorio.Agregar(nueva);

                var registrada = repositorio.Buscar(codigo).First();

                registrada.Precio = 250;

                repositorio.Actualizar(registrada);

                var resultado = repositorio.ObtenerPorId(
                    registrada.IdRefaccion
                );

                Assert.NotNull(resultado);
                Assert.Equal(250, resultado.Precio);
            }
            finally
            {
                EliminarRefaccionPrueba(codigo);
            }
        }

        [Fact]
        public void Desactivar_DebeCambiarEstadoDeRefaccion()
        {
            var repositorio = CrearRepositorio();

            string codigo = "IT-" + Guid.NewGuid().ToString("N")[..12];

            try
            {
                repositorio.Agregar(new Refaccion
                {
                    Codigo = codigo,
                    Nombre = "Refaccion para desactivar",
                    Descripcion = "Prueba de desactivacion",
                    Precio = 150,
                    Stock = 4,
                    Activo = true
                });

                var registrada = repositorio.Buscar(codigo).First();

                repositorio.Desactivar(registrada.IdRefaccion);

                var resultado = repositorio.ObtenerPorId(
                    registrada.IdRefaccion
                );

                Assert.NotNull(resultado);
                Assert.False(resultado.Activo);
            }
            finally
            {
                EliminarRefaccionPrueba(codigo);
            }
        }

        [Fact]
        public void SincronizarImportacion_DebeInsertarYActualizarRefacciones()
        {
            var repositorio = CrearRepositorio();

            string codigoNuevo = "IT-" + Guid.NewGuid().ToString("N")[..12];
            string codigoExistente = "IT-" + Guid.NewGuid().ToString("N")[..12];

            try
            {
                repositorio.Agregar(new Refaccion
                {
                    Codigo = codigoExistente,
                    Nombre = "Refaccion existente",
                    Descripcion = "Registro para sincronizacion",
                    Precio = 100,
                    Stock = 10,
                    Activo = true
                });

                var refacciones = new List<Refaccion>
                {
                    new Refaccion
                    {
                        Codigo = codigoExistente,
                        Nombre = "Memoria RAM 8GB",
                        Descripcion = "Memoria de prueba",
                        Precio = 999,
                        Stock = 10,
                        Activo = true
                    },
                    new Refaccion
                    {
                        Codigo = codigoNuevo,
                        Nombre = "Refaccion nueva",
                        Descripcion = "Prueba de sincronizacion",
                        Precio = 450,
                        Stock = 8,
                        Activo = true
                    }
                };

                var resultado = repositorio.SincronizarImportacion(refacciones);

                Assert.Equal(1, resultado.Insertadas);
                Assert.Equal(1, resultado.Actualizadas);

                var actualizada = repositorio.Buscar(codigoExistente)
                    .First(r => r.Codigo == codigoExistente);

                Assert.Equal(999, actualizada.Precio);

                Assert.Contains(
                    repositorio.Buscar(codigoNuevo),
                    r => r.Codigo == codigoNuevo
                );
            }
            finally
            {
                EliminarRefaccionPrueba(codigoNuevo);
                EliminarRefaccionPrueba(codigoExistente);
            }
        }
    }
}
