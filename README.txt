# Watchlist

Aplicación web para llevar el registro de películas y series: lo que quiero ver, lo que estoy viendo y lo que ya terminé, con calificación, comentarios y foto.

## Funciones
- CRUD completo básico (crear, listar, ver detalle, editar y eliminar)
- Subida de fotos (JPG) para cada contenido
- Vista de lista y vista de catálogo
- Menú de acciones por registro

## Tecnologías
- ASP.NET MVC 5 (.NET Framework)
- SQL Server con procedimientos almacenados
- Bootstrap 5 y CSS propio

## Cómo ejecutarlo
1. Abre 'Watchlist.sln' en Visual Studio.
2. Ejecuta 'Database/watchlist.sql' en SQL Server (crea la base 'watchlist_prac').
3. En la carpeta 'proyWatchlist', copia 'ConnectionStrings.example.config'
   como 'ConnectionStrings.config' y pon los datos de tu conexión.
4. Asegúrate de que exista la carpeta 'Fotos' dentro de 'proyWatchlist'.
5. Ejecuta el proyecto.

## Notas
- Las fotos subidas no se incluyen en el repositorio.