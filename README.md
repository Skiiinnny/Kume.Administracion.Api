# Kume.Administracion.Api

Microservicio de administración .NET 10 con arquitectura en capas (Clean Architecture).

## Subir a GitHub

Si acabas de clonar o inicializar el repo y quieres subir a GitHub:

1. Crea un repositorio vacío en GitHub (sin README ni .gitignore).
2. Ejecuta:

```bash
git remote add origin https://github.com/TU_USUARIO/Kume.Administracion.Api.git
git push -u origin main
```

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- MySQL (base de datos)

## Configuración

### Cadena de conexión

Configura la cadena de conexión mediante **User Secrets** para desarrollo local:

```bash
cd Kume.Administracion.Api
dotnet user-secrets set "ConnectionStrings:KumeDb" "Server=localhost;Database=db_kume;Uid=root;Pwd=TU_PASSWORD;"
```

Alternativamente, copia `appsettings.example.json` a `appsettings.Development.json` y ajusta los valores. El archivo `appsettings.Development.json` está en `.gitignore` y no se sube al repositorio.

## Ejecutar el proyecto

```bash
cd Kume.Administracion.Api
dotnet run
```

La API estará disponible en `https://localhost:7xxx` (o el puerto configurado). Swagger/OpenAPI se habilita en modo desarrollo.
