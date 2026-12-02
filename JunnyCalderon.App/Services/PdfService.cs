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

        private string FormatoMoneda(decimal monto)
        {
            return monto.ToString("C2", new CultureInfo("es-MX"));
        }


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
                    page.Margin(25);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Helvetica"));
                    page.Background(Colors.White);

                    page.Header().Element(c => EncabezadoCita(c, cita));
                    page.Content().Element(c => ContenidoCita(c, cita, cliente, empleado));
                    page.Footer().Element(PieDePagina);
                });
            });

            using var stream = new MemoryStream();
            documento.GeneratePdf(stream);
            return stream.ToArray();
        }

        private void EncabezadoCita(IContainer container, Cita cita)
        {
            container.PaddingBottom(15).Column(col =>
            {
                // Logo o nombre del negocio
                var logoBytes = CargarLogo();
                if (logoBytes.Length > 0)
                {
                    col.Item().AlignCenter().Height(80).Image(logoBytes);
                }
                else
                {
                    col.Item().AlignCenter().Text("Juny Calderon")
                        .Bold().FontSize(24).FontColor(Colors.Black).FontFamily("Helvetica");
                }

                // Fecha de emisión del documento
                col.Item().AlignRight()
           .Text($"Fecha de emisión: {DateTime.Now.ToString("dd/MM/yyyy HH:mm", new CultureInfo("es-MX"))}")
           .FontSize(9).FontColor(Colors.Grey.Darken1);
            
        });
        }

        private void ContenidoCita(IContainer container, Cita cita, Cliente? cliente, Empleado? empleado)
        {
            container.Column(col =>
            {
                col.Spacing(20);

                // 📋 Información principal de la cita
                col.Item().Background(Colors.Grey.Lighten3).Padding(15).Column(infoCol =>
                {
                    infoCol.Item().Text("INFORMACIÓN DE LA CITA").Bold().FontSize(12).FontColor(Colors.Black);

                    infoCol.Item().PaddingTop(10).Row(row =>
                    {
                        row.RelativeColumn().Column(leftCol =>
                        {
                            leftCol.Item().Text($"+ Fecha:{cita.Fecha.ToString("dddd, dd MMMM yyyy", new CultureInfo("es-MX"))}").FontSize(12);
                            leftCol.Item().Text($"+ Hora: {FormatoHora12Horas(cita.Hora)}").FontSize(12);
                            leftCol.Item().Text($"+ Duración estimada: {CalcularDuracionTotal(cita)}").FontSize(12);
                            leftCol.Item().Text($"+ Estado: {cita.Estatus}").FontSize(12);
                        });

                        row.RelativeColumn().Column(rightCol =>
                        {
                            var nombreCliente = cliente != null
                     ? $"{cliente.Nombre} {cliente.Apellidos} ".Trim()
                     : "N/A";
                            var nombreEmpleado = empleado != null
                     ? $"{empleado.Nombre} {empleado.Apellidos}".Trim()
                     : "N/A";
                            rightCol.Item().Text($"+ Cliente: {nombreCliente}").FontSize(12);
                            rightCol.Item().Text($"+ Profesional: {nombreEmpleado}").FontSize(12);
                            
                           
                        });
                    });
                });

                // 🧪 Servicios agendados
                if (cita.Servicios != null && cita.Servicios.Any())
                {
                    col.Item().Column(serviciosCol =>
                    {
                        serviciosCol.Item().Text("SERVICIOS AGENDADOS").Bold().FontSize(14).FontColor(Colors.Black);

                        serviciosCol.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(3); // Servicio
                                c.RelativeColumn(5); // Descripción
                                c.RelativeColumn(2); // Duración
                                c.RelativeColumn(2); // Precio
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellEstilo).Text("SERVICIO");
                                header.Cell().Element(CellEstilo).Text("DESCRIPCIÓN");
                                header.Cell().Element(CellEstilo).Text("DURACIÓN");
                                header.Cell().Element(CellEstilo).Text("PRECIO");
                            });

                            foreach (var s in cita.Servicios)
                            {
                                var servicio = s.Servicio;
                                var nombre = servicio?.Nombre ?? $"Servicio #{s.ServicioId}";
                                var descripcion = servicio?.Descripcion ?? "—";
                                var duracion = servicio?.Tiempo.ToString(@"hh\:mm") ?? "—";
                                var precio = servicio?.PrecioUnitario ?? s.PrecioUnitario;

                                table.Cell().Element(CellContenido).Text(nombre).FontSize(10);
                                table.Cell().Element(CellContenido).Text(descripcion).FontSize(9);
                                table.Cell().Element(CellContenido).AlignCenter().Text(duracion).FontSize(9);
                                table.Cell().Element(CellContenido).AlignRight().Text(FormatoMoneda(precio)).FontSize(10);
                            }

                            // Fila de total
                            table.Cell().ColumnSpan(3).Element(CellContenido).AlignRight().Text("TOTAL:").Bold().FontSize(11);
                            table.Cell().Element(CellContenido).AlignRight().Text(FormatoMoneda(cita.Total)).Bold().FontSize(11);
                        });
                    });
                }

                // 💬 Comentarios adicionales
                if (!string.IsNullOrWhiteSpace(cita.Comentario))
                {
                    col.Item().Background(Colors.Grey.Lighten4).Padding(15).Column(comentariosCol =>
                    {
                        comentariosCol.Item().Text("COMENTARIOS ADICIONALES").Bold().FontSize(12).FontColor(Colors.Grey.Darken2);
                        comentariosCol.Item().PaddingTop(5).Text(cita.Comentario).Italic().FontSize(10).FontColor(Colors.Grey.Darken1);
                    });
                }

                // 📝 Notas importantes
                col.Item().PaddingTop(20).Column(notasCol =>
                {
                    notasCol.Item().Text("📋 Notas importantes:").Bold().FontSize(10).FontColor(Colors.Grey.Darken2);
                    notasCol.Item().Text("• Llegar 10 minutos antes de la cita").FontSize(9).FontColor(Colors.Grey.Darken1);
                    notasCol.Item().Text("• Cancelaciones con 24 horas de anticipación").FontSize(9).FontColor(Colors.Grey.Darken1);
                    
                });
            });
        }

        // Métodos auxiliares
        private string FormatoHora12Horas(TimeOnly hora)
        {
            return hora.ToString("hh:mm tt", new CultureInfo("es-MX"));
        }

        private string CalcularDuracionTotal(Cita cita)
        {
            var totalMinutos = cita.DuracionTotalMinutos;
            var horas = totalMinutos / 60;
            var minutos = totalMinutos % 60;

            if (horas > 0 && minutos > 0)
                return $"{horas}h {minutos}min";
            else if (horas > 0)
                return $"{horas}h";
            else
                return $"{minutos}min";
        }

       
       
        private byte[] CargarLogo()
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "assets", "logo-jc.jpg");
            return File.Exists(path) ? File.ReadAllBytes(path) : Array.Empty<byte>();
        }

    }
}