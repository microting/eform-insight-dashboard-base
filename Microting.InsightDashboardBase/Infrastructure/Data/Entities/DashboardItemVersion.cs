// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.InsightDashboardBase.Infrastructure.Data.Entities
{
    using eFormApi.BasePn.Infrastructure.Database.Base;
    using Enums;

    public class DashboardItemVersion : BaseEntity
    {
        public int FirstQuestionId { get; set; } // questions.id

        public int? FilterQuestionId { get; set; } // questions.id

        public int? FilterAnswerId { get; set; } // options.id

        public DashboardPeriodUnits Period { get; set; }

        public DashboardChartTypes ChartType { get; set; }

        public bool CompareEnabled { get; set; }

        public bool CalculateAverage { get; set; }

        public int Position { get; set; }

        public int DashboardItemId { get; set; }

        public virtual DashboardItem DashboardItem { get; set; }

        public bool CalculateByWeight { get; set; }
    }
}