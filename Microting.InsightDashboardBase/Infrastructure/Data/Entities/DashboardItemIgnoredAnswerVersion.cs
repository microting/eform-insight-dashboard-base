// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microting.eFormApi.BasePn.Infrastructure.Database.Base;

namespace Microting.InsightDashboardBase.Infrastructure.Data.Entities
{
    public class DashboardItemIgnoredAnswerVersion : BaseEntity
    {
        public int AnswerId { get; set; }
        public int DashboardItemId { get; set; }
        public int DashboardItemIgnoredAnswerId { get; set; }
    }
}