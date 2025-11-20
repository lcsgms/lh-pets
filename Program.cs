using Lh_Pets;
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Projeto web - LH Pets versão 1!");

Banco dba = new Banco();

app.MapGet("/listaClientes", (HttpContext contexto) =>
{
    return contexto.Response.WriteAsync(dba.GetListaString());
});

app.UseStaticFiles();

app.Run();

