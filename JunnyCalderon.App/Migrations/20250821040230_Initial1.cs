using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JunnyCalderon.App.Migrations
{
    /// <inheritdoc />
    public partial class Initial1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetallesProducto_Marcas_MarcaId",
                table: "DetallesProducto");

            migrationBuilder.DropForeignKey(
                name: "FK_DetallesProducto_Productos_ProductoId",
                table: "DetallesProducto");

            migrationBuilder.DropForeignKey(
                name: "FK_Productos_Categorias_CategoriaId",
                table: "Productos");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Empleados_EmpleadoId",
                table: "Ventas");

            migrationBuilder.DropTable(
                name: "DetallesVenta");

            migrationBuilder.DropIndex(
                name: "IX_Productos_CategoriaId",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "CategoriaId",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "StockMinimo",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "ProxFecha",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "IsEnabled",
                table: "Categorias");

            migrationBuilder.AlterColumn<int>(
                name: "NoVenta",
                table: "Ventas",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "EmpleadoId",
                table: "Ventas",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Comentario",
                table: "Ventas",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "CitaId",
                table: "Ventas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CorteCajaId",
                table: "Ventas",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "CantidadUsada",
                table: "ServiciosProductos",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<int>(
                name: "DetalleProductoId",
                table: "ServiciosProductos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Color",
                table: "Servicios",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Nombre",
                table: "Servicios",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Direccion",
                table: "Proveedores",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Correo",
                table: "Proveedores",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Descripcion",
                table: "Proveedores",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "Marcas",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "ProductoId",
                table: "Marcas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Apellidos",
                table: "Empleados",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaEntrada",
                table: "Empleados",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaNac",
                table: "Empleados",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaSalida",
                table: "Empleados",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageName",
                table: "Empleados",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notas",
                table: "Empleados",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "PrecioCompra",
                table: "DetallesProducto",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<int>(
                name: "CategoriaId",
                table: "DetallesProducto",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Codigo",
                table: "DetallesProducto",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Descripcion",
                table: "DetallesProducto",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "StockMinimo",
                table: "DetallesProducto",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DetalleProductoId",
                table: "DetallesCompra",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Total",
                table: "DetallesCompra",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<int>(
                name: "NoCompra",
                table: "ComprasProveedor",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Telefono",
                table: "Clientes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Correo",
                table: "Clientes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateOnly>(
                name: "FechaNac",
                table: "Clientes",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageName",
                table: "Clientes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EmpleadoId",
                table: "CitaServicios",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PrecioUnitario",
                table: "CitaServicios",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "ServicioId1",
                table: "CitaServicios",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Subtotal",
                table: "CitaServicios",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "Comentario",
                table: "Citas",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "EmpleadoId",
                table: "Citas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<TimeOnly>(
                name: "Hora",
                table: "Citas",
                type: "time",
                nullable: false,
                defaultValue: new TimeOnly(0, 0, 0));

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "Categorias",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "ProductoId",
                table: "Categorias",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CitaServicioProductos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CitaServicioId = table.Column<int>(type: "int", nullable: false),
                    ProductoId = table.Column<int>(type: "int", nullable: false),
                    DetalleProductoId = table.Column<int>(type: "int", nullable: true),
                    CantidadUsada = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CitaServicioProductos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CitaServicioProductos_CitaServicios_CitaServicioId",
                        column: x => x.CitaServicioId,
                        principalTable: "CitaServicios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CitaServicioProductos_DetallesProducto_DetalleProductoId",
                        column: x => x.DetalleProductoId,
                        principalTable: "DetallesProducto",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CitaServicioProductos_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CortesCaja",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NoCorte = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MontoInicial = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MontoIngresado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalVentas = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalEfectivo = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalTransferencia = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Diferencia = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Notas = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmpleadoId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CortesCaja", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CortesCaja_Empleados_EmpleadoId",
                        column: x => x.EmpleadoId,
                        principalTable: "Empleados",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DetallesVentaProducto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VentaId = table.Column<int>(type: "int", nullable: false),
                    ProductoDetalleId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DescuentoPorcentaje = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallesVentaProducto", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetallesVentaProducto_DetallesProducto_ProductoDetalleId",
                        column: x => x.ProductoDetalleId,
                        principalTable: "DetallesProducto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DetallesVentaProducto_Ventas_VentaId",
                        column: x => x.VentaId,
                        principalTable: "Ventas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DetallesVentaServicio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VentaId = table.Column<int>(type: "int", nullable: false),
                    ServicioId = table.Column<int>(type: "int", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallesVentaServicio", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetallesVentaServicio_Servicios_ServicioId",
                        column: x => x.ServicioId,
                        principalTable: "Servicios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DetallesVentaServicio_Ventas_VentaId",
                        column: x => x.VentaId,
                        principalTable: "Ventas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_CorteCajaId",
                table: "Ventas",
                column: "CorteCajaId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiciosProductos_DetalleProductoId",
                table: "ServiciosProductos",
                column: "DetalleProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_Marcas_ProductoId",
                table: "Marcas",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesProducto_CategoriaId",
                table: "DetallesProducto",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesCompra_DetalleProductoId",
                table: "DetallesCompra",
                column: "DetalleProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_CitaServicios_EmpleadoId",
                table: "CitaServicios",
                column: "EmpleadoId");

            migrationBuilder.CreateIndex(
                name: "IX_CitaServicios_ServicioId1",
                table: "CitaServicios",
                column: "ServicioId1");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_EmpleadoId",
                table: "Citas",
                column: "EmpleadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_ProductoId",
                table: "Categorias",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_CitaServicioProductos_CitaServicioId",
                table: "CitaServicioProductos",
                column: "CitaServicioId");

            migrationBuilder.CreateIndex(
                name: "IX_CitaServicioProductos_DetalleProductoId",
                table: "CitaServicioProductos",
                column: "DetalleProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_CitaServicioProductos_ProductoId",
                table: "CitaServicioProductos",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_CortesCaja_EmpleadoId",
                table: "CortesCaja",
                column: "EmpleadoId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesVentaProducto_ProductoDetalleId",
                table: "DetallesVentaProducto",
                column: "ProductoDetalleId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesVentaProducto_VentaId",
                table: "DetallesVentaProducto",
                column: "VentaId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesVentaServicio_ServicioId",
                table: "DetallesVentaServicio",
                column: "ServicioId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesVentaServicio_VentaId",
                table: "DetallesVentaServicio",
                column: "VentaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Categorias_Productos_ProductoId",
                table: "Categorias",
                column: "ProductoId",
                principalTable: "Productos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Citas_Empleados_EmpleadoId",
                table: "Citas",
                column: "EmpleadoId",
                principalTable: "Empleados",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CitaServicios_Empleados_EmpleadoId",
                table: "CitaServicios",
                column: "EmpleadoId",
                principalTable: "Empleados",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CitaServicios_Servicios_ServicioId1",
                table: "CitaServicios",
                column: "ServicioId1",
                principalTable: "Servicios",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesCompra_DetallesProducto_DetalleProductoId",
                table: "DetallesCompra",
                column: "DetalleProductoId",
                principalTable: "DetallesProducto",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesProducto_Categorias_CategoriaId",
                table: "DetallesProducto",
                column: "CategoriaId",
                principalTable: "Categorias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesProducto_Marcas_MarcaId",
                table: "DetallesProducto",
                column: "MarcaId",
                principalTable: "Marcas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesProducto_Productos_ProductoId",
                table: "DetallesProducto",
                column: "ProductoId",
                principalTable: "Productos",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Marcas_Productos_ProductoId",
                table: "Marcas",
                column: "ProductoId",
                principalTable: "Productos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiciosProductos_DetallesProducto_DetalleProductoId",
                table: "ServiciosProductos",
                column: "DetalleProductoId",
                principalTable: "DetallesProducto",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_CortesCaja_CorteCajaId",
                table: "Ventas",
                column: "CorteCajaId",
                principalTable: "CortesCaja",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Empleados_EmpleadoId",
                table: "Ventas",
                column: "EmpleadoId",
                principalTable: "Empleados",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Categorias_Productos_ProductoId",
                table: "Categorias");

            migrationBuilder.DropForeignKey(
                name: "FK_Citas_Empleados_EmpleadoId",
                table: "Citas");

            migrationBuilder.DropForeignKey(
                name: "FK_CitaServicios_Empleados_EmpleadoId",
                table: "CitaServicios");

            migrationBuilder.DropForeignKey(
                name: "FK_CitaServicios_Servicios_ServicioId1",
                table: "CitaServicios");

            migrationBuilder.DropForeignKey(
                name: "FK_DetallesCompra_DetallesProducto_DetalleProductoId",
                table: "DetallesCompra");

            migrationBuilder.DropForeignKey(
                name: "FK_DetallesProducto_Categorias_CategoriaId",
                table: "DetallesProducto");

            migrationBuilder.DropForeignKey(
                name: "FK_DetallesProducto_Marcas_MarcaId",
                table: "DetallesProducto");

            migrationBuilder.DropForeignKey(
                name: "FK_DetallesProducto_Productos_ProductoId",
                table: "DetallesProducto");

            migrationBuilder.DropForeignKey(
                name: "FK_Marcas_Productos_ProductoId",
                table: "Marcas");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiciosProductos_DetallesProducto_DetalleProductoId",
                table: "ServiciosProductos");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_CortesCaja_CorteCajaId",
                table: "Ventas");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Empleados_EmpleadoId",
                table: "Ventas");

            migrationBuilder.DropTable(
                name: "CitaServicioProductos");

            migrationBuilder.DropTable(
                name: "CortesCaja");

            migrationBuilder.DropTable(
                name: "DetallesVentaProducto");

            migrationBuilder.DropTable(
                name: "DetallesVentaServicio");

            migrationBuilder.DropIndex(
                name: "IX_Ventas_CorteCajaId",
                table: "Ventas");

            migrationBuilder.DropIndex(
                name: "IX_ServiciosProductos_DetalleProductoId",
                table: "ServiciosProductos");

            migrationBuilder.DropIndex(
                name: "IX_Marcas_ProductoId",
                table: "Marcas");

            migrationBuilder.DropIndex(
                name: "IX_DetallesProducto_CategoriaId",
                table: "DetallesProducto");

            migrationBuilder.DropIndex(
                name: "IX_DetallesCompra_DetalleProductoId",
                table: "DetallesCompra");

            migrationBuilder.DropIndex(
                name: "IX_CitaServicios_EmpleadoId",
                table: "CitaServicios");

            migrationBuilder.DropIndex(
                name: "IX_CitaServicios_ServicioId1",
                table: "CitaServicios");

            migrationBuilder.DropIndex(
                name: "IX_Citas_EmpleadoId",
                table: "Citas");

            migrationBuilder.DropIndex(
                name: "IX_Categorias_ProductoId",
                table: "Categorias");

            migrationBuilder.DropColumn(
                name: "CitaId",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "CorteCajaId",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "DetalleProductoId",
                table: "ServiciosProductos");

            migrationBuilder.DropColumn(
                name: "Color",
                table: "Servicios");

            migrationBuilder.DropColumn(
                name: "Nombre",
                table: "Servicios");

            migrationBuilder.DropColumn(
                name: "Descripcion",
                table: "Proveedores");

            migrationBuilder.DropColumn(
                name: "ProductoId",
                table: "Marcas");

            migrationBuilder.DropColumn(
                name: "Apellidos",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "FechaEntrada",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "FechaNac",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "FechaSalida",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "ImageName",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "Notas",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "CategoriaId",
                table: "DetallesProducto");

            migrationBuilder.DropColumn(
                name: "Codigo",
                table: "DetallesProducto");

            migrationBuilder.DropColumn(
                name: "Descripcion",
                table: "DetallesProducto");

            migrationBuilder.DropColumn(
                name: "StockMinimo",
                table: "DetallesProducto");

            migrationBuilder.DropColumn(
                name: "DetalleProductoId",
                table: "DetallesCompra");

            migrationBuilder.DropColumn(
                name: "Total",
                table: "DetallesCompra");

            migrationBuilder.DropColumn(
                name: "FechaNac",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "ImageName",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "EmpleadoId",
                table: "CitaServicios");

            migrationBuilder.DropColumn(
                name: "PrecioUnitario",
                table: "CitaServicios");

            migrationBuilder.DropColumn(
                name: "ServicioId1",
                table: "CitaServicios");

            migrationBuilder.DropColumn(
                name: "Subtotal",
                table: "CitaServicios");

            migrationBuilder.DropColumn(
                name: "EmpleadoId",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "Hora",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "ProductoId",
                table: "Categorias");

            migrationBuilder.AlterColumn<string>(
                name: "NoVenta",
                table: "Ventas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "EmpleadoId",
                table: "Ventas",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Comentario",
                table: "Ventas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "CantidadUsada",
                table: "ServiciosProductos",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Direccion",
                table: "Proveedores",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Correo",
                table: "Proveedores",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CategoriaId",
                table: "Productos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StockMinimo",
                table: "Productos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "Marcas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "PrecioCompra",
                table: "DetallesProducto",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NoCompra",
                table: "ComprasProveedor",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Telefono",
                table: "Clientes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Correo",
                table: "Clientes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Comentario",
                table: "Citas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ProxFecha",
                table: "Citas",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "Categorias",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                table: "Categorias",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "DetallesVenta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductoId = table.Column<int>(type: "int", nullable: true),
                    ServicioId = table.Column<int>(type: "int", nullable: true),
                    VentaId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallesVenta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetallesVenta_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "Productos",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DetallesVenta_Servicios_ServicioId",
                        column: x => x.ServicioId,
                        principalTable: "Servicios",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DetallesVenta_Ventas_VentaId",
                        column: x => x.VentaId,
                        principalTable: "Ventas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Productos_CategoriaId",
                table: "Productos",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesVenta_ProductoId",
                table: "DetallesVenta",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesVenta_ServicioId",
                table: "DetallesVenta",
                column: "ServicioId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesVenta_VentaId",
                table: "DetallesVenta",
                column: "VentaId");

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesProducto_Marcas_MarcaId",
                table: "DetallesProducto",
                column: "MarcaId",
                principalTable: "Marcas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesProducto_Productos_ProductoId",
                table: "DetallesProducto",
                column: "ProductoId",
                principalTable: "Productos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Productos_Categorias_CategoriaId",
                table: "Productos",
                column: "CategoriaId",
                principalTable: "Categorias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Empleados_EmpleadoId",
                table: "Ventas",
                column: "EmpleadoId",
                principalTable: "Empleados",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
