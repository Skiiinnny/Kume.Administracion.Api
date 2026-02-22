using Kume.Administracion.Application;
using Kume.Administracion.Api.Mapper;
using Kume.Administracion.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Kume Administración API", Version = "v1" });
});

AdministracionApplicationDependencyInjection.InjectDependencies(builder.Services);
builder.Services.AddAutoMapper(typeof(OrganizationApiMapper).Assembly);
AdministracionDependencyInjection.InjectDependencies(builder.Services, builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
