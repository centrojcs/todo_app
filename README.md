
🚀 Challenge Full Stack: TodoApp

Hola mi nombre es Julio Sosa, este proyecto es una solución integral para un sistema de gestión de tareas, desarrollado con una arquitectura desacoplada y moderna, totalmente contenedorizada para facilitar su despliegue y revisión.

🛠️ Tecnologías Utilizadas
Backend: ASP.NET Core 8 (Web API) siguiendo principios de Clean Architecture.

Frontend: React + Vite + TypeScript + React Router DOM.

Base de Datos: SQLite (Persistencia mediante Entity Framework Core).

Servidor Web: Nginx (configurado como servidor de archivos estáticos para el frontend).

Contenedores: Docker & Docker Compose.

📋 Requisitos Previos
Para ejecutar este proyecto, solo necesitas tener instalado:

Docker Desktop (asegúrate de que esté iniciado).

Git (para clonar el repositorio).

⚙️ Instrucciones de Ejecución
El proyecto está configurado para iniciar todos sus componentes con un único comando, automatizando la creación de la base de datos y la configuración del servidor web.

Clonar el repositorio:

Bash

git clone https://github.com/centrojcs/todo_app.git
cd todo_app
Levantar la infraestructura: Ejecuta el siguiente comando en la raíz del proyecto para construir las imágenes y levantar los servicios:

Bash

docker-compose up -d --build
Nota: El flag --build garantiza que las imágenes se construyan localmente a partir del código fuente actualizado.

Acceder a la aplicación:

Frontend: http://localhost

Backend (Swagger): http://localhost:8080/swagger

💡 Detalles de Implementación
Migraciones Automáticas: El backend está configurado para verificar y aplicar migraciones de Entity Framework automáticamente al arrancar, asegurando que la base de datos SQLite y sus tablas estén listas sin intervención manual.

Persistencia: Se utiliza un volumen de Docker mapeado a la carpeta ./datos_db para garantizar que la información de la base de datos no se pierda al reiniciar los contenedores.

Enrutamiento: El servidor Nginx incluye una configuración para soportar el enrutado de react-router-dom (manejo de 404 en SPAs).
