// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.InsightDashboardBase.Infrastructure.Enums
{
    public enum DashboardChartTypes
    {
        Line = 1,
        Pie,
        AdvancedPie,
        PieGrid,
        HorizontalBar,
        HorizontalBarStacked,
        HorizontalBarGrouped,
        VerticalBar,
        VerticalBarStacked,
        VerticalBarGrouped,
        GroupedStackedBarChart,

        /// <summary>
        /// 100% stacked vertical bars, one band per location or tag.
        ///
        /// Appended, never inserted: DashboardItem.ChartType is persisted as a
        /// plain int with no string conversion, so renumbering this enum would
        /// silently reclassify every dashboard item already saved.
        /// </summary>
        GroupedNormalizedStackedBarChart
    }
}