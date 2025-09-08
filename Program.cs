using CP1_FIAP.Data;

Console.WriteLine("Iniciando CP1 FIAP...");
using var db = new AppDbContext();
Console.WriteLine("DbContext configurado. Você criará o banco dotnet ef migrations add Inicialvia migrations.");