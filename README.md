# ConectaRD

**Sistema digital para facilitar el acceso y seguimiento de trámites gubernamentales.**

## Descripción

ConectaRD es un proyecto desarrollado para la asignatura Ingeniería de Software I de la Universidad Abierta para Adultos (UAPA). Busca facilitar la realización y el seguimiento de trámites gubernamentales mediante una plataforma digital, reduciendo la necesidad de desplazamientos y permitiendo que los ciudadanos consulten información, realicen solicitudes y conozcan el estado de sus trámites.

## Objetivo

Facilitar el acceso y seguimiento de trámites gubernamentales mediante una plataforma digital que permita consultar requisitos, realizar solicitudes, dar seguimiento a los trámites y obtener documentos cuando estén disponibles.

## Usuarios principales

- **Ciudadano / usuario final:** consulta requisitos, realiza solicitudes, efectúa pagos cuando corresponde, consulta el estado de sus solicitudes y descarga documentos disponibles.
- **Funcionario de la institución:** participa en la gestión y procesamiento de las solicitudes realizadas mediante el sistema.

## Funcionalidades principales

- Consultar requisitos de los trámites.
- Realizar solicitudes de manera digital.
- Realizar pagos cuando el trámite lo requiera.
- Consultar el estado de una solicitud.
- Recibir notificaciones sobre actualizaciones relevantes.
- Descargar documentos disponibles.

## Arquitectura seleccionada

La arquitectura inicial seleccionada para ConectaRD es una **arquitectura por capas**, basada en el principio de **separación de responsabilidades**.

La propuesta contempla estas partes:

- **Frontend:** interfaz con la que interactúan los ciudadanos y funcionarios. Presenta la información, recibe los datos y muestra las respuestas del sistema.
- **Backend:** procesa las solicitudes recibidas, aplica las reglas del negocio y coordina el acceso a la información.
- **Base de datos:** almacena la información necesaria para gestionar ciudadanos, trámites y solicitudes.
- **Servicio externo de pago:** se contempla para los trámites que requieran un pago.

### Organización y comunicación entre frontend y backend

En la organización propuesta, el frontend enviará las solicitudes al backend mediante una interfaz de comunicación definida (por ejemplo, una API). El backend validará y procesará la información y, cuando sea necesario, consultará o actualizará la base de datos. Luego devolverá una respuesta al frontend para mostrar el resultado al usuario.

El frontend no accederá directamente a la base de datos; el acceso a los datos corresponderá al backend. La integración con el servicio de pago deberá contemplar respuestas de éxito, rechazo o indisponibilidad del servicio.

**Nota:** esta sección describe la arquitectura propuesta para el proyecto; no significa que el frontend, el backend, la base de datos o la integración de pagos ya estén implementados.

## Modelado del sistema

Durante el desarrollo se elaboraron los siguientes modelos utilizando Visual Paradigm Online:

- Diagrama de casos de uso.
- Diagrama de clases.
- Diagrama de secuencia.
- Diagrama de actividades.
- Diagrama arquitectónico.

## Diseño de interfaz

El diseño visual de ConectaRD fue elaborado en **Figma**, donde se representan las principales pantallas y elementos de interacción de la propuesta.

## Gestión y seguimiento del proyecto

GitHub se utiliza para organizar y documentar el trabajo mediante:

- **GitHub Projects:** organización y seguimiento de tareas por estado.
- **GitHub Issues:** registro de historias de usuario, decisiones de arquitectura y tareas de seguimiento.

Las Issues #1 a #6, correspondientes a las cinco historias de usuario y a la definición de la arquitectura inicial, están cerradas. Las Issues #7 a #10 se registraron como tareas futuras para completar la documentación técnica, definir el modelo de datos, establecer criterios de validación y manejo de errores, y planificar las pruebas y la recuperación ante fallos.

## Herramientas utilizadas

- GitHub
- GitHub Projects
- GitHub Issues
- Visual Paradigm Online
- Figma

## Estado actual del proyecto

ConectaRD cuenta con requisitos e historias de usuario documentados, modelos UML, una arquitectura inicial por capas, un diseño de interfaz en Figma y seguimiento de tareas mediante GitHub Projects. La etapa actual se centra en consolidar la documentación y definir aspectos técnicos que servirán de base para futuras etapas de desarrollo.

El repositorio reúne evidencias del trabajo realizado durante la asignatura Ingeniería de Software I. Las funcionalidades descritas son parte de la propuesta del sistema y no deben interpretarse como funcionalidades ya implementadas.

## Autor

**Hannel Sánchez**

**Ingeniería de Software I — UAPA**
