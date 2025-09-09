using CP1_FIAP.Data;

Console.WriteLine("Iniciando CP1 FIAP...");

var factory = new ApplicationDbContextFactory();
using var db = factory.CreateDbContext(args);

Console.WriteLine("DbContext criado com sucesso!");
