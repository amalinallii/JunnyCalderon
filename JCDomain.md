classDiagram

class IValidateObject {
  <<interface>>
  Validate() IEnumerable~ValidationResult~
}

class Cliente {
  +Id : Guid
  +Nombre : string
  +Apellidos : string
  +NombreCompleto : string
  +Validate() IEnumerable~ValidationResult~
}

Cliente --> IValidateObject
