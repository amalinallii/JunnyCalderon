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
			+Servicios: List~Servicio~
			+Fecha:DateTime
			+Total:decimal
			+Comentario:string
			+ProxFecha:DateTime?
			+Estatus: StatusEnum
			+ClienteId:int

		}
		class Servicio{
			+Id:int
			+Nombre:string
			+PrecioUnitario:decimal
			+IsEnabled:bool
			+Tiempo:TimeOnly
		}
		class Producto{
		+Id:int
		+Nombre:string
		+Marca:string
		+PrecioPublico:decimal
		+PrecioCompra:decimal
		+Stock:int 
		+IdProveedor

		}
		class Proveedor{
		+Id:int  
		+Nombre:string  
		+Telefono:string  
		+Correo:string  
		+Direccion:string  
		+IsEnabled:bool  
		+Productos: List~Producto~
		}
		class Venta{
		+Id:int  
		+ClienteId:int?  
		+EmpleadoId:int  
		+Fecha:DateTime  
		+Total:decimal  
		+MetodoPago:PagoEnum  
		+Comentario:string  
		+Productos: List~Producto~
		+Servicios: List~Servicio~
		}

		
	}

	Cliente --> GenderEnum :has
	Empleado --> PuestoEnum : has
	Servicio --> StatusEnum : has
	Venta -->PagoEnum : has
	Cita "1" --> "1..*" Servicio : has
	Cliente "1" --> "1..*" Cita : has
	Proveedor "1" --> "1..*" Producto : has
	Cliente   "1" --> "1..*" Venta : has  
    Empleado  "1" --> "1..*" Venta     
	Venta "1" --> "1..*" Producto  : has
    Venta  "1" --> "1..*" Servicio  : has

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
	}

```
