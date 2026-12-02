# Helvis — Especificación funcional consolidada

**Versión del documento:** 1.1  
**Fecha:** 19 de octubre de 2026 · **actualizada el 2 de diciembre de 2026** (sección 21: Etapa 4 y cadena de mando por proyecto)  
**Organización:** Renergeia S.A.S.  
**Estado:** las Etapas 1, 2, 3 y 5 están implementadas y en producción con el número real (ver `GUIA_DE_DESARROLLO.md` §33 y §38). La Etapa 4 (sección 21) quedó **especificada y aprobada por la usuaria el 2 de diciembre de 2026**; no está construida.  
**Origen:** decisiones expresadas por Luisa Becerra en esta conversación, documentación compartida y revisión de lectura del código y la plataforma.

Este documento describe el comportamiento que se quiere construir. No significa que estas funciones estén implementadas, habilitadas ni enviando mensajes. Su creación no autoriza modificar o desplegar RenergeIA, cambiar Meta ni contactar a los participantes. La instrucción vigente sobre el proyecto es revisar sin intervenir.

Las reglas identificadas como **confirmadas** provienen de las decisiones de la usuaria. Las **propuestas técnicas** explican cómo hacerlas consistentes y comprobables. Los **puntos por validar** no deben convertirse en decisiones silenciosas durante el desarrollo.

## 1. Propósito y resultado esperado

Helvis será el asistente de RenergeIA por WhatsApp. Permitirá a los responsables de obra reportar desde su teléfono personal, sin abrir un computador o preparar archivos Excel. Recogerá avances, recursos, fotografías y novedades; actualizará el avance oficial después de la confirmación del reportante; consolidará el informe diario; gestionará su revisión, aprobación y distribución; y dará seguimiento a atrasos y bloqueos.

La app será la fuente de información operativa. WhatsApp y RenergeIA deberán mostrar los mismos estados, con trazabilidad de quién reportó, corrigió, confirmó y aprobó.

Flujo principal:

1. Identificar persona, proyecto y actividades asignadas.
2. Confirmar jornada y horario por responsable/frente.
3. Consultar atrasos y planes de acción.
4. Recibir reportes en cualquier momento y solicitarlos al cierre de la jornada.
5. Aclarar inconsistencias y mostrar un resumen para confirmar.
6. Guardar los datos confirmados y actualizar el avance oficial.
7. Consolidar un informe diario por proyecto cuando estén completos los aportes requeridos.
8. Obtener revisión y aprobación por WhatsApp o por la app.
9. Guardar la revisión aprobada y enviar el PDF y el enlace a gerencia.
10. Retomar pendientes, correcciones, planes y bloqueos hasta su solución.

## 2. Alcance del piloto

### 2.1 Proyectos reales

| Código | Proyecto | Situación observada el 19/10/2026 |
|---|---|---|
| COS5SO | La Soberana | Visible en la app; WBS e informe consultados |
| COS6ML | Malambo | En la papelera; Luisa confirmó que se habilitará próximamente y debe mantenerse en el piloto |
| COS6VL | Villanueva | Visible en la app |

No restaurar ni crear Malambo como consecuencia de este documento. Su habilitación se realizará aparte. Debe verificarse la identidad del proyecto antes de vincular el agente, evitando duplicar su historial.

Los reportes confirmados del piloto afectarán proyectos reales. Los mensajes se identificarán como **«Helvis — RenergeIA · prueba»**.

### 2.2 Participantes

| Persona | Función acordada en el piloto |
|---|---|
| Eduard Rodríguez | Coordinador mecánico; actúa como jefe de obra por asignación y responsable de reportes durante el piloto |
| Yesid Cortés | Project Manager; aprobador principal; gestión y seguimiento de bloqueos |
| Luisa Becerra | Coordinadora de Calidad, administradora, seguimiento de pruebas, correcciones y aprobación de respaldo; recibe informes aprobados |
| Michelle Barney | Gerente de operaciones; recibe informes aprobados, atiende consultas de pagos y designa aprobador cuando corresponde |
| Juan Francisco | Planner; consulta avances y planes de acción; puede corregir información |
| Stephania Quintana | Participante de pruebas; alcance de costos reservado para una etapa posterior |
| Javier Torres | Gerente de compras; interlocutor adicional necesario para suministros, herramientas y gestión de maquinaria |

El equipo se mantiene para los tres proyectos. Los seis participantes iniciales podrán consultar los tres. Javier se incorporó después al flujo de compras: su teléfono y alcance de consulta deben configurarse antes de activar ese seguimiento. No se han recopilado los teléfonos personales en esta conversación.

### 2.3 Incluido y posterior

**Incluido:** WBS, reportes de avance, recursos, fotografías, novedades, planes de acción, observaciones de cierre, informe diario, revisiones, aprobaciones, PDF, enlace a la app, consultas, avisos y seguimiento de bloqueos con compras y pagos.

**Posterior:** notas de voz; captura completa de presupuestos, costos, activos, compras y gastos; envío de informes por correo. La consulta de pagos como causa de un bloqueo sí pertenece al flujo inicial: no implica ejecutar, aprobar ni programar pagos.

La operación acordada es por chats privados. No dependerá de leer los grupos existentes de cada proyecto. La lectura de grupos no está validada ni forma parte de un requisito del piloto.

## 3. Identidad, acceso y administración

- Cada persona escribirá desde su WhatsApp personal al número del agente.
- La configuración relacionará teléfono, identidad, permisos, proyectos y actividades.
- Yesid, Michelle y Luisa administrarán la configuración desde el panel administrativo de RenergeIA.
- Eduard, Yesid, Juan Francisco y Luisa podrán corregir avances; se conservará su autoría.
- Un permiso de consulta no concede automáticamente permiso para reportar, corregir o aprobar.
- Los teléfonos y asignaciones se configuran en la app; no se otorgan permisos porque alguien escriba un nombre o afirme tener un cargo.

**Números no registrados:** Helvis preguntará qué necesitan y enviará a Luisa el teléfono y el motivo cuando corresponda. No compartirá los datos de Luisa con esa persona. El acceso a información de proyectos dependerá de su registro y permisos.

**Número candidato del agente:** +1 555-305-7165. El panel compartido lo mostró como «Conectado»; la documentación local posterior lo describe como número de prueba. No hay respuesta automática confirmada. Debe comprobarse en Meta su condición y habilitación real antes de comprometer el alcance del piloto.

## 4. Forma de conversar

Helvis iniciará con un trato cordial, profesional y respetuoso. Evitará repetir «tú» o «usted» y adaptará gradualmente el tono si la persona habla con confianza, sin exceso de familiaridad.

