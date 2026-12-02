using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RenergeIA.Core.Entities;
using RenergeIA.Core.Entities.Acceso;
using RenergeIA.Core.Entities.Helvis;
using RenergeIA.Core.Entities.HSEQ;
using RenergeIA.Infrastructure.Identity;

namespace RenergeIA.Infrastructure.Data;

public class RenergeIADbContext : IdentityDbContext<ApplicationUser>, IDataProtectionKeyContext
{
    public RenergeIADbContext(DbContextOptions<RenergeIADbContext> options) : base(options) { }

    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    // Permisos por usuario (panel /configuracion)
    public DbSet<ProyectoUsuario> ProyectosUsuario => Set<ProyectoUsuario>();
    public DbSet<PermisoUsuario> PermisosUsuario => Set<PermisoUsuario>();
    public DbSet<PerfilAcceso> PerfilesAcceso => Set<PerfilAcceso>();
    public DbSet<PermisoPerfil> PermisosPerfil => Set<PermisoPerfil>();
    public DbSet<BitacoraAcceso> BitacoraAccesos => Set<BitacoraAcceso>();

    // Helvis — asistente de WhatsApp
    public DbSet<ContactoHelvis> ContactosHelvis => Set<ContactoHelvis>();
    public DbSet<ContactoHelvisProyecto> ContactoHelvisProyectos => Set<ContactoHelvisProyecto>();
    public DbSet<MensajeHelvis> MensajesHelvis => Set<MensajeHelvis>();
    public DbSet<AsignacionHelvis> AsignacionesHelvis => Set<AsignacionHelvis>();
    public DbSet<ReporteAvanceHelvis> ReportesAvanceHelvis => Set<ReporteAvanceHelvis>();
    public DbSet<FotoHelvis> FotosHelvis => Set<FotoHelvis>();

    public DbSet<Proyecto> Proyectos => Set<Proyecto>();
    public DbSet<CronogramaVersion> CronogramasVersion => Set<CronogramaVersion>();
    public DbSet<ActividadWBS> ActividadesWBS => Set<ActividadWBS>();
    public DbSet<InformeDiario> InformesDiarios => Set<InformeDiario>();
    public DbSet<RegistroAvanceDiario> RegistrosAvanceDiario => Set<RegistroAvanceDiario>();
    public DbSet<Fotografia> Fotografias => Set<Fotografia>();
    public DbSet<Documento> Documentos => Set<Documento>();
    public DbSet<VersionDocumento> VersionesDocumento => Set<VersionDocumento>();
    public DbSet<ResponsableAreaDocumento> ResponsablesAreaDocumento => Set<ResponsableAreaDocumento>();
    public DbSet<Partida> Partidas => Set<Partida>();
    public DbSet<CostoReal> CostosReales => Set<CostoReal>();
    public DbSet<CompromisoCosto> CompromisoCostos => Set<CompromisoCosto>();
    public DbSet<FlujoCajaExclusion> FlujoCajaExclusiones => Set<FlujoCajaExclusion>();
    public DbSet<LineaBOM> LineasBOM => Set<LineaBOM>();
    public DbSet<MapeoCodigoTesoreria> MapeosCodigoTesoreria => Set<MapeoCodigoTesoreria>();
    public DbSet<HitoCompromiso> HitosCompromiso => Set<HitoCompromiso>();
    public DbSet<AsignacionTesoreria> AsignacionesTesoreria => Set<AsignacionTesoreria>();
    public DbSet<PersonalHistogramaMes> PersonalHistogramaMeses => Set<PersonalHistogramaMes>();
    public DbSet<CorteFlujoTesoreria> CortesFlujoTesoreria => Set<CorteFlujoTesoreria>();
    public DbSet<ContratoFacturacion> ContratosFacturacion => Set<ContratoFacturacion>();
    public DbSet<ItemFacturacion> ItemsFacturacion => Set<ItemFacturacion>();
    public DbSet<CorteFacturacion> CortesFacturacion => Set<CorteFacturacion>();
    public DbSet<DetalleCorteFacturacion> DetallesCorteFacturacion => Set<DetalleCorteFacturacion>();
    public DbSet<ArchivoAlmacenado> ArchivosAlmacenados => Set<ArchivoAlmacenado>();
    public DbSet<EquivalenciaCantidad> EquivalenciasCantidad => Set<EquivalenciaCantidad>();
    public DbSet<CambioCantidadActividad> CambiosCantidadActividad => Set<CambioCantidadActividad>();
    public DbSet<ActaReunion> ActasReunion => Set<ActaReunion>();
    public DbSet<CompromisoReunion> CompromisosReunion => Set<CompromisoReunion>();
    public DbSet<ActualizacionCompromisoReunion> ActualizacionesCompromisoReunion => Set<ActualizacionCompromisoReunion>();
    public DbSet<ComentarioActaReunion> ComentariosActaReunion => Set<ComentarioActaReunion>();
    public DbSet<ArchivoActaReunion> ArchivosActaReunion => Set<ArchivoActaReunion>();
    public DbSet<RegistroSeguimientoActa> RegistrosSeguimientoActa => Set<RegistroSeguimientoActa>();
    public DbSet<ProyectoActa> ProyectosActa => Set<ProyectoActa>();
    public DbSet<LoteImportacionActas> LotesImportacionActas => Set<LoteImportacionActas>();
    public DbSet<PuntoCurvaReal> PuntosCurvaReal => Set<PuntoCurvaReal>();
    public DbSet<CategoriaCurvaS> CategoriasCurvaS => Set<CategoriaCurvaS>();
    public DbSet<ComentarioDisciplinaInforme> ComentariosDisciplinaInforme => Set<ComentarioDisciplinaInforme>();
    public DbSet<NoConformidad> NoConformidades => Set<NoConformidad>();
    public DbSet<AccionCorrectiva> AccionesCorrectivas => Set<AccionCorrectiva>();
    public DbSet<Restriccion> Restricciones => Set<Restriccion>();
    public DbSet<Alerta> Alertas => Set<Alerta>();
    public DbSet<RegistroClima> RegistrosClima => Set<RegistroClima>();
    public DbSet<RegistroAvanceRestriccion> RegistrosAvanceRestriccion => Set<RegistroAvanceRestriccion>();
    public DbSet<PlantillaHistograma> PlantillasHistograma => Set<PlantillaHistograma>();
    public DbSet<ItemHistograma> ItemsHistograma => Set<ItemHistograma>();
    public DbSet<HistogramaReal> HistogramasReales => Set<HistogramaReal>();
    public DbSet<ItemHistogramaReal> ItemsHistogramaReal => Set<ItemHistogramaReal>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<PersonaExterna> PersonasExternas => Set<PersonaExterna>();
    public DbSet<RecursoEquipo> RecursosEquipo => Set<RecursoEquipo>();
    public DbSet<TipoDocumentoControl> TiposDocumentoControl => Set<TipoDocumentoControl>();
    public DbSet<DocumentoControl> DocumentosControl => Set<DocumentoControl>();
    public DbSet<EtapaRevision> EtapasRevision => Set<EtapaRevision>();
    public DbSet<InformeConsolidado> InformesConsolidados => Set<InformeConsolidado>();
    public DbSet<LineaConsolidado> LineasConsolidado => Set<LineaConsolidado>();
    public DbSet<FlujoCajaSemanal> FlujosCajaSemanal => Set<FlujoCajaSemanal>();
    public DbSet<PagoCorteSemanal> PagosCorteSemanal => Set<PagoCorteSemanal>();

