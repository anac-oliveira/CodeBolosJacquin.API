using CodeBolosJacquin.API.Context;
using CodeBolosJacquin.API.Interfaces;
using CodeBolosJacquin.API.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

//pegando a connection string do appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Registrando o dbcontext com a connection string
builder.Services.AddDbContext<BolosJacquinContext>(options =>
    options.UseSqlServer(connectionString));

//registrando as dependencias do repositório
builder.Services.AddScoped<IBoloRepository, BoloRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

//Configurar a politica de CORS para permitir requisições do frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {

        //policy.AllowAnyOrigin();
        policy.WithOrigins("http://localhost:5173") // Substitua pela URL do seu frontend React
        .AllowAnyHeader()//Permitir qualquer cabeçalho
        .AllowAnyMethod();//Permitir qualquer método HTTP (GET, POST, etc.)

    });
});

// Add services to the container.

// Add Serialização para evitar erros de ciclo
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add autenticação com Swagger
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Coloque seu Bearer {token}"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

//habilitando autenticação via JWT
var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Ativar a exibição do Swagger
    app.UseSwagger();
    app.UseSwaggerUI();
}

// CONFIGURANDO UM ROTA ESTATICA PRA ACESAR OS ARQUVOS DE IMAGEM
var uploadPath = Path.Combine(app.Environment.ContentRootPath, "Uploads");

Directory.CreateDirectory(uploadPath);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadPath),

    //http://localhost:numeroDaPorta/Uploads/nome-do-arquivo.jpg
    RequestPath = "/Uploads"
});


// Habilitar a política de CORS
app.UseCors("AllowReact");

app.UseHttpsRedirection();

// Habilitar e disponibiliza a autenticação
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