Ejemplos: «Buen día, Eduard. ¿Me confirma el horario de hoy?»; «¿Qué avance tienes?»; «Ayer quedó pendiente el minicargador. ¿Ya está operativo?».

Reglas confirmadas:

- Aceptar mensajes de texto y fotografías. Las notas de voz quedan para después.
- Interpretar un reporte completo si llega en un solo mensaje, o recogerlo por partes según la conversación.
- Preguntar una cosa a la vez cuando falten datos; aprovechar lo ya escrito y no repetir preguntas resueltas.
- Permitir iniciar reportes y consultas en cualquier momento, además de los contactos programados.
- Identificar proyecto, frente, actividad y fecha; una persona puede trabajar en varios proyectos.
- Preguntar ante nombres ambiguos, incongruencias o datos que admiten varias interpretaciones.
- Mostrar un resumen y pedir confirmación antes de guardar avances oficiales.
- Al cierre, mostrar lo consolidado y preguntar si falta algo antes de cerrar el aporte del responsable.

**Propuesta técnica:** conservar los datos conversados como borrador hasta su confirmación. Los avisos que dependan de un reporte confirmado se activarán después de guardar ese reporte, evitando comunicar como hecho una interpretación todavía pendiente.

## 5. Jornadas y horarios

Todos los horarios del piloto son de **Colombia**.

### 5.1 Confirmación diaria

De lunes a domingo, cada responsable confirmará la jornada de su frente. No se asumirá un horario común para todo el proyecto.

| Momento | Acción |
|---|---|
| 12:00 m. | Preguntar si hubo o habrá jornada y confirmar su horario |
| 12:30 p. m. | Recordar si no respondió |
| 1:00 p. m. | Avisar al jefe de obra si sigue sin respuesta |
| Hora de fin confirmada | Solicitar reporte de avance y recursos |
| Fin + 10 minutos | Primer recordatorio por reporte faltante |
| Fin + 20 minutos | Segundo recordatorio |
| Fin + 30 minutos | Avisar al jefe de obra si no respondió |

Ejemplos de jornada: 7:00 a. m.–4:00 p. m.; 7:00 a. m.–7:00 p. m.; 7:00 a. m.–12:00 m. Se admitirán otros horarios.

Si termina a las 12:00 m., se recogerá el reporte en esa misma conversación. La hora fija inicial de las 6:00 p. m. queda sustituida por el cierre real de cada jornada.

Si confirma que no hubo jornada, pedir y conservar el motivo: descanso, clima, suministros u otro. Si ningún frente trabajó, **no generar informe diario**. Si alguno trabajó, consolidar el informe incluyendo los motivos relevantes de los frentes sin jornada.

El silencio significa «sin confirmar», no «no se trabajó».

### 5.2 Atrasos

A la 1:00 p. m., consultar las actividades con atraso superior a **5 puntos porcentuales**, usando el atraso calculado por RenergeIA en la versión vigente del WBS. No crear un cálculo paralelo diferente.

Ejemplo: programado 30 %, real 24 % activa la consulta; real 25 % no.

Después del reporte de cierre, actualizar el estado con los datos guardados. Si sigue atrasada, recordar lo acordado a la 1:00 p. m. y pedir confirmar si el plan se mantiene o cambia.

## 6. Asignación y reconocimiento de actividades

- Las actividades se asignarán y revisarán desde RenergeIA.
- Helvis consultará las asignadas y preguntará si hay otras por reportar.
- Podrá reconocer nombres habituales como «hincado». Si hay varias coincidencias, preguntará por el frente o la actividad concreta.
- Dos personas pueden reportar la misma actividad; no se sumarán reportes automáticamente si pueden describir el mismo trabajo.
- Cuando cambia el responsable, transferir planes y novedades pendientes, conservar el historial y avisar al nuevo responsable qué recibe.
- Cuando cambia la versión del cronograma, revisar y marcar/reasignar actividades desde RenergeIA. No trasladar automáticamente pendientes a una actividad por mera semejanza de nombre.
- Una actividad fuera del WBS se registrará como observación del informe y se notificará a Yesid y Luisa para decidir su incorporación.

**Propuesta técnica:** registrar avance en actividades hoja y conservar los cálculos automáticos de sus agrupaciones. No registrar el mismo trabajo simultáneamente en padre e hija.

## 7. Avances, cantidades y validaciones

### 7.1 Formas de reporte

Se aceptarán cantidades y porcentajes. Las cantidades pueden ser diarias o acumuladas; Helvis debe distinguirlo y preguntar cuando no esté claro.

Ejemplos:

- «Hoy hincamos 80 pilotes»: cantidad del día.
- «Llevamos 400 pilotes»: acumulado.
- «Vamos en 20 %»: porcentaje acumulado.
- «80 pilotes»: preguntar si son del día o acumulados.

Los totales y unidades del WBS aún deben configurarse. Mientras tanto, aceptar cantidades y porcentajes. Sin cantidad total válida, conservar la cantidad reportada y marcar pendiente su conversión a porcentaje; no inventar un total ni convertir lo desconocido en 0 %.

### 7.2 Coherencia y correcciones

- Si cantidad y porcentaje no coinciden, mostrar la diferencia, pedir rectificación y justificación antes de guardar.
- Si el nuevo porcentaje es menor al registrado, mostrar ambos valores, confirmar que es una corrección y exigir el motivo.
- Si dos reportes pueden duplicarse, preguntar si es trabajo adicional, actualización acumulada o corrección.
- Consolidar actualizaciones del día en un único reporte por actividad, conservando cada envío en el historial.
- El avance máximo es **100 %**.

Ejemplo: «Antes teníamos 25 % y ahora indica 20 %. ¿Es una corrección? ¿Cuál es el motivo?».

La confirmación del reportante actualiza el avance oficial antes de la aprobación gerencial del informe. Aprobar el informe no debe volver a sumar cantidades ni recursos.

### 7.3 Reporte del día anterior

- Puede completarse o corregirse hasta las **10:00 a. m. del día siguiente**.
- Exigir justificación del reporte tardío si cambia el avance en más de 5 puntos porcentuales, agrega una actividad o incorpora una novedad que afectó la jornada.
- Toda reducción de avance exige justificación, cualquiera que sea su tamaño.
- Después de las 10:00 a. m., requiere autorización de Yesid o Luisa.
- Conservar la fecha real del trabajo y aplicar el control de revisión y aprobación cuando el informe ya estaba aprobado.

**Propuesta técnica:** reconstruir los acumulados posteriores afectados por una corrección histórica de forma controlada y trazable, evitando alterar informes aprobados sin una nueva revisión.

