using Golden_Club_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Golden_Club_Backend.Data;

public class GoldenClubDbContext : DbContext
{
    public GoldenClubDbContext(DbContextOptions<GoldenClubDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Customer> Customers => Set<Customer>();


    public DbSet<SpaceType> SpaceTypes => Set<SpaceType>();
    public DbSet<Space> Spaces => Set<Space>();
    public DbSet<SpaceRate> SpaceRates => Set<SpaceRate>();
    public DbSet<SpaceBlock> SpaceBlocks => Set<SpaceBlock>();
    public DbSet<ReservationStatus> ReservationStatuses => Set<ReservationStatus>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<ReservationSpace> ReservationSpaces => Set<ReservationSpace>();

    public DbSet<EquipmentType> EquipmentTypes => Set<EquipmentType>();
    public DbSet<Equipment> Equipments => Set<Equipment>();
    public DbSet<ReservationEquipment> ReservationEquipments => Set<ReservationEquipment>();
    public DbSet<Package> Packages => Set<Package>();
    public DbSet<PackageItem> PackageItems => Set<PackageItem>();
    public DbSet<EventReservation> EventReservations => Set<EventReservation>();
    public DbSet<EventGuest> EventGuests => Set<EventGuest>();


    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<PurchaseDetail> PurchaseDetails => Set<PurchaseDetail>();
    public DbSet<BarSale> BarSales => Set<BarSale>();
    public DbSet<BarSaleDetail> BarSaleDetails => Set<BarSaleDetail>();

    public DbSet<LoyaltyLevel> LoyaltyLevels => Set<LoyaltyLevel>();
    public DbSet<LoyaltyCard> LoyaltyCards => Set<LoyaltyCard>();
    public DbSet<LoyaltyMovement> LoyaltyMovements => Set<LoyaltyMovement>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            var tableName = entity.GetTableName();
            if (!string.IsNullOrEmpty(tableName))
            {
                entity.SetTableName(ToSnakeCase(tableName));
            }

            foreach (var property in entity.GetProperties())
            {
                property.SetColumnName(ToSnakeCase(property.Name));
            }

            foreach (var key in entity.GetKeys())
            {
                key.SetName(ToSnakeCase(key.GetName()!));
            }

            foreach (var foreignKey in entity.GetForeignKeys())
            {
                foreignKey.SetConstraintName(ToSnakeCase(foreignKey.GetConstraintName()!));
            }

            foreach (var index in entity.GetIndexes())
            {
                index.SetDatabaseName(ToSnakeCase(index.GetDatabaseName()!));
            }
        }

        modelBuilder.Entity<User>().ToTable("usuarios");
        modelBuilder.Entity<Role>().ToTable("roles");
        modelBuilder.Entity<UserRole>().ToTable("usuario_rol");
        modelBuilder.Entity<Customer>().ToTable("clientes");
        modelBuilder.Entity<SpaceType>().ToTable("tipos_espacio");
        modelBuilder.Entity<Space>().ToTable("espacios");
        modelBuilder.Entity<SpaceRate>().ToTable("tarifas_espacio");
        modelBuilder.Entity<SpaceBlock>().ToTable("bloqueos_espacio");
        modelBuilder.Entity<ReservationStatus>().ToTable("estados_reserva");
        modelBuilder.Entity<Reservation>().ToTable("reservas");
        modelBuilder.Entity<ReservationSpace>().ToTable("reserva_espacio");
        modelBuilder.Entity<EquipmentType>().ToTable("tipos_equipamiento");
        modelBuilder.Entity<Equipment>().ToTable("equipamientos");
        modelBuilder.Entity<ReservationEquipment>().ToTable("reserva_equipamiento");
        modelBuilder.Entity<Package>().ToTable("paquetes");
        modelBuilder.Entity<PackageItem>().ToTable("items_paquete");
        modelBuilder.Entity<EventReservation>().ToTable("reservas_evento");
        modelBuilder.Entity<EventGuest>().ToTable("invitados_evento");
        modelBuilder.Entity<ProductCategory>().ToTable("categorias_producto");
        modelBuilder.Entity<Product>().ToTable("productos");
        modelBuilder.Entity<Supplier>().ToTable("proveedores");
        modelBuilder.Entity<Purchase>().ToTable("compras");
        modelBuilder.Entity<PurchaseDetail>().ToTable("detalles_compra");
        modelBuilder.Entity<BarSale>().ToTable("ventas_bar");
        modelBuilder.Entity<BarSaleDetail>().ToTable("detalles_venta_bar");
        modelBuilder.Entity<LoyaltyLevel>().ToTable("niveles_fidelizacion");
        modelBuilder.Entity<LoyaltyCard>().ToTable("tarjetas_fidelizacion");
        modelBuilder.Entity<LoyaltyMovement>().ToTable("movimientos_fidelizacion");
        modelBuilder.Entity<Payment>().ToTable("pagos");

       
        modelBuilder.Entity<SpaceRate>(e =>
        {
            e.Property(x => x.Price).HasColumnType("decimal(10,2)");
            e.ToTable(t => t.HasCheckConstraint("ck_tarifas_espacio_dia", "day_of_week BETWEEN 0 AND 6"));
            e.ToTable(t => t.HasCheckConstraint("ck_tarifas_espacio_precio", "price >= 0"));
        });