    // HSEQ
    public DbSet<ChecklistAuditoria> ChecklistsAuditoria => Set<ChecklistAuditoria>();
    public DbSet<ItemChecklist> ItemsChecklist => Set<ItemChecklist>();
    public DbSet<PPI> PPIs => Set<PPI>();
    public DbSet<EquipoCalibracion> EquiposCalibracion => Set<EquipoCalibracion>();
    public DbSet<DocumentoHSEQ> DocumentosHSEQ => Set<DocumentoHSEQ>();
    public DbSet<HallazgoHSEQ> HallazgosHSEQ => Set<HallazgoHSEQ>();
    public DbSet<AccionHSEQ> AccionesHSEQ => Set<AccionHSEQ>();
    public DbSet<InspeccionSST> InspeccionesSST => Set<InspeccionSST>();
    public DbSet<PermisoTrabajo> PermisosTrabajo => Set<PermisoTrabajo>();
    public DbSet<AnalisisTrabajoSeguro> AnalisisTrabajoSeguro => Set<AnalisisTrabajoSeguro>();
    public DbSet<IncidenteAccidente> IncidentesAccidentes => Set<IncidenteAccidente>();
    public DbSet<EntregaEPP> EntregasEPP => Set<EntregaEPP>();
    public DbSet<Capacitacion> Capacitaciones => Set<Capacitacion>();
    public DbSet<PlanTrabajoHSE> PlanesTrabajoHSE => Set<PlanTrabajoHSE>();
    public DbSet<PlanTrabajoHSEEncabezado> PlanesTrabajoHSEEncabezados => Set<PlanTrabajoHSEEncabezado>();
    public DbSet<PausaActiva> PausasActivas => Set<PausaActiva>();
    public DbSet<RegistroSTC> RegistrosSTC => Set<RegistroSTC>();
    public DbSet<RegistroOTS> RegistrosOTS => Set<RegistroOTS>();
    public DbSet<CapacitacionPlanificada> CapacitacionesPlanificadas => Set<CapacitacionPlanificada>();
    public DbSet<InspeccionAmbiental> InspeccionesAmbientales => Set<InspeccionAmbiental>();
    public DbSet<GestionResiduos> GestionResiduos => Set<GestionResiduos>();
    public DbSet<AspectoImpacto> AspectosImpactos => Set<AspectoImpacto>();
    public DbSet<Derrame> Derrames => Set<Derrame>();
    public DbSet<RegistroFaunaFlora> RegistrosFaunaFlora => Set<RegistroFaunaFlora>();
    public DbSet<Comunidad> Comunidades => Set<Comunidad>();
    public DbSet<ReunionComunitaria> ReunionesComunitarias => Set<ReunionComunitaria>();
    public DbSet<PQRHseq> PQRsHseq => Set<PQRHseq>();
    public DbSet<CompromisoSocial> CompromissosSociales => Set<CompromisoSocial>();
    public DbSet<ContratacionLocal> ContratacionesLocales => Set<ContratacionLocal>();
    public DbSet<CompraLocal> ComprasLocales => Set<CompraLocal>();
    public DbSet<ActaEvidencia> ActasEvidencias => Set<ActaEvidencia>();

    // Matriz de Riesgos IPERV
    public DbSet<InspeccionIA> InspeccionesIA => Set<InspeccionIA>();
    public DbSet<RiesgoIPERV> RiesgosIPERV => Set<RiesgoIPERV>();
    public DbSet<BibliotecaPeligro> BibliotecaPeligros => Set<BibliotecaPeligro>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Proyecto
        modelBuilder.Entity<Proyecto>(e =>
        {
            e.ToTable("Proyectos");
            e.Property(p => p.CapacidadKWp).HasColumnType("decimal(10,2)");
            e.Property(p => p.PresupuestoContractual).HasColumnType("decimal(18,2)");
            e.Property(p => p.Latitud).HasColumnType("decimal(10,7)");
            e.Property(p => p.Longitud).HasColumnType("decimal(10,7)");
            e.Property(p => p.Eliminado).HasDefaultValue(false);
            e.HasQueryFilter(p => !p.Eliminado);
            // Plantas de un proyecto general (Villanueva → VL 1…VL 4). Borrar el general no borra las plantas.
            e.HasOne(p => p.ProyectoGeneral).WithMany(p => p.Plantas)
                .HasForeignKey(p => p.ProyectoGeneralId).OnDelete(DeleteBehavior.SetNull);
        });

