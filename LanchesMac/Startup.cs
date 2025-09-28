using LanchesMac.Context;
using Microsoft.EntityFrameworkCore;

namespace LanchesMac;
public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    // This method gets called by the runtime. Use this method to add services to the container.
    public void ConfigureServices(IServiceCollection services)
    {
        // Registra o AppDbContext no sistema de injeção de dependência da aplicação ASP.NET Core.
        // Isso permite que ele seja automaticamente injetado (por exemplo, em controllers).
        services.AddDbContext<AppDbContext>(

            // Expressão lambda que recebe o parâmetro 'options' e configura o provedor de banco de dados.
            // Aqui usamos uma função anônima para aplicar as configurações de forma fluente.
            options =>

                // Especifica que o Entity Framework Core deve usar o SQL Server como provedor de banco de dados.
                // A string de conexão necessária para conectar ao SQL Server é obtida da configuração da aplicação.
                options.UseSqlServer(

                    // Busca a string de conexão chamada "DefaultConnection" do arquivo de configuração
                    // (geralmente localizado no appsettings.json). Exemplo:
                    // "ConnectionStrings": {
                    //     "DefaultConnection": "Server=PC-GAMER\\SQLEXPRESS;Database=LanchesDB;Trusted_Connection=True;"
                    // }
                    Configuration.GetConnectionString("DefaultConnection")));

        services.AddControllersWithViews();
    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        else
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }
        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
        });
    }
}