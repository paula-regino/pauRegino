using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tallerPOO
{
    internal class Program
    {
        static void Main()
        {
            //        // Ejemplo de uso
            //        Persona persona = new Persona("Juan", 25, "12345678");
            //        persona.MostrarDatos();
            //        Console.WriteLine(persona.EsMayorDeEdad() ? "Es mayor de edad" : "No es mayor de edad");
            //    }
            //}

            //public class Persona
            //{
            //    // Campos privados (encapsulamiento)
            //    private string _nombre;
            //    private int _edad;
            //    private string _documento;

            //    // Propiedades con validación
            //    public string Nombre
            //    {
            //        get => _nombre;
            //        set => _nombre = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("El nombre no puede estar vacío");
            //    }

            //    public int Edad
            //    {
            //        get => _edad;
            //        set => _edad = value >= 0 ? value : throw new ArgumentException("La edad no puede ser negativa");
            //    }

            //    public string Documento
            //    {
            //        get => _documento;
            //        set => _documento = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("El documento no puede estar vacío");
            //    }

            //    // Constructor
            //    public Persona(string nombre, int edad, string documento)
            //    {
            //        Nombre = nombre;
            //        Edad = edad;
            //        Documento = documento;
            //    }

            //    // Método para mostrar datos
            //    public virtual void MostrarDatos()
            //    {
            //        Console.WriteLine($"Nombre: {Nombre}");
            //        Console.WriteLine($"Edad: {Edad}");
            //        Console.WriteLine($"Documento: {Documento}");
            //    }

            //    // Método para verificar mayoría de edad
            //    public bool EsMayorDeEdad()
            //    {
            //        return Edad >= 18;



















            //            //CUENTA BANCARIA
            //            CuentaBancaria cuenta = new CuentaBancaria("Juan Pérez", "001-123456", 1000m);
            //            cuenta.MostrarSaldo();

            //            cuenta.Depositar(500m);
            //            cuenta.MostrarSaldo();

            //            cuenta.Retirar(300m);
            //            cuenta.MostrarSaldo();

            //            cuenta.Retirar(1500m); // Intento de retiro mayor al saldo
            //            cuenta.MostrarSaldo();
            //        }
            //             // Abstracción y reutilización
            //    public abstract class CuentaBase
            //        {
            //            private string _titular;
            //            private decimal _saldo;
            //            private string _numeroCuenta;

            //            public string Titular
            //            {
            //                get => _titular;
            //                protected set => _titular = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("El titular no puede estar vacío");
            //            }

            //            public decimal Saldo
            //            {
            //                get => _saldo;
            //                protected set => _saldo = value >= 0 ? value : throw new ArgumentException("El saldo no puede ser negativo");
            //            }
            //            public string NumeroCuenta
            //            {
            //                get => _numeroCuenta;
            //                protected set => _numeroCuenta = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("El número de cuenta no puede estar vacío");
            //            }

            //            public CuentaBase(string titular, string numeroCuenta, decimal saldoInicial)
            //            {
            //                Titular = titular;
            //                NumeroCuenta = numeroCuenta;
            //                Saldo = saldoInicial;
            //            }

            //            public abstract void MostrarSaldo();

            //            public virtual void Depositar(decimal cantidad)
            //            {
            //                if (cantidad <= 0)
            //                    throw new ArgumentException("La cantidad a depositar debe ser mayor a cero");
            //                Saldo += cantidad;
            //            }

            //            public virtual void Retirar(decimal cantidad)
            //            {
            //                if (cantidad <= 0)
            //                    throw new ArgumentException("La cantidad a retirar debe ser mayor a cero");
            //                if (Saldo - cantidad < 0)
            //                {
            //                    Console.WriteLine("No se puede retirar más dinero del disponible.");
            //                    return;
            //                }
            //                Saldo -= cantidad;
            //            }
            //        }
            //        // Herencia y polimorfismo
            //        public class CuentaBancaria : CuentaBase
            //        {
            //            public CuentaBancaria(string titular, string numeroCuenta, decimal saldoInicial)
            //                : base(titular, numeroCuenta, saldoInicial)
            //            {
            //            }

            //            public override void MostrarSaldo()
            //            {
            //                Console.WriteLine($"Titular: {Titular}");
            //                Console.WriteLine($"Número de cuenta: {NumeroCuenta}");
            //                Console.WriteLine($"Saldo actual: {Saldo:C}");
            //                Console.WriteLine();
            //            }
            //        }
            //    }
            //}









        












            //SISTEMA DE VEHICULOS
            // Ejemplo de Cuenta Bancaria
            //            CuentaBancaria cuenta = new CuentaBancaria("Juan Pérez", "001-123456", 1000m);
            //            cuenta.MostrarSaldo();
            //            cuenta.Depositar(500m);
            //            cuenta.MostrarSaldo();
            //            cuenta.Retirar(300m);
            //            cuenta.MostrarSaldo();
            //            cuenta.Retirar(1500m);
            //            cuenta.MostrarSaldo();

            //            //Sistema de Vehículos
            //            List<Vehiculo> vehiculos = new List<Vehiculo>
            //        {
            //            new Automovil("Toyota", "Corolla", 2022, 18000m, 4),
            //            new Motocicleta("Honda", "CBR600RR", 2021, 12000m, 600),
            //            new Automovil("BMW", "X5", 2023, 55000m, 5),
            //            new Motocicleta("Yamaha", "MT-09", 2020, 9000m, 890)
            //        };

            //            Console.WriteLine("Información de vehículos en venta:");
            //            foreach (var v in vehiculos)
            //            {
            //                v.MostrarInfo();
            //                Console.WriteLine();
            //            }
            //        }

            //        // Abstracción y reutilización
            //        public abstract class CuentaBase
            //        {
            //            private string _titular;
            //            private decimal _saldo;
            //            private string _numeroCuenta;

            //            public string Titular
            //            {
            //                get => _titular;
            //                protected set => _titular = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("El titular no puede estar vacío");
            //            }

            //            public decimal Saldo
            //            {
            //                get => _saldo;
            //                protected set => _saldo = value >= 0 ? value : throw new ArgumentException("El saldo no puede ser negativo");
            //            }
            //            public string NumeroCuenta
            //            {
            //                get => _numeroCuenta;
            //                protected set => _numeroCuenta = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("El número de cuenta no puede estar vacío");
            //            }

            //            public CuentaBase(string titular, string numeroCuenta, decimal saldoInicial)
            //            {
            //                Titular = titular;
            //                NumeroCuenta = numeroCuenta;
            //                Saldo = saldoInicial;
            //            }

            //            public abstract void MostrarSaldo();

            //            public virtual void Depositar(decimal cantidad)
            //            {
            //                if (cantidad <= 0)
            //                    throw new ArgumentException("La cantidad a depositar debe ser mayor a cero");
            //                Saldo += cantidad;
            //            }

            //            public virtual void Retirar(decimal cantidad)
            //            {
            //                if (cantidad <= 0)
            //                    throw new ArgumentException("La cantidad a retirar debe ser mayor a cero");
            //                if (Saldo - cantidad < 0)
            //                {
            //                    Console.WriteLine("No se puede retirar más dinero del disponible.");
            //                    return;
            //                }
            //                Saldo -= cantidad;
            //            }
            //        }

            //        // Herencia y polimorfismo
            //        public class CuentaBancaria : CuentaBase
            //        {
            //            public CuentaBancaria(string titular, string numeroCuenta, decimal saldoInicial)
            //                : base(titular, numeroCuenta, saldoInicial)
            //            {
            //            }

            //            public override void MostrarSaldo()
            //            {
            //                Console.WriteLine($"Titular: {Titular}");
            //                Console.WriteLine($"Número de cuenta: {NumeroCuenta}");
            //                Console.WriteLine($"Saldo actual: {Saldo:C}");
            //                Console.WriteLine();
            //            }
            //        }

            //        // Vehículo base
            //        public class Vehiculo
            //        {
            //            private string _marca;
            //            private string _modelo;
            //            private int _año;
            //            private decimal _precio;

            //            public string Marca
            //            {
            //                get => _marca;
            //                protected set => _marca = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("La marca no puede estar vacía");
            //            }

            //            public string Modelo
            //            {
            //                get => _modelo;
            //                protected set => _modelo = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("El modelo no puede estar vacío");
            //            }

            //            public int Año
            //            {
            //                get => _año;
            //                protected set => _año = value > 1900 ? value : throw new ArgumentException("El año debe ser válido");
            //            }

            //            public decimal Precio
            //            {
            //                get => _precio;
            //                protected set => _precio = value >= 0 ? value : throw new ArgumentException("El precio no puede ser negativo");
            //            }

            //            public Vehiculo(string marca, string modelo, int año, decimal precio)
            //            {
            //                Marca = marca;
            //                Modelo = modelo;
            //                Año = año;
            //                Precio = precio;
            //            }

            //            public virtual void MostrarInfo()
            //            {
            //                Console.WriteLine($"Marca: {Marca}");
            //                Console.WriteLine($"Modelo: {Modelo}");
            //                Console.WriteLine($"Año: {Año}");
            //                Console.WriteLine($"Precio: {Precio:C}");
            //            }
            //        }

            //        public class Automovil : Vehiculo
            //        {
            //            public int CantidadPuertas { get; private set; }

            //            public Automovil(string marca, string modelo, int año, decimal precio, int cantidadPuertas)
            //                : base(marca, modelo, año, precio)
            //            {
            //                CantidadPuertas = cantidadPuertas > 0 ? cantidadPuertas : throw new ArgumentException("La cantidad de puertas debe ser mayor a cero");
            //            }

            //            public override void MostrarInfo()
            //            {
            //                base.MostrarInfo();
            //                Console.WriteLine($"Cantidad de puertas: {CantidadPuertas}");
            //            }
            //        }

            //        public class Motocicleta : Vehiculo
            //        {
            //            public int Cilindraje { get; private set; }

            //            public Motocicleta(string marca, string modelo, int año, decimal precio, int cilindraje)
            //                : base(marca, modelo, año, precio)
            //            {
            //                Cilindraje = cilindraje > 0 ? cilindraje : throw new ArgumentException("El cilindraje debe ser mayor a cero");
            //            }

            //            public override void MostrarInfo()
            //            {
            //                base.MostrarInfo();
            //                Console.WriteLine($"Cilindraje: {Cilindraje} cc");
            //            }
            //        }
            //    }
            //}
















            //TIENDA EN LINEA
            //            List<Producto> productos = new List<Producto>
            //        {
            //            new Electronico("Smartphone", 800m, 10, 24),
            //            new Ropa("Camiseta", 25m, 50, "M"),
            //            new Electronico("Laptop", 1500m, 5, 12),
            //            new Ropa("Pantalón", 40m, 30, "L")
            //        };

            //            Console.WriteLine("Productos en tienda (con descuento aplicado):");
            //            foreach (var p in productos)
            //            {
            //                p.AplicarDescuento();
            //                p.MostrarInfo();
            //                Console.WriteLine();
            //            }
            //        }

            //        // Clase base Producto
            //        public class Producto
            //        {
            //            private string _nombre;
            //            private decimal _precio;
            //            private int _stock;

            //            public string Nombre
            //            {
            //                get => _nombre;
            //                protected set => _nombre = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("El nombre no puede estar vacío");
            //            }

            //            public decimal Precio
            //            {
            //                get => _precio;
            //                protected set => _precio = value >= 0 ? value : throw new ArgumentException("El precio no puede ser negativo");
            //            }

            //            public int Stock
            //            {
            //                get => _stock;
            //                protected set => _stock = value >= 0 ? value : throw new ArgumentException("El stock no puede ser negativo");
            //            }

            //            public Producto(string nombre, decimal precio, int stock)
            //            {
            //                Nombre = nombre;
            //                Precio = precio;
            //                Stock = stock;
            //            }

            //            public virtual void AplicarDescuento()
            //            {
            //                // Sin descuento por defecto
            //            }

            //            public virtual void MostrarInfo()
            //            {
            //                Console.WriteLine($"Nombre: {Nombre}");
            //                Console.WriteLine($"Precio final: {Precio:C}");
            //                Console.WriteLine($"Stock disponible: {Stock}");
            //            }
            //        }

            //        // Electrónico
            //        public class Electronico : Producto
            //        {
            //            public int GarantiaMeses { get; private set; }

            //            public Electronico(string nombre, decimal precio, int stock, int garantiaMeses)
            //                : base(nombre, precio, stock)
            //            {
            //                GarantiaMeses = garantiaMeses > 0 ? garantiaMeses : throw new ArgumentException("La garantía debe ser mayor a cero");
            //            }

            //            public override void AplicarDescuento()
            //            {
            //                Precio -= Precio * 0.10m;
            //            }

            //            public override void MostrarInfo()
            //            {
            //                base.MostrarInfo();
            //                Console.WriteLine($"Garantía: {GarantiaMeses} meses");
            //            }
            //        }

            //        // Ropa
            //        public class Ropa : Producto
            //        {
            //            public string Talla { get; private set; }

            //            public Ropa(string nombre, decimal precio, int stock, string talla)
            //                : base(nombre, precio, stock)
            //            {
            //                Talla = !string.IsNullOrWhiteSpace(talla) ? talla : throw new ArgumentException("La talla no puede estar vacía");
            //            }

            //            public override void AplicarDescuento()
            //            {
            //                Precio -= Precio * 0.20m;
            //            }

            //            public override void MostrarInfo()
            //            {
            //                base.MostrarInfo();
            //                Console.WriteLine($"Talla: {Talla}");
            //            }
            //        }
            //    }
            //}









            //GESTION DE EMPLEADOS
            //            List<Empleado> empleados = new List<Empleado>
            //            {
            //                new EmpleadoTiempoCompleto("Ana López", 2500m),
            //                new EmpleadoPorHoras("Carlos Ruiz", 15m, 160),
            //                new EmpleadoTiempoCompleto("María Torres", 3200m),
            //                new EmpleadoPorHoras("Luis Gómez", 18m, 120)
            //            };

            //            Console.WriteLine("Salarios de empleados:");
            //            foreach (var e in empleados)
            //            {
            //                Console.WriteLine($"Nombre: {e.Nombre}");
            //                Console.WriteLine($"Salario: {e.CalcularSalario():C}");
            //                Console.WriteLine();
            //            }
            //        }

            //        // Clase base Empleado
            //        public abstract class Empleado
            //        {
            //            private string _nombre;
            //            private decimal _salarioBase;

            //            public string Nombre
            //            {
            //                get => _nombre;
            //                protected set => _nombre = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("El nombre no puede estar vacío");
            //            }

            //            public decimal SalarioBase
            //            {
            //                get => _salarioBase;
            //                protected set => _salarioBase = value >= 0 ? value : throw new ArgumentException("El salario base no puede ser negativo");
            //            }

            //            public Empleado(string nombre, decimal salarioBase)
            //            {
            //                Nombre = nombre;
            //                SalarioBase = salarioBase;
            //            }

            //            public abstract decimal CalcularSalario();
            //        }

            //        // Empleado tiempo completo
            //        public class EmpleadoTiempoCompleto : Empleado
            //        {
            //            public EmpleadoTiempoCompleto(string nombre, decimal salarioBase)
            //                : base(nombre, salarioBase)
            //            {
            //            }

            //            public override decimal CalcularSalario()
            //            {
            //                return SalarioBase;
            //            }
            //        }

            //        // Empleado por horas
            //        public class EmpleadoPorHoras : Empleado
            //        {
            //            public int HorasTrabajadas { get; private set; }

            //            public EmpleadoPorHoras(string nombre, decimal salarioBase, int horasTrabajadas)
            //                : base(nombre, salarioBase)
            //            {
            //                HorasTrabajadas = horasTrabajadas >= 0 ? horasTrabajadas : throw new ArgumentException("Las horas trabajadas no pueden ser negativas");
            //            }

            //            public override decimal CalcularSalario()
            //            {
            //                return SalarioBase * HorasTrabajadas;
            //            }
            //        }
            //    }
            //}