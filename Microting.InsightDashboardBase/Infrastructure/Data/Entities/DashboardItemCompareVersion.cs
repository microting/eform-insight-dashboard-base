// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microting.eFormApi.BasePn.Infrastructure.Database.Base;

namespace Microting.InsightDashboardBase.Infrastructure.Data.Entities
{
    public class DashboardItemCompareVersion : BaseEntity
    {
        public int? LocationId { get; set; }
        public int? TagId { get; set; }
        public int Position { get; set; }
        public int DashboardItemId { get; set; }
        public int DashboardItemCompareId { get; set; }
    }
}