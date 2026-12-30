// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.InsightDashboardBase.Infrastructure.Data
{
    using eFormApi.BasePn.Abstractions;
    using eFormApi.BasePn.Infrastructure.Database.Entities;
    using Entities;
    using Microsoft.EntityFrameworkCore;

    public class InsightDashboardPnDbContext : DbContext, IPluginDbContext
    {
        public InsightDashboardPnDbContext() { }

        public InsightDashboardPnDbContext(DbContextOptions<InsightDashboardPnDbContext> options) : base(options)
        {
        }

        public DbSet<Dashboard> Dashboards { get; set; }
        public DbSet<DashboardVersion> DashboardVersions { get; set; }
        public DbSet<DashboardItem> DashboardItems { get; set; }
        public DbSet<DashboardItemVersion> DashboardItemVersions { get; set; }
        public DbSet<DashboardItemCompare> DashboardItemCompares { get; set; }
        public DbSet<DashboardItemCompareVersion> DashboardItemCompareVersions { get; set; }
        public DbSet<DashboardItemIgnoredAnswer> DashboardItemIgnoredAnswers { get; set; }
        public DbSet<DashboardItemIgnoredAnswerVersion> DashboardItemIgnoredAnswerVersions { get; set; }

        // default tables
        public DbSet<PluginConfigurationValue> PluginConfigurationValues { get; set; }
        public DbSet<PluginConfigurationValueVersion> PluginConfigurationValueVersions { get; set; }
        public DbSet<PluginPermission> PluginPermissions { get; set; }
        public DbSet<PluginGroupPermission> PluginGroupPermissions { get; set; }
        public DbSet<PluginGroupPermissionVersion> PluginGroupPermissionVersions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Dashboard>()
                .HasIndex(x => x.SurveyId);

            modelBuilder.Entity<Dashboard>()
                .HasIndex(x => x.LocationId);

            modelBuilder.Entity<Dashboard>()
                .HasIndex(x => x.TagId);

            modelBuilder.Entity<Dashboard>()
                .HasIndex(x => x.Name);

            modelBuilder.Entity<DashboardItem>()
                .HasIndex(x => x.FirstQuestionId);

            modelBuilder.Entity<DashboardItem>()
                .HasIndex(x => x.FilterQuestionId);

            modelBuilder.Entity<DashboardItem>()
                .HasIndex(x => x.FilterAnswerId);

            modelBuilder.Entity<DashboardItemCompare>()
                .HasIndex(x => x.LocationId);

            modelBuilder.Entity<DashboardItemCompare>()
                .HasIndex(x => x.TagId);

            modelBuilder.Entity<DashboardItemIgnoredAnswer>()
                .HasIndex(x => x.AnswerId);
        }
    }
}