        modelBuilder.Entity<ReservationSpace>(e =>
            e.Property(x => x.UnitPrice).HasColumnType("decimal(10,2)"));

        modelBuilder.Entity<ReservationEquipment>(e =>
            e.Property(x => x.UnitPrice).HasColumnType("decimal(10,2)"));

        modelBuilder.Entity<Package>(e =>
            e.Property(x => x.Price).HasColumnType("decimal(10,2)"));

        modelBuilder.Entity<PackageItem>(e =>
            e.Property(x => x.Quantity).HasColumnType("decimal(10,2)"));

        modelBuilder.Entity<Product>(e =>
        {
            e.Property(x => x.Stock).HasColumnType("decimal(10,2)");
            e.Property(x => x.SalePrice).HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<PurchaseDetail>(e =>
        {
            e.Property(x => x.Quantity).HasColumnType("decimal(10,2)");
            e.Property(x => x.UnitCost).HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<BarSaleDetail>(e =>
        {
            e.Property(x => x.Quantity).HasColumnType("decimal(10,2)");
            e.Property(x => x.UnitPrice).HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<Payment>(e =>
            e.Property(x => x.Amount).HasColumnType("decimal(10,2)"));

        
        modelBuilder.Entity<User>().HasIndex(x => x.Username).IsUnique();
        modelBuilder.Entity<User>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<Role>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Customer>().HasIndex(x => x.UserId).IsUnique();
        modelBuilder.Entity<Customer>().HasIndex(x => x.DocumentNumber).IsUnique();
        modelBuilder.Entity<SpaceType>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<ReservationStatus>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<EquipmentType>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Equipment>().HasIndex(x => x.Code).IsUnique();
        modelBuilder.Entity<Package>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<EventReservation>().HasIndex(x => x.ReservationId).IsUnique();
        modelBuilder.Entity<ProductCategory>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Product>().HasIndex(x => x.Code).IsUnique();
        modelBuilder.Entity<Supplier>().HasIndex(x => x.TaxId).IsUnique();
        modelBuilder.Entity<LoyaltyLevel>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<LoyaltyCard>().HasIndex(x => x.CustomerId).IsUnique();
        modelBuilder.Entity<LoyaltyCard>().HasIndex(x => x.CardNumber).IsUnique();
    }

    private static string ToSnakeCase(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return input;

        var chars = new List<char>(input.Length + 5);
        for (int i = 0; i < input.Length; i++)
        {
            var c = input[i];
            if (char.IsUpper(c))
            {
                if (i > 0 && (char.IsLower(input[i - 1]) || (i + 1 < input.Length && char.IsLower(input[i + 1]))))
                {
                    chars.Add('_');
                }
                chars.Add(char.ToLowerInvariant(c));
            }
            else
            {
                chars.Add(c);
            }
        }
        return new string(chars.ToArray());
    }
}