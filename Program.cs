
using System;
using System.Text.Json;
using espacioProducto;

internal class Program
{
    private static void Main()
    {
        //Ejercicio 1
        string path = "./productos1.json";
        string cuerpo = File.ReadAllText(path);

        //Ejercicio 2
        List<Producto> listaProductos = JsonSerializer.Deserialize<List<Producto>>(cuerpo);

        //Ejercicio 4
        List<NuevoProducto> nuevaLista = new List<NuevoProducto>();
        foreach (Producto P in listaProductos)
        {
            nuevaLista.Add(new NuevoProducto {Nombre = P.Nombre , NecesitaRepo = P.NecesitaRepo, ValorTotalStock = P.ValorTotalStock});

        }

        //Ejercicio 5
        string nuevoCuerpo = JsonSerializer.Serialize(nuevaLista);
        string nuevoPath = "./Reporte.json";

        //Ejercicio 6
        File.WriteAllText(nuevoPath, nuevoCuerpo);
    }
}
