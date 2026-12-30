// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.InsightDashboardBase.Infrastructure.Data.Entities
{
    using Enums;
    using System.Collections.Generic;

    public class DashboardItem : PnBase
    {
        public int FirstQuestionId { get; set; } // questions.id

        public int? FilterQuestionId { get; set; } // questions.id

        public int? FilterAnswerId { get; set; } // options.id

        public DashboardPeriodUnits Period { get; set; }

        public DashboardChartTypes ChartType { get; set; }

        public bool CompareEnabled { get; set; }

        public bool CalculateAverage { get; set; }

        public int Position { get; set; }

        public int DashboardId { get; set; }

        public bool CalculateByWeight { get; set; }

        public virtual Dashboard Dashboard { get; set; }

        public virtual List<DashboardItemCompare> CompareLocationsTags { get; set; }
            = new List<DashboardItemCompare>();

        public virtual List<DashboardItemIgnoredAnswer> IgnoredAnswerValues { get; set; }
            = new List<DashboardItemIgnoredAnswer>();
    }
}
