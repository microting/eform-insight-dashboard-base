// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.InsightDashboardBase.Tests
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;
    using Base;
    using eForm.Infrastructure.Constants;
    using Helpers;
    using Infrastructure.Data.Entities;
    using Microsoft.EntityFrameworkCore;
    using NUnit.Framework;

    [TestFixture]
    public class DashboardItemIgnoredAnswerUTests : DbTestFixture
    {
        [Test]
        public async Task DashboardItemIgnoredAnswer_Create_DoesCreate()
        {
            // Arrange
            var dashboardItemIgnoredAnswer = await DashboardHelpers.CreateDashboardItemIgnoredAnswer(DbContext);

            // Assert
            DashboardItemIgnoredAnswer dbDashboardItemIgnoredAnswer =
                DbContext.DashboardItemIgnoredAnswers.AsNoTracking().First();
            List<DashboardItemIgnoredAnswer> dashboardItemIgnoredAnswers =
                DbContext.DashboardItemIgnoredAnswers.AsNoTracking().ToList();

            Assert.That(dbDashboardItemIgnoredAnswer, Is.Not.Null);
            Assert.That(dashboardItemIgnoredAnswers.Count, Is.EqualTo(1));

            Assert.That(dbDashboardItemIgnoredAnswer.Id, Is.EqualTo(dashboardItemIgnoredAnswer.Id));
            Assert.That(dbDashboardItemIgnoredAnswer.Version, Is.EqualTo(1));
            Assert.That(dbDashboardItemIgnoredAnswer.WorkflowState, Is.EqualTo(dashboardItemIgnoredAnswer.WorkflowState));
            Assert.That(dbDashboardItemIgnoredAnswer.CreatedAt.ToString(CultureInfo.InvariantCulture),
                Is.EqualTo(dashboardItemIgnoredAnswer.CreatedAt.ToString(CultureInfo.InvariantCulture)));
            Assert.That(dbDashboardItemIgnoredAnswer.CreatedByUserId, Is.EqualTo(dashboardItemIgnoredAnswer.CreatedByUserId));
            Assert.That(dbDashboardItemIgnoredAnswer.UpdatedAt.ToString(), Is.EqualTo(dashboardItemIgnoredAnswer.UpdatedAt.ToString()));
            Assert.That(dbDashboardItemIgnoredAnswer.UpdatedByUserId, Is.EqualTo(dashboardItemIgnoredAnswer.UpdatedByUserId));
            Assert.That(dbDashboardItemIgnoredAnswer.AnswerId, Is.EqualTo(dashboardItemIgnoredAnswer.AnswerId));
            Assert.That(dbDashboardItemIgnoredAnswer.DashboardItemId, Is.EqualTo(dashboardItemIgnoredAnswer.DashboardItemId));
        }

        [Test]
        public async Task DashboardItemIgnoredAnswer_Delete_DoesDelete()
        {
            // Arrange
            var dashboardItemIgnoredAnswer = await DashboardHelpers.CreateDashboardItemIgnoredAnswer(DbContext);

            // Act
            await dashboardItemIgnoredAnswer.Delete(DbContext);

            // Assert
            DashboardItemIgnoredAnswer dbDashboardItemIgnoredAnswer = DbContext.DashboardItemIgnoredAnswers.AsNoTracking().First();
            List<DashboardItemIgnoredAnswer> dashboardItemIgnoredAnswers = DbContext.DashboardItemIgnoredAnswers.AsNoTracking().ToList();

            Assert.That(dbDashboardItemIgnoredAnswer, Is.Not.Null);
            Assert.That(dashboardItemIgnoredAnswers.Count, Is.EqualTo(1));

            Assert.That(dbDashboardItemIgnoredAnswer.Id, Is.EqualTo(dashboardItemIgnoredAnswer.Id));
            Assert.That(dbDashboardItemIgnoredAnswer.Version, Is.EqualTo(2));
            Assert.That(dbDashboardItemIgnoredAnswer.WorkflowState, Is.EqualTo(Constants.WorkflowStates.Removed));
            Assert.That(dbDashboardItemIgnoredAnswer.CreatedAt.ToString(CultureInfo.InvariantCulture), Is.EqualTo(dashboardItemIgnoredAnswer.CreatedAt.ToString(CultureInfo.InvariantCulture)));
            Assert.That(dbDashboardItemIgnoredAnswer.CreatedByUserId, Is.EqualTo(dashboardItemIgnoredAnswer.CreatedByUserId));
            Assert.That(dbDashboardItemIgnoredAnswer.UpdatedByUserId, Is.EqualTo(dashboardItemIgnoredAnswer.UpdatedByUserId));
            Assert.That(dbDashboardItemIgnoredAnswer.AnswerId, Is.EqualTo(dashboardItemIgnoredAnswer.AnswerId));
        }
    }
}