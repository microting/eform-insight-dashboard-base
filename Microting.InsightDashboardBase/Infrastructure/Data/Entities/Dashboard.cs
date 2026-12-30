// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.InsightDashboardBase.Infrastructure.Data.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class Dashboard : PnBase
    {
        [StringLength(250)]
        public string Name { get; set; }
        public int SurveyId { get; set; } // Question set
        public int? LocationId { get; set; } // Site id
        public int? TagId { get; set; } // Tag id
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public bool Today { get; set; }

        public virtual List<DashboardItem> DashboardItems { get; set; }
            = new List<DashboardItem>();
    }
}
