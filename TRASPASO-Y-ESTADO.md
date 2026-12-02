# Traspaso y estado del proyecto — LÉEME PRIMERO

> **Propósito:** que cualquier persona o cuenta de IA (Claude u otra) retome el trabajo sin perder el hilo.
> Aquí está **dónde vamos, qué está hecho, qué queda pendiente y hacia dónde queremos llegar**.
> **Última actualización:** 2026-11-29 (secciones 2, 5 y 7 al día; el detalle completo de estado y pendientes está en `GUIA_DE_DESARROLLO.md` §44).

---

## 0. Cómo retomar con una cuenta de Claude nueva (pasos)

1. Abrir esta carpeta del repo con Claude Code. Al iniciar, Claude lee automáticamente `CLAUDE.md` (y `AGENTS.md` / `GEMINI.md`, que son idénticos).
2. Leer **este archivo completo** (`TRASPASO-Y-ESTADO.md`) — da el panorama.
3. Según en qué se vaya a trabajar, leer la guía detallada correspondiente:
   - Plataforma .NET RenergeIA → `GUIA_DE_DESARROLLO.md` y `docs/`.
   - Plataforma de evaluaciones → `evaluacion-hse/README.md`.
4. Revisar la sección **“Registro de aprendizajes”** de `CLAUDE.md`: contiene los gotchas del entorno (deploys, Windows sin Python, etc.).
5. Antes de ejecutar cambios, respetar las **convenciones** (sección 6): confirmar antes de aplicar, trabajar contra producción, y mantener los tres `.md` sincronizados.

> ⚠️ La “memoria” automática de Claude **no se comparte entre cuentas**. Toda la trazabilidad viva debe quedar en **archivos del repo** (este documento + las guías + el registro de aprendizajes), no en la memoria de una cuenta.

---

## 1. Qué hay en este repositorio (son DOS proyectos)

El repo `github.com/luisabecerra22/RenergeIA` (rama `main`, **público**) contiene dos plataformas distintas:

