using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RenergeIA.Infrastructure.Data;
using RenergeIA.Infrastructure.Identity;
using RenergeIA.Web.Components;
using RenergeIA.Infrastructure.Services;
using RenergeIA.Web.Services;
using RenergeIA.Web.Services.WhatsApp;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<RenergeIADbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Persistir claves de DataProtection en la BD: sin esto, cada deploy de Cloud Run
// genera claves nuevas y las cookies antiforgery/login previas dan HTTP 400
builder.Services.AddDataProtection()
    .PersistKeysToDbContext<RenergeIADbContext>()
    .SetApplicationName("RenergeIA");

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireDigit = true;
    options.SignIn.RequireConfirmedAccount = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<RenergeIADbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login";
    options.LogoutPath = "/logout";
    options.AccessDeniedPath = "/login";
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<RenergeIA.Web.Services.Acceso.PermisosService>();
builder.Services.AddScoped<RenergeIA.Web.Services.Acceso.UsuariosAccesoService>();
builder.Services.AddScoped<InformeDiarioService>();
builder.Services.AddScoped<FacturacionService>();
builder.Services.AddScoped<CantidadesCronogramaService>();
builder.Services.AddScoped<ProyectoGeneralService>();
builder.Services.AddSingleton<ArchivoService>();
builder.Services.AddScoped<DocumentoService>();
builder.Services.AddScoped<PlanificacionDocumentalService>();
builder.Services.AddScoped<CostoService>();
builder.Services.AddScoped<TesoreriaImportService>();
builder.Services.AddScoped<HistogramaService>();
builder.Services.AddScoped<PersonalHistogramaService>();
builder.Services.AddScoped<RenergeIA.Web.Services.Actas.ActasImportService>();
builder.Services.AddScoped<PortafolioService>();
builder.Services.AddScoped<ChecklistISO9001Service>();
builder.Services.AddScoped<NormaChecklistService>();
builder.Services.AddScoped<IAInspeccionService>();
builder.Services.AddScoped<ControlIngresoService>();
builder.Services.AddScoped<CambiosPendientesService>();
builder.Services.AddSingleton<ControlIngresoNotifier>();
builder.Services.AddHttpClient();
builder.Services.AddHttpClient<TrmService>(c => c.BaseAddress = new Uri("https://www.datos.gov.co/"));
builder.Services.AddSingleton(sp =>
{
    var http = sp.GetRequiredService<IHttpClientFactory>().CreateClient();
    var apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? "";
    return new AnalisisIAService(http, apiKey);
});

// Canal de WhatsApp (Cloud API de Meta): las credenciales llegan por variables de entorno
builder.Services.Configure<WhatsAppOptions>(builder.Configuration.GetSection(WhatsAppOptions.Seccion));
builder.Services.AddHttpClient<WhatsAppClient>(c => c.BaseAddress = new Uri("https://graph.facebook.com/"));
builder.Services.AddScoped<WhatsAppConversacion>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

if (app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapWhatsAppWebhook();
// Fotos que llegan por WhatsApp (se guardan en la base de datos): solo con sesión iniciada.
app.MapGet("/helvis/fotos/{id:int}", async (int id, RenergeIADbContext db) =>
{
    var foto = await db.FotosHelvis.AsNoTracking().Where(f => f.Id == id)
        .Select(f => new { f.Contenido, f.MimeType }).FirstOrDefaultAsync();
    return foto is null ? Results.NotFound() : Results.File(foto.Contenido, foto.MimeType);
}).RequireAuthorization();
// Archivos subidos por los usuarios (guardados en la base de datos): solo con sesión iniciada.
app.MapGet("/archivos/{clave}/{**nombre}", async (string clave, RenergeIADbContext db, HttpContext http) =>
{
    if (!Guid.TryParseExact(clave, "N", out var g)) return Results.NotFound();
    var a = await db.ArchivosAlmacenados.AsNoTracking().Where(x => x.Clave == g)
        .Select(x => new { x.Contenido, x.MimeType, x.NombreArchivo }).FirstOrDefaultAsync();
    if (a is null) return Results.NotFound();
    var disposicion = ArchivoService.SeMuestraEnNavegador(a.MimeType) ? "inline" : "attachment";
    var cd = new Microsoft.Net.Http.Headers.ContentDispositionHeaderValue(disposicion);
    cd.SetHttpFileName(a.NombreArchivo); // filename* en UTF-8 para nombres con tildes
    http.Response.Headers.ContentDisposition = cd.ToString();
    http.Response.Headers["X-Content-Type-Options"] = "nosniff";
    return Results.File(a.Contenido, a.MimeType);
}).RequireAuthorization();
// Enlaces a archivos de antes del 2026-12-01 (wwwroot/uploads): el disco del contenedor se borró en
// los despliegues. Se explica qué pasó en vez de mostrar una página vacía.
app.MapGet("/uploads/{**ruta}", () => Results.Content(
    "<!doctype html><html lang=\"es\"><meta charset=\"utf-8\"><title>Archivo no disponible</title>" +
    "<body style=\"font-family:Montserrat,Verdana,sans-serif;max-width:640px;margin:60px auto;padding:0 16px;color:#111921\">" +
    "<h1 style=\"color:#183963;font-size:22px\">Archivo no disponible</h1>" +
    "<p>Este archivo se subió antes del 1 de diciembre de 2026, cuando la plataforma guardaba los archivos en el servidor " +
    "temporal, y se perdió en una actualización. Desde esa fecha los archivos se guardan en la base de datos.</p>" +
    "<p><strong>Qué hacer:</strong> vuelve a subir el archivo desde la misma pantalla (evidencia, versión del documento o documento de control de ingreso).</p>" +
    "</body></html>", "text/html; charset=utf-8", statusCode: 404)).RequireAuthorization();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RenergeIADbContext>();
    await db.Database.MigrateAsync();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    // La primera cuenta de administrador solo se crea en una base nueva y con Seed__AdminPassword definida.
    await DatabaseSeeder.SeedRolesAndAdminAsync(roleManager, userManager,
        app.Configuration["Seed:AdminEmail"], app.Configuration["Seed:AdminPassword"]);

    var controlIngresoSvc = scope.ServiceProvider.GetRequiredService<ControlIngresoService>();
    await controlIngresoSvc.SembrarCatalogoAsync();
    await controlIngresoSvc.SembrarEtapasFaltantesAsync();

    await CodificacionSeeder.SeedLaSoberanaAsync(db);
    await CodificacionSeeder.RepararRubrosTesoreriaAsync(db);
    await CodificacionSeeder.ActualizarPlantillasViejasAsync(db);
    await CodificacionSeeder.AgregarCodigosFaltantesCatalogoAsync(db);
    await WbsMantenimiento.LimpiarVersionesDuplicadasAsync(db);
}

app.Run();
