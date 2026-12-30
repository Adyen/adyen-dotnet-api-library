using System.Net;
using Adyen.Management.Models;
using Adyen.Management.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Adyen.Test.Management
{
    [TestClass]
    public class TerminalsServiceTest
    {
        private static string Mock(string name) => ManagementMocks.Read("terminals/" + name);

        [TestMethod]
        public async Task Given_Pagination_When_ListTerminals_Then_ReturnsFirmwareVersions()
        {
            // Arrange
            string listJson = Mock("list-terminals-firmware.json");
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, listJson);
            var service = mock.Service<ITerminalsTerminalLevelService>();

            // Act
            var response = await service.ListTerminalsAsync(pageNumber: 1, pageSize: 10);

            // Assert
            var request = mock.SingleRequest();
            ManagementAssert.Request(request, HttpMethod.Get, "/v3/terminals");
            ManagementAssert.NoBody(request);
            Assert.AreEqual(2, request.Query.Count);
            Assert.AreEqual("1", request.Query["pageNumber"]);
            Assert.AreEqual("10", request.Query["pageSize"]);
            Assert.IsTrue(response.TryDeserializeOkResponse(out var terminals));
            Assert.AreEqual("1.2.3", terminals.Data[0].ApplicationFirmwareVersion);
            Assert.AreEqual("4.5.6", terminals.Data[0].BluetoothFirmwareVersion);
            ManagementAssert.Json(listJson, mock.Serialize(terminals));
        }

        [TestMethod]
        public async Task Given_ReleaseUpdate_When_CreateTerminalAction_Then_SendsActionAndReturnsTotals()
        {
            // Arrange
            string responseJson = Mock("schedule-release-update-response.json");
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, responseJson);
            var service = mock.Service<ITerminalActionsTerminalLevelService>();
            var request = new ScheduleTerminalActionsRequest
            {
                ActionDetails = new ScheduleTerminalActionsRequestActionDetails(new ReleaseUpdateDetails
                {
                    Type = ReleaseUpdateDetails.TypeEnum.ReleaseUpdate,
                    UpdateAtFirstMaintenanceCall = false
                }),
                TerminalIds = new List<string> { "terminalId" }
            };

            // Act
            var response = await service.CreateTerminalActionAsync(request);

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Post, "/v3/terminals/scheduleActions", Mock("schedule-release-update-request.json"));
            Assert.IsTrue(response.TryDeserializeOkResponse(out var result));
            Assert.AreEqual(1, result.TotalScheduled);
            Assert.AreEqual(0, result.TotalErrors);
            Assert.IsFalse(result.ActionDetails.ReleaseUpdateDetails.UpdateAtFirstMaintenanceCall);
            ManagementAssert.Json(responseJson, mock.Serialize(result));
        }

        [TestMethod]
        [DataRow("unknown-type")]
        [DataRow("missing-type")]
        public async Task Given_UnknownOrMissingActionType_When_CreateTerminalAction_Then_ActionDetailsIsNullAndTotalsAreKept(string fixture)
        {
            // Arrange
            string responseJson = ManagementMocks.Read("terminals/schedule-response-action-details.json",
                ("actionDetails", Mock($"action-details-{fixture}.json")));
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, responseJson);
            var service = mock.Service<ITerminalActionsTerminalLevelService>();
            var request = new ScheduleTerminalActionsRequest
            {
                ActionDetails = new ScheduleTerminalActionsRequestActionDetails(new ForceRebootDetails { Type = ForceRebootDetails.TypeEnum.ForceReboot }),
                TerminalIds = new List<string> { "terminalId" }
            };

            // Act
            var response = await service.CreateTerminalActionAsync(request);

            // Assert
            Assert.IsTrue(response.TryDeserializeOkResponse(out var result));
            Assert.IsNull(result.ActionDetails);
            Assert.AreEqual(1, result.TotalScheduled);
            Assert.AreEqual(0, result.TotalErrors);
            Assert.AreEqual("action-1", result.Items.Single().Id);
        }
    }
}
