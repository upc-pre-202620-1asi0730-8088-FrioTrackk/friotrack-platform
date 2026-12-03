# Registro público y cuentas de coordinación

## Registro de una empresa

`POST /api/auth/companies` crea una organización independiente y su primer coordinador. Recibe nombre, correo, empresa, contraseña de 12 a 128 caracteres, consentimiento y `planId` (`basic` o `pro`). La organización, la cuenta y su sesión se guardan en una transacción. La solicitud no puede seleccionar una empresa existente ni asignar permisos dentro de ella. El correo normalizado es único.

El recorrido iniciado en la landing conserva el plan, el periodo y el idioma durante el registro o inicio de sesión. Después continúa en `/billing`. Las cuentas de cliente de carga mantienen el endpoint separado que se describe a continuación.

El endpoint `POST /api/auth/register` es el alta pública de clientes de carga. La solicitud puede omitir `role` o enviarlo como `cargo-client`; en ambos casos la cuenta se crea con el rol `cargo-client` dentro de la organización configurada por `FRIOTRACK_PUBLIC_ORGANIZATION_ID`.

El formulario público no crea organizaciones, no permite elegir una organización arbitraria y no puede solicitar el rol `coordinator`. Un valor distinto devuelve `403 forbidden`. Esta separación evita que una solicitud anónima eleve sus permisos.

Las cuentas de coordinación se provisionan mediante `POST /api/accounts` y `PUT /api/accounts/{id}/access`, operaciones protegidas que solo puede ejecutar un coordinador de la misma organización. El cambio de rol conserva la validación de envíos asignados y revoca las sesiones cuando corresponde.

El alta devuelve `201` y un encabezado `Location` que permite consultar la cuenta mediante `GET /api/accounts/{id}`. Esa consulta requiere un coordinador de la misma organización y devuelve `404` para cuentas ajenas o inexistentes.

## Comprobación rápida en Scalar

1. Abrir `/scalar/v1` y ejecutar `POST /api/auth/register` con `consent: true`, una contraseña de 12 a 128 caracteres y un correo nuevo.
2. Confirmar que la respuesta contiene una sesión y que `profile.role` es `cargo-client`.
3. Repetir la solicitud con `role: "coordinator"`; la respuesta esperada es `403` con código `forbidden`.
4. Para una cuenta coordinadora, iniciar sesión con una cuenta provisionada y usar la sección de administración de cuentas.

Las pruebas unitarias de `PublicRegistrationPolicy` cubren los roles omitido, `cargo-client`, `coordinator` y valores desconocidos. La base de datos mantiene además un índice único sobre el correo normalizado.