## 8. Personal, equipos y fotografías

### 8.1 Recursos por actividad

Recoger cantidad de personas por cargo y horas trabajadas, sin exigir nombres. Ejemplo: cinco ayudantes, un supervisor y un técnico, durante cinco horas. Recoger máquina, horas de uso y si su operador ya está incluido en el personal.

Si se reportan varias actividades y una lista general de recursos:

1. Preguntar si corresponden a todas o a una actividad específica.
2. Pedir el desglose por actividad.
3. Si un recurso se compartió, preguntar cómo se distribuyeron sus horas.
4. Puede proponer una división equitativa, pero necesita confirmación.

Ejemplos: supervisor repartido entre dos actividades; minicargador en reparto de estructuras, hincas, módulos o traslado de materiales; hincadora normalmente dedicada al hincado.

No duplicar horas ni contar dos veces al operador. Distinguir horas por persona de horas-persona: ocho ayudantes durante ocho horas equivalen a 64 horas-persona, no a una jornada individual de 64 horas.

### 8.2 Fotografías

- Preguntar si tiene fotos e invitar a adjuntarlas; no son obligatorias.
- Preguntar a qué actividad corresponde cada foto o grupo si hay varias actividades.
- Vincularlas a la actividad WBS y al informe diario.
- Incluirlas en el PDF.

## 9. Actividades al 100 % y detalles de cierre

Una actividad al 100 % se considera completada en avance. El trabajo posterior puede corresponder a pendientes menores, hallazgos, orden, aseo, pintura, correcciones o punch list.

Registrar en observaciones del WBS y del informe:

- Qué detalle se realiza para dar cierre a la actividad.
- Quién lo solicitó: calidad, interventoría, cliente, gerencia, jefe de obra, HSE u otro.
- Si no hubo solicitante, la necesidad o buena práctica que lo origina.
- Justificación de seguir utilizando tiempo, personal o maquinaria.
- Si quedó terminado o continúa pendiente.

Separar los recursos posteriores al 100 % de los utilizados para el avance original. No aumentar el porcentaje. Retomar al día siguiente los detalles que sigan pendientes, aunque queden presentados como observaciones.

## 10. Atrasos, causas y planes de acción

Recoger causa del atraso, acción concreta, responsable, fecha de cumplimiento y recuperación esperada cuando aplique. Ejemplos: aumentar personal, ampliar jornada, incorporar una máquina o trabajar un fin de semana.

Si la causa es clima, falta de acceso autorizado, aprobación pendiente u otra condición externa, registrarla. Helvis evaluará si la explicación guarda relación con el atraso y pedirá información si falta contexto. Esa evaluación no equivale a una aceptación contractual ni sustituye al revisor humano.

Preguntar por medidas adicionales: «¿Tienes algo adicional como plan de acción?». Si la persona confirma que no hay más medidas, aceptarlo y dejar constancia; no mantenerla en un ciclo de preguntas.

Al cierre, si continúa atrasada, recordar el plan previo y preguntar si se mantiene o cambió. Guardar la causa y el plan en las observaciones del informe y del WBS, con historial para retomar lo acordado el día anterior.

## 11. Novedades y bloqueos

### 11.1 Maquinaria varada

Recoger máquina, propiedad o subcontratación, horas de parada, causa conocida, atención técnica recibida o pendiente, gestión realizada, personas/áreas a las que se informó y actividades afectadas.

Si es subcontratada, preguntar por la gestión con compras o el proveedor. Si es propia, preguntar por la gestión con Yesid. En el piloto los avisos se dirigirán a Yesid y Javier; no se acordó contactar directamente a proveedores.

### 11.2 Clima

Recoger duración de lluvia, intensidad, horas afectadas y si se continuó, se hicieron trabajos alternativos o se reprogramó. Registrar lo reportado; no sustituirlo por una inferencia de una API meteorológica.

### 11.3 Suministros y herramientas

Recoger lo faltante, cantidades cuando existan, actividad afectada y si impide iniciar, continuar o recuperar el atraso.

Cuando el reporte confirmado indique detención, avance impedido o un plan que depende de ese recurso, **avisar automáticamente a Yesid y Javier** con proyecto, actividad, causa e impacto.

El seguimiento debe distinguir un mismo bloqueo compartido por varias actividades de varios bloqueos independientes, evitando avisos duplicados del mismo hecho.

### 11.4 Escalamiento a pagos

1. Consultar a Javier estado de gestión y fecha estimada de solución.
2. Comunicar la actualización al responsable de obra.
3. Si Javier indica pago o anticipo pendiente, informarle que se consultará a Michelle.
4. Informar a Michelle el bloqueo, el impacto, la gestión previa con Yesid/Javier y lo indicado por compras.
5. Preguntar si el pago está programado y para qué fecha.
6. Comunicar su respuesta a Yesid y Javier, atribuyéndola a Michelle y conservando la trazabilidad.

No presentar «pago programado» como «pago ejecutado», ni «pago ejecutado» como «material recibido».

### 11.5 Frecuencia administrativa

| Regla | Comportamiento confirmado |
|---|---|
| Calendario | Lunes a viernes, excluyendo festivos de Colombia |
| Ventana | 8:00 a. m.–6:00 p. m. |
| Consulta inicial | Inmediata cuando surge la dependencia, si está dentro de horario |
| Recordatorios | Cada 30 minutos, máximo tres mensajes diarios por consulta pendiente, contando el inicial |
| Sin respuesta | Después del tercero, informar a Yesid que se contactó sin obtener respuesta y pedir apoyo |
| Siguiente jornada | Si sigue pendiente, retomar a las 8:00 a. m. del siguiente día hábil |
| Respuesta recibida | Detener recordatorios de esa pregunta y comunicar/registrar lo respondido |

Ejemplo: dependencia de pago reportada a la 1:00 p. m. → Michelle a la 1:00, 1:30 y 2:00; si no responde al tercer intento, aviso a Yesid. Fuera de horario, diferir al siguiente día hábil. No forzar tres mensajes si ya terminó la ventana de envío.

Esta ventana no restringe el envío de informes aprobados a Michelle y Luisa, que puede hacerse cualquier día.

### 11.6 Llegada y solución efectiva

Compras y Yesid pueden informar progreso, disponibilidad o una solución prevista. **La confirmación final debe provenir de obra:** un despacho puede no haber llegado y un pago puede no haberse traducido en despacho.

