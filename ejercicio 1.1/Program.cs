// See https://aka.ms/new-console-template for more information
Dictionary<int, Producto> productos = new Dictionary<int, Producto>();
int opcion;

do
{
    Console.Clear();
    Console.WriteLine("bienenido a la maxidespensa de Oscar");
    Console.WriteLine("1) Agregar producto");
    Console.WriteLine("2) Modificar producto");
    Console.WriteLine("3) Eliminar producto");
    Console.WriteLine("4) Buscar producto");
    Console.WriteLine("5) Mostrar todos los productos");
    Console.WriteLine("6) Registrar venta");
    Console.WriteLine("7) Registrar compra o ingreso de inventario");
    Console.WriteLine("8) Mostrar el producto más caro");
    Console.WriteLine("9) Mostrar el producto con menor existencia");
    Console.WriteLine("10) Mostrar el valor total del inventario");
    Console.WriteLine("11) Salir");
    opcion=int.Parse(Console.ReadLine());
    switch(opcion)
    {
        case 1:
            Console.Write("Ingrese clave  del producto: ");
             int id = int.Parse(Console.ReadLine());
            if (productos.ContainsKey(id))
            {
                Console.WriteLine("ID ya existe. Intente con otro ID.");
                Console.ReadKey();
                break;
            }
            else
            {
                Producto P= new Producto();
                P.Clave = id;
                Console.Write("Ingrese nombre del producto: ");P.NombreDelProducto= Console.ReadLine();
                Console.Write("Ingrese precio del producto: Q");P.Precio = double.Parse(Console.ReadLine());
                Console.Write("Ingrese cantidad del producto: "); P.Cantidad =double.Parse( Console.ReadLine());
                productos.Add(id, (P));
                Console.WriteLine("Producto  agregado.");
            }
            Console.ReadKey();
            break;
        case 2:
            Console.Write("Ingrese ID del producto: ");
            id = int.Parse(Console.ReadLine());
            if (productos.ContainsKey(id))
            {
                
                Producto N = new Producto();
                N.Clave = id;
                Console.Write("Ingrese nuevo nombre del producto: ");
                N.NombreDelProducto = Console.ReadLine();
                Console.Write("Ingrese nuevo precio del producto: Q");
                N.Precio = double.Parse(Console.ReadLine());
                Console.Write("Ingrese nueva cantidad del producto: ");
                N.Cantidad = double.Parse(Console.ReadLine());
                productos[id] = (N);
                Console.WriteLine("se ha cambiado correctamente");
                Console.ReadKey();
                break;
            }
            else
            {

                Console.Write(" Id no encontrado ");

            }
            break;
        case 3:
            Console.Write("Ingrese clave  del prooducto: ");
            id = int.Parse(Console.ReadLine());
            if (productos.ContainsKey(id))
            {
                Console.WriteLine("Seguro que desea eliminar este estudiante? (si/ni)");
                string opcioneliminar = Console.ReadLine();
                if (opcioneliminar == "si")
                {
                    productos.Remove(id);
                    Console.WriteLine("estudiante eliminado");
                    Console.ReadKey();
                }
                else Console.WriteLine("estudiante no eliminado");

                Console.ReadKey();
                break;
            }
            else
            {
                Console.WriteLine("ID no encontrado... pruebe de nuevo");
            }
            Console.ReadKey();
            break;
        case 4:
            Console.Write("Ingrese clave  del producto a buscar: ");
            id = int.Parse(Console.ReadLine());
            Producto I;
            if (productos.ContainsKey(id))
            {
                productos[id].Datos();

                Console.ReadKey();
                break;
            }
            else
            {
                Console.WriteLine("ID no encontrado... pruebe de nuevo");
            }
            Console.ReadKey();
            break;
        case 5:
            Console.WriteLine("ustes ha escogido la opcion de mostrar todos los productos");
            foreach (var kvp in productos) { kvp.Value.Datos(); }
            Console.ReadKey();
            break;
        case 6:
            Console.Write("Ingrese clave  del producto para registrar venta: ");
             id = int.Parse(Console.ReadLine());
            if (productos.ContainsKey(id))
            {
                productos[id].Datos();
                Console.WriteLine("ingrese la cantidad que desee despachar");
                double cantidaddedespacho = double.Parse(Console.ReadLine());
                if (productos[id].Cantidad > cantidaddedespacho)
                {
                    double subtotal = productos[id].Precio * cantidaddedespacho;
                    productos[id].Cantidad -= cantidaddedespacho;
                Console.WriteLine($"El subtotal es de:  Q{subtotal}");

                 Console.WriteLine($"La existencia actual es de  {productos[id].Cantidad}");
                }
                else  productos[id].Fallo();
                
                Console.ReadKey();
                break;
            }
            else
            {
                Console.WriteLine("El producto no existe, intente de nuevo");
            }
            Console.ReadKey();
            break;
            case 7:
            Console.Write("Ingrese clave  del producto para registrar entrada en inventario: ");
            id = int.Parse(Console.ReadLine());
            if (productos.ContainsKey(id))
            {
                productos[id].Datos();
                Console.WriteLine("ingrese la cantidad que desee ingresar");
                double cantidaddeingreso = double.Parse(Console.ReadLine());

                productos[id].Cantidad += cantidaddeingreso;
                Console.WriteLine($"La existencia actual es de  {productos[id].Cantidad}");
            }

            else
            {
                Console.WriteLine("El producto no existe, intente de nuevo");
            }
               
                Console.ReadKey();
                break;
            case 8:
            if (productos.Count == 0)
            {
                Console.WriteLine("No hay productos en el inventario.");
                Console.ReadKey();
                break;
            }
            Producto Productomascaro = null;
            foreach (var kvp in productos)
            {
                if (Productomascaro == null || kvp.Value.Precio > Productomascaro.Precio)
                {
                    Productomascaro = kvp.Value;
                }
            }
            Console.WriteLine("Producto más caro:");
            Productomascaro.Datos();
            Console.ReadKey();
            break;
        case 9:
            if (productos.Count == 0)
            {
                Console.WriteLine("No hay productos en el inventario.");
                Console.ReadKey();
                break;
            }
            Producto Productomenor = null;
            foreach (var kvp in productos)
            {
                if (Productomenor == null || kvp.Value.Precio < Productomenor.Cantidad)
                {
                    Productomascaro = kvp.Value;
                }
            }
            Console.WriteLine("Producto con menor existencia:");
            Productomenor.Datos();
            Console.ReadKey();
            break;
        case 10:
            double totalInventario = 0;
            foreach (var kvp in productos)
            {
                totalInventario += kvp.Value.PrecioEnINventario();
            }
            Console.WriteLine($"El valor del inventario es: Q{totalInventario}");
            Console.ReadKey();
            break;
        case 11:
            Console.WriteLine("Saliendo del programa.....");
            break;
        default:
            Console.WriteLine(" Opcion invalida, intente de nuevo por favor");
            Console.ReadKey();
            break;

    }
} while (opcion != 11);

class Producto
{
    public int Clave;
    public string NombreDelProducto;
    public double Precio;
    public double Cantidad;
    public double PrecioEnINventario()
    {
        return Precio * Cantidad;
    }
    public String Stock ()
    {
        if (Cantidad == 0) return $"inexistene en inventario: {Cantidad} en existencia";
        else if (Cantidad < 25) return $"La existecia es mínima: {Cantidad} en existencia";
        else   return $"existencia suficiente: {Cantidad} en existencia";

    }
    public void Datos()
    {
        Console.WriteLine($"Clave del producto: {Clave} | Nombre del producto : {NombreDelProducto} | Precio : Q{Precio} | Cantidad {Cantidad} | Estado {Stock()} ");
    }
    public double SubtotalVenta(double cantidaddedespacho)
    {
        return Precio * cantidaddedespacho;
    }
    public void Fallo()
    {
        Console.WriteLine($"No se puede hacer la transaccion... regresando a menu");
    }
}