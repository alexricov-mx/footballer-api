# API Footballer - Backend Service 🚀

> **Sistema backend robusto para la gestión profesional de torneos de fútbol**

[![.NET 10](https://img.shields.io/badge/.NET-10.0%20Preview-purple.svg)](https://dotnet.microsoft.com/)
[![API Status](https://img.shields.io/badge/API-Active-brightgreen.svg)](https://localhost:8090)
[![Swagger](https://img.shields.io/badge/API%20Docs-Swagger-orange.svg)](https://localhost:8090/swagger)
[![License](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

## 🚀 Características

- **🏆 API RESTful Completa**: Endpoints para gestión de contenido dinámico
- **📊 Documentación Swagger**: API completamente documentada con OpenAPI 3.0
- **🔄 Contenido Dinámico**: Carousel y características editables sin recompilación
- **⚡ .NET 10 Preview**: Última tecnología con rendimiento optimizado
- **🎨 Interfaz API Personalizada**: Landing page personalizada para desarrolladores
- **🔍 Logging Avanzado**: Sistema de logs integrado para debugging y monitoreo

## 🛠️ Tecnologías

- **Framework**: ASP.NET Core 10.0 Preview
- **Lenguaje**: C# 13 con nullable references habilitado
- **Documentación**: Swagger/OpenAPI con UI personalizada
- **Configuración**: JSON-based configuration con Development overrides
- **Logging**: Microsoft.Extensions.Logging integrado
- **CORS**: Configurado para desarrollo con múltiples origins

## 📁 Estructura del Proyecto

\`\`\`
footballer-api/
├── Controllers/
│   └── ContentController.cs    # API endpoints para contenido
├── Data/
│   └── homepage-content.json   # Contenido editable del carousel y features
├── Properties/
│   └── launchSettings.json     # Configuración de desarrollo y puertos
├── wwwroot/
│   ├── index.html              # Landing page de la API
│   └── swagger-ui/
│       └── custom.css          # Estilos personalizados para Swagger
├── Program.cs                  # Configuración principal de la aplicación
├── appsettings.json            # Configuración base
├── appsettings.Development.json # Configuración de desarrollo
├── global.json                 # Configuración del SDK de .NET
└── api-footballer.csproj       # Archivo de proyecto
\`\`\`

## 🚀 Instalación y Ejecución

### Prerrequisitos

- **.NET 10.0 Preview SDK** o superior
- **Visual Studio 2025** o **VS Code** con extensión C#
- **Git** para control de versiones

### Pasos de instalación

1. **Clonar el repositorio**
   \`\`\`bash
   git clone https://github.com/alexricov-mx/footballer-api.git
   cd footballer-api
   \`\`\`

2. **Restaurar dependencias**
   \`\`\`bash
   dotnet restore
   \`\`\`

3. **Compilar el proyecto**
   \`\`\`bash
   dotnet build
   \`\`\`

4. **Ejecutar la API**
   \`\`\`bash
   dotnet run
   \`\`\`

5. **Acceder a la API**
   - **API Homepage**: \`https://localhost:8090\`
   - **Swagger Documentation**: \`https://localhost:8090/swagger\`
   - **HTTP (desarrollo)**: \`http://localhost:8089\`

## 🎯 Endpoints de la API

### 📊 **Contenido**

| Método | Endpoint | Descripción | Respuesta |
|--------|----------|-------------|-----------|
| \`GET\` | \`/api/content/homepage\` | Obtiene todo el contenido de la homepage | JSON con hero, carousel, features |
| \`GET\` | \`/api/content/carousel\` | Obtiene solo las imágenes del carousel | JSON con array de imágenes |

### ⚡ **Endpoints de Prueba**

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| \`GET\` | \`/weatherforecast\` | Endpoint de prueba con datos meteorológicos |

## ⚙️ Configuración

### Puertos de Desarrollo

La API está configurada para ejecutarse en:
- **HTTPS**: Puerto \`8090\`
- **HTTP**: Puerto \`8089\`

### Variables de Entorno

\`\`\`bash
ASPNETCORE_ENVIRONMENT=Development
ASPNETCORE_HTTPS_PORT=8090
ASPNETCORE_HTTP_PORT=8089
\`\`\`

### CORS Configuration

La API está configurada para aceptar requests desde:
- \`https://localhost:7003\` (FootballerWeb HTTPS)
- \`http://localhost:7004\` (FootballerWeb HTTP)
- Puertos adicionales para desarrollo

## 📝 Personalización del Contenido

### Editar Carousel y Features

El contenido de la homepage se puede personalizar editando:

\`\`\`json
// Data/homepage-content.json
{
  "hero": {
    "title": "Tu título personalizado",
    "subtitle": "Tu subtítulo",
    "description": "Tu descripción personalizada"
  },
  "carousel": {
    "images": [
      {
        "url": "https://tu-imagen.com/imagen1.jpg",
        "alt": "Descripción de la imagen",
        "title": "Título de la imagen",
        "description": "Descripción detallada"
      }
    ]
  },
  "features": [
    {
      "icon": "oi-trophy",
      "title": "Tu Feature",
      "description": "Descripción de tu característica",
      "highlight": true
    }
  ]
}
\`\`\`

### Personalizar Swagger UI

Edita los estilos en:
\`\`\`css
/* wwwroot/swagger-ui/custom.css */
.swagger-ui .topbar {
    background: linear-gradient(135deg, #tu-color 0%, #tu-otro-color 100%);
}
\`\`\`

## 🔧 Desarrollo

### Comandos Útiles

\`\`\`bash
# Compilar y ejecutar
dotnet run

# Solo compilar
dotnet build

# Limpiar compilación
dotnet clean

# Restaurar paquetes
dotnet restore

# Ejecutar en modo watch (recarga automática)
dotnet watch run
\`\`\`

### Debugging

La API incluye logging detallado que puedes ver en:
- **Consola**: Durante la ejecución
- **Visual Studio**: Panel de Output
- **VS Code**: Terminal integrada

## 🏃‍♂️ Quick Start

\`\`\`bash
# Clonar ambos repositorios
git clone https://github.com/alexricov-mx/footballer-api.git
git clone https://github.com/alexricov-mx/footballer-web.git

# Ejecutar API (Terminal 1)
cd footballer-api
dotnet run

# Ejecutar Web App (Terminal 2)  
cd footballer-web
dotnet run

# Abrir navegador
# API: https://localhost:8090
# Web: https://localhost:7003
\`\`\`

## 📱 Integración con FootballerWeb

Esta API está diseñada para trabajar perfectamente con [FootballerWeb](https://github.com/alexricov-mx/footballer-web):

1. **ContentService** en FootballerWeb consume \`/api/content/homepage\`
2. **Carousel dinámico** carga imágenes desde \`/api/content/carousel\`
3. **Features editables** sin necesidad de recompilar el frontend
4. **CORS configurado** para comunicación sin problemas

## 🤝 Contribuir

1. Fork el proyecto
2. Crea tu feature branch (\`git checkout -b feature/AmazingFeature\`)
3. Commit tus cambios (\`git commit -m 'Add some AmazingFeature'\`)
4. Push al branch (\`git push origin feature/AmazingFeature\`)
5. Abre un Pull Request

## 📄 Licencia

Este proyecto está bajo la Licencia MIT - ver el archivo [LICENSE](LICENSE) para detalles.

## 👨‍💻 Autor

**Alex Rico** - [@alexricov-mx](https://github.com/alexricov-mx)

---

⚽ **Desarrollado con pasión para la gestión profesional de torneos de fútbol**