- Consultar a compras y Yesid la fecha prevista y notificarla a obra.
- El día previsto, preguntar a obra a las **7:00 a. m.**.
- Si no llegó o sigue sin operar, volver a consultar a las **12:00 m.** y **5:00 p. m.**.
- Si no responde, esperar al siguiente horario de esa secuencia, sin mensajes intermedios.
- Si a las 5:00 p. m. sigue pendiente, avisar a Javier y Yesid y pedir una nueva fecha, respetando la ventana administrativa para compras.
- Detener la secuencia al confirmar obra la recepción o funcionamiento efectivo.

Si la entrega es parcial, recoger cantidad recibida, faltante, posibilidad de iniciar/continuar y hasta cuándo alcanza. Mantener el seguimiento del faltante y las alertas a compras y Yesid aunque permita avanzar.

Las novedades abiertas se retomarán en la siguiente jornada para conocer causa actual, gestión y estado de solución.

## 12. Informe diario, revisión y distribución

### 12.1 Consolidación

- Un informe diario por proyecto con todos los aportes requeridos.
- Cada proyecto conserva su propio consecutivo.
- Si falta información de un responsable, el PM o jefe de obra deberá completarla antes de aprobar.
- Usar el formato de RenergeIA, incluyendo fotografías.
- Guardar el informe en la app y permitir revisión/aprobación desde ambos canales.

**Propuesta técnica:** configurar los aportes esperados según los responsables y frentes con jornada confirmada. El avance de WBS y el estado de aprobación del informe son hechos distintos.

### 12.2 Aprobadores y derivaciones

> **Actualización 2026-12-02:** los aprobadores y el orden de derivación ya no son fijos: salen de la **cadena de mando de cada proyecto** (sección 21.2). La secuencia de abajo es el caso original; los tiempos se conservan como valores por defecto.

Yesid es el aprobador principal. Puede declarar por WhatsApp que no está disponible. Luisa puede solicitar al agente asumir la revisión.

| Secuencia diurna | Acción |
|---|---|
| Informe completo | Aviso inmediato a Yesid con PDF y enlace; opciones aprobar o solicitar correcciones |
| Minuto 5 | Recordatorio a Yesid |
| Minuto 10 sin respuesta | Recordatorio y derivación a Luisa |
| Luisa: minutos 5 y 10 | Misma secuencia |
| Luisa sin respuesta al minuto 10 o no disponible | Consultar a Michelle quién debe aprobar |

Eduard puede ser designado como aprobador de respaldo. La regla posterior acordada es Yesid → Luisa → Michelle designa; no hay una derivación automática directa a Eduard.

Si queda listo a las **6:00 p. m. o después**, enviar el aviso inmediato y pausar los recordatorios/derivaciones nocturnos. Retomar a las **7:00 a. m.**: recordatorios a las 7:05 y 7:10 y derivación si sigue pendiente. La pausa también aplica a Luisa. El seguimiento de aprobación funciona todos los días, incluidos festivos.

**Propuesta técnica:** si responde alguien después de una derivación, permitir una sola decisión válida sobre la revisión actual, comprobar sus permisos y detener las solicitudes pendientes que ya no correspondan.

### 12.3 Correcciones durante la revisión

El revisor decide si corrige directamente o devuelve al área encargada. Helvis identificará al destinatario según actividad/asignación y preguntará si hay duda: mecánico, eléctrico, civil, jefe de obra u otra persona designada.

Si corrige directamente, consolidar el cambio y avisar al reportante original qué se corrigió, para que lo tenga en cuenta en próximos informes. Conservar los valores y el motivo; no limitar el aviso a «el informe cambió».

Si devuelve para corrección:

- Plazo inicial: 30 minutos.
- Recordatorio al encargado cada 30 minutos mientras continúe pendiente.
- Avisar a Yesid y Luisa al cumplirse una hora.
- Avisar también al cumplirse dos horas y luego cada dos horas, después de cuatro recordatorios, para solicitar apoyo.
- Insistir hasta las 6:00 p. m.; retomar a las 7:00 a. m. del día siguiente.
- Si se solicita fuera de jornada, iniciar el seguimiento a las 7:00 a. m. del día siguiente, informando a Yesid de lo pendiente.
- Detener los avisos de la corrección cuando esté completada; volver a revisión según corresponda.

### 12.4 Revisiones y control de cambios

Formato acordado: **001-0 → 001-1 → 001-2**. El consecutivo pertenece al proyecto; el sufijo representa la revisión del mismo informe.

Si se modifica un informe aprobado:

1. Conservar la revisión aprobada anterior.
2. Crear una nueva revisión con autor, fecha, motivo y diferencias.
3. Mostrar al aprobador qué cambió.
4. Pedir una nueva aprobación.
5. Enviar automáticamente la revisión aprobada a los destinatarios.

**Propuesta técnica:** los aportes sucesivos a un borrador diario no deben incrementar el consecutivo ni generar un informe separado por mensaje. La relación entre revisiones de borrador, rechazos y revisiones publicadas debe definirse antes de migrar el modelo existente.

### 12.5 Entrega

Al aprobar, enviar automáticamente a **Michelle y Luisa**:

- PDF de la revisión aprobada.
- Enlace para consultar el informe en RenergeIA.
- Si es una nueva revisión, identificación de que hubo un cambio y su resumen.

La distribución puede ocurrir cualquier día de la semana. Los destinatarios se configuran en la app, con posibilidad de incorporar otros. No hace falta otra confirmación de envío después de aprobar.

El correo es un canal futuro. No se ha autorizado enviar mensajes reales durante esta etapa de especificación.

## 13. Panel de Helvis en RenergeIA

Funciones acordadas:

- Administrar teléfonos, identidades, permisos, proyectos, actividades y destinatarios.
- Ver conversaciones e historial.
- Ver reportes y confirmaciones pendientes, jornadas, planes, novedades y bloqueos.
- Ver correcciones, revisiones, aprobaciones y responsables actuales.
- Permitir a Yesid y Luisa pausar mensajes por persona o proyecto con fecha de reactivación.
- Permitir suspender una alerta específica con motivo y fecha de reactivación.
- Al reactivarse, consultar el estado actual de los pendientes conservados.
- Revisar y marcar/reasignar actividades al cambiar la versión del cronograma.

**Propuesta técnica:** mostrar el próximo contacto previsto y distinguir «pendiente de respuesta», «pendiente de confirmación», «fallo de entrega» y «pausado». No tratar un mensaje que no se pudo enviar como falta de respuesta de la persona.

## 14. Hallazgos técnicos de lectura

La plataforma y el código fueron revisados sin cambios. Estos hallazgos describen la base existente, no garantizan la configuración desplegada ni un funcionamiento completo de WhatsApp.

| Componente | Hallazgo | Trabajo necesario para Helvis |
|---|---|---|
| WhatsAppWebhook.cs | GET/POST en `/api/whatsapp`, validación de firma, lectura de textos y botones | Recepción de fotos, tratamiento confiable de eventos y asociación a conversaciones |
| WhatsAppConversacion.cs | Menú determinista; opciones informativas de futuras fases | Conversación con contexto, permisos, reportes y herramientas de dominio |
| WhatsAppClient.cs | Texto, botones, plantillas y marcado de lectura | Envío de documentos/fotos según necesidad y tratamiento de errores/estados |
| Duplicados de mensajes | Diccionario en memoria del proceso | Persistencia para reinicios y varias instancias; no perder reportes por reintentos |
| ActividadWBS | Responsable en texto, frente, cantidades, unidades, avance y recomendación manual | Asignaciones por identidad y versión; historial de observaciones/planes |
| RegistroAvanceDiario | Cantidad diaria, porcentaje, horas, personal, novedades, observaciones y clima | Recursos por cargo/equipo, división de horas, confirmaciones y auditoría |
| InformeDiario | Estado, versión inicial 1, revisor y enlace a informe anterior | Revisiones 0/1/2, diferencias y flujo común app/WhatsApp |
| Aprobación actual | Métodos de la página actualizan directamente el estado | Servicio compartido que aplique permisos, integridad y distribución |
| PDF | `window.print` desde el navegador | Generación automática de un archivo en servidor, conservando el formato |
| Automatización | No se identificó la programación de Helvis en Program.cs | Ejecutor programado persistente y reglas de calendario |
| Identity | Usuario con nombre, cargo y estado; hereda datos de Identity | Vinculación verificada de teléfono y permisos efectivos del agente |

La nota local del 15/10/2026 indica una configuración de Meta pendiente de btodigital y credenciales cargadas en Cloud Run. Esa nota es antecedente, no una verificación actual. La prueba reportada por Luisa no obtuvo respuesta automática. La consulta pública de diagnóstico recibió HTTP 403 con HTML de la app; no demuestra por sí sola que la recepción de eventos o la respuesta del bot estén operativas.

## 15. Diseño técnico propuesto

Estas propuestas no eligen todavía proveedor de IA, producto de programación ni librería PDF:

1. **Canal WhatsApp:** validar eventos, guardar identificador único y recibir medios.
2. **Conversación persistente:** asociar persona, proyecto, fecha, borrador y pregunta pendiente; permitir reportes por partes.
3. **Servicios de dominio compartidos:** consultar los cálculos existentes y ejecutar cambios validados tanto desde la app como desde WhatsApp.
4. **Reglas explícitas:** el modelo puede interpretar lenguaje, pero porcentajes, permisos, horarios, revisiones, aprobaciones y envíos deben controlarse en servidor.
5. **Seguimiento persistente:** cada pendiente con estado, responsable, origen, próximo contacto, intentos diarios y calendario.
6. **PDF y distribución:** conservar archivo aprobado por revisión; registrar envío y fallos para recuperar entregas sin duplicarlas.
7. **Panel administrativo:** configurar y auditar lo anterior.

Guardar el evento antes de darlo por procesado. Usar identificadores y transacciones que eviten duplicar avances, aprobaciones y envíos ante reintentos o respuestas simultáneas. Los datos del borrador deben revalidarse al confirmar si el WBS cambió mientras se conversaba.

La automatización debe funcionar sin el computador de Luisa encendido. Se propone ejecución programada en infraestructura del servidor, con fechas persistidas y calendario de Colombia. Las restricciones de Meta para iniciar conversaciones y los mensajes de plantilla deben validarse antes de activar los horarios. No basta con programar mensajes de texto libre.

## 16. Datos que deben conservarse

**Propuesta de información**, no esquema de base de datos definitivo:

- Identidad del reportante, teléfono vinculado, permisos y proyectos.
- Asignación por actividad, versión vigente, frente y fechas de vigencia.
- Jornada confirmada, horario y motivo de no trabajo.
- Mensajes y borrador de reporte; confirmación explícita y fecha.
- Avance diario/acumulado, unidad, porcentaje, valor previo, nuevo y justificación.
- Personal por cargo, cantidades, horas y distribución entre actividades.
- Máquinas, operadores, horas productivas y paradas.
- Fotografías, autor, fecha y actividad asociada.
- Novedad/bloqueo, actividades afectadas, causa y gestiones.
- Plan de acción, responsable, compromiso y actualizaciones.
- Recepción parcial, cantidad faltante, autonomía de trabajo y confirmación final de obra.
- Informe, consecutivo del proyecto, revisión, archivo aprobado y diferencias.
- Solicitudes de corrección, destinatario, plazo y avisos.
- Aprobaciones, sustituciones y designación del aprobador.
- Destinatarios, mensajes salientes, resultado y reintentos.
- Pausas, motivo, fecha de reactivación e historial.

## 17. Criterios de aceptación del piloto

