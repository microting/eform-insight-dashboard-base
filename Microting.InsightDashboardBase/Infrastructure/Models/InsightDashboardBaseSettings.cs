// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.InsightDashboardBase.Infrastructure.Models
{
    public class InsightDashboardBaseSettings
    {
        public string MaxNumberOfWorkers { get; set; }
        public string MaxParallelism { get; set; }
        public string SdkConnectionString { get; set; }
    }
}