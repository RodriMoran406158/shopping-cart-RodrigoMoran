# 🛒 Shopping Cart API - Rodrigo Moran

Proyecto backend desarrollado en **.NET Core** con **Entity Framework Core** bajo el enfoque **Code First**.  
Es una aplicación simple que expone una **API REST** para la gestión de usuarios, autenticación con JWT y administración de productos.  

---

##  Tecnologías utilizadas
- **C# / .NET Core**
- **Entity Framework Core (Code First)**
- **SQL Server**
- **JWT Authentication**
- **AutoMapper**
- **FluentValidation**
- **Swagger / OpenAPI**
- **Git**

---

##  Funcionalidades principales
- **Autenticación y Autorización**
  - Login con validación de credenciales.
  - Generación de tokens JWT con roles (admin/usuario).

- **Gestión de Productos (solo administradores)**
  - Crear, consultar, actualizar y eliminar productos (CRUD).

- **Gestión de Usuarios**
  - Obtener información del usuario autenticado mediante claims.

- **Validaciones**
  - Uso de FluentValidation para validar DTOs antes de la lógica de negocio.

---

##  Arquitectura
- **Controllers** → Exponen endpoints REST (`ProductController`, `LoginController`, `UserController`).  
- **Services** → Lógica de negocio (`LoginService`, `UserProfileService`).  
- **Repositories** → Acceso a datos usando EF Core (`DbShoppingCartRepository`).  
- **DTOs + AutoMapper** → Separación entre entidades de base de datos y modelos de transporte.