| ID | Caso | Resultado esperado |
|---|---|---|
| P01 | Persona con varios proyectos reporta «hincado» | Identifica proyecto/actividad sin mezclar información |
| P02 | Mensaje con todos los datos | Aprovecha lo recibido y pregunta solo lo faltante |
| P03 | «80 pilotes» sin contexto | Pregunta si son diarios o acumulados |
| P04 | Cantidad sin total del WBS | Conserva la cantidad; no inventa porcentaje |
| P05 | Cantidad y porcentaje incompatibles | Pide rectificación y justificación; no guarda silenciosamente |
| P06 | Porcentaje menor al previo | Muestra ambos y exige motivo antes de confirmar |
| P07 | Dos personas reportan el mismo trabajo | Aclara adicional/corrección; no duplica |
| P08 | Reentrega del mismo evento de WhatsApp | Un solo registro operativo |
| P09 | Datos sin confirmación del responsable | Permanecen como borrador |
| P10 | Reporte confirmado | Actualiza avance oficial una sola vez |
| P11 | Recurso general en tres actividades | Solicita desglose y distribución de horas |
| P12 | Máquina u operador compartido | No duplica horas ni al operador |
| P13 | Reporte sin fotos | Puede completarse; fotos opcionales |
| P14 | Fotos de varias actividades | Solicita asociación antes de incorporarlas |
| P15 | Trabajo posterior al 100 % | Observaciones, origen, justificación y recursos separados |
| P16 | Detalle de cierre pendiente | Lo retoma al día siguiente; avance sigue en 100 % |
| P17 | Desviación exactamente de 5 puntos | No activa el umbral «superior a 5» |
| P18 | Atraso superior a 5 puntos | Consulta causa/plan y lo recuerda al cierre |
| P19 | Sin medidas adicionales | Registra el «no» y no insiste en un ciclo |
| P20 | Falta de recurso detiene avance | Avisa a Yesid/Javier después de confirmar el reporte |
| P21 | Javier indica pago pendiente | Informa la consulta a Michelle y pregunta programación/fecha |
| P22 | Michelle responde | Detiene recordatorios y notifica a Yesid/Javier |
| P23 | Tres consultas sin respuesta | No envía una cuarta administrativa ese día; avisa a Yesid |
| P24 | Sábado, domingo o festivo | Compras/pagos esperan al siguiente día hábil |
| P25 | Despacho o pago confirmado | No cierra recepción en obra |
| P26 | Fecha de llegada alcanzada | Consulta a obra a las 7, 12 y 17 si sigue pendiente |
| P27 | Obra no responde sobre llegada | Espera al siguiente horario, sin recordatorios intermedios |
| P28 | Entrega parcial | Recoge cantidades y autonomía; mantiene seguimiento del faltante |
| P29 | Obra confirma solución efectiva | Cierra bloqueo y detiene consultas correspondientes |
| P30 | Todos los frentes sin jornada | Conserva motivos y no genera informe |
| P31 | Jornadas de distintos horarios | Solicita cada aporte a su hora de cierre |
| P32 | Falta un aporte | PM/jefe completa antes de aprobar |
| P33 | Informe completo | Aviso inmediato a Yesid con PDF y enlace |
| P34 | No responde Yesid/Luisa | Cumple secuencia de derivación; Michelle designa si corresponde |
| P35 | Informe listo a las 18:00 o después | Aviso inicial y seguimiento al día siguiente a las 7 |
| P36 | Corrección devuelta | Recordatorios cada 30 minutos y escalamiento acordado |
| P37 | Corrección directa del revisor | Comunica cambio al reportante original |
| P38 | Informe aprobado corregido | Nueva revisión, diferencias, nueva aprobación y nuevo envío |
| P39 | Aprobación por uno de dos canales | Estado único; no repite aplicación de avances ni distribución |
| P40 | Informes de distintos proyectos | Consecutivos independientes |
| P41 | Cambio histórico antes/después de las 10 | Aplica justificación y autorización según regla |
| P42 | Cambio de responsable | Transfiere pendientes y notifica, conserva autoría anterior |
| P43 | Cambio de cronograma | Espera revisión de asignaciones desde la app |
| P44 | Pausa/reanudación | No insiste durante pausa; consulta pendientes actuales al volver |
| P45 | Teléfono desconocido | Recoge motivo y avisa a Luisa; no comparte sus datos |
| P46 | Envío o recepción falla | Registra error; no acusa a la persona de no responder |

## 18. Puntos por validar antes de implementar

No es necesario repetir las decisiones ya confirmadas. Estos puntos requieren comprobación técnica o una decisión puntual:

1. **Meta:** condición real del número; webhook verificado; suscripción `messages` y de la app a la cuenta; destinatarios de prueba; recepción, respuesta y estados de entrega. Confirmar si el número admite el alcance previsto de seis personas y Javier.
2. **Mensajes programados:** plantillas necesarias, consentimiento de los destinatarios, restricciones y costos vigentes del canal. No se ha elegido ni presupuestado una modalidad de producción.
3. **Datos iniciales:** teléfonos, cuentas, permisos y asignaciones por proyecto; incorporación de Javier; disponibilidad de Malambo; cantidades y unidades del WBS.
4. **Cierre operativo del día:** cómo tratar un responsable que no confirmó jornada al mediodía o un reporte incompleto aunque haya contestado. Los recordatorios acordados dicen «sin respuesta»; no se definió un plazo distinto para una respuesta incompleta.
5. **Solapamientos:** evitar varios mensajes simultáneos al mismo interlocutor por jornada, atraso, aprobación y bloqueo. Propuesta: agrupar por persona/proyecto sin perder los plazos ni el contexto.
6. **Corte de las 18:00:** precisar cómo tratar una aprobación solicitada antes de las 18:00 cuyo siguiente recordatorio cruza ese límite. Propuesta: aplicar la misma pausa nocturna al seguimiento pendiente.
7. **Jornada que termina antes de la 1:** definir si la consulta de planes se integra al cierre del mediodía o permanece a la 1. No asumir una jornada nueva.
8. **Informes viejos:** mapear la versión actual que empieza en 1 al formato de revisión inicial 0 sin cambiar el historial aprobado; precisar cuándo aumenta revisión antes de la primera aprobación.
9. **Fotografías y documentos:** almacenamiento persistente, acceso, conservación, tamaño y distribución de fotos en PDF. No depender de archivos efímeros del contenedor.
10. **Acceso al panel:** se acordaron administradores; definir quién más puede ver conversaciones y datos de contactos. Configuración administrativa no equivale a lectura ilimitada de todas las conversaciones.
11. **Validación de identidad:** mecanismo de alta/verificación del teléfono y procedimiento si cambia o se pierde.
12. **Concurrencia y revisión:** tratamiento de un reporte confirmado mientras hay aprobación en curso; solo puede aprobarse y enviarse la revisión vigente que efectivamente se revisó.
13. **Respuestas pendientes de recepción:** si obra guarda silencio a las 5:00, el aviso debe decir «sin confirmación de llegada», no asegurar que no llegó. Propuesta conservadora coherente con el seguimiento acordado.
14. **Plazos y fallos:** comportamiento al acumular múltiples días pendientes o ante fallos de servicio, y duración deseada del piloto antes de evaluar resultados.

## 19. Secuencia de implementación propuesta

| Etapa | Entregable verificable |
|---|---|
| 0. Validación de conexión | Mensaje entrante y respuesta básica comprobados de extremo a extremo; número y destinatarios confirmados |
| 1. Base operativa | Identidades, permisos, asignaciones, historial y calendario; pruebas con datos controlados antes de tocar avances reales |
| 2. Reporte WBS | Texto, cantidades/porcentajes, confirmación, recursos, fotos, deduplicación y consulta |
| 3. Informe y aprobación | Consolidación, revisiones, diferencias, respaldo, PDF y envío automático de revisión aprobada |
| 4. Seguimiento | Jornadas, atrasos, planes, correcciones y detalles de cierre |
| 5. Bloqueos | Compras, pagos, fechas, recepciones parciales y cierre por obra |
| 6. Piloto real | Activación progresiva en proyectos/personas autorizados y revisión de criterios de aceptación |

Esta secuencia permite preparar el diseño y pruebas sin esperar a Meta. La activación real y cualquier cambio en el proyecto se realizarán solo cuando Luisa indique que se puede intervenir.

## 20. Referencias revisadas

