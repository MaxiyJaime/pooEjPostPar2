using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using System.Threading.Channels;

namespace pooEjPostPar1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ejercicio 1:
            Auto Ferrari = new Auto(3, 10, "Ferrari", "A11", 2015);
            Auto Bughatti = new Auto(2, 5, "Bughatti", "A112", 2016);
            Moto Yamane = new Moto(1, 30, "Yamane", "B454", 2020);
            Moto Francis = new Moto(2, 25, "Francis", "4GT", 2040);
            Camion Grua = new Camion(true, 40, "nose", "tampoco", 2025);
            Camion Tractor = new Camion(false, 35, "queseyo", "bruh", 2026);

            List<Vehiculo> Moviles = [Ferrari, Bughatti, Yamane, Francis, Grua, Tractor];
            Ferrari.Modelo = "A111"; //todo esto gracias al set y get
            
            for(int i=0; i < Moviles.Count; i++)
            {
                if (Moviles[i].Id == 25)
                {
                    Moviles.Remove(Moviles[i]); //acá podes borrar elementos (de la lista) por id.
                    //no encontré como borrar el objeto entero, pero el punto es que entiendo como funcionan las listas.
                }
                Moviles[i].MostrarInfo();
                Console.WriteLine("------------------------------------------");
            }

            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");

            //Ejercicio 2:
            EmpleadoTemporal gabi = new EmpleadoTemporal(1, "gabi", "el gabi", 245);
            EmpleadoPermanente trebor = new EmpleadoPermanente(3, 4, "trebor", "wenas", 300);
            EmpleadoTemporal yepa = new EmpleadoTemporal(2, "yepa", "quepasagente", 150);
            EmpleadoPermanente juni = new EmpleadoPermanente(5, 5, "Juni", "Per", 400);
            List<Empleado> misEmpleados = [gabi, trebor, yepa, juni];
            gabi.Apellido = "Sandro";

            for (int i=0; i<misEmpleados.Count; i++)
            {
                if (misEmpleados[i].Id == 2)
                {
                    misEmpleados.Remove(misEmpleados[i]);
                }
                misEmpleados[i].MostrarInfo();
                Console.WriteLine("------------------------------------------");
            }

            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");

            //Ejercicio 3:
            ProductoAlimenticio Yogurt = new ProductoAlimenticio("mayo 2025", 2, "Yogur", 10.5);
            ProductoAlimenticio Papitas = new ProductoAlimenticio("mayo 2027", 3, "Papitas", 20);
            ProductoElectronico Telev = new ProductoElectronico("4 años", 4, "Tv", 500);
            ProductoElectronico Tostadora = new ProductoElectronico("2 años", 5, "Tostadora", 250);
            List<Producto> tienda = [Yogurt, Papitas, Telev, Tostadora];
            Yogurt.PrecioBase = 15.2;

            for (int i= 0; i< tienda.Count; i++)
            {
                if (tienda[i].Id == 2)
                {
                    tienda.Remove(tienda[i]);
                }
               tienda[i].MostrarInfo();
                Console.WriteLine("------------------------------------------");
            }

            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
        }
    }
    //Ej 1
    class Vehiculo
    {
        protected int id { get; set; } //el get y set creo que no sirven de na acá porque igual no me va a dejar acceder si está protegido
        protected string marca { get; set; }
        protected string modelo { get; set; }
        protected int anio { get; set; }
        public Vehiculo()
        {

        }
        public Vehiculo(int Id, string Marca, string Modelo, int Anio)
        {
            this.id = Id;
            this.marca = Marca;
            this.modelo = Modelo;
            this.anio = Anio;
        }
        public int Id //con esto podes acceder a las variables y cambiarlas.
        {
            get { return id; }
            set { id = value; }
        }
        public string Marca
        {
            get { return marca; }
            set { marca = value; }
        }
        public string Modelo
        {
            get { return modelo; }
            set { modelo = value; }
        }
        public int Anio
        {
            get { return anio; }
            set { anio = value; }
        }
        public virtual void MostrarInfo()
        {
            Console.WriteLine("Yatusae");
        }
        
    }
    class Auto : Vehiculo
    {
        protected int tipoAuto;
        public Auto()
        {

        }
        public Auto(int TipoAuto, int Id, string Marca, string Modelo, int Anio): base (Id, Marca, Modelo, Anio)
        {
            this.tipoAuto = TipoAuto;
            this.id = Id;
            this.marca = Marca;
            this.modelo = Modelo;
            this.anio = Anio;
        }
        public override void MostrarInfo()
        {
            Console.WriteLine("Hola, soy un auto. Mi id es: "+ id);
            Console.WriteLine("Marca: " + marca + " , modelo: " + modelo + " y año " + anio);
            Console.WriteLine("mi tipo de auto es: " + tipoAuto);
        }
        public int TipoAuto //con esto podes acceder a las variables y cambiarlas.
        {
            get { return tipoAuto; }
            set { tipoAuto = value; }
        }
        
        
    }
    class Moto: Vehiculo
    {
        protected int ruidoMotor;
        public Moto()
        {

        }
        public Moto(int RuidoMotor, int Id, string Marca, string Modelo, int Anio) : base(Id, Marca, Modelo, Anio)
        {
            this.ruidoMotor = RuidoMotor;
            this.id = Id;
            this.marca = Marca;
            this.modelo = Modelo;
            this.anio = Anio;
        }
        public int RuidoMotor
        {
            get { return ruidoMotor; }
            set { ruidoMotor = value; }
        }
        public override void MostrarInfo()
        {
            Console.WriteLine("Hola, soy un auto. Mi id es: " + id);
            Console.WriteLine("Marca: " + marca + " , modelo: " + modelo + " y año " + anio);
            Console.WriteLine("La cantidad de ruido de motor es: " + ruidoMotor);
        }
    }
    class Camion :Vehiculo
    {
        protected bool esTipoCarga;
        public Camion()
        {

        }
        public Camion(bool EsTipoCarga, int Id, string Marca, string Modelo, int Anio) : base(Id, Marca, Modelo, Anio)
        {
            this.esTipoCarga = EsTipoCarga;
            this.id = Id;
            this.marca = Marca;
            this.modelo = Modelo;
            this.anio = Anio;
        }
        public bool EsTipoCarga
        {
            get { return esTipoCarga; }
            set { esTipoCarga = value; }
        }
        public override void MostrarInfo()
        {
            Console.WriteLine("Hola, soy un auto. Mi id es: " + id);
            Console.WriteLine("Marca: " + marca + " , modelo: " + modelo + " y año " + anio);
            Console.WriteLine("Soy un camion de carga?: " + esTipoCarga);
        }
    }
    //Ej 2:
    class Empleado
    {
        protected int id;
        protected string nombre;
        protected string apellido;
        protected double sueldoBase;

        public Empleado()
        {
            
        }
        public Empleado(int Id, string Nombre, string Apellido, float SueldoBase)
        {
            this.id = Id;
            this.nombre = Nombre;
            this.apellido = Apellido;
            this.sueldoBase = SueldoBase;
        }
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        public string Apellido
        {
            get { return apellido; }
            set { apellido = value; }
        }
        public double SueldoBase
        {
            get { return sueldoBase; }
            set { sueldoBase = value; }
        }
        public virtual void CalcularSueldo()
        {
            Console.WriteLine("UuUuU, mirenme, soy un metodo que te asusta.");
        }
        public virtual void MostrarInfo()
        {
            Console.WriteLine("Hola, soy " + nombre + " " + apellido + ". Mi id es: " + id);
        }
    }
    class EmpleadoTemporal : Empleado
    {
        public EmpleadoTemporal()
        {

        }
        public EmpleadoTemporal(int Id, string Nombre, string Apellido, float SueldoBase) : base(Id, Nombre, Apellido, SueldoBase)
        {
            this.id = Id;
            this.nombre = Nombre;
            this.apellido = Apellido;
            this.sueldoBase = SueldoBase;
        }
        public override void CalcularSueldo()
        {
            //base.CalcularSueldo();
            sueldoBase= sueldoBase * 0.95; //le baja el sueldo
            return;
        }
        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine("Y tambien soy un empleado temporal");
        }
    }
    class EmpleadoPermanente : Empleado
    {
        protected int aniosXp;
        public EmpleadoPermanente()
        {

        }
        public EmpleadoPermanente(int AniosXp, int Id, string Nombre, string Apellido, float SueldoBase) : base (Id, Nombre, Apellido, SueldoBase)
        {
            this.id = Id;
            this.nombre = Nombre;
            this.apellido = Apellido;
            this.sueldoBase = SueldoBase;
            this.aniosXp = AniosXp;
        }
        public int AniosXp
        {
            get { return aniosXp; }
            set { aniosXp = value; }
        }
        public override void CalcularSueldo()
        {
            //base.CalcularSueldo();
            sueldoBase = sueldoBase * aniosXp; //le sube el sueldo
            return;
        }
        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine("Mis años de XP son: " + aniosXp);
        }
    }

    //Ej 3:
    class Producto
    {
        protected int id;
        protected string nombre;
        protected double precioBase;

        public Producto()
        {

        }
        public Producto(int Id, string Nombre, double PrecioBase)
        {
            this.id = Id;
            this.nombre = Nombre;
            this.precioBase = PrecioBase;
        }
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        public double PrecioBase
        {
            get { return precioBase; }
            set { precioBase = value; }
        }
        public virtual void MostrarInfo()
        {
            Console.WriteLine("Soy " + nombre + " con id " + id + ". Mi precio es: " + precioBase);
        }
    }
    class ProductoAlimenticio : Producto
    {
        protected string fechaVencimiento;
        public ProductoAlimenticio()
        {

        }
        public ProductoAlimenticio(string FechaVencimiento, int Id, string Nombre, double PrecioBase) : base (Id, Nombre, PrecioBase)
        {
            this.fechaVencimiento = FechaVencimiento;
            this.id = Id;
            this.nombre = Nombre;
            this.precioBase = PrecioBase;
        }
        public string FechaVencimiento
        {
            get { return fechaVencimiento; }
            set { fechaVencimiento = value; }
        }

        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine("Y mi fecha de vencimiento es: " + fechaVencimiento);
        }
    }
    class ProductoElectronico: Producto
    {
        protected string garantia;
        public ProductoElectronico()
        {

        }
        public ProductoElectronico(string Garantia, int Id, string Nombre, double PrecioBase) : base(Id, Nombre, PrecioBase)
        {
            this.garantia = Garantia;
            this.id = Id;
            this.nombre = Nombre;
            this.precioBase = PrecioBase;
        }
        public string Garantia
        {
            get { return garantia; }
            set { garantia = value; }
        }
        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine("Y mi garantía dura hasta: " + garantia);
        }
    }
}
