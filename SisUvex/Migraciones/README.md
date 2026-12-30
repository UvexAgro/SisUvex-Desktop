# Migraciones de la base de datos (Flyway)

SisUvex Desktop y SisUvex-Api pueden actualizar la misma base. Las dos usan el mismo paquete de scripts, la misma
tabla de historial (`dbo.flyway_schema_history`) y el mismo bloqueo (`SisUvex_Migrations`): la primera que abre
aplica lo pendiente y la otra ya no encuentra nada que hacer.

## Qué pasa al abrir SisUvex

1. Se valida la conexión, como siempre.
2. Se revisa la base de **escritura** del servidor en uso (`dbWrite`). La base de usuarios no se toca.
3. Mientras tanto el botón de entrar dice "Verificando base…" o "Actualizando base…" y no se puede iniciar sesión.
4. Si algo falla, el botón queda en "Base no disponible". Se puede reintentar o cambiar de servidor, pero no entrar.

Cambiar de servidor reinicia la aplicación, así que cada servidor se revisa al empezar a usarlo.

| Estado de la base | Qué hace |
| --- | --- |
| Al día | Nada. No necesita permisos para modificar el esquema |
| Con migraciones pendientes | Aplica las `V__` en orden y luego las `R__` nuevas o cambiadas |
| Más nueva que el paquete | Nada. Permite entrar y lo anota en la bitácora |
| Con tablas pero sin historial | Si su huella es la del baseline, registra el baseline y sigue. Si no, se detiene sin modificarla |
| Vacía | Ejecuta el script `bootstrap` y registra el baseline |
| Con una migración fallida o un checksum distinto | Se detiene. Requiere al administrador |

Cada script se aplica en una transacción junto con su registro en el historial: si falla, se revierte completo.

## Bitácora

`%APPDATA%\SisUvex\logs\migraciones-aaaaMM.log`, con el prefijo `[Flyway]`. No guarda usuarios ni contraseñas de conexión.

## Permisos del usuario de escritura

- Siempre: `SELECT` sobre `dbo.flyway_schema_history`.
- Si la base no tiene historial: además `VIEW DEFINITION` en la base.
- Si hay migraciones pendientes: permisos para modificar el esquema (por ejemplo `db_owner`).

Si no se quiere dar ese último permiso a los equipos, se actualiza primero la base con la API y después se publica Desktop.

## Cambiar el paquete

`SisUvex/DatabaseMigrations/` es el contenido del zip de un release aprobado de SisUvex-Scripts-SQL. **No se edita.**

1. Comprobar el SHA-256 del zip con el publicado en el release.
2. Borrar todo `SisUvex/DatabaseMigrations/` y copiar el contenido del zip.
3. Comprobar que `compatibility.desktop` del `manifest.json` incluye la `<Version>` de `SisUvex.csproj`.
4. Ejecutar las pruebas (abajo) y publicar con ClickOnce como siempre. La carpeta se incluye sola.

`.gitattributes` evita que git cambie los finales de línea de esos archivos, porque alterarían los SHA-256.

La API y Desktop deben llevar el mismo paquete. Un cambio de una `R__` debe ir acompañado de una `V__` nueva: con la
misma versión final y distinta `R__`, cada aplicación reemplazaría la de la otra al abrir.

## Versión de Desktop

La que se compara con el paquete es `<Version>` en `SisUvex.csproj` (hoy `26.5.20`), igual que hace la API con la suya.
No es la versión de publicación de ClickOnce. Debe tener tres partes: `26.5.20.0` se considera mayor que `26.5.20`.

## Volver a la publicación anterior

1. Antes de publicar, respaldar la base y guardar una copia completa de la carpeta de publicación actual.
2. Si hay que regresar, restaurar esa carpeta y publicar la versión anterior con un número de ClickOnce mayor.
3. La base **no** retrocede. Una versión anterior con este ejecutor abre sin cambiar una base más nueva.
   Si un cambio de esquema es incompatible con la versión anterior, se corrige con una migración nueva o se restaura el respaldo.

## Relación con la API

`DatabaseMigrationRunner`, `FlywayChecksum`, `SchemaFingerprint` y `DbMigrationManifest` son adaptaciones de las clases
del mismo nombre en `Services/Database` de SisUvex-Api. Un cambio en esas reglas debe hacerse en los dos proyectos.
Diferencias, todas para evitar daños:

- Rechaza las bases del sistema y `UsuariosSisUvex` como destino.
- Comprueba `VIEW DEFINITION` antes de concluir que una base está vacía o no tiene historial.
- El bootstrap, la tabla de historial y el baseline van en una sola transacción.
- Espera hasta 120 s a que termine la otra aplicación y 60 s por una tabla en uso; después avisa.

Flyway CLI entiende el mismo historial, pero usa un bloqueo distinto: no debe ejecutarse mientras se abre la API o Desktop.

## Pruebas

```powershell
dotnet test SisUvex.Migraciones.Tests
```

Las pruebas de base de datos se omiten si no se define `SISUVEX_PRUEBAS_SQL` con la cadena de conexión de un SQL Server
**local** y desechable. Crean y borran sus propias bases, y rechazan servidores remotos.
