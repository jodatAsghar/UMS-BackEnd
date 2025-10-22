using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace UserManag.EFModels;

public partial class UmsContext : DbContext
{
    public UmsContext()
    {
    }

    public UmsContext(DbContextOptions<UmsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AppDepartment> AppDepartments { get; set; }

    public virtual DbSet<AppGroup> AppGroups { get; set; }

    public virtual DbSet<AppOrganization> AppOrganizations { get; set; }

    public virtual DbSet<AppPermission> AppPermissions { get; set; }

    public virtual DbSet<AppUser> AppUsers { get; set; }

    public virtual DbSet<EmailTemplate> EmailTemplates { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=10.1.3.150;Initial Catalog=UserManagement;Persist Security Info=True;User ID=DarEngi;Password=Test@12345;Encrypt=True;Trust Server Certificate=True", x => x.UseNetTopologySuite());

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppDepartment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Departme__C22324220493186F");

            entity.ToTable("AppDepartment");

            entity.HasIndex(e => e.DepartmentCode, "UQ_Department_Code").IsUnique();

            entity.HasIndex(e => e.Guid, "UQ_Department_Guid").IsUnique();

            entity.HasIndex(e => e.DepartmentCode, "UQ__Departme__EBC3495EE78AE28D").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ContactEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("contact_email");
            entity.Property(e => e.ContactPhone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("contact_phone");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.DepartmentCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("department_code");
            entity.Property(e => e.DepartmentId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("department_id");
            entity.Property(e => e.DepartmentName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("department_name");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Guid)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("guid");
            entity.Property(e => e.HeadOfDepartment)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("head_of_department");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<AppGroup>(entity =>
        {
            entity.ToTable("AppGroup");

            entity.HasIndex(e => e.Name, "UQ_AppGroup_name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");

            entity.HasMany(d => d.Permissions).WithMany(p => p.Groups)
                .UsingEntity<Dictionary<string, object>>(
                    "AppGroupPermission",
                    r => r.HasOne<AppPermission>().WithMany()
                        .HasForeignKey("Permissionid")
                        .HasConstraintName("FK_AppGroupPermission_AppPermission"),
                    l => l.HasOne<AppGroup>().WithMany()
                        .HasForeignKey("Groupid")
                        .HasConstraintName("FK_AppGroupPermission_AppGroup"),
                    j =>
                    {
                        j.HasKey("Groupid", "Permissionid");
                        j.ToTable("AppGroupPermission");
                        j.IndexerProperty<int>("Groupid").HasColumnName("groupid");
                        j.IndexerProperty<int>("Permissionid").HasColumnName("permissionid");
                    });
        });

        modelBuilder.Entity<AppOrganization>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_PCOrganization");

            entity.ToTable("AppOrganization");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CommercialNumber)
                .HasMaxLength(15)
                .HasColumnName("commercialNumber");
            entity.Property(e => e.ContactInfo)
                .HasMaxLength(50)
                .HasColumnName("contactInfo");
            entity.Property(e => e.CountryOfOrigin)
                .HasMaxLength(50)
                .HasColumnName("countryOfOrigin");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("createDate");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
            entity.Property(e => e.Namear).HasColumnName("namear");
            entity.Property(e => e.PictureUrl)
                .HasMaxLength(500)
                .HasColumnName("pictureUrl");
            entity.Property(e => e.Sector)
                .HasMaxLength(50)
                .HasColumnName("sector");
            entity.Property(e => e.UpdateDate).HasColumnName("updateDate");
            entity.Property(e => e.Website)
                .HasMaxLength(50)
                .HasColumnName("website");
        });

        modelBuilder.Entity<AppPermission>(entity =>
        {
            entity.ToTable("AppPermission");

            entity.HasIndex(e => e.Name, "UQ_AppPermission_name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("AppUser");

            entity.HasIndex(e => e.Email, "UQ_AppUser_email").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Avatar)
                .HasMaxLength(500)
                .HasColumnName("avatar");
            entity.Property(e => e.Bio).HasColumnName("bio");
            entity.Property(e => e.ContactInfo)
                .HasMaxLength(15)
                .HasColumnName("contactInfo");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("createDate");
            entity.Property(e => e.DepartmentId).HasColumnName("departmentId");
            entity.Property(e => e.Desigination)
                .HasMaxLength(500)
                .HasColumnName("desigination");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.Firstname)
                .HasMaxLength(100)
                .HasColumnName("firstname");
            entity.Property(e => e.Isactive)
                .HasDefaultValue(false)
                .HasColumnName("isactive");
            entity.Property(e => e.JoinDate).HasColumnName("joinDate");
            entity.Property(e => e.Lastname)
                .HasMaxLength(100)
                .HasColumnName("lastname");
            entity.Property(e => e.Location)
                .HasMaxLength(150)
                .HasColumnName("location");
            entity.Property(e => e.OrganizationId).HasColumnName("organizationId");
            entity.Property(e => e.Passwordhash).HasColumnName("passwordhash");
            entity.Property(e => e.Salt).HasColumnName("salt");
            entity.Property(e => e.UpdateDate)
                .HasColumnType("datetime")
                .HasColumnName("updateDate");
            entity.Property(e => e.Website)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("website");

            entity.HasOne(d => d.Department).WithMany(p => p.AppUsers)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK_AppUser_Department");

            entity.HasOne(d => d.Organization).WithMany(p => p.AppUsers)
                .HasForeignKey(d => d.OrganizationId)
                .HasConstraintName("FK_AppUser_PCOrganization");

            entity.HasMany(d => d.Groups).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "AppUserGroup",
                    r => r.HasOne<AppGroup>().WithMany()
                        .HasForeignKey("Groupid")
                        .HasConstraintName("FK_AppUserGroup_AppGroup"),
                    l => l.HasOne<AppUser>().WithMany()
                        .HasForeignKey("Userid")
                        .HasConstraintName("FK_AppUserGroup_AppUser"),
                    j =>
                    {
                        j.HasKey("Userid", "Groupid");
                        j.ToTable("AppUserGroup");
                        j.IndexerProperty<int>("Userid").HasColumnName("userid");
                        j.IndexerProperty<int>("Groupid").HasColumnName("groupid");
                    });
        });

        modelBuilder.Entity<EmailTemplate>(entity =>
        {
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Subject).HasMaxLength(255);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
