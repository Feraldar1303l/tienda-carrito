using System.Text;
using System.Text.Json.Serialization;
using GestionTiendas.Business;
using GestionTiendas.Data;
using GestionTiendas.Data.Inicializacion;
using GestionTiendas.Front.Middleware;
using GestionTiendas.Front.Seguridad;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
var configuracion = builder.Configuration;

var cadenaConexion = configuracion.GetConnectionString("GestionTiendas")
    ?? throw new InvalidOperationException("Falta la cadena de conexión ConnectionStrings:GestionTiendas.");

var jwt = configuracion.GetSection(OpcionesJwt.Seccion).Get<OpcionesJwt>() ?? new OpcionesJwt();
if (!jwt.ClaveValida)
    throw new InvalidOperationException(
        $"Falta Jwt:Clave o mide menos de {OpcionesJwt.BytesMinimosClave} bytes. Consulta el README.");

builder.Services.AddData(cadenaConexion);
builder.Services.AddBusiness();

builder.Services.Configure<OpcionesJwt>(configuracion.GetSection(OpcionesJwt.Seccion));
builder.Services.AddSingleton<GeneradorToken>();

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorExcepciones>();
builder.Services.AddHealthChecks().AddDbContextCheck<GestionTiendasContext>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Emisor,
            ValidAudience = jwt.Audiencia,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Clave)),
            NameClaimType = ClaimsCliente.Nombre,
            RoleClaimType = ClaimsCliente.Rol,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

var origenes = configuracion.GetSection("Cors:Origenes").Get<string[]>() ?? [];
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(origenes).AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Gestión de tiendas API",
        Version = "v1",
        Description = "Administración de tiendas, artículos y clientes, con carrito de compras."
    });

    var esquema = new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Pega el token que devuelve POST /api/auth/login, sin el prefijo Bearer.",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    o.AddSecurityDefinition("Bearer", esquema);
    o.AddSecurityRequirement(new OpenApiSecurityRequirement { [esquema] = [] });
});

var app = builder.Build();

if (configuracion.GetValue<bool>("BaseDatos:InicializarAlArrancar"))
{
    await using var alcance = app.Services.CreateAsyncScope();
    await alcance.ServiceProvider.GetRequiredService<InicializadorBaseDatos>().EjecutarAsync();
}

app.UseExceptionHandler();
app.UseStatusCodePages();

if (configuracion.GetValue<bool>("Swagger:Habilitado"))
{
    app.UseSwagger();
    app.UseSwaggerUI(o => o.DocumentTitle = "Gestión de tiendas API");
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health").AllowAnonymous();

app.Run();

public partial class Program;