        // CronogramaVersion
        modelBuilder.Entity<CronogramaVersion>(e =>
        {
            e.ToTable("CronogramasVersion");
            e.HasOne(v => v.Proyecto)
             .WithMany()
             .HasForeignKey(v => v.ProyectoId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ActividadWBS — auto-referencia con Restrict para evitar ciclos
        modelBuilder.Entity<ActividadWBS>(e =>
        {
            e.ToTable("ActividadesWBS");
            e.Property(p => p.AvancePlanificado).HasColumnType("decimal(5,2)");
            e.Property(p => p.AvanceReal).HasColumnType("decimal(5,2)");
            e.HasOne(a => a.ActividadPadre)
             .WithMany(a => a.SubActividades)
             .HasForeignKey(a => a.ActividadPadreId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(a => a.CronogramaVersion)
             .WithMany(v => v.Actividades)
             .HasForeignKey(a => a.CronogramaVersionId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // RegistroAvanceDiario — múltiples FK a Proyectos, usar Restrict en 2 de 3
        modelBuilder.Entity<RegistroAvanceDiario>(e =>
        {
            e.ToTable("RegistrosAvanceDiario");
            e.Property(p => p.PorcentajeAvance).HasColumnType("decimal(5,2)");
            e.Property(p => p.HorasTrabajadas).HasColumnType("decimal(6,2)");
            e.HasOne(r => r.ActividadWBS)
             .WithMany(a => a.RegistrosAvance)
             .HasForeignKey(r => r.ActividadWBSId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.InformeDiario)
             .WithMany(i => i.RegistrosAvance)
             .HasForeignKey(r => r.InformeDiarioId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // Proyecto — TRM COP/USD con valor por defecto
        modelBuilder.Entity<Proyecto>(e =>
        {
            e.Property(p => p.TasaCambioCOPUSD).HasColumnType("decimal(18,2)").HasDefaultValue(4000m);
        });

        // Partida — jerarquía WBS + propiedad calculada ignorada
        modelBuilder.Entity<Partida>(e =>
        {
            e.ToTable("Partidas");
            e.Property(p => p.CantidadPresupuestada).HasColumnType("decimal(18,4)");
            e.Property(p => p.PrecioUnitario).HasColumnType("decimal(18,2)");
            e.Ignore(p => p.MontoPresupuestado);
            e.Property(p => p.ValorEjecutado).HasColumnType("decimal(18,2)");
            e.Property(p => p.MontoComprometido).HasColumnType("decimal(18,2)").HasDefaultValue(0m);
            e.Property(p => p.MonedaOriginal).HasMaxLength(3).HasDefaultValue("COP");
            e.HasOne(p => p.Padre)
             .WithMany(p => p.SubPartidas)
             .HasForeignKey(p => p.PadreId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // CostoReal — propiedad calculada ignorada
        modelBuilder.Entity<CostoReal>(e =>
        {
            e.ToTable("CostosReales");
            e.Property(p => p.Cantidad).HasColumnType("decimal(18,4)");
            e.Property(p => p.PrecioUnitario).HasColumnType("decimal(18,2)");
            e.Property(p => p.AdjuntoUrl).HasMaxLength(500);
            e.Ignore(p => p.Monto);
        });

        // CompromisoCosto
        modelBuilder.Entity<CompromisoCosto>(e =>
        {
            e.ToTable("CompromisoCostos");
            e.Property(c => c.Valor).HasColumnType("decimal(18,2)");
            e.Property(c => c.Estado).HasConversion<int>();
            e.Property(c => c.Codigo).HasMaxLength(50);
            e.Property(c => c.Proveedor).HasMaxLength(200);
            e.Property(c => c.Prioridad).HasMaxLength(20);
            e.Property(c => c.Moneda).HasMaxLength(3);
            e.Property(c => c.DescripcionServicio).HasMaxLength(500);
            e.Property(c => c.NumeroFactura).HasMaxLength(100);
            e.Property(c => c.ValorFactura).HasColumnType("decimal(18,2)");
            e.Property(c => c.SaldoPorPagar).HasColumnType("decimal(18,2)");
            e.Property(c => c.ValorPagado).HasColumnType("decimal(18,2)");
            e.Property(c => c.Origen).HasMaxLength(20).HasDefaultValue("Manual");
            e.Property(c => c.Grupo).HasMaxLength(20).HasDefaultValue("OC");
            e.Property(c => c.ClaveTesoreria).HasMaxLength(400);
            e.HasMany(c => c.Hitos).WithOne(h => h.CompromisoCosto)
             .HasForeignKey(h => h.CompromisoCostoId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(c => c.Proyecto).WithMany()
             .HasForeignKey(c => c.ProyectoId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(c => c.Partida).WithMany()
             .HasForeignKey(c => c.PartidaId).IsRequired(false).OnDelete(DeleteBehavior.SetNull);
        });

        // HitoCompromiso
        modelBuilder.Entity<HitoCompromiso>(e =>
        {
            e.ToTable("HitosCompromiso");
            e.Property(h => h.Periodo).HasMaxLength(120);
            e.Property(h => h.Codigo).HasMaxLength(20);
            e.Property(h => h.Descripcion).HasMaxLength(400);
            e.Property(h => h.Detalle).HasMaxLength(300);
            e.Property(h => h.Documento).HasMaxLength(120);
            foreach (var campo in new[] { nameof(HitoCompromiso.Subtotal), nameof(HitoCompromiso.Iva), nameof(HitoCompromiso.Importe),
                                          nameof(HitoCompromiso.RetFuente), nameof(HitoCompromiso.RetIca), nameof(HitoCompromiso.TotalPagar) })
                e.Property(campo).HasColumnType("decimal(18,2)");
        });

        // AsignacionTesoreria
        modelBuilder.Entity<AsignacionTesoreria>(e =>
        {
            e.ToTable("AsignacionesTesoreria");
            e.Property(a => a.Tipo).HasMaxLength(20);
            e.Property(a => a.Clave).HasMaxLength(600);
            e.Property(a => a.Valor).HasMaxLength(100);
            e.HasIndex(a => new { a.ProyectoId, a.Tipo, a.Clave }).IsUnique();
        });

        // ComentarioDisciplinaInforme (comentarios por disciplina al final del informe diario)
        modelBuilder.Entity<ComentarioDisciplinaInforme>(e =>
        {
            e.ToTable("ComentariosDisciplinaInforme");
            e.Property(x => x.Clave).HasMaxLength(50);
            e.Property(x => x.Titulo).HasMaxLength(120);
            e.HasIndex(x => new { x.InformeDiarioId, x.Clave }).IsUnique();
            e.HasOne(x => x.InformeDiario).WithMany().HasForeignKey(x => x.InformeDiarioId).OnDelete(DeleteBehavior.Cascade);
        });

        // CategoriaCurvaS (categorías con peso para la Curva S)
        modelBuilder.Entity<CategoriaCurvaS>(e =>
        {
            e.ToTable("CategoriasCurvaS");
            e.Property(x => x.Nombre).HasMaxLength(150);
            e.Property(x => x.Incluye).HasMaxLength(1000);
            e.Property(x => x.Excluye).HasMaxLength(1000);
            e.Property(x => x.Peso).HasColumnType("decimal(6,2)");
            e.HasIndex(x => new { x.ProyectoId, x.Orden });
            e.HasOne(x => x.Proyecto).WithMany().HasForeignKey(x => x.ProyectoId).OnDelete(DeleteBehavior.Cascade);
        });

        // PuntoCurvaReal (histórico de la Curva S real cargado desde el informe interno)
        modelBuilder.Entity<PuntoCurvaReal>(e =>
        {
            e.ToTable("PuntosCurvaReal");
            e.Property(x => x.PorcentajeReal).HasColumnType("decimal(6,2)");
            e.Property(x => x.Origen).HasMaxLength(200);
            e.HasIndex(x => new { x.ProyectoId, x.SoloConstruccion, x.Fecha }).IsUnique();
            e.HasOne(x => x.Proyecto).WithMany().HasForeignKey(x => x.ProyectoId).OnDelete(DeleteBehavior.Cascade);
        });

        // ── Módulo Compromisos (actas de reunión) ────────────────────────────
        modelBuilder.Entity<ActaReunion>(e =>
        {
            e.ToTable("ActasReunion");
            e.Property(x => x.Codigo).HasMaxLength(150);
            e.HasIndex(x => x.Codigo).IsUnique();
            e.Property(x => x.Estado).HasConversion<int>();
            e.Property(x => x.FechaTexto).HasMaxLength(200);
            e.Property(x => x.ProyectoTexto).HasMaxLength(300);
            e.Property(x => x.Area).HasMaxLength(50);
            e.Property(x => x.Asunto).HasMaxLength(500);
            e.Property(x => x.Modalidad).HasMaxLength(150);
            e.Property(x => x.Hora).HasMaxLength(150);
            e.Property(x => x.ActaAnteriorCodigo).HasMaxLength(150);
            e.Property(x => x.FuenteUrl).HasMaxLength(600);
            e.Property(x => x.Origen).HasMaxLength(20);
            e.Property(x => x.Eliminado).HasDefaultValue(false);
            e.HasQueryFilter(x => !x.Eliminado);
            e.HasOne(x => x.ProyectoActa).WithMany().HasForeignKey(x => x.ProyectoActaId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<CompromisoReunion>(e =>
        {
            e.ToTable("CompromisosReunion");
            e.Property(x => x.IdOrigen).HasMaxLength(170);
            e.HasIndex(x => x.IdOrigen).IsUnique();
            e.Property(x => x.Estado).HasConversion<int>();
            e.Property(x => x.Tipo).HasConversion<int>();
            e.Property(x => x.Texto).HasMaxLength(3000);
            e.Property(x => x.Responsable).HasMaxLength(400);
            e.Property(x => x.ResponsablePrincipal).HasMaxLength(200);
            e.Property(x => x.Empresa).HasMaxLength(200);
            e.Property(x => x.FechaTexto).HasMaxLength(400);
            e.Property(x => x.Categoria).HasMaxLength(100);
            e.Property(x => x.NotaCierre).HasMaxLength(2000);
            e.Property(x => x.CerradoPor).HasMaxLength(200);
            e.Property(x => x.ObservacionSeguimiento).HasMaxLength(2000);
            e.Property(x => x.ContinuidadDeOrigen).HasMaxLength(170);
            e.Property(x => x.ProyectoTexto).HasMaxLength(300);
            e.Property(x => x.Area).HasMaxLength(50);
            e.Property(x => x.EditadoPor).HasMaxLength(200);
            e.Property(x => x.Eliminado).HasDefaultValue(false);
            e.HasQueryFilter(x => !x.Eliminado);
            e.HasOne(x => x.ActaReunion).WithMany(a => a.Compromisos).HasForeignKey(x => x.ActaReunionId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.ContinuidadDe).WithMany().HasForeignKey(x => x.ContinuidadDeId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<ActualizacionCompromisoReunion>(e =>
        {
            e.ToTable("ActualizacionesCompromisoReunion");
            e.Property(x => x.Autor).HasMaxLength(200);
            e.Property(x => x.TipoActualizacion).HasMaxLength(50);
            e.Property(x => x.EstadoAnterior).HasMaxLength(30);
            e.Property(x => x.EstadoNuevo).HasMaxLength(30);
            e.Property(x => x.Observacion).HasMaxLength(3000);
            e.Property(x => x.ActaReferencia).HasMaxLength(150);
            e.Property(x => x.Origen).HasMaxLength(20);
            e.HasOne(x => x.CompromisoReunion).WithMany(c => c.Actualizaciones).HasForeignKey(x => x.CompromisoReunionId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ComentarioActaReunion>(e =>
        {
            e.ToTable("ComentariosActaReunion");
            e.Property(x => x.Texto).HasMaxLength(3000);
            e.Property(x => x.Autor).HasMaxLength(200);
            e.Property(x => x.AtendidoPor).HasMaxLength(200);
            e.Property(x => x.IdOrigen).HasMaxLength(100);
            e.HasOne(x => x.ActaReunion).WithMany(a => a.Comentarios).HasForeignKey(x => x.ActaReunionId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ArchivoActaReunion>(e =>
        {
            e.ToTable("ArchivosActaReunion");
            e.Property(x => x.Tipo).HasConversion<int>();
            e.Property(x => x.Filename).HasMaxLength(300);
            e.HasIndex(x => new { x.ActaReunionId, x.Tipo }).IsUnique();
            e.HasOne(x => x.ActaReunion).WithMany(a => a.Archivos).HasForeignKey(x => x.ActaReunionId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RegistroSeguimientoActa>(e =>
        {
            e.ToTable("RegistrosSeguimientoActa");
            e.Property(x => x.IdOrigen).HasMaxLength(150);
            e.HasIndex(x => x.IdOrigen).IsUnique();
            e.Property(x => x.ProyectoTexto).HasMaxLength(300);
            e.Property(x => x.Tema).HasMaxLength(600);
            e.Property(x => x.Accion).HasMaxLength(2000);
            e.Property(x => x.EstadoRegistro).HasMaxLength(100);
            e.Property(x => x.Evidencia).HasMaxLength(2000);
            e.Property(x => x.ConfirmadoPor).HasMaxLength(200);
        });

        modelBuilder.Entity<ProyectoActa>(e =>
        {
            e.ToTable("ProyectosActa");
            e.Property(x => x.Nombre).HasMaxLength(200);
            e.Property(x => x.Codigo).HasMaxLength(50);
            e.Property(x => x.IdOrigen).HasMaxLength(100);
            e.HasOne(x => x.Proyecto).WithMany().HasForeignKey(x => x.ProyectoId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<LoteImportacionActas>(e =>
        {
            e.ToTable("LotesImportacionActas");
            e.Property(x => x.Archivo).HasMaxLength(300);
            e.Property(x => x.Usuario).HasMaxLength(200);
        });

        // CorteFlujoTesoreria — copia del flujo semanal de cada importación de tesorería
        modelBuilder.Entity<CorteFlujoTesoreria>(e =>
        {
            e.ToTable("CortesFlujoTesoreria");
            e.Property(x => x.Archivo).HasMaxLength(250);
            e.Property(x => x.PagosCOP).HasColumnType("decimal(18,2)");
            e.Property(x => x.PagosUSD).HasColumnType("decimal(18,2)");
            e.HasIndex(x => new { x.ProyectoId, x.FechaCorte, x.Semana }).IsUnique();
            e.HasOne(x => x.Proyecto).WithMany().HasForeignKey(x => x.ProyectoId).OnDelete(DeleteBehavior.Cascade);
        });

        // ===== C3 · Avance de facturación =====
        modelBuilder.Entity<ContratoFacturacion>(e =>
        {
            e.ToTable("ContratosFacturacion");
            e.Property(x => x.Nombre).HasMaxLength(150);
            e.Property(x => x.NumeroContrato).HasMaxLength(100);
            e.Property(x => x.Moneda).HasMaxLength(3);
            e.Property(x => x.Cliente).HasMaxLength(150);
            e.Property(x => x.ValorVenta).HasColumnType("decimal(20,2)");
            foreach (var p in new[] { nameof(ContratoFacturacion.PctAnticipo), nameof(ContratoFacturacion.PctAvanceObra),
                         nameof(ContratoFacturacion.PctCulminacionMecanica), nameof(ContratoFacturacion.PctCulminacionSustancial),
                         nameof(ContratoFacturacion.PctAceptacionProvisional), nameof(ContratoFacturacion.PctIva),
                         nameof(ContratoFacturacion.PctAdministracion), nameof(ContratoFacturacion.PctImprevistos),
                         nameof(ContratoFacturacion.PctUtilidad) })
                e.Property(p).HasColumnType("decimal(9,4)");
            e.HasQueryFilter(x => !x.Eliminado);
            e.HasIndex(x => x.ProyectoId);
            e.HasOne(x => x.Proyecto).WithMany().HasForeignKey(x => x.ProyectoId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<ItemFacturacion>(e =>
        {
            e.ToTable("ItemsFacturacion");
            e.Property(x => x.Codigo).HasMaxLength(50);
            e.Property(x => x.Nombre).HasMaxLength(300);
            e.Property(x => x.Valor).HasColumnType("decimal(20,2)");
            e.Property(x => x.Regimen).HasConversion<int>();
            e.Property(x => x.ActividadesWbs).HasMaxLength(2000);
            e.HasOne(x => x.Contrato).WithMany(c => c.Items).HasForeignKey(x => x.ContratoFacturacionId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<CorteFacturacion>(e =>
        {
            e.ToTable("CortesFacturacion");
            e.Property(x => x.Tipo).HasConversion<int>();
            e.Property(x => x.Estado).HasConversion<int>();
            e.Property(x => x.ActaGeneradaPor).HasMaxLength(200);
            e.Property(x => x.NumeroFactura).HasMaxLength(60);
            e.Property(x => x.FacturaRegistradaPor).HasMaxLength(200);
            e.Property(x => x.Observaciones).HasMaxLength(2000);
            foreach (var p in new[] { nameof(CorteFacturacion.BaseAvance), nameof(CorteFacturacion.BaseHitos), nameof(CorteFacturacion.ValorAiu),
                         nameof(CorteFacturacion.ValorIva), nameof(CorteFacturacion.Amortizacion), nameof(CorteFacturacion.Total) })
                e.Property(p).HasColumnType("decimal(20,2)");
            e.HasIndex(x => new { x.ContratoFacturacionId, x.Tipo, x.FechaCorte }).IsUnique();
            e.HasOne(x => x.Contrato).WithMany(c => c.Cortes).HasForeignKey(x => x.ContratoFacturacionId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<DetalleCorteFacturacion>(e =>
        {
            e.ToTable("DetallesCorteFacturacion");
            e.Property(x => x.PctPlaneado).HasColumnType("decimal(9,4)");
            e.Property(x => x.PctCronograma).HasColumnType("decimal(9,4)");
            e.Property(x => x.PctReal).HasColumnType("decimal(9,4)");
            e.Property(x => x.PctAnterior).HasColumnType("decimal(9,4)");
            e.Property(x => x.Monto).HasColumnType("decimal(20,2)");
            e.Property(x => x.AjustadoPor).HasMaxLength(200);
            e.HasIndex(x => new { x.CorteFacturacionId, x.ItemFacturacionId }).IsUnique();
            e.HasOne(x => x.Corte).WithMany(c => c.Detalles).HasForeignKey(x => x.CorteFacturacionId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Item).WithMany().HasForeignKey(x => x.ItemFacturacionId).OnDelete(DeleteBehavior.Restrict);
        });

        // ===== Archivos subidos (antes en wwwroot/uploads, que Cloud Run borra en cada despliegue) =====
        modelBuilder.Entity<ArchivoAlmacenado>(e =>
        {
            e.ToTable("ArchivosAlmacenados");
            e.HasIndex(x => x.Clave).IsUnique();
            e.Property(x => x.NombreArchivo).HasMaxLength(260);
            e.Property(x => x.MimeType).HasMaxLength(150);
            e.Property(x => x.Categoria).HasMaxLength(50);
            e.Property(x => x.SubidoPor).HasMaxLength(200);
            e.HasIndex(x => new { x.Categoria, x.ProyectoId });
        });

        // ===== Cantidades del cronograma (control de cantidades) =====
        modelBuilder.Entity<EquivalenciaCantidad>(e =>
        {
            e.ToTable("EquivalenciasCantidad");
            e.Property(x => x.ClaveFila).HasMaxLength(600);
            e.Property(x => x.CodigoWBS).HasMaxLength(50);
            e.Property(x => x.AsignadoPor).HasMaxLength(200);
            e.HasIndex(x => new { x.ProyectoId, x.ClaveFila }).IsUnique();
            e.HasOne(x => x.Proyecto).WithMany().HasForeignKey(x => x.ProyectoId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<CambioCantidadActividad>(e =>
        {
            e.ToTable("CambiosCantidadActividad");
            e.Property(x => x.CodigoWBS).HasMaxLength(50);
            e.Property(x => x.CantidadAnterior).HasColumnType("decimal(18,4)");
            e.Property(x => x.CantidadNueva).HasColumnType("decimal(18,4)");
            e.Property(x => x.AvanceAnterior).HasColumnType("decimal(9,4)");
            e.Property(x => x.AvanceNuevo).HasColumnType("decimal(9,4)");
            e.Property(x => x.UnidadAnterior).HasMaxLength(30);
            e.Property(x => x.UnidadNueva).HasMaxLength(30);
            e.Property(x => x.Fuente).HasMaxLength(30);
            e.Property(x => x.Origen).HasMaxLength(20);
            e.Property(x => x.Regla).HasMaxLength(20);
            e.Property(x => x.Archivo).HasMaxLength(260);
            e.Property(x => x.FilasExcel).HasMaxLength(2000);
            e.Property(x => x.RevisionIngenieria).HasMaxLength(60);
            e.Property(x => x.RevisionConstruccion).HasMaxLength(60);
            e.Property(x => x.Motivo).HasMaxLength(1000);
            e.Property(x => x.Usuario).HasMaxLength(200);
            e.HasIndex(x => new { x.ProyectoId, x.CodigoWBS });
            e.HasOne(x => x.Proyecto).WithMany().HasForeignKey(x => x.ProyectoId).OnDelete(DeleteBehavior.Cascade);
        });

        // ===== Permisos por usuario =====
        modelBuilder.Entity<ProyectoUsuario>(e =>
        {
            e.ToTable("ProyectosUsuario");
            e.Property(x => x.UsuarioId).HasMaxLength(450);
            e.HasIndex(x => new { x.UsuarioId, x.ProyectoId }).IsUnique();
            e.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Proyecto).WithMany().HasForeignKey(x => x.ProyectoId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PermisoUsuario>(e =>
        {
            e.ToTable("PermisosUsuario");
            e.Property(x => x.UsuarioId).HasMaxLength(450);
            e.Property(x => x.Modulo).HasMaxLength(50);
            e.Property(x => x.Nivel).HasConversion<int>();
            e.HasIndex(x => new { x.UsuarioId, x.ProyectoId, x.Modulo }).IsUnique().AreNullsDistinct(false);
            e.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Proyecto).WithMany().HasForeignKey(x => x.ProyectoId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PerfilAcceso>(e =>
        {
            e.ToTable("PerfilesAcceso");
            e.Property(x => x.Nombre).HasMaxLength(100);
            e.Property(x => x.Descripcion).HasMaxLength(300);
            e.HasIndex(x => x.Nombre).IsUnique();
        });

        modelBuilder.Entity<PermisoPerfil>(e =>
        {
            e.ToTable("PermisosPerfil");
            e.Property(x => x.Modulo).HasMaxLength(50);
            e.Property(x => x.Nivel).HasConversion<int>();
            e.HasIndex(x => new { x.PerfilAccesoId, x.Modulo }).IsUnique();
            e.HasOne(x => x.Perfil).WithMany(p => p.Permisos).HasForeignKey(x => x.PerfilAccesoId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<BitacoraAcceso>(e =>
        {
            e.ToTable("BitacoraAccesos");
            e.Property(x => x.Autor).HasMaxLength(150);
            e.Property(x => x.UsuarioAfectado).HasMaxLength(150);
            e.Property(x => x.Accion).HasMaxLength(100);
            e.Property(x => x.Detalle).HasMaxLength(4000);
            e.HasIndex(x => x.FechaCreacion);
        });

        // ===== Helvis (asistente de WhatsApp) =====
        modelBuilder.Entity<ContactoHelvis>(e =>
        {
            e.ToTable("ContactosHelvis");
            e.Property(x => x.Nombre).HasMaxLength(150);
            e.Property(x => x.Telefono).HasMaxLength(20);
            e.Property(x => x.Cargo).HasMaxLength(100);
            e.Property(x => x.Email).HasMaxLength(150);
            e.Property(x => x.MotivoPausa).HasMaxLength(300);
            e.Property(x => x.Flujo).HasMaxLength(30);
            e.Property(x => x.FlujoPaso).HasMaxLength(30);
            e.Property(x => x.OpcionPendiente).HasMaxLength(30);
            e.Property(x => x.Notas).HasMaxLength(1000);
            e.HasIndex(x => x.Telefono).IsUnique();
        });

        modelBuilder.Entity<ContactoHelvisProyecto>(e =>
        {
            e.ToTable("ContactoHelvisProyectos");
            e.HasIndex(x => new { x.ContactoHelvisId, x.ProyectoId }).IsUnique();
            e.HasOne(x => x.Contacto).WithMany(c => c.Proyectos).HasForeignKey(x => x.ContactoHelvisId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Proyecto).WithMany().HasForeignKey(x => x.ProyectoId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MensajeHelvis>(e =>
        {
            e.ToTable("MensajesHelvis");
            e.Property(x => x.Telefono).HasMaxLength(20);
            e.Property(x => x.WaMessageId).HasMaxLength(128);
            e.Property(x => x.Tipo).HasMaxLength(30);
            e.Property(x => x.OpcionId).HasMaxLength(64);
            e.Property(x => x.Estado).HasMaxLength(20);
            e.Property(x => x.DetalleError).HasMaxLength(1000);
            e.HasIndex(x => x.WaMessageId).IsUnique().HasFilter("\"WaMessageId\" IS NOT NULL");
            e.HasIndex(x => new { x.Telefono, x.FechaCreacion });
            e.HasOne(x => x.Contacto).WithMany().HasForeignKey(x => x.ContactoHelvisId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<AsignacionHelvis>(e =>
        {
            e.ToTable("AsignacionesHelvis");
            e.Property(x => x.Frente).HasMaxLength(100);
            e.Property(x => x.Notas).HasMaxLength(500);
            e.HasIndex(x => new { x.ContactoHelvisId, x.ActividadWBSId }).IsUnique();
            e.HasOne(x => x.Contacto).WithMany().HasForeignKey(x => x.ContactoHelvisId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Actividad).WithMany().HasForeignKey(x => x.ActividadWBSId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ReporteAvanceHelvis>(e =>
        {
            e.ToTable("ReportesAvanceHelvis");
            e.Property(x => x.Estado).HasMaxLength(20);
            e.Property(x => x.Paso).HasMaxLength(30);
            e.Property(x => x.TextoOriginal).HasMaxLength(2000);
            e.Property(x => x.Motivo).HasMaxLength(1000);
            e.Property(x => x.Observaciones).HasMaxLength(2000);
            e.HasIndex(x => new { x.ContactoHelvisId, x.Estado });
            e.HasIndex(x => new { x.ProyectoId, x.FechaTrabajo });
            e.HasOne(x => x.Contacto).WithMany().HasForeignKey(x => x.ContactoHelvisId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Actividad).WithMany().HasForeignKey(x => x.ActividadWBSId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<FotoHelvis>(e =>
        {
            e.ToTable("FotosHelvis");
            e.Property(x => x.WaMediaId).HasMaxLength(128);
            e.Property(x => x.MimeType).HasMaxLength(60);
            e.Property(x => x.Descripcion).HasMaxLength(1000);
            e.HasIndex(x => x.InformeDiarioId);
            e.HasIndex(x => x.ReporteAvanceHelvisId);
            e.HasOne(x => x.Contacto).WithMany().HasForeignKey(x => x.ContactoHelvisId).OnDelete(DeleteBehavior.SetNull);
        });

        // PersonalHistogramaMes
        modelBuilder.Entity<PersonalHistogramaMes>(e =>
        {
            e.ToTable("PersonalHistogramaMeses");
            e.Property(x => x.Tipo).HasMaxLength(20);
            e.Property(x => x.Cargo).HasMaxLength(150);
            e.Property(x => x.Cantidad).HasColumnType("decimal(10,2)");
            e.Property(x => x.CantidadNomina).HasColumnType("decimal(10,2)");
            e.HasIndex(x => new { x.ProyectoId, x.Tipo, x.Anio, x.Mes });
            e.HasOne(x => x.Proyecto).WithMany().HasForeignKey(x => x.ProyectoId).OnDelete(DeleteBehavior.Cascade);
        });

        // MapeoCodigoTesoreria
        modelBuilder.Entity<MapeoCodigoTesoreria>(e =>
        {
            e.ToTable("MapeosCodigoTesoreria");
            e.Property(x => x.CodigoTesoreria).HasMaxLength(20);
            e.Property(x => x.Rubro).HasMaxLength(20);
            e.HasIndex(x => x.CodigoTesoreria).IsUnique();
        });

        // LineaBOM
        modelBuilder.Entity<LineaBOM>(e =>
        {
            e.ToTable("LineasBOM");
            e.Property(x => x.Codigo).HasMaxLength(20);
            e.Property(x => x.Fuente).HasMaxLength(30);
            e.Property(x => x.Concepto).HasMaxLength(20);
            e.Property(x => x.Descripcion).HasMaxLength(300);
            e.Property(x => x.Unidad).HasMaxLength(50);
            e.Property(x => x.MonedaCosto).HasMaxLength(3);
            e.Property(x => x.CantidadBOM).HasColumnType("decimal(18,2)");
            e.Property(x => x.CostoUnitarioBOM).HasColumnType("decimal(18,2)");
            e.Property(x => x.CostoTotalBOM).HasColumnType("decimal(18,2)");
            e.Property(x => x.CantidadReal).HasColumnType("decimal(18,2)");
            e.Property(x => x.ValorReal).HasColumnType("decimal(18,2)");
            e.HasIndex(x => new { x.ProyectoId, x.Codigo });
            e.HasOne(x => x.Proyecto).WithMany()
             .HasForeignKey(x => x.ProyectoId).OnDelete(DeleteBehavior.Restrict);
        });

        // FlujoCajaExclusion
        modelBuilder.Entity<FlujoCajaExclusion>(e =>
        {
            e.ToTable("FlujoCajaExclusiones");
            e.Property(x => x.Moneda).HasMaxLength(3);
            e.HasIndex(x => new { x.ProyectoId, x.PartidaId, x.Moneda }).IsUnique();
            e.HasOne(x => x.Proyecto).WithMany()
             .HasForeignKey(x => x.ProyectoId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Partida).WithMany()
             .HasForeignKey(x => x.PartidaId).OnDelete(DeleteBehavior.Cascade);
        });

        // PagoCorteSemanal
        modelBuilder.Entity<PagoCorteSemanal>(e =>
        {
            e.ToTable("PagosCorteSemanal");
            e.Property(p => p.Monto).HasColumnType("decimal(18,2)");
            e.Property(p => p.Moneda).HasMaxLength(3).HasDefaultValue("COP");
            e.Property(p => p.Descripcion).HasMaxLength(500);
            e.Property(p => p.NumeroFactura).HasMaxLength(100);
            e.Property(p => p.Proveedor).HasMaxLength(200);
            e.HasOne(p => p.Proyecto).WithMany(pr => pr.PagosCorteSemanal)
             .HasForeignKey(p => p.ProyectoId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(p => p.Partida).WithMany(pa => pa.PagosCorteSemanal)
             .HasForeignKey(p => p.PartidaId).OnDelete(DeleteBehavior.Restrict);
        });

        // RegistroClima
        modelBuilder.Entity<RegistroClima>(e =>
        {
            e.ToTable("RegistrosClima");
            e.Property(p => p.TemperaturaMaxima).HasColumnType("decimal(5,2)");
            e.Property(p => p.TemperaturaMinima).HasColumnType("decimal(5,2)");
            e.Property(p => p.HumedadRelativa).HasColumnType("decimal(5,2)");
            e.Property(p => p.VelocidadViento).HasColumnType("decimal(6,2)");
            e.Property(p => p.PrecipitacionMm).HasColumnType("decimal(8,2)");
            e.Property(p => p.HorasDisponiblesTrabajar).HasColumnType("decimal(4,2)");
            e.HasOne(c => c.InformeDiario)
             .WithMany(i => i.RegistrosClima)
             .HasForeignKey(c => c.InformeDiarioId)
             .OnDelete(DeleteBehavior.NoAction);
        });

        // InformeDiario — auto-referencia + unique constraint ProyectoId+Fecha
        modelBuilder.Entity<InformeDiario>(e =>
        {
            e.ToTable("InformesDiarios");
            e.HasIndex(i => new { i.ProyectoId, i.Fecha }).IsUnique();
            e.HasOne(i => i.InformeDiarioAnterior)
             .WithMany()
             .HasForeignKey(i => i.InformeDiarioAnteriorId)
             .OnDelete(DeleteBehavior.NoAction);
        });

        // RegistroAvanceDiario — columnas decimales nuevas
        modelBuilder.Entity<RegistroAvanceDiario>(e =>
        {
            e.Property(r => r.CantidadEjecutadaDia).HasColumnType("decimal(18,4)");
            e.Property(r => r.AvanceEsperado).HasColumnType("decimal(5,2)");
            e.Property(r => r.AvanceAcumulado).HasColumnType("decimal(5,2)");
            e.Property(r => r.Desviacion).HasColumnType("decimal(5,2)");
            e.Property(r => r.HorasAfectadasClima).HasColumnType("decimal(6,2)");
        });

        // ActividadWBS — columnas decimales nuevas
        modelBuilder.Entity<ActividadWBS>(e =>
        {
            e.Property(a => a.CantidadTotal).HasColumnType("decimal(18,4)");
            e.Property(a => a.CantidadEjecutadaAcumulada).HasColumnType("decimal(18,4)");
        });

        // M:N — claves compuestas
        modelBuilder.Entity<RegistroAvanceRestriccion>(e =>
        {
            e.ToTable("RegistrosAvanceRestriccion");
            e.HasKey(r => new { r.RegistroAvanceDiarioId, r.RestriccionId });
            e.HasOne(r => r.RegistroAvanceDiario)
             .WithMany(rd => rd.RestriccionesRelacionadas)
             .HasForeignKey(r => r.RegistroAvanceDiarioId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(r => r.Restriccion)
             .WithMany()
             .HasForeignKey(r => r.RestriccionId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // Nombres de tablas para las demás entidades
        modelBuilder.Entity<Fotografia>().ToTable("Fotografias");
        modelBuilder.Entity<Documento>(e =>
        {
            e.ToTable("Documentos");
            e.Property(d => d.Disciplina).HasConversion<int>();
        });
        modelBuilder.Entity<VersionDocumento>().ToTable("VersionesDocumento");
        modelBuilder.Entity<ResponsableAreaDocumento>(e =>
        {
            e.ToTable("ResponsablesAreaDocumento");
            e.HasIndex(r => new { r.ProyectoId, r.Area }).IsUnique();
            e.HasOne(r => r.Proyecto).WithMany().HasForeignKey(r => r.ProyectoId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<NoConformidad>().ToTable("NoConformidades");
        modelBuilder.Entity<AccionCorrectiva>().ToTable("AccionesCorrectivas");
        modelBuilder.Entity<Restriccion>().ToTable("Restricciones");
        modelBuilder.Entity<Alerta>().ToTable("Alertas");

        // Control de Ingreso — Proveedores, Recursos, Personas y Documentos con vencimiento
        modelBuilder.Entity<Proveedor>(e =>
        {
            e.ToTable("Proveedores");
            e.HasOne(p => p.Proyecto)
             .WithMany(pr => pr.Proveedores)
             .HasForeignKey(p => p.ProyectoId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PersonaExterna>(e =>
        {
            e.ToTable("PersonasExternas");
            e.HasOne(p => p.Proyecto)
             .WithMany(pr => pr.PersonasExternas)
             .HasForeignKey(p => p.ProyectoId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(p => p.Proveedor)
             .WithMany(pv => pv.Personas)
             .HasForeignKey(p => p.ProveedorId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RecursoEquipo>(e =>
        {
            e.ToTable("RecursosEquipo");
            e.HasOne(r => r.Proyecto)
             .WithMany(pr => pr.RecursosEquipo)
             .HasForeignKey(r => r.ProyectoId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(r => r.Proveedor)
             .WithMany(pv => pv.Recursos)
             .HasForeignKey(r => r.ProveedorId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.ConductorOperador)
             .WithMany()
             .HasForeignKey(r => r.ConductorOperadorId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TipoDocumentoControl>().ToTable("TiposDocumentoControl");

        modelBuilder.Entity<DocumentoControl>(e =>
        {
            e.ToTable("DocumentosControl");
            e.HasOne(d => d.Proyecto)
             .WithMany(pr => pr.DocumentosControl)
             .HasForeignKey(d => d.ProyectoId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(d => d.TipoDocumentoControl)
             .WithMany()
             .HasForeignKey(d => d.TipoDocumentoControlId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(d => d.PersonaExterna)
             .WithMany(p => p.Documentos)
             .HasForeignKey(d => d.PersonaExternaId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(d => d.RecursoEquipo)
             .WithMany(r => r.Documentos)
             .HasForeignKey(d => d.RecursoEquipoId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(d => d.Proveedor)
             .WithMany(pv => pv.Documentos)
             .HasForeignKey(d => d.ProveedorId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EtapaRevision>(e =>
        {
            e.ToTable("EtapasRevision");
            e.HasIndex(x => new { x.RecursoEquipoId, x.Etapa }).IsUnique();
            e.HasOne(x => x.RecursoEquipo)
             .WithMany(r => r.Etapas)
             .HasForeignKey(x => x.RecursoEquipoId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // Histogramas
        modelBuilder.Entity<PlantillaHistograma>(e =>
        {
            e.ToTable("PlantillasHistograma");
            e.HasMany(p => p.Items)
             .WithOne(i => i.PlantillaHistograma)
             .HasForeignKey(i => i.PlantillaHistogramaId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ItemHistograma>(e =>
        {
            e.ToTable("ItemsHistograma");
            e.Property(i => i.Mes1).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes2).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes3).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes4).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes5).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes6).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes7).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes8).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes9).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes10).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes11).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes12).HasColumnType("decimal(10,2)");
        });

        // HistogramaReal
        modelBuilder.Entity<HistogramaReal>(e =>
        {
            e.ToTable("HistogramasReales");
            e.HasMany(h => h.Items)
             .WithOne(i => i.HistogramaReal)
             .HasForeignKey(i => i.HistogramaRealId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ItemHistogramaReal>(e =>
        {
            e.ToTable("ItemsHistogramaReal");
            e.Property(i => i.Mes1).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes2).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes3).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes4).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes5).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes6).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes7).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes8).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes9).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes10).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes11).HasColumnType("decimal(10,2)");
            e.Property(i => i.Mes12).HasColumnType("decimal(10,2)");
        });

        // HSEQ
        modelBuilder.Entity<ChecklistAuditoria>(e =>
        {
            e.ToTable("ChecklistsAuditoria");
            e.Property(c => c.PorcentajeCumplimiento).HasColumnType("decimal(5,2)");
            e.Property(c => c.EstadoAuditoria).HasConversion<int>();
            e.Property(c => c.UsuarioId).HasMaxLength(450);
            e.Property(c => c.NormaISO).HasMaxLength(100);
            e.Property(c => c.ProcesoArea).HasMaxLength(200);
            e.Property(c => c.TipoNorma).HasConversion<int>();
            e.Property(c => c.TipoAuditoria).HasConversion<int>();
            e.HasOne(c => c.Proyecto).WithMany()
             .HasForeignKey(c => c.ProyectoId).IsRequired(false).OnDelete(DeleteBehavior.SetNull);
            e.HasMany(c => c.Items).WithOne(i => i.ChecklistAuditoria)
             .HasForeignKey(i => i.ChecklistAuditoriaId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<ItemChecklist>(e =>
        {
            e.ToTable("ItemsChecklist");
            e.Property(i => i.Puntaje).HasColumnType("decimal(5,2)");
            e.Property(i => i.Clausula).HasMaxLength(20);
            e.Property(i => i.TituloClausula).HasMaxLength(200);
            e.Property(i => i.EvidenciaUrl).HasMaxLength(500);
            e.Property(i => i.Responsable).HasMaxLength(200);
            e.Property(i => i.Seguimiento).HasConversion<int>();
            e.Property(i => i.Estado).HasConversion<int>();
        });
        modelBuilder.Entity<PPI>().ToTable("PPIs");
        modelBuilder.Entity<EquipoCalibracion>(e =>
        {
            e.ToTable("EquiposCalibracion");
            e.Ignore(eq => eq.Estado);
        });
        modelBuilder.Entity<DocumentoHSEQ>().ToTable("DocumentosHSEQ");
        modelBuilder.Entity<HallazgoHSEQ>(e =>
        {
            e.ToTable("HallazgosHSEQ");
            e.HasMany(h => h.Acciones).WithOne(a => a.HallazgoHSEQ)
             .HasForeignKey(a => a.HallazgoHSEQId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<AccionHSEQ>().ToTable("AccionesHSEQ");
        modelBuilder.Entity<InspeccionSST>().ToTable("InspeccionesSST");
        modelBuilder.Entity<PermisoTrabajo>().ToTable("PermisosTrabajo");
        modelBuilder.Entity<AnalisisTrabajoSeguro>().ToTable("AnalisisTrabajoSeguro");
        modelBuilder.Entity<IncidenteAccidente>().ToTable("IncidentesAccidentes");
        modelBuilder.Entity<EntregaEPP>().ToTable("EntregasEPP");
        modelBuilder.Entity<Capacitacion>(e =>
        {
            e.ToTable("Capacitaciones");
            e.Property(c => c.DuracionHoras).HasColumnType("decimal(6,2)");
        });
        modelBuilder.Entity<PlanTrabajoHSE>().ToTable("PlanesTrabajoHSE");
        modelBuilder.Entity<PlanTrabajoHSEEncabezado>().ToTable("PlanesTrabajoHSEEncabezados");
        modelBuilder.Entity<PausaActiva>().ToTable("PausasActivas");
        modelBuilder.Entity<RegistroSTC>().ToTable("RegistrosSTC");
        modelBuilder.Entity<RegistroOTS>().ToTable("RegistrosOTS");
        modelBuilder.Entity<CapacitacionPlanificada>(e =>
        {
            e.ToTable("CapacitacionesPlanificadas");
            e.Property(c => c.DuracionEstimadaHoras).HasColumnType("decimal(6,2)");
        });
        modelBuilder.Entity<InspeccionAmbiental>().ToTable("InspeccionesAmbientales");
        modelBuilder.Entity<GestionResiduos>(e =>
        {
            e.ToTable("GestionResiduos");
            e.Property(g => g.CantidadKg).HasColumnType("decimal(10,2)");
        });
        modelBuilder.Entity<AspectoImpacto>().ToTable("AspectosImpactos");
        modelBuilder.Entity<Derrame>(e =>
        {
            e.ToTable("Derrames");
            e.Property(d => d.VolumenLitros).HasColumnType("decimal(10,2)");
        });
        modelBuilder.Entity<RegistroFaunaFlora>().ToTable("RegistrosFaunaFlora");
        modelBuilder.Entity<Comunidad>(e =>
        {
            e.ToTable("Comunidades");
            e.HasMany(c => c.Reuniones).WithOne(r => r.Comunidad)
             .HasForeignKey(r => r.ComunidadId).OnDelete(DeleteBehavior.Restrict);
            e.HasMany(c => c.PQRs).WithOne(p => p.Comunidad)
             .HasForeignKey(p => p.ComunidadId).OnDelete(DeleteBehavior.ClientSetNull);
        });
        modelBuilder.Entity<ReunionComunitaria>().ToTable("ReunionesComunitarias");
        modelBuilder.Entity<PQRHseq>().ToTable("PQRsHseq");
        modelBuilder.Entity<CompromisoSocial>(e =>
        {
            e.ToTable("CompromissosSociales");
            e.HasOne(c => c.Comunidad).WithMany()
             .HasForeignKey(c => c.ComunidadId).OnDelete(DeleteBehavior.ClientSetNull);
        });
        modelBuilder.Entity<ContratacionLocal>().ToTable("ContratacionesLocales");
        modelBuilder.Entity<CompraLocal>(e =>
        {
            e.ToTable("ComprasLocales");
            e.Property(c => c.ValorCOP).HasColumnType("decimal(18,2)");
        });
        modelBuilder.Entity<ActaEvidencia>().ToTable("ActasEvidencias");

        // InformeConsolidado
        modelBuilder.Entity<InformeConsolidado>(e =>
        {
            e.ToTable("InformesConsolidados");
            e.Property(c => c.TRM).HasColumnType("decimal(18,2)");
            e.Property(c => c.TRMBomInicial).HasColumnType("decimal(18,2)");
            e.Property(c => c.VentaContractualCOP).HasColumnType("decimal(18,2)");
            e.Property(c => c.VentaContractualUSD).HasColumnType("decimal(18,2)");
            e.Property(c => c.PresupuestoCOP).HasColumnType("decimal(18,2)");
            e.Property(c => c.EjecutadoCOP).HasColumnType("decimal(18,2)");
            e.Property(c => c.ComprometidoCOP).HasColumnType("decimal(18,2)");
            e.Property(c => c.PresupuestoUSD).HasColumnType("decimal(18,2)");
            e.Property(c => c.EjecutadoUSD).HasColumnType("decimal(18,2)");
            e.Property(c => c.ComprometidoUSD).HasColumnType("decimal(18,2)");
            e.Property(c => c.ImprevistosCOP).HasColumnType("decimal(18,2)");
            e.Property(c => c.ImprevistosUSD).HasColumnType("decimal(18,2)");
            e.Property(c => c.TotalPOsCOP).HasColumnType("decimal(18,2)");
            e.Property(c => c.TotalPOsUSD).HasColumnType("decimal(18,2)");
            e.Property(c => c.Estado).HasConversion<int>();
            e.Property(c => c.CreadoPor).HasMaxLength(200);
            e.Property(c => c.Responsable).HasMaxLength(200);
            e.HasOne(c => c.Proyecto).WithMany(p => p.InformesConsolidados)
             .HasForeignKey(c => c.ProyectoId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(c => c.ConsolidadoAnterior).WithMany()
             .HasForeignKey(c => c.ConsolidadoAnteriorId).OnDelete(DeleteBehavior.NoAction);
            e.Property(c => c.Eliminado).HasDefaultValue(false);
            e.HasQueryFilter(c => !c.Eliminado);
        });

        modelBuilder.Entity<LineaConsolidado>(e =>
        {
            e.ToTable("LineasConsolidado");
            e.Property(l => l.Categoria).HasMaxLength(200);
            e.Property(l => l.CodigoCategoria).HasMaxLength(50);
            e.Property(l => l.PresupuestoCOP).HasColumnType("decimal(18,2)");
            e.Property(l => l.EjecutadoCOP).HasColumnType("decimal(18,2)");
            e.Property(l => l.ComprometidoCOP).HasColumnType("decimal(18,2)");
            e.Property(l => l.PresupuestoUSD).HasColumnType("decimal(18,2)");
            e.Property(l => l.EjecutadoUSD).HasColumnType("decimal(18,2)");
            e.Property(l => l.ComprometidoUSD).HasColumnType("decimal(18,2)");
            e.HasOne(l => l.InformeConsolidado).WithMany(c => c.Lineas)
             .HasForeignKey(l => l.InformeConsolidadoId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<FlujoCajaSemanal>(e =>
        {
            e.ToTable("FlujosCajaSemanal");
            e.Property(f => f.Ingresos).HasColumnType("decimal(18,2)");
            e.Property(f => f.Pagos).HasColumnType("decimal(18,2)");
            e.HasOne(f => f.InformeConsolidado).WithMany(c => c.FlujosCaja)
             .HasForeignKey(f => f.InformeConsolidadoId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
