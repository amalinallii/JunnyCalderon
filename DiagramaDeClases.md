```mermaid
	classDiagram 
	namespace JunnyCalderon.Shared.Domain{
		class Cliente{
			 +Id : int
             +Nombre : string
			 +Apellidos : string
			 +Sexo:GenderEnum
			 +Telefono: string
			 +Correo:string 
			 +RFC:string?
			 +IsEnable:bool
			 +Nota:string?

		}
		class Empleado{
			+Id:int
			+Nombre:string
			+Cargo:PuestoEnum
			+Sexo:GenderEnum
			+Telefono: string
			+Correo:string 
			+RFC:string?
			+IsEnabled:bool
		
		}
		class Cita{
			+Id:int
			+Servicios: List~CitaServicio~
			+Fecha:DateTime
			+Total:decimal
			+Comentario:string
			+ProxFecha:DateTime?
			+Estatus: StatusEnum
			+Cliente:Cliente

		}
		class Servicio{
			+Id:int
			+Descripcion:string
			+PrecioUnitario:decimal
			+IsEnabled:bool
			+Tiempo:TimeOnly
			+Productos: List~ServicioProducto~
		}
		class CitaServicio {
			+Id: int
			+CitaId: int
			+ServicioId: int
		}
		class Producto{
			+Id:int
			+Nombre:string
			+StockMinimo:int 
			+CategoriaId: int
			+Categoria: Categoria
	
		}
		class DetalleProducto{
			+Id:int
			+ProductoId:int
			+MarcaId:int
			+PrecioPublico:decimal
			+PrecioCompra:decimal
			+CantidadTotal:decimal               
			+UnidadMedida:UnidadEnum 
		}

		class ServicioProducto {
			+Id:int
			+ServicioId:int
			+ProductoId:int
			+CantidadUsada:decimal                
		}
		class Proveedor{
			+Id:int  
			+Nombre:string  
			+Telefono:string  
			+Correo:string  
			+Direccion:string  
			+IsEnabled:bool  
			
		}
		class CompraProveedor{
			  +Id:int
			  +NoCompra:string
			  +ProveedorId:int
			  +FechaCompra:DateTime
			  +Detalle: List~DetalleCompra~
		}
		class DetalleCompra{
			+Id: int
			+IdCompra: int
			+ProductoId: int
			+Cantidad: decimal
			+PrecioUnitario: decimal
			+Subtotal: decimal
			
		}
		class Venta{
			+Id:int  
			+NoVenta:string
			+ClienteId:int?  
			+EmpleadoId:int  
			+Fecha:DateTime  
			+Total:decimal
			+MetodoPago:PagoEnum 
			+Comentario:string  
			+Detalles:List~DetalleVenta~
		}
		class DetalleVenta{
			+Id:int  
			+VentaId:int  
			+ProductoId:int?  
			+ServicioId:int?  
			+Cantidad:int  
			+PrecioUnitario:decimal  
			+Subtotal:decimal
		}
		class Marca{
			+Id:int
			+Nombre:string
			+Descripcion:string
		}
		class Categoria {
			+Id: int
			+Nombre: string
			+Descripcion: string
			+IsEnabled: bool
		}
		class Usuario {
		+Id: int
		+NombreUsuario: string
		+ContraseñaHash: string
		+EmpleadoId: int
		+Rol: PuestoEnum
		+IsActivo: bool
	}

		
	}

	
	
	Cliente "1" --> "1..*" Cita
	Cita "1" --> "1..*" Servicio
	Servicio "1" --> "1..*" ServicioProducto
	ServicioProducto "1" --> "*" DetalleProducto
	Producto "1" --> "1..*" DetalleProducto
	DetalleProducto "1" --> "1" Marca
	Producto "1" --> "1" Categoria : has 

	Proveedor "1" --> "1..*" CompraProveedor
	CompraProveedor "1" --> "1..*" DetalleCompra
	DetalleCompra "1" --> "1..*" Producto

	Cliente "1" --> "1..*" Venta
	Empleado "1" --> "1..*" Venta
	Venta "1" --> "1..*" DetalleVenta

	Empleado "1" --> "1" Usuario 

	Cliente --> GenderEnum :has
	Empleado --> PuestoEnum : has
	Cita --> StatusEnum : has
	Venta -->PagoEnum : has
	DetalleProducto --> UnidadEnum

	namespace JunnyCalderon.Shared.Enums{
		class GenderEnum{
			<<enumeration>>
			Otro:0
			Hombre:1
			Mujer:2
			
		}
		class PuestoEnum{
			<<enumeration>>
			Administrador:0
			Estilista:1
			Asistente:2
		}
		class StatusEnum{
			<<enumeration>>
			Disponible:0
			Ocupado:1
			Concretado:2
			Cancelado:3
		}
		class PagoEnum{
			<<enumeration>>
			Tarjeta:0
			Efectivo:1
			Transferencia:2
			Mixto:3
		}
		class UnidadEnum {
		   <<enumeration>>
			Unidad:0    
			Mililitro:1
			Gramo:2
			Porcion:3
		}
		


	}

```
