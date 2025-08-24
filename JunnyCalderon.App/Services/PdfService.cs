using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;
using JunnyCalderon.App.Contracts.Repositories;
using JunnyCalderon.App.Contracts.Services;
using JunnyCalderon.Shared.Domain;
using JunnyCalderon.Shared.Enums;

namespace JunnyCalderon.App.Services
{
    public class PdfService : IPdfService
    {
        private static readonly CultureInfo Currency = new("es-MX");
        private const string PrimaryFont = "Cormorant Garamond";
        public byte[] GenerarPdfVenta(Venta venta, Cliente? cliente = null, Empleado? empleado = null)
        {
            QuestPDF.Settings.License = LicenseType.Community;
            cliente ??= venta.Cliente;
            empleado ??= venta.Empleado;

            var documento = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Helvetica"));
                    page.Background(Colors.White);

                    page.Header().Element(c => EncabezadoVenta(c, venta, cliente, empleado));
                    page.Content().Element(c => ContenidoVenta(c, venta));
                    page.Footer().Element(PieDePagina);
                });
            });

            using var stream = new MemoryStream();
            documento.GeneratePdf(stream);
            return stream.ToArray();
        }

        private void EncabezadoVenta(IContainer container, Venta venta, Cliente? cliente, Empleado? empleado) => container
      .BorderBottom(1).BorderColor(Colors.Black)
      .PaddingBottom(10)
      .Column(col =>
      {

          var logoBytes = CargarLogo();
          if (logoBytes.Length > 0)
          {
              col.Item().AlignCenter().Height(100).Image(logoBytes);
          }
          else
          {
              col.Item().AlignCenter().Text("Juny Calderon").Bold().FontSize(28).FontColor(Colors.Black).FontFamily(PrimaryFont);
          }


          col.Item().PaddingTop(15).Row(row =>
          {
              row.RelativeColumn().Column(detalleCol =>
              {
                  detalleCol.Item().Text($"Ticket #: {venta.NoVenta}").FontSize(12);
                  detalleCol.Item().Text($"Fecha: {venta.Fecha:dd/MM/yyyy HH:mm}").FontSize(12);
                  if (venta.MetodoPago != 0)
                      detalleCol.Item().Text($"Método: {ObtenerNombreMetodoPago(venta.MetodoPago)}").Italic();
              });

              row.ConstantColumn(180).Column(infoCol =>
              {
                  
                  var nombreCliente = cliente != null
                      ? $"{cliente.Nombre} {cliente.Apellidos} ".Trim()
                      : "N/A";
                  infoCol.Item().Text($"Cliente: {nombreCliente}").FontSize(12);

                  
                  var nombreEmpleado = empleado != null
                      ? $"{empleado.Nombre} {empleado.Apellidos}".Trim()
                      : "N/A";
                  infoCol.Item().Text($"Atendió: {nombreEmpleado}").FontSize(12);

                 
              });
          });
      });
    

        private void ContenidoVenta(IContainer container, Venta venta) => container.Column(col =>
        {
            col.Spacing(10);

            var totalServicios = venta.Servicios?.Sum(s => s.Subtotal) ?? 0m;
            var totalProductos = venta.Productos?.Sum(p => p.Subtotal) ?? 0m;
            var subtotal = totalServicios + totalProductos;
            var total = venta.Total > 0 ? venta.Total : subtotal;

            
            if (venta.Servicios != null && venta.Servicios.Any())
            {
                col.Item().Text("SERVICIOS").Bold().FontSize(12).FontColor(Colors.Black);
                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(3); 
                        c.RelativeColumn(4); 
                        c.ConstantColumn(80); 
                        c.ConstantColumn(80); 
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(CellEstilo).Text("SERVICIO").FontColor(Colors.White);
                        header.Cell().Element(CellEstilo).Text("DESCRIPCIÓN");
                        header.Cell().Element(CellEstilo).AlignRight().Text("PRECIO");
                        header.Cell().Element(CellEstilo).AlignRight().Text("SUBTOTAL");
                    });

                    foreach (var d in venta.Servicios)
                    {
                        table.Cell().Element(CellContenido).Text(d.Servicio?.Nombre ?? "—").FontSize(10);
                        table.Cell().Element(CellContenido).Text(d.Servicio?.Descripcion ?? "—").FontSize(9);
                        table.Cell().Element(CellContenido).AlignRight().Text(FormatoMoneda(d.PrecioUnitario));
                        table.Cell().Element(CellContenido).AlignRight().Text(FormatoMoneda(d.Subtotal));
                    }
                });
            }

           
            if (venta.Productos != null && venta.Productos.Any())
            {
                col.Item().PaddingTop(10).Text("PRODUCTOS").Bold().FontSize(12).FontColor(Colors.Black);
                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(4); // Producto
                        c.ConstantColumn(50); // Cantidad
                        c.ConstantColumn(80); // Precio
                        c.ConstantColumn(60); // Desc.%
                        c.ConstantColumn(80); // Subtotal
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(CellEstilo).Text("PRODUCTO").FontColor(Colors.White);
                        header.Cell().Element(CellEstilo).AlignCenter().Text("CANT.");
                        header.Cell().Element(CellEstilo).AlignRight().Text("PRECIO");
                        header.Cell().Element(CellEstilo).AlignCenter().Text("DESC.%");
                        header.Cell().Element(CellEstilo).AlignRight().Text("SUBTOTAL");
                    });

                    foreach (var d in venta.Productos)
                    {
                        var nombre = d.DetalleProducto?.Descripcion ?? d.DetalleProducto?.Producto?.Nombre ?? $"Detalle #{d.ProductoDetalleId}";

                        table.Cell().Element(CellContenido).Text(nombre).FontSize(9);
                        table.Cell().Element(CellContenido).AlignCenter().Text(d.Cantidad.ToString());
                        table.Cell().Element(CellContenido).AlignRight().Text(FormatoMoneda(d.PrecioUnitario));
                        table.Cell().Element(CellContenido).AlignCenter().Text(d.DescuentoPorcentaje.ToString("0.##"));
                        table.Cell().Element(CellContenido).AlignRight().Text(FormatoMoneda(d.Subtotal));
                    }
                });
            }

            // Totales
            col.Item().PaddingTop(15).AlignRight().Column(sum =>
            {
                sum.Spacing(5);
                sum.Item().Text($"SUBTOTAL: {FormatoMoneda(subtotal)}").Bold();
                if (total != subtotal)
                    sum.Item().Text($"DESCUENTO: {FormatoMoneda(subtotal - total)}").FontColor(Colors.Red.Darken1);
                sum.Item().BorderTop(1).BorderColor(Colors.Black).PaddingTop(5)
                    .Text($"TOTAL: {FormatoMoneda(total)}").Bold().FontSize(12);
            });

            if (!string.IsNullOrWhiteSpace(venta.Comentario))
                col.Item().PaddingTop(10).Text($"Notas: {venta.Comentario}").Italic().FontSize(9).FontColor(Colors.Grey.Darken1);
        });

        private void PieDePagina(IContainer container) => container
            .PaddingTop(10)
            .AlignCenter()
            .Text(text =>
            {
                text.Span("Gracias por su visita • ").FontColor(Colors.Grey.Medium);
                text.Span("Juny Calderon").Bold().FontColor(Colors.Black);
            });

        private static IContainer CellEstilo(IContainer container) =>
            container.Background(Colors.Black)
                     .PaddingVertical(5).PaddingHorizontal(8)
                     .DefaultTextStyle(x => x.Bold().FontColor(Colors.White));

        private static IContainer CellContenido(IContainer container) =>
            container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                     .PaddingVertical(8).PaddingHorizontal(8)
                     .Background(Colors.White);

        private static string FormatoMoneda(decimal valor) => valor.ToString("C", Currency);

        private static string ObtenerNombreMetodoPago(PagoEnum metodo)
        {
            return metodo switch
            {
                PagoEnum.Efectivo => "Efectivo",
                PagoEnum.Transferencia => "Transferencia",
                _ => "Otro método"
            };
        }
        public byte[] GenerarPdfCita(Cita cita, Cliente? cliente = null, Empleado? empleado = null)
        {
            QuestPDF.Settings.License = LicenseType.Community;
            cliente ??= cita.Cliente;
            empleado ??= cita.Empleado;

            var documento = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Helvetica"));
                    page.Background(Colors.White);

                    page.Header().Element(c => EncabezadoCita(c, cita, cliente, empleado));
                    page.Content().Element(c => ContenidoCita(c, cita));
                    page.Footer().Element(PieDePagina);
                });
            });

            using var stream = new MemoryStream();
            documento.GeneratePdf(stream);
            return stream.ToArray();
        }

        private void EncabezadoCita(IContainer container, Cita cita, Cliente? cliente, Empleado? empleado) => container
            .BorderBottom(1).BorderColor(Colors.Black)
            .PaddingBottom(10)
            .Column(col =>
            {
                var logoBytes = CargarLogo();
                if (logoBytes.Length > 0)
                {
                    col.Item().AlignCenter().Height(100).Image(logoBytes);
                }
                else
                {
                    col.Item().AlignCenter().Text("Juny Calderon").Bold().FontSize(28).FontColor(Colors.Black).FontFamily(PrimaryFont);
                }



                col.Item().PaddingTop(15).Row(row =>
                {
                    row.RelativeColumn().Column(detalleCol =>
                    {
                        detalleCol.Item().Text($"Cita #: {cita.Id}").FontSize(12);
                        detalleCol.Item().Text($"Fecha: {cita.Fecha:dd/MM/yyyy} {cita.Hora:HH:mm}").FontSize(12);
                        detalleCol.Item().Text($"Estatus: {cita.Estatus}").FontSize(12);
                    });

                    row.ConstantColumn(180).Column(infoCol =>
                    {
                        var nombreCliente = cliente != null
                            ? $"{cliente.Nombre} {cliente.Apellidos}".Trim()
                            : "N/A";
                        infoCol.Item().Text($"Cliente: {nombreCliente}").FontSize(12);

                        var nombreEmpleado = empleado != null
                     ? $"{empleado.Nombre} {empleado.Apellidos}".Trim()
                     : "N/A";
                        infoCol.Item().Text($"Atendió: {nombreEmpleado}").FontSize(12);
                    });
                });
            });

        private void ContenidoCita(IContainer container, Cita cita) => container.Column(col =>
        {
            col.Spacing(15);

            // 🧩 Datos generales
            col.Item().Text("Detalles de la cita").Bold().FontSize(14).FontColor(Colors.Black);
            col.Item().Column(info =>
            {
                info.Item().Text($"Cliente: {cita.Cliente?.Nombre ?? "N/A"}").FontSize(12);
                info.Item().Text($"Profesional: {cita.Empleado?.Nombre ?? "N/A"}").FontSize(12);
                info.Item().Text($"Fecha: {cita.Fecha.ToString("dddd dd MMMM", new CultureInfo("es-MX"))}").FontSize(12);
                info.Item().Text($"Hora: {cita.Hora.ToString("HH:mm")}").FontSize(12);
                info.Item().Text($"Estatus: {cita.Estatus}").FontSize(12);
            });

            // 🧩 Servicios agendados
            if (cita.Servicios != null && cita.Servicios.Any())
            {
                col.Item().Text("Servicios agendados").Bold().FontSize(14).FontColor(Colors.Black);
                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(4); // Servicio
                        c.RelativeColumn(6); // Descripción
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(CellEstilo).Text("SERVICIO").FontColor(Colors.White);
                        header.Cell().Element(CellEstilo).Text("DESCRIPCIÓN");
                    });

                    foreach (var s in cita.Servicios)
                    {
                        var nombre = s.Servicio?.Nombre ?? $"Servicio #{s.ServicioId}";
                        var descripcion = s.Servicio?.Descripcion ?? "—";

                        table.Cell().Element(CellContenido).Text(nombre).FontSize(10);
                        table.Cell().Element(CellContenido).Text(descripcion).FontSize(9);
                    }
                });
            }

            // 🧩 Total
            col.Item().PaddingTop(10).AlignRight().Text($"Total: {FormatoMoneda(cita.Total)}").Bold().FontSize(12);

            // 🧩 Comentario
            if (!string.IsNullOrWhiteSpace(cita.Comentario))
            {
                col.Item().PaddingTop(10)
                    .Text($"Comentario: {cita.Comentario}")
                    .Italic().FontSize(10).FontColor(Colors.Grey.Darken1);
            }
        });


        private byte[] CargarLogo()
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "assets", "logo-jc.jpg");
            return File.Exists(path) ? File.ReadAllBytes(path) : Array.Empty<byte>();
        }

    }
}