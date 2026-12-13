# ConectaRD

**Una propuesta para hacer trámites del Gobierno de forma más fácil y sin tantos viajes.**

## ¿De qué trata?

ConectaRD es un proyecto que estoy trabajando para la asignatura Ingeniería de Software I de la UAPA. La idea es que las personas puedan consultar información sobre trámites gubernamentales y hacer seguimiento a sus solicitudes desde una plataforma digital, sin tener que trasladarse tantas veces a una institución.

## Objetivo

Ayudar a las personas a conocer los requisitos de un trámite, enviar solicitudes, revisar cómo van y descargar sus documentos cuando estén disponibles.

## ¿Quiénes usarían el sistema?

- **Ciudadanos:** consultar requisitos, hacer solicitudes, revisar el estado de sus trámites y descargar documentos.
- **Funcionarios:** revisar y dar seguimiento a las solicitudes recibidas.

## Funciones principales

- Consultar qué se necesita para realizar un trámite.
- Enviar solicitudes por internet.
- Realizar pagos cuando sean necesarios.
- Consultar el estado de una solicitud.
- Recibir avisos cuando haya cambios importantes.
- Descargar documentos cuando estén disponibles.

## ¿Cómo estaría organizado?

Para ConectaRD se eligió una **arquitectura por capas**. En palabras sencillas, esto significa separar el sistema por partes para que cada una tenga su propia responsabilidad.

- **Frontend:** es la parte que ve y utiliza la persona. Aquí se mostraría la información y se llenarían los formularios.
- **Backend:** recibe las solicitudes, revisa los datos y se encarga de procesar lo que pide el usuario.
- **Base de datos:** guarda la información de los ciudadanos, trámites y solicitudes.
- **Servicio de pago:** se usaría cuando un trámite necesite un pago.

### ¿Cómo se comunicarían?

El frontend enviaría la información al backend. Este la revisaría y, cuando haga falta, consultaría la base de datos. Después, enviaría una respuesta para que el usuario vea el resultado.

La idea es que el frontend no trabaje directamente con la base de datos. Cada parte tendría su función y así sería más fácil organizar el sistema.

**Importante:** esta es la forma en que se propone organizar ConectaRD. No significa que todas estas partes estén programadas o funcionando todavía.

## Diagramas del sistema

Para representar y entender mejor la propuesta se trabajaron estos diagramas en Visual Paradigm Online:

- Diagrama de casos de uso.
- Diagrama de clases.
- Diagrama de secuencia.
- Diagrama de actividades.
- Diagrama de arquitectura.

## Diseño de las pantallas

El diseño de la interfaz se trabajó en **Figma**, donde se prepararon las pantallas y la forma en que las personas interactuarían con la plataforma.

## Organización del trabajo

Estoy utilizando GitHub para llevar el control del proyecto:

- **GitHub Projects:** organizar las tareas y ver en qué estado se encuentran.
- **GitHub Issues:** guardar las historias de usuario, decisiones y tareas que hay que revisar o completar.

Las Issues #1 a #6 están cerradas. Incluyen las cinco historias de usuario y la decisión de utilizar una arquitectura por capas.

Las Issues #7 a #10 quedaron abiertas como tareas pendientes:
- Definir mejor la organización del frontend y backend.
- Diseñar el modelo de datos.
- Establecer las validaciones y el manejo de errores.
- Definir las pruebas y qué hacer si ocurre una falla.

## Herramientas utilizadas

- GitHub y GitHub Projects.
- GitHub Issues.
- Visual Paradigm Online.
- Figma.

## Estado actual

Hasta ahora, ConectaRD tiene sus requisitos e historias de usuario, los diagramas principales, una propuesta de arquitectura por capas y el diseño de las pantallas en Figma. También se está organizando el trabajo en GitHub.

El próximo paso es completar la documentación técnica y definir mejor cómo se organizarían los datos, las validaciones y las pruebas antes de avanzar con el desarrollo.

Este proyecto forma parte de las actividades de Ingeniería de Software I en la UAPA. Las funciones descritas son parte de la propuesta y no se presentan como funciones ya programadas.

## Control de versiones

Para organizar los cambios del proyecto se utiliza una rama principal llamada `main` y ramas de trabajo independientes. Las modificaciones se registran mediante commits antes de revisar su incorporación a la rama principal.

## Autor

**Hannel Sánchez**  
Ingeniería de Software I — UAPA
