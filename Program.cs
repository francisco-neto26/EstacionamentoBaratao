using Microsoft.EntityFrameworkCore;
using EstacionamentoBaratao.Data;
using EstacionamentoBaratao.Repositories;
using EstacionamentoBaratao.Services;

var builder = WebApplication.CreateBuilder(args);

// Registra o banco de dados SQLite
builder.Services.AddDbContext<EstacionamentoContext>(opcoes =>
    opcoes.UseSqlite(builder.Configuration
        .GetConnectionString("ConexaoPadrao")));

// Registra os Repositories (injeção de dependência)
builder.Services.AddScoped<ITabelaPrecoRepository, TabelaPrecoRepository>();
builder.Services.AddScoped<IRegistroVeiculoRepository, RegistroVeiculoRepository>();

// Registra os Services (injeção de dependência)
builder.Services.AddScoped<ICalculadoraDePreco, CalculadoraDePreco>();

// Registra o MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Cria/atualiza o banco de dados automaticamente ao iniciar
using (var escopo = app.Services.CreateScope())
{
    var contexto = escopo.ServiceProvider
        .GetRequiredService<EstacionamentoContext>();
    contexto.Database.Migrate();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Rota padrão aponta para o Estacionamento
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Estacionamento}/{action=Index}/{id?}");

app.Run();
