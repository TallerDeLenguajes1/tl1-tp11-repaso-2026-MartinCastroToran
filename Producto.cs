namespace espacioProducto;

public class Producto
{
    //ejercicio 2
    private decimal valorTotalStock;
    private bool necesitaRepo;
    public int Id {get; set;}
    public string Nombre {get; set;}
    public decimal Precio {get; set;}
    public int Stock {get; set;}
    public string Categoria {get; set;}

    //Ejercicio 3
    public decimal ValorTotalStock
    {
        get
        {
            return this.Stock * this.Precio;
        }
        
    }
    public bool NecesitaRepo {
        get
        {
            if (this.Stock < 3)
            {
                return true;
            }
            return false;
        }
    }
}

//Ejercicio 5
public class NuevoProducto
{
    public string Nombre {get; set;}
    public decimal ValorTotalStock {get; set;}
    public bool NecesitaRepo {get; set;}
}