- Conversación de definición con Luisa Becerra: fuente principal de reglas funcionales.
- `C:\Users\Luisa Becerra\Downloads\RenergeIA\GUIA_DE_DESARROLLO.md`: documentación compartida del proyecto.
- `C:\Users\Luisa Becerra\Downloads\RenergeIA\AGENTS.md` y `TRASPASO-Y-ESTADO.md`: antecedentes, estado y notas del equipo; sus afirmaciones de configuración externa requieren validación actual.
- `RenergeIA.Web/Services/WhatsApp/`: canal existente revisado en lectura.
- `RenergeIA.Core/Entities/ActividadWBS.cs`, `RegistroAvanceDiario.cs`, `InformeDiario.cs` y `RenergeIA.Infrastructure/Identity/ApplicationUser.cs`: modelo existente.
- `RenergeIA.Web/Components/Pages/InformeDiario/DetalleInformeDiario.razor` y `Program.cs`: revisión, impresión e integración registradas.
- Plataforma: https://renergeia-web-577313322290.us-central1.run.app/ ; consulta de WBS, informe y proyectos, sin guardar cambios.
- Maqueta de la cadena de mando y la Etapa 4 (2 de diciembre de 2026): claude.ai/artifact/LnPyvr75s1uhZFB4NhR4yQ.

## 21. Etapa 4 — Seguimiento programado y cadena de mando por proyecto (acordado el 2 de diciembre de 2026)

La usuaria aprobó el comportamiento de esta sección el 2 de diciembre de 2026 («me gusta como suena; vayamos dejándolo con estas especificaciones»). Maqueta de referencia: claude.ai/artifact/LnPyvr75s1uhZFB4NhR4yQ (pantallas «Cadena de mando del proyecto» y «Un día de Helvis siguiendo la cadena»).

### 21.1 Qué es

Helvis escribe **por iniciativa propia** a horas fijas (hora de Colombia), sin esperar a que la persona le escriba primero, para cuatro seguimientos: confirmación de la jornada, pedido del reporte al cierre, seguimiento de la aprobación del informe y correcciones devueltas. Además, los avisos de bloqueo y de número desconocido usan el mismo mecanismo cuando el destinatario no ha escrito en las últimas 24 horas.

### 21.2 Cadena de mando por proyecto (confirmado)

Cada proyecto configura su propia **cadena de mando**: niveles en orden, cada uno con un cargo, una persona (contacto registrado en Helvis) y lo que hace en la cadena. Helvis sigue ese orden para saber a quién escribir y a quién escalar: si un nivel no responde dentro del tiempo de espera, pasa al siguiente.

**Cadena confirmada para Villanueva (2 de diciembre de 2026):**

| Nivel | Cargo | Persona | Qué hace en la cadena |
|---|---|---|---|
| 1 | Coordinador mecánico | Eduard Rodríguez | Confirma la jornada y reporta el avance |
| 1 | Otros coordinadores / responsables de frente | *(espacios por registrar por la usuaria)* | Confirman la jornada y reportan el avance de su frente |
| 2 | Jefe de obra | Luisa Becerra | Recibe escalamientos; **aprueba primero** los informes; completa los reportes incompletos (21.7); recibe bloqueos |
| 3 | Project manager | Yesid Cortés | Recibe escalamientos; aprueba si el jefe de obra no lo hace (o si fue ella quien completó el informe, 21.7); recibe bloqueos; recibe el informe aprobado |
| 4 | Directora de operaciones | Michelle Barney | Último nivel: recibe escalamientos, designa quién aprueba si nadie lo hizo y recibe el informe aprobado |

**Roles que puede tener un nivel** (se activan por separado): confirma la jornada · reporta avance · recibe escalamientos · aprueba informes · designa quién aprueba · recibe bloqueos · recibe el informe aprobado.

Decisiones del 2 de diciembre de 2026: **aprueba primero el jefe de obra (Luisa) y luego el project manager (Yesid)**; las plantas **VL 1–VL 4 usan la misma cadena de Villanueva general**; por ahora el único responsable de frente es el **coordinador mecánico Eduard Rodríguez**, y la pantalla debe dejar espacios para que la usuaria registre a los demás coordinadores cuando los tenga; **se trabaja domingos y festivos** (Villanueva).

**Configuración por proyecto** (pantalla en el panel `/helvis`):

- Agregar, quitar y ordenar niveles; elegir la persona entre los contactos de Helvis.
- **Tiempos de espera antes de escalar** (valores por defecto, editables): confirmar la jornada 30 min · enviar el reporte 30 min · aprobar el informe 10 min · corregir un informe devuelto 60 min.
- **Horario de Helvis en el proyecto:** escribe desde las 7:00 a. m. y pausa los recordatorios a las 6:00 p. m. (por defecto); casillas para sábados y para domingos y festivos.
- **Proyecto general con plantas** (Villanueva → VL 1…VL 4): por defecto las plantas **usan la cadena del general** (decidido para Villanueva); se deja la opción de que una planta tenga la suya si en el futuro tiene otro coordinador.
- **Varios responsables en un mismo nivel:** el nivel 1 admite varias personas (un coordinador por frente o disciplina); cada uno recibe la confirmación de jornada y el pedido de reporte de su frente.

### 21.3 Los cuatro seguimientos (confirmado; ejemplo con la cadena de Villanueva)

**1. Confirmación de la jornada (todos los días hábiles del proyecto)**

| Hora | A quién | Mensaje / acción |
|---|---|---|
| 12:00 m. | Quien «confirma la jornada» (Eduard) | «Buen día, Eduard. ¿Hoy hay jornada en Villanueva? ¿A qué hora termina?», con botones Sí / No |
| 12:30 p. m. | El mismo | Recordatorio si no respondió |
| 1:00 p. m. | Siguiente nivel con «recibe escalamientos» (Luisa) | «Eduard no ha confirmado la jornada de hoy en Villanueva» |

Si no hubo jornada, Helvis pide el motivo (descanso, clima, suministros u otro). Si ningún frente trabajó, no se genera informe. El silencio es «sin confirmar», no «no se trabajó» (sección 5.1).

**2. Pedido del reporte al cierre de la jornada confirmada**

| Hora | A quién | Mensaje / acción |
|---|---|---|
| Hora de fin confirmada | Quien «reporta avance» (Eduard) | «Su jornada terminó. ¿Me envía el avance de hoy?» |
| Fin + 10 y + 20 min | El mismo | Recordatorios |
| Fin + 30 min | Siguiente nivel con «recibe escalamientos» (Luisa) | «El reporte de Villanueva sigue pendiente» |

El reporte sigue el flujo ya implementado (resumen → confirmación → Informe diario → avance del cronograma).

