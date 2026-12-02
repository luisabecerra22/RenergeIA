# 19. Helvis — asistente de WhatsApp

> **Para qué sirve:** reportar desde WhatsApp el avance del día, las fotos y las novedades o bloqueos de obra; revisar y aprobar el informe diario; consultar el avance, las alertas documentales y las actividades asignadas; y administrar quién puede hacerlo.
> **Quién lo usa:** el equipo de obra (reporta), los aprobadores del informe diario, quienes consultan, y las personas administradoras de Helvis (panel en RenergeIA).
> **Dónde está:** menú lateral → **Helvis** (`/helvis`). El detalle completo está en el **Instructivo de Helvis** (`docs/instructivo-helvis/Instructivo-Helvis-WhatsApp.md`) y la especificación en `docs/helvis/ESPECIFICACION_HELVIS.md`.

---

## Conceptos clave

| Término | Qué significa |
|---|---|
| **Helvis** | Asistente de RenergeIA en WhatsApp, en el número **+57 312 8751116**. |
| **Contacto** | Persona registrada con su celular. **El celular es su identidad**: sin registro, Helvis no entrega información. |
| **Permisos** | Consultar información, Reportar avances, Corregir avances, Aprobar informes y Administrador de Helvis. Son independientes. |
| **Avisos** | Informe diario aprobado y Bloqueos que detienen o limitan el avance: quién los recibe por WhatsApp. |
| **Proyecto activo** | Proyecto sobre el que se está conversando; Helvis lo recuerda 12 horas. |
| **Asignación** | Actividad hoja del cronograma vigente asignada a un responsable (y opcionalmente a un frente). |
| **Reporte en borrador** | Reporte que Helvis armó pero la persona aún no confirmó: no toca el avance oficial. |
| **Cadena de mando** | Orden de personas que Helvis seguirá para escalar y aprobar cuando escriba por su cuenta (Etapa 4, especificada). |

---

## Cómo funciona

- La persona escribe a Helvis; RenergeIA la reconoce por su celular, le pregunta el proyecto (si tiene varios) y le muestra el menú según sus permisos: **✍️ Reportar avance**, **🚧 Novedad o bloqueo**, **✅ Revisar informe**, **📊 Ver avance**, **📋 Alertas** y **📝 Informe diario**.
- **Reportar avance:** entiende frases como «hoy hincamos 80 pilotes en VL 1», «llevamos 400», «35 %» o «8 personas, 9 horas»; arma un **resumen** con el avance antes → después y solo guarda al **confirmar**. Lo confirmado queda en el **Informe diario** ([3](03-informe-diario.md)) y actualiza el avance del cronograma ([2](02-cronograma-actividades.md)).
- La cantidad del día se convierte en % con la **cantidad total** de la actividad (**Cronograma → Cantidades**). Sin total, la cantidad se guarda y el % queda pendiente.
- **Fotos:** se guardan en la base de datos y salen en el Informe diario y su PDF.
- **Novedad o bloqueo:** queda como **restricción** del proyecto; si detiene o limita el avance, avisa a quienes tienen el aviso de bloqueos.
- **Terminé por hoy** pasa el informe a revisión y avisa a los aprobadores, que lo **aprueban o devuelven** desde WhatsApp; vale la primera decisión.
- **Ver avance** usa el mismo cálculo de la Curva S del Dashboard ([14](14-dashboard-proyecto.md)); **Alertas** usa los semáforos de Documentos ([4](04-documentos.md)).
- Notas de voz, videos y documentos no se guardan (Helvis avisa). Números no registrados reciben una respuesta cordial sin información y Helvis avisa a los administradores.
- Hoy Helvis **responde y avisa**; los mensajes por horario (confirmación de jornada, pedido del reporte, recordatorios) están **especificados** para la Etapa 4 y requieren plantillas aprobadas por Meta.

---

## Paso a paso

### Registrar a una persona
1. **Helvis → Contactos → Nuevo contacto**.
2. Nombre, Celular (un celular colombiano de 10 dígitos recibe el 57 automáticamente), Cargo y Correo.
3. Marca **Proyectos que puede ver** (en Villanueva, el proyecto de su planta), **Qué puede hacer** y los **avisos**.
4. **Guardar**.

### Asignar actividades
1. **Helvis → Asignaciones**, elige **Responsable** y **Proyecto**.
2. Marca las actividades (o **✓ Asignar todas**) y escribe el **Frente** si aplica.
3. **Guardar**.

### Reportar el avance por WhatsApp
1. Escribe el avance («hoy hincamos 20 pilotes en VL 1») o toca **✍️ Reportar avance**.
2. Si Helvis pregunta, elige la actividad y completa el valor, el personal y las fotos.
3. Revisa el resumen y **confirma**.
4. Toca **➕ Otra actividad** o **📤 Terminé por hoy**.

### Revisar el informe (aprobadores)
1. Al recibir el aviso, o desde **✅ Revisar informe**, lee el informe del día.
2. Toca **Aprobar** o **Devolver** (con lo que hay que corregir).

### Revisar lo que llegó por WhatsApp
1. **Helvis → Conversaciones**: el hilo de cada número (hora Colombia) con el estado de cada respuesta.
2. **Helvis → Reportes**: los reportes de avance y las novedades, con su estado (borrador, confirmado, cancelado) y sus fotos.

---

## Qué hacer en caso de…

| Situación | Causa probable | Qué hacer |
|---|---|---|
| *«Este número aún no está registrado conmigo»* | Celular sin registrar, mal escrito o inactivo. | Revisar el contacto en **Contactos**. |
| No aparece **Reportar avance** | Falta el permiso **Reportar avances**. | Activarlo en **Contactos → Editar**. |
| El % queda pendiente al reportar en cantidad | La actividad no tiene cantidad total. | Cargarla en **Cronograma → Cantidades**. |
| Helvis rechaza el dato por superar el total | El acumulado supera la cantidad total. | Revisar el dato o corregir el total en **Cantidades**. |
| El aprobador no recibió el aviso | No le había escrito a Helvis en 24 horas (regla de Meta). | Que entre a **✅ Revisar informe**; se resolverá con las plantillas de la Etapa 4. |
| Respuestas con estado **fallo** en Conversaciones | Token de Meta vencido o rechazo de Meta. | Ver el Instructivo de Helvis, sección 7.2. |
| Aviso de asignaciones en una versión anterior | Hubo reprogramación del cronograma. | **Desactivarlas** y asignar de nuevo en la versión vigente. |

---

## Relación con otros módulos

- **Cronograma de Actividades** ([2](02-cronograma-actividades.md)): de aquí salen las actividades que se asignan, y en **Cantidades** su cantidad total.
- **Informe Diario** ([3](03-informe-diario.md)): recibe lo que se confirma por WhatsApp, con fotos; se revisa y aprueba también desde WhatsApp.
- **Restricciones**: las novedades y bloqueos reportados por WhatsApp quedan como restricciones del proyecto.
- **Dashboard** ([14](14-dashboard-proyecto.md)) y **Centro de control** ([18](18-centro-de-control.md)): mismo cálculo de avance.
- **Documentos** ([4](04-documentos.md)): fuente de las alertas.
- **Proyectos** ([1](01-proyectos.md)): en un proyecto general (Villanueva), cada persona se asigna al proyecto de su planta.

---

## Buenas prácticas

- Carga las **cantidades totales** y las **asignaciones** antes de pedir reportes por WhatsApp.
- Desactiva contactos en lugar de eliminarlos para conservar su historial.
- Revisa **Conversaciones** y **Reportes** cada semana.
- Nunca compartas tokens ni códigos de Meta por chat o correo.
