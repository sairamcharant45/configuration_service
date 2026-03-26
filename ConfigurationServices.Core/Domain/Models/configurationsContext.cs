using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ConfigurationServices.Core.Domain.Models;

public partial class configurationsContext : DbContext
{
    public configurationsContext()
    {
    }

    public configurationsContext(DbContextOptions<configurationsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AppConfig> AppConfigs { get; set; }

    public virtual DbSet<Banner> Banners { get; set; }

    public virtual DbSet<BannerText> BannerTexts { get; set; }

    public virtual DbSet<ConfigStatus> ConfigStatuses { get; set; }

    public virtual DbSet<DatabaseConfig> DatabaseConfigs { get; set; }

    public virtual DbSet<FieldOption> FieldOptions { get; set; }

    public virtual DbSet<GeneralConfig> GeneralConfigs { get; set; }

    public virtual DbSet<OnboardingMethod> OnboardingMethods { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppConfig>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("app_config_pkey");

            entity.ToTable("app_config");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.LatestVersion)
                .HasMaxLength(45)
                .HasColumnName("latest_version");
            entity.Property(e => e.MinimumVersion)
                .HasMaxLength(45)
                .HasColumnName("minimum_version");
            entity.Property(e => e.OsVersion)
                .HasMaxLength(45)
                .HasColumnName("os_version");
            entity.Property(e => e.UpdateLink)
                .HasMaxLength(250)
                .HasColumnName("update_link");
        });

        modelBuilder.Entity<Banner>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("banners_pkey");

            entity.ToTable("banners");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(50)
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate).HasColumnName("created_date");
            entity.Property(e => e.Name)
                .HasMaxLength(256)
                .HasColumnName("name");
            entity.Property(e => e.Uid)
                .HasMaxLength(256)
                .HasColumnName("uid");
            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(50)
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate).HasColumnName("updated_date");
            entity.Property(e => e.Value).HasColumnName("value");
        });

        modelBuilder.Entity<BannerText>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("banner_texts_pkey");

            entity.ToTable("banner_texts");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(50)
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate).HasColumnName("created_date");
            entity.Property(e => e.Name)
                .HasMaxLength(256)
                .HasColumnName("name");
            entity.Property(e => e.Uid)
                .HasMaxLength(256)
                .HasColumnName("uid");
            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(50)
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate).HasColumnName("updated_date");
            entity.Property(e => e.Value).HasColumnName("value");
        });

        modelBuilder.Entity<ConfigStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("config_status_pkey");

            entity.ToTable("config_status");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ConfigName)
                .HasMaxLength(50)
                .HasColumnName("config_name");
            entity.Property(e => e.ConfigUpdate).HasColumnName("config_update");
            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(50)
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_date");
        });

        modelBuilder.Entity<DatabaseConfig>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("database_config_pkey");

            entity.ToTable("database_config");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(50)
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedTime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_time");
            entity.Property(e => e.DatabaseCredentials).HasColumnName("database_credentials");
            entity.Property(e => e.DatabaseName)
                .HasMaxLength(50)
                .HasColumnName("database_name");
            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(50)
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedTime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_time");
        });

        modelBuilder.Entity<FieldOption>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("field_options_pkey");

            entity.ToTable("field_options");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.Value).HasColumnName("value");
        });

        modelBuilder.Entity<GeneralConfig>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.ConfigName }).HasName("general_config_pkey");

            entity.ToTable("general_config");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");
            entity.Property(e => e.ConfigName)
                .HasMaxLength(256)
                .HasColumnName("config_name");
            entity.Property(e => e.ConfigValue).HasColumnName("config_value");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(50)
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_date");
            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(50)
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_date");
        });

        modelBuilder.Entity<OnboardingMethod>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("onboarding_methods_pkey");

            entity.ToTable("onboarding_methods");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ApplicableStakeHolder)
                .HasMaxLength(500)
                .HasColumnName("applicable_stake_holder");
            entity.Property(e => e.CaptureIdImage)
                .HasMaxLength(500)
                .HasColumnName("capture_id_image");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(500)
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedTime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_time");
            entity.Property(e => e.DataCapturingMethods)
                .HasMaxLength(500)
                .HasColumnName("data_capturing_methods");
            entity.Property(e => e.Loa)
                .HasMaxLength(500)
                .HasColumnName("loa");
            entity.Property(e => e.MethodId)
                .HasMaxLength(500)
                .HasColumnName("method_id");
            entity.Property(e => e.Name)
                .HasMaxLength(500)
                .HasColumnName("name");
            entity.Property(e => e.NfcSupported).HasColumnName("nfc_supported");
            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(500)
                .HasColumnName("updated_by");
            entity.Property(e => e.UpdatedTime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_time");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