| Proyecto | Carpeta | Stack | Proyecto GCP | Servicio Cloud Run | URL de producción |
|---|---|---|---|---|---|
| **RenergeIA** (gestión EPC) | raíz (`RenergeIA.Web/`, `.Core/`, `.Infrastructure/`) | .NET 10 + Blazor Server + PostgreSQL | `renergeia-app` (#577313322290) | `renergeia-web` | https://renergeia-web-577313322290.us-central1.run.app |
| **Evaluaciones HSE** | `evaluacion-hse/` | Next.js 15 + TypeScript + Firestore | `renergeia-evaluaciones` (#64204106653) | `evaluacion-hse` | https://evaluacion-hse-64204106653.us-central1.run.app |

> Son **proyectos GCP diferentes**. No mezclar credenciales ni comandos de deploy entre uno y otro (ver sección 4).

---

## 2. Estado actual (qué está hecho y funcionando)

> Mapa completo con fechas, hitos y pendientes: `GUIA_DE_DESARROLLO.md` **sección 44**. Aquí va el resumen.

| Plataforma | Revisión en producción | Último cambio |
|---|---|---|
| RenergeIA (.NET) — `renergeia-web` | `renergeia-web-00221` | Proyecto general (Villanueva = suma de sus plantas) y archivos en la base de datos (2026-12-01) |
| Evaluaciones HSE — `evaluacion-hse` | `evaluacion-hse-00062` | Área **Calidad** y opción **"Otra…"** con texto libre en el editor (2026-11-29) |

### RenergeIA (.NET) — lo construido entre octubre y noviembre de 2026
- **Compromisos** (`/actas`): actas de reunión migradas de "Actas IA" (ZIP) y carga de actas **Word** una a una que complementa sin reescribir; tablero, detalle y **Seguimiento por persona** con % de cumplimiento. Firebase y la carpeta Actas IA siguen intactas (guía §37).
- **Helvis** (asistente de WhatsApp, `/helvis`): número real +57 312 8751116; identidad por celular registrado; reporte de avance por texto natural con confirmación, fotos, revisión del informe (Aprobar/Devolver) y bloqueos que crean restricciones; panel con contactos, conversaciones, asignaciones y editor de respuestas. **No** envía mensajes por horario todavía (exige plantillas aprobadas por Meta) (guía §33 y §38).
- **Centro de control**: inicio y dashboard del proyecto comparten `PortafolioService` (avance, brecha, índice de cumplimiento, sobrecosto, bloqueos, estado con umbrales propuestos) (guía §39).
- **Usuarios y permisos** (`/configuracion/usuarios`): niveles Ver/Editar/Aprobar por proyecto y módulo, perfiles, bitácora; una ruta nueva no mapeada exige Administrador (guía §40).
- **Respaldos de la BD**: copias automáticas de Cloud SQL + exportación diaria a `gs://renergeia-app-respaldos-db` (guía §41 y `directives/respaldos_base_datos.md`).
- **Cantidades del cronograma** (`/proyectos/{id}/wbs/cantidades`, 2026-12-01, en producción): carga del Excel de control de cantidades con vista previa, regla de qué cantidad manda (Construcción → Ingeniería → Propuesta), memoria de asignaciones por código WBS e historial; con el total, Helvis convierte los reportes en cantidad a % (guía §36).
- **Proyecto general** (`/proyectos/{id}/general`, 2026-12-01): un proyecto suma a sus plantas (Villanueva → VL 1…VL 4, pesos iguales): avance, Curva S, costos, restricciones, informes y documentos; su cronograma es solo referencia. Falta crear VL 1–VL 4 y cargar sus cronogramas (guía §45).
- **Archivos subidos en la base de datos** (2026-12-01): ya no se pierden en cada despliegue; los anteriores no se pudieron recuperar.
- **C3 · Avance de facturación** en Costos: contratos, ítems ligados al cronograma, cierres mensuales con acta provisional, facturas e ingresos al Consolidado (guía §42).
- **Documentación**: manual de usuario (20 capítulos), manual general e instructivo de Helvis en PDF y en la plantilla oficial Word (guía §43).
- Módulos anteriores (Proyectos, Cronograma, Informe Diario, Documentos, Costos con Seguimiento de pagos, Histogramas, Clima, HSEQ, Dashboard/Curva S): detalle en la guía §1–§36 y en `docs/manual/`.

### Evaluaciones HSE
- Panel admin de 6 pestañas (Resultados, Evaluaciones, Dashboard, Asistencia, Personal, Usuarios); roles `admin` y `area`.
- Las **áreas son datos** (colección `areas` de Firestore). Desde el 2026-11-29 se garantizan **HSE, Recursos Humanos y Calidad** (`src/lib/areas.ts`) y el editor de evaluaciones ofrece **"Otra…"** con campo de texto que crea el área al guardar.
- Pestaña Personal con matriz de asistencia ✓/✗ (asistencia registrada O evaluación presentada) y exportación a Excel.

---

## 3. Cuentas y credenciales

### Evaluaciones HSE (panel admin)
| Usuario | Rol | Área |
|---|---|---|
| `renergeia-administrador` | admin | — |
| `hseq` | area | hse |
| `rrhh` | area | rrhh |
| *(por crear si se requiere)* | area | calidad |

> **Las contraseñas NO se guardan en este repo** (es público). Desde el 2026-12-02 tampoco hay contraseñas en el código: la primera cuenta de RenergeIA se crea con `Seed__AdminPassword` y la de Evaluaciones con `ADMIN_PASSWORD`. Las contraseñas que estuvieron escritas siguen en el historial de GitHub: **cámbialas** desde el panel. Están en el manual interno:
> `docs/Manual-Plataforma-Evaluaciones-HSE.pdf` (ese archivo está en `.gitignore`, solo existe local).
> Para cambiar una contraseña: pestaña **Usuarios** (admin) o **Mi cuenta** (cada quien).

### GCP
- Autenticación local con la cuenta Google dueña de los proyectos GCP.
- En Windows, `gcloud` requiere `CLOUDSDK_PYTHON` apuntando al Python embebido del SDK:
  `...\google-cloud-sdk\platform\bundledpython\python.exe`.

---

## 4. Cómo desplegar cada proyecto

### Evaluaciones HSE (Next.js) — ⚠️ NO usar `--source .`
`--source .` toma el `Dockerfile` .NET de la raíz y falla (empuja al registry equivocado). Flujo correcto:
```bash
# 1) build de la imagen en el registry del proyecto correcto
gcloud builds submit \
  --tag us-central1-docker.pkg.dev/renergeia-evaluaciones/cloud-run-source-deploy/evaluacion-hse \
  --project renergeia-evaluaciones --quiet
# 2) deploy de esa imagen
gcloud run deploy evaluacion-hse \
  --image us-central1-docker.pkg.dev/renergeia-evaluaciones/cloud-run-source-deploy/evaluacion-hse:latest \
  --region us-central1 --project renergeia-evaluaciones --allow-unauthenticated --port 8080 --min-instances=1 --quiet
```
(Se ejecuta desde `evaluacion-hse/`; hay un `.gcloudignore` que reduce el upload.)

### RenergeIA (.NET) — publicar SIEMPRE antes
```bash
dotnet publish RenergeIA.Web -c Release -o publish
gcloud run deploy renergeia-web --source . --project renergeia-app \
  --region us-central1 --allow-unauthenticated --port 8080 --timeout=3600 --session-affinity --quiet
```

> Tras cada deploy, **verificar en la URL de producción** (no asumir éxito).

---

## 5. PENDIENTES (lo que falta)

> Lista completa y ordenada por prioridad en `GUIA_DE_DESARROLLO.md` **sección 44**. Resumen:

### Villanueva: proyecto general y cantidades (lo más próximo)
- [ ] Crear los proyectos "Villanueva VL 1" … "VL 4", cargar sus cronogramas (.mpp) y el cronograma general de referencia, y marcar Villanueva como **Proyecto general** con sus 4 plantas (guía §45).
- [ ] Decidir qué pasa con lo ya cargado en el proyecto Villanueva (cronograma de 95 actividades, informes, costos, documentos): el panel general solo suma las plantas.
- [ ] Primera carga del control de cantidades con Juan y Yesid desde Cantidades del general (regla de qué cantidad manda, material por actividad agrupada, hoja "Ejecución").
- [ ] Asignar en Helvis a cada persona el proyecto de su planta; confirmar si se mantienen los pesos iguales (25 %).

### Archivos perdidos en despliegues anteriores
- [ ] Avisar a HSEQ y Documentos que vuelvan a subir lo cargado antes del 01/12/2026 (no se puede recuperar; desde la rev 00220 queda en la base de datos).

### Helvis — Etapa 4 especificada (2026-12-02, sin construir)
- [ ] Especificación aprobada en `docs/helvis/ESPECIFICACION_HELVIS.md` §21: confirmación de jornada, pedido de reporte, seguimiento de aprobación y correcciones siguiendo la **cadena de mando de cada proyecto** (Villanueva: Eduard → Luisa → Yesid → Michelle). Decidido el 2026-12-02: aprueba primero Luisa (jefe de obra) y luego Yesid; las plantas usan la cadena del general; se trabaja domingos y festivos; el reporte incompleto lo completa el jefe de obra y quien lo completa no lo aprueba: pasa a Yesid (§21.7, confirmado). Falta registrar a los demás responsables de frente (hoy solo Eduard), construir y enviar las 6 plantillas a Meta.

### Helvis / Meta (destraba la Etapa 4: mensajes que Helvis inicia por horario)
- [ ] Método de pago en el Administrador de WhatsApp; aprobación del nombre visible "Renergeia Group"; verificación de la empresa.
- [ ] Plantillas aprobadas (recordatorio de reporte, aviso a aprobadores, aviso de bloqueo, número desconocido). Hasta entonces los avisos que inicia Helvis pueden fallar (131037 / fuera de 24 h).
- [ ] Decisiones J (menú de lista) y K (vigencia 12 h) de la usuaria; probar el flujo de número desconocido con el número real; cargar teléfonos del equipo y las cantidades del cronograma con **Cantidades → Importar control de cantidades** (antes, Juan y Yesid confirman la regla de qué cantidad manda, con qué material se mide cada actividad que agrupa varios y el uso de la hoja "Ejecución"; el cronograma de Villanueva no separa plantas).

### Decisiones por confirmar con la usuaria / gerencia
- [ ] Umbrales de estado del Centro de control (hoy propuestos).
- [ ] Formato oficial del acta de avance del C3 y validación de IVA/AIU/amortización con contabilidad.
- [ ] Regla de Documentos cuando app y Excel difieren; "Puntos por confirmar" del manual (`docs/word/Pendientes.docx`); campos amarillos de control documental de los Word; pasar los documentos de la carpeta temporal de SharePoint (`SGC > 06. RenergeIA`) a la carpeta oficial cuando se defina.
- [ ] Cambiar desde el panel las contraseñas fijas del `DatabaseSeeder` (repo público) y confirmar los perfiles de acceso por defecto.

### Compromisos (actas)
- [ ] Auditoría de Firebase y cuándo apagar "Actas IA"; vínculo manual `ProyectoActa` → `Proyecto` en la UI; probar la carga Word con base de datos.

### Seguridad (urgente)
- [ ] Cambiar las contraseñas que estuvieron escritas en el repositorio público: RenergeIA (`admin@renergeia.com` y la cuenta de Luisa, en Configuración → Usuarios) y Evaluaciones HSE (administrador, en Usuarios o Mi cuenta). El código ya no las tiene (2026-12-02), pero siguen en el historial de GitHub.

### Infraestructura
- [ ] **CI/CD con GitHub Actions**: la service account `github-actions-deploy@renergeia-app.iam.gserviceaccount.com` YA existe (no recrearla). Faltan los roles IAM (`roles/run.admin`, `roles/artifactregistry.writer`, `roles/iam.serviceAccountUser`, `roles/cloudbuild.builds.editor`; bloqueado por el clasificador: lo ejecuta la usuaria o se hace en la consola), la key como secreto `GCP_SA_KEY` y `.github/workflows/deploy.yml`.
- [ ] Gemini: facturación/cuota (429 `RESOURCE_EXHAUSTED`). Dominio `app.renergeia.com`.
- [x] **Archivos subidos guardados en la base de datos** (2026-12-01): las evidencias de los checklists ISO 9001/14001/45001 y Resolución 0312 y de la inspección con IA (`ChecklistISO9001Service`), las de las auditorías por norma (`NormaChecklistService`) y los archivos de Documentos y de Control de ingreso → Alertas (`DocumentoService`) se guardaban en `wwwroot/uploads/` y Cloud Run los borraba en cada despliegue. Ahora van a la tabla `ArchivosAlmacenados` (migración `AddArchivosAlmacenados`) mediante `ArchivoService` (singleton con DbContext propio, para no guardar cambios pendientes del circuito) y se sirven en `/archivos/{clave}/{nombre}` con sesión iniciada (PDF e imágenes se abren en el navegador; lo demás se descarga). Los enlaces viejos `/uploads/…` muestran una página que explica que el archivo se perdió y pide volver a subirlo; esos archivos NO se pueden recuperar.
- [x] Instructivo de Helvis v2.0 y capítulo 19 del manual actualizados y PDF regenerados (2026-12-02).
- [ ] Regenerar los Word en la plantilla oficial: falta el archivo `MA-SG-GC-001-A.docx` (ya no está en Descargas).

### Evaluaciones HSE
- [ ] **Certificado por correo**: `src/lib/email.ts` (Resend) ya existe y `MAIL_FROM` está en Cloud Run; falta `RESEND_API_KEY`. Mientras tanto solo se descarga.
- [ ] Si Calidad va a administrar sus evaluaciones, crear una cuenta de rol `area` con área `calidad`.

### Mejoras identificadas (sin fecha)
- [ ] Curva S ponderada por costo u horas-hombre; Documentos desde SharePoint (Graph, lo registra IT) y correos a responsables; **"La Oficina"** (agentes por área, decidido 2026-09-25, fases 0–3, sin iniciar); exportación PDF nativa; PWA para campo.

---

## 6. Convenciones de trabajo (importantes)

- **Confirmar antes de aplicar cambios.** La usuaria pidió expresamente: avisar qué se va a hacer y esperar su confirmación antes de ejecutar.
- **Trabajar contra producción**, no localhost, cuando así lo pida (es su flujo habitual en Evaluaciones HSE).
- **Los tres archivos `CLAUDE.md`, `AGENTS.md`, `GEMINI.md` deben ser idénticos.** Si se cambia uno, replicar en los otros dos.
- **Registrar aprendizajes** no triviales en la sección “Registro de aprendizajes” de esos tres archivos (formato con fecha y “Por qué importa”).
- Colores de marca: azul `#183963`, verde `#6ABF4B`, gris `#D9D9D6`, oscuro `#111921`.

---

## 7. Hacia dónde queremos llegar (rumbo)

Objetivo general: una plataforma corporativa de Renergeia que centralice la gestión EPC (RenergeIA .NET), el seguimiento de compromisos de las reuniones, la conversación con el equipo de obra por WhatsApp (Helvis) y el cumplimiento HSE/SST con evaluaciones, asistencia y trazabilidad del personal (Evaluaciones HSE).

Rumbo cercano concreto (noviembre 2026):
1. **Helvis Etapa 4**: con método de pago, nombre visible aprobado y plantillas, activar los recordatorios y avisos que Helvis inicia por horario.
2. **Cerrar las decisiones de gerencia**: umbrales del Centro de control, formato oficial del acta C3, puntos por confirmar del manual.
3. **CI/CD** de RenergeIA para desplegar desde GitHub Actions (sin depender del PC).
4. **Certificado por correo** en Evaluaciones HSE (`RESEND_API_KEY`).

> 🔎 **Por confirmar con la usuaria** antes de asumir metas nuevas: "La Oficina" (agentes por área), SharePoint/Outlook vía Graph, IA en la lectura de reportes de Helvis, integración entre ambas plataformas y cualquier módulo nuevo. **Preguntar primero.**