**3. Seguimiento de la aprobación del informe**

| Momento | A quién | Mensaje / acción |
|---|---|---|
| Informe listo («Terminé por hoy») | Primer nivel con «aprueba informes» (Luisa) | Informe listo con botones Aprobar / Devolver |
| + 5 min | El mismo | Recordatorio |
| + 10 min | Siguiente nivel con «aprueba informes» (Yesid) | Mismos botones; vale la primera decisión |
| Sin decisión al final de la cadena | Nivel con «designa quién aprueba» (Michelle) | «¿Quién debe aprobar el informe de hoy de Villanueva?» |
| Después de las 6:00 p. m. | — | Solo se envía el primer aviso; los recordatorios y derivaciones siguen a las 7:00 a. m. (sección 12.2) |

**4. Correcciones devueltas** (sección 12.3): plazo de 60 min por defecto, recordatorio al encargado cada 30 min, aviso a los niveles con «recibe escalamientos» a la hora y luego cada dos horas, hasta las 6:00 p. m.; se retoma a las 7:00 a. m.

**Avisos inmediatos:** un bloqueo que detiene o limita la obra avisa a los niveles con «recibe bloqueos»; el informe aprobado se envía a los niveles con «recibe el informe aprobado».

**Regla general:** apenas alguien responde, Helvis detiene los recordatorios de ese paso. Una sola decisión es válida por revisión.

### 21.4 Cómo funciona por dentro (propuesta técnica)

- **Motor de seguimientos:** una tabla de seguimientos pendientes (proyecto, tipo, persona, paso actual, próxima fecha, estado) y un reloj que revisa cada pocos minutos qué toca enviar.
- **Reloj:** Cloud Scheduler llama a un endpoint protegido de la app (igual que el respaldo diario de la base de datos), para que funcione sin el computador de la usuaria encendido y aunque nadie esté usando la app.
- **Ventana de 24 horas de Meta:** si la persona escribió en las últimas 24 horas, Helvis envía texto libre (dentro de las 1.000 respuestas gratis al mes por número); si no, envía la **plantilla aprobada** correspondiente (≈ COP 2,95 por mensaje, categoría utilidad).
- **Modo inicial «solo dentro de 24 horas»:** se puede encender antes de que Meta apruebe las plantillas; lo que cae fuera de la ventana no se envía y queda registrado.
- **Panel `/helvis`:** pestaña «Programados» con lo que se va a enviar y lo enviado, e interruptor por proyecto y por persona. Todo queda en el historial de mensajes.

### 21.5 Plantillas a aprobar en Meta (categoría utilidad)

1. Confirmación de jornada (botones Sí / No).
2. Pedido de reporte al cierre.
3. Informe listo para aprobar (botones Aprobar / Devolver).
4. Corrección pendiente.
5. Aviso de bloqueo.
6. Aviso de número desconocido a los administradores.

Variables previstas: nombre, proyecto o planta, hora, fecha. Requisitos previos en Meta: nombre visible «Renergeia Group» aprobado, verificación de la empresa y método de pago asignado a la cuenta de WhatsApp.

### 21.6 Decisiones y pendientes antes de construir

Resuelto por la usuaria el 2 de diciembre de 2026:

1. ~~Quién aprueba primero~~ → **el jefe de obra (Luisa)**; si no responde, el **project manager (Yesid)**.
2. ~~Plantas VL 1–VL 4~~ → **usan la cadena de Villanueva general**.
3. ~~Domingos y festivos~~ → **se trabaja** (Villanueva): Helvis hace los seguimientos todos los días.
4. ~~Reporte incompleto~~ → lo **completa el jefe de obra** (Luisa) con la secuencia de 21.7, **confirmada** por la usuaria, incluida la regla de que quien completa el informe no lo aprueba (pasa al project manager).

Sigue pendiente:

5. **Registrar a los demás responsables de frente** (por ahora solo Eduard Rodríguez, coordinador mecánico) con sus teléfonos en Helvis: lo hace la usuaria en los espacios de la cadena.
6. Las plantillas deben estar aprobadas por Meta para enviar fuera de la ventana de 24 horas.

### 21.7 Reporte incompleto (confirmado por la usuaria el 2 de diciembre de 2026)

**Principio (decidido por la usuaria):** si el reporte del día queda incompleto, el responsable final es el **jefe de obra**, que debe llenarlo.

**Cuándo se considera incompleto** (Helvis lo revisa 30 minutos después del fin de la jornada confirmada, o cuando el coordinador dice «Terminé por hoy»):

- Una actividad **asignada** a un responsable con jornada confirmada no tiene avance del día (ni cantidad, ni %, ni «hoy no se trabajó en esto» con motivo).
- Falta el **personal y las horas** del frente.
- Un frente confirmó jornada y no envió ningún reporte.
- Una actividad tiene cantidad total y se reportó solo un % sin cantidad (aviso, no bloquea).

**Secuencia propuesta:**

| Momento | A quién | Mensaje / acción |
|---|---|---|
| Al detectar el faltante | El coordinador que reportó (Eduard) | Lista concreta: «Para cerrar el informe de hoy falta: Hincado VL 2 (sin avance), personal y horas.» Puede completarlo ahí mismo o responder «no se trabajó» con el motivo |
| + 15 min | El mismo | Un recordatorio |
| + 30 min | **Jefe de obra (Luisa)** | «El informe de hoy de Villanueva quedó incompleto. Falta: … Complételo en la app o respóndame aquí.» Con el enlace al informe |
| Mientras siga incompleto | Luisa | Recordatorio cada 30 min hasta las 6:00 p. m.; si pasa de esa hora, se retoma a las 7:00 a. m. |

**Reglas propuestas:**

- El informe **no pasa a aprobación como completo** mientras falte algo: queda marcado «Incompleto» con la lista de lo que falta, visible en la app y en el panel de Helvis.
- Luisa puede completarlo **en la app** (Informe diario) o **por WhatsApp** respondiéndole a Helvis (mismo flujo de reporte, con confirmación).
- **Trazabilidad:** cada dato que complete la jefe de obra queda con su nombre («completado por Luisa Becerra, jefe de obra»), separado de lo que reportó el coordinador; Helvis le avisa al coordinador qué se completó, para que lo tenga en cuenta en los próximos reportes (como en 12.3).
- **No aprobarse a sí misma:** si quien completó el informe es el primer aprobador (Luisa), la aprobación de ese informe pasa directo al siguiente nivel con «aprueba informes» (Yesid). *(Confirmado: nadie aprueba un informe que llenó.)*
- Si se completa marcando «no se trabajó» en una actividad, el motivo queda en el informe como novedad del día.
