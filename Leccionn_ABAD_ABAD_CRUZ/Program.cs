using Leccionn_ABAD_ABAD_CRUZ.Contex;
using Leccionn_ABAD_ABAD_CRUZ.Models;

Console.WriteLine("CRUD CON EFC");

var DB = new General_Context();
Console.WriteLine();
if (DB.Gatos.Count() == 0)
{
    

    Gato item = new Gato(0, "Firulais","Alemán", 2, " NEGRO", 0.35m, "MASCULINO");
    DB.Gatos.Add(item);
    DB.SaveChanges();
    Console.WriteLine("Artículo creado: " + item.Nombre);
}