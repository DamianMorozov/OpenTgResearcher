<h1 align="center">OpenTgResearcher</h1>

<p align="center">
  <a href="README.md">Русский</a> ·
  <a href="README-ENG.md">English</a> ·
  <a href="README-ZH-HANS.md">简体中文</a> ·
  <a href="README-ZH-HANT.md">繁體中文</a> ·
  <a href="README-ES.md">Español</a>
</p>

<p align="center">
  <strong>Su archivo local de Telegram</strong><br>
  Archive mensajes y archivos multimedia y explore chats en una aplicación de código abierto
</p>

<p align="center">
  <a href="https://github.com/DamianMorozov/OpenTgResearcher/releases/latest"><strong>Descargar</strong></a> ·
  <a href="#telegram-connection">Primer inicio</a> ·
  <a href="SCREENSHOTS.md">Capturas de pantalla</a> ·
  <a href="https://t.me/OpenTgResearcher">Soporte</a>
</p>

<p align="center"><sub>Desktop para Windows · Console para la línea de comando · Base de datos local SQLite</sub></p>

---

## Qué hace OpenTgResearcher

La aplicación se conecta a través de su cuenta Telegram y funciona con los chats, grupos y canales a los que puede acceder.

- **Recopilar mensajes** en una base de datos local SQLite. Guarde el texto del mensaje y los metadatos para navegar y analizar.
- **Descargue archivos multimedia** a una carpeta de su elección. Guarde fotos, vídeos, audio y documentos, con opciones de filtros, nombres de archivos y miniaturas.
- **Explore chats** por ID, nombre de usuario o título en la lista guardada. Explore las descripciones, el contenido y las estadísticas del chat.
- **Explore los participantes** utilizando la información disponible sobre los usuarios y miembros del chat. Relacione a los participantes con sus mensajes guardados.
- **Reanude la recopilación** desde la posición guardada. Omita los archivos ya descargados y descargue nuevamente los archivos de cero bytes.
- **Conéctese a través de un proxy** usando HTTP, SOCKS5 o MTProto. Desktop puede importar servidores proxy desde Telegram Desktop y comprobar si sus servidores son accesibles.

OpenTgResearcher es adecuado para el archivado personal, la estudio de comunidades y el análisis de inteligencia de código abierto (OSINT) de datos accesibles de Telegram. Viene en dos versiones, Desktop para Windows y Console para la línea de comandos.

<p align="center">
  <a href="SCREENSHOTS.md"><img src="Assets/v0.8.1000/OpenTgResearcherDesktop_02_Main.png" alt="Página de inicio de OpenTgResearcher Desktop con el perfil, el estado de conexión y el acceso al archivo" width="900"></a>
</p>
<p align="center"><sub>Desktop 0.8.1000 · Datos de demostración · <a href="SCREENSHOTS.md">Todas las capturas de pantalla</a></sub></p>

## Documentación

| Sección | Enlaces |
| --- | --- |
| **Primeros pasos** | [Guías en inglés](Docs/GUIDES-ENG.md) · [Conectar a Telegram](#telegram-connection) · [Capturas de pantalla](SCREENSHOTS.md) |
| **Proyecto** | [Registro de cambios](CHANGELOG.md) · [Estadísticas de descargas](RELEASES.md) · [Lista de tareas](TODO.md) |
| **Desarrollo** | [Guía del desarrollador](README-DEV.md) · [Arquitectura](ARCHITECTURE.md) · [Licencia](LICENSE.md) |

## Descargar

- [Todas las versiones](https://github.com/DamianMorozov/OpenTgResearcher/releases)
- [Última versión](https://github.com/DamianMorozov/OpenTgResearcher/releases/latest)

## Comunidad GitHub

- [Repositorio GitHub](https://github.com/DamianMorozov/OpenTgResearcher)
- [Reportar un error](https://github.com/DamianMorozov/OpenTgResearcher/issues)
- [Discusiones](https://github.com/DamianMorozov/OpenTgResearcher/discussions)

## Soporte al usuario

- [Grupo de OpenTgResearcher en Telegram](https://t.me/OpenTgResearcher)

## Docker

- [Imagen de Docker](https://hub.docker.com/repository/docker/damianmorozov/opentgresearcher-console)

## Requisitos de instalación

- Para compilaciones que no incluyen el tiempo de ejecución, instale .NET Runtime 10 y ASP.NET Core Runtime 10.
- [Registrar una aplicación Telegram](https://my.telegram.org/apps).
- Guarde los valores `App api_id` y `App api_hash` de la sección `App configuration`.

## Administrar servidores proxy en Desktop

Si necesita un proxy para conectarse, abra **Proxies** y siga estos pasos.

1. Seleccione **Crear**, ingrese el tipo, el servidor y el puerto, luego guarde. Ingrese un nombre de usuario, contraseña o secreto MTProto si es necesario.
2. Seleccione **Comprobar todos los proxies** para probar si se puede acceder a los servidores. La conectividad Telegram aún puede depender de la configuración del proxy.
3. Haga clic con el botón derecho en la entrada de proxy y seleccione **Aplicar proxy**. Luego conéctese a Telegram en la página **Conexión del cliente**.

Para importar servidores proxy, cierre Telegram Desktop, ingrese la ruta a su carpeta `tdata` y seleccione **Importar desde Telegram Desktop**. Elija el proxy que desea utilizar después de la importación.

<a name="telegram-connection"></a>

## Conexión a Telegram y el archivo de sesión

Para iniciar sesión por primera vez, abra **Conexión del cliente**. El **Asistente de inicio de sesión** le guía a través de los siguientes pasos.

1. Ingrese el ID de API y el hash de API que obtuvo de [my.telegram.org](https://my.telegram.org/apps).
2. Ingrese su número de teléfono con su código de país y seleccione un proxy si es necesario.
3. Ingrese el código Telegram solicitado y, si la verificación en dos pasos está habilitada, su contraseña.

Utilice el **Centro de conexión** para volver a conectarse. Seleccione **Asistente de inicio de sesión** para abrir el asistente nuevamente.

El **archivo de sesión** mantiene activa su sesión entre reinicios. Establezca su ubicación en **Configuración** → **Perfil**. Si el archivo no se puede leer, verifique el ID de API, el hash de API y el archivo seleccionado. **Restablecer sesión…** elimina el archivo de sesión después de la confirmación y conserva sus credenciales de conexión. Inicie sesión nuevamente después de restablecer la sesión.

Un **perfil** almacena un nombre, una ubicación de la base de datos y una ubicación del archivo de sesión. Cree perfiles para diferentes cuentas en **Configuración** → **Perfil**. Seleccione un perfil allí o en la pantalla de inicio. La aplicación se reinicia al cambiar la base de datos o los archivos de sesión. Eliminar un perfil mantiene sus archivos en el disco. Debe quedar al menos un perfil.

## Página de inicio de Desktop

El **Centro de inicio** muestra el perfil actual y el estado de la conexión. Desde aquí puede conectarse a Telegram y abrir chats, actividad de red, almacenamiento o configuraciones. La tarjeta de almacenamiento muestra el tamaño de la base de datos.

**Continuar trabajando** enumera los chats abiertos recientemente. La guía de primera ejecución, la información de la aplicación y los enlaces del proyecto se encuentran en la parte inferior de la página.

## Trabajar con un chat

1. Abra un chat desde la página **Chats**.
2. Seleccione una carpeta de descarga y configure cómo guardar mensajes y archivos.
3. Seleccione **Iniciar análisis de chat**. La aplicación guarda la configuración del chat automáticamente antes de que comience el análisis.

Los mensajes y medios descargados están disponibles en la pestaña **Contenido**. La información y las estadísticas de los participantes se encuentran en las pestañas adyacentes. Actualice **Contenido** después de la descarga para ver los resultados más recientes.

Utilice **Actividad de red** para realizar un seguimiento, pausar, reanudar o detener el análisis. Puede analizar varios chats al mismo tiempo. Al analizar un chat nuevamente, la aplicación reutiliza los archivos que ya están en el disco y descarga archivos vacíos nuevamente.

## Barra de herramientas y actualizaciones Desktop

Utilice la barra de herramientas para:

- Actualizar la página actual.
- Cambie el idioma o el tema. La aplicación guarda su selección inmediatamente.
- Muestre u oculte datos confidenciales usando el botón del ojo.
- Abra la sección de actualizaciones en Configuración.

En Configuración están disponibles **Buscar actualizaciones** y **Buscar una versión preliminar**. La aplicación pregunta antes de instalar una versión preliminar.

Las actualizaciones automáticas están disponibles en la versión instalada de Desktop. Después de descargar una actualización, la aplicación finaliza las operaciones actuales y se reinicia. Puede buscar actualizaciones mientras está desconectado de Telegram.

## Cerrar Desktop

Cuando cierra la aplicación, deja de analizar todos los chats, se desconecta de Telegram y libera el archivo de sesión. Su inicio de sesión Telegram se conserva para el próximo lanzamiento.

## Palabras clave

OpenTgResearcher, archivo Telegram, descargador Telegram, exportación de chat, investigación de chat, descargador de medios, SQLite, OSINT

---

## Animación

<details>
<summary>Ver la animación de inicio de Desktop</summary>

<p align="center"><img src="Assets/Animations/OpenTgResearcherDesktop_SplashScreen.gif" alt="Animación de inicio de OpenTgResearcher Desktop" width="900"></p>

</details>
