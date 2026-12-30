// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microting.EntityFrameworkCore.MySql.Infrastructure;
using Microting.EntityFrameworkCore.MySql.Storage;

namespace Microting.InsightDashboardBase.Infrastructure.Data.Factories
{
    using System;
    using System.Linq;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;

    public class InsightDashboardPnDbContextFactory : IDesignTimeDbContextFactory<InsightDashboardPnDbContext>
    {
        public InsightDashboardPnDbContext CreateDbContext(string[] args)
        {
            var defaultCs = "Server = localhost; port = 3306; Database = insight-pn; user = root; password = secretpassword; Convert Zero Datetime = true;";
            var optionsBuilder = new DbContextOptionsBuilder<InsightDashboardPnDbContext>();
            optionsBuilder.UseMySql(args.Any() ? args[0] : defaultCs, new MariaDbServerVersion(
                ServerVersion.AutoDetect(args.Any() ? args[0] : defaultCs)), mySqlOptionsAction: builder =>
            {
                builder.EnableRetryOnFailure();
            });

            return new InsightDashboardPnDbContext(optionsBuilder.Options);
            // dotnet ef migrations add InitialCreate--project Microting.InsightDashboardBase--startup - project DBMigrator
        }
    }
}