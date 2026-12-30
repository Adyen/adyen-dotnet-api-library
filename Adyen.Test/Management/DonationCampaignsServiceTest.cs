using System.Net;
using System.Text.Json;
using Adyen.Core;
using Adyen.Core.Client;
using Adyen.Management.Models;
using Adyen.Management.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Adyen.Test.Management
{
    [TestClass]
    public class DonationCampaignsServiceTest
    {
        private const string CompanyId = "company/1";
        private const string CampaignId = "campaign/1";
        private const string CampaignsPath = "/v3/companies/company%2F1/campaignManagement";
        private const string CampaignPath = CampaignsPath + "/campaign%2F1";

        private static string CampaignJson => Mock("donation-campaign.json");
        private static string NonprofitsJson => Mock("nonprofits.json");
        private static string ErrorJson => Mock("error-422.json");

        private static string Mock(string name) => ManagementMocks.Read("donation-campaigns/" + name);

        private static RequestOptions CustomHeaders() =>
            new RequestOptions().AddAdditionalHeaders(new Dictionary<string, string> { { "x-test-source", "donation-tests" } });

        private static void AssertCustomHeader(RecordedRequest request) =>
            Assert.AreEqual("donation-tests", request.Headers["x-test-source"]);

        [TestMethod]
        public async Task Given_CampaignRequestAndCustomHeader_When_CreateDonationCampaign_Then_SendsBodyAndReturnsCampaign()
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, CampaignJson);
            var service = mock.Service<IDonationCampaignsService>();

            // Act
            var response = await service.CreateDonationCampaignAsync(CompanyId, CampaignRequest(), CustomHeaders());

            // Assert
            var request = mock.SingleRequest();
            ManagementAssert.Request(request, HttpMethod.Post, CampaignsPath, Mock("create-request.json"));
            AssertCustomHeader(request);
            Assert.IsTrue(response.TryDeserializeOkResponse(out var campaign));
            Assert.AreEqual(CampaignId, campaign.Id);
            Assert.AreEqual(DonationCampaignStatus.Active, campaign.Status);
            Assert.AreEqual("Test nonprofit", campaign.NonprofitCause.NonprofitName);
            Assert.AreEqual(DonationFlow.TwoStep, campaign.InPerson.DonationFlow);
            CollectionAssert.AreEqual(new List<long> { 100, 200 }, campaign.InPerson.Amounts[0].Amounts);
            Assert.AreEqual(DonationType.FixedAmountsRoundup, campaign.Online.DonationType);
            Assert.AreEqual(0, campaign.Online.StoreIds.Count);
            ManagementAssert.Json(CampaignJson, mock.Serialize(campaign));
        }

        [TestMethod]
        [DataRow("values")]
        [DataRow("nulls")]
        [DataRow("channels-null")]
        [DataRow("omitted")]
        public async Task Given_CampaignUpdate_When_UpdateDonationCampaign_Then_SendsExactPatch(string updateCase)
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, CampaignJson);
            var service = mock.Service<IDonationCampaignsService>();
            var update = CampaignUpdate(updateCase);

            // Act
            var response = await service.UpdateDonationCampaignAsync(CompanyId, CampaignId, update, CustomHeaders());

            // Assert
            var request = mock.SingleRequest();
            AssertCustomHeader(request);
            ManagementAssert.Request(request, HttpMethod.Patch, CampaignPath, Mock($"update-{updateCase}.json"));
            Assert.IsTrue(response.TryDeserializeOkResponse(out var campaign));
            Assert.AreEqual(CampaignId, campaign.Id);
        }

        [TestMethod]
        [DataRow("activate")]
        [DataRow("end")]
        public async Task Given_StatusTransition_When_UpdateDonationCampaignStatus_Then_PostsWithoutBody(string transition)
        {
            // Arrange
            bool activate = transition == "activate";
            string body = activate ? CampaignJson : Mock("ended-campaign.json");
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, body);
            var service = mock.Service<IDonationCampaignsService>();
            var status = activate ? CampaignStatusTransition.Activate : CampaignStatusTransition.End;

            // Act
            var response = await service.UpdateDonationCampaignStatusAsync(CompanyId, CampaignId, status, CustomHeaders());

            // Assert
            var request = mock.SingleRequest();
            AssertCustomHeader(request);
            ManagementAssert.Request(request, HttpMethod.Post, CampaignPath + "/status/" + transition);
            ManagementAssert.NoBody(request);
            Assert.IsTrue(response.TryDeserializeOkResponse(out var campaign));
            Assert.AreEqual(CampaignId, campaign.Id);
            Assert.AreEqual(activate ? DonationCampaignStatus.Active : DonationCampaignStatus.Ended, campaign.Status);
            Assert.AreEqual(new DateTimeOffset(2026, 6, 18, 10, 28, 59, 820, TimeSpan.Zero), campaign.ActivatedAt);
            DateTimeOffset? expectedEnd = activate ? null : new DateTimeOffset(2026, 6, 19, 11, 30, 0, TimeSpan.Zero);
            Assert.AreEqual(expectedEnd, campaign.EndedAt);
        }

        [TestMethod]
        public async Task Given_Campaign_When_DeleteDonationCampaign_Then_SendsNoBodyAndReturnsNoContent()
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.NoContent);
            var service = mock.Service<IDonationCampaignsService>();

            // Act
            var response = await service.DeleteDonationCampaignAsync(CompanyId, CampaignId, CustomHeaders());

            // Assert
            var request = mock.SingleRequest();
            AssertCustomHeader(request);
            ManagementAssert.Request(request, HttpMethod.Delete, CampaignPath);
            ManagementAssert.NoBody(request);
            Assert.IsTrue(response.IsNoContent);
        }

        [TestMethod]
        [DataRow("active", 2, 10)]
        [DataRow("ended", null, null)]
        [DataRow(null, 2, null)]
        [DataRow(null, null, 10)]
        public async Task Given_Filters_When_ListDonationCampaignsForAccountHolder_Then_SendsOnlyGivenQueryAndReturnsLinks(
            string status, int? pageNumber, int? pageSize)
        {
            // Arrange
            string page = (pageNumber ?? 1).ToString();
            string listJson = ManagementMocks.Read("donation-campaigns/list-campaigns.json",
                ("page", page), ("status", status ?? "active"));
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, listJson);
            var service = mock.Service<IDonationCampaignsService>();

            // Act
            var response = await service.ListDonationCampaignsForAccountHolderAsync(CompanyId, "holder/1",
                status == null ? default : new Option<string>(status),
                pageNumber.HasValue ? new Option<int>(pageNumber.Value) : default,
                pageSize.HasValue ? new Option<int>(pageSize.Value) : default, CustomHeaders());

            // Assert
            var request = mock.SingleRequest();
            ManagementAssert.Request(request, HttpMethod.Get, CampaignsPath + "/accountHolders/holder%2F1");
            ManagementAssert.NoBody(request);
            AssertCustomHeader(request);
            Assert.AreEqual(status, request.Query["status"]);
            Assert.AreEqual(pageNumber?.ToString(), request.Query["pageNumber"]);
            Assert.AreEqual(pageSize?.ToString(), request.Query["pageSize"]);
            Assert.AreEqual(new object[] { status, pageNumber, pageSize }.Count(value => value != null), request.Query.Count);
            Assert.IsTrue(response.TryDeserializeOkResponse(out var result));
            Assert.AreEqual($"https://management-test.adyen.com/v3/campaigns?pageNumber={page}", result.Links.Self.Href);
            Assert.AreEqual(CampaignId, result.Campaigns.Single().Id);
            ManagementAssert.Json(listJson, mock.Serialize(result));
        }

        [TestMethod]
        [DataRow("list-campaigns-missing.json")]
        [DataRow("list-campaigns-empty.json")]
        public async Task Given_MissingOrEmptyCampaigns_When_ListDonationCampaignsForAccountHolder_Then_ShapeIsPreserved(string fixture)
        {
            // Arrange
            string listJson = Mock(fixture);
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, listJson);
            var service = mock.Service<IDonationCampaignsService>();

            // Act
            var response = await service.ListDonationCampaignsForAccountHolderAsync(CompanyId, "holder/1");

            // Assert
            ManagementAssert.NoQuery(mock.SingleRequest());
            Assert.IsTrue(response.TryDeserializeOkResponse(out var result));
            Assert.AreEqual(0, result.ItemsTotal);
            ManagementAssert.Json(listJson, mock.Serialize(result));
        }

        [TestMethod]
        [DataRow("campaigns", "itemsTotal")]
        [DataRow("campaigns", "pagesTotal")]
        [DataRow("nonprofits", "itemsTotal")]
        [DataRow("nonprofits", "pagesTotal")]
        public async Task Given_NullPaginationTotal_When_List_Then_DeserializationFails(string operation, string field)
        {
            // Arrange
            string body = """{"itemsTotal":1,"pagesTotal":1}""".Replace($"\"{field}\":1", $"\"{field}\":null");
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, body);
            var service = mock.Service<IDonationCampaignsService>();

            // Act & Assert
            string model;
            if (operation == "campaigns")
            {
                model = nameof(ListDonationCampaignsResponse);
                var response = await service.ListDonationCampaignsForAccountHolderAsync(CompanyId, "holder/1");
                Assert.IsFalse(response.TryDeserializeOkResponse(out var result));
                Assert.IsNull(result);
                var exception = Assert.ThrowsExactly<JsonException>(() => response.Ok());
                StringAssert.Contains(exception.Message, $"Property '{field}' on '{model}' cannot be null.");
            }
            else
            {
                model = nameof(ListNonprofitsResponse);
                var response = await service.ListNonprofitsAsync(CompanyId, new ListNonprofitsRequest { AccountHolderIds = new List<string> { "holder/1" } });
                Assert.IsFalse(response.TryDeserializeOkResponse(out var result));
                Assert.IsNull(result);
                var exception = Assert.ThrowsExactly<JsonException>(() => response.Ok());
                StringAssert.Contains(exception.Message, $"Property '{field}' on '{model}' cannot be null.");
            }
            Assert.AreEqual(1, mock.Requests.Count);
        }

        [TestMethod]
        [DataRow("unsdg_6")]
        [DataRow("unsdg_6,unsdg_2")]
        public async Task Given_SearchAndGoal_When_ListNonprofits_Then_SendsBodyAndEscapedQuery(string goal)
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, NonprofitsJson);
            var service = mock.Service<IDonationCampaignsService>();
            var request = new ListNonprofitsRequest { AccountHolderIds = new List<string> { "holder/1" } };

            // Act
            var response = await service.ListNonprofitsAsync(CompanyId, request, "water & sanitation", 2, 100, goal, CustomHeaders());

            // Assert
            var recorded = mock.SingleRequest();
            ManagementAssert.Request(recorded, HttpMethod.Post, "/v3/companies/company%2F1/nonprofits", Mock("list-nonprofits-request.json"));
            Assert.AreEqual(4, recorded.Query.Count);
            Assert.AreEqual("water & sanitation", recorded.Query["searchTerm"]);
            Assert.AreEqual("2", recorded.Query["pageNumber"]);
            Assert.AreEqual("100", recorded.Query["pageSize"]);
            Assert.AreEqual(goal, recorded.Query["goal"]);
            AssertCustomHeader(recorded);
            Assert.IsTrue(response.TryDeserializeOkResponse(out var result));
            var nonprofit = result.Nonprofits.Single();
            CollectionAssert.AreEqual(new[] { "en-US", "nl-NL" }, nonprofit.Causes[0].Locales);
            ManagementAssert.Json(NonprofitsJson, mock.Serialize(result));
        }

        [TestMethod]
        [DataRow("create")]
        [DataRow("update")]
        [DataRow("status")]
        [DataRow("delete")]
        [DataRow("list")]
        [DataRow("nonprofits")]
        public async Task Given_UnprocessableContent_When_CallingOperation_Then_ErrorIsPreserved(string operation)
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.UnprocessableEntity, ErrorJson);
            var service = mock.Service<IDonationCampaignsService>();

            // Act
            IUnprocessableContent<DefaultErrorResponseEntity> response = operation switch
            {
                "create" => await service.CreateDonationCampaignAsync(CompanyId, CampaignRequest()),
                "update" => await service.UpdateDonationCampaignAsync(CompanyId, CampaignId, new DonationCampaignUpdate { Name = "Updated campaign" }),
                "status" => await service.UpdateDonationCampaignStatusAsync(CompanyId, CampaignId, CampaignStatusTransition.Activate),
                "delete" => await service.DeleteDonationCampaignAsync(CompanyId, CampaignId),
                "list" => await service.ListDonationCampaignsForAccountHolderAsync(CompanyId, "holder/1"),
                "nonprofits" => await service.ListNonprofitsAsync(CompanyId, new ListNonprofitsRequest { AccountHolderIds = new List<string> { "holder/1" } }),
                _ => throw new ArgumentOutOfRangeException(nameof(operation))
            };

            // Assert
            Assert.AreEqual(1, mock.Requests.Count);
            Assert.AreEqual(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.IsFalse(response.IsSuccessStatusCode);
            Assert.AreEqual(ErrorJson, response.RawContent);
            var error = response.UnprocessableContent();
            Assert.AreEqual("Invalid donation campaign request.", error.Detail);
            Assert.AreEqual("TEST_ERROR", error.ErrorCode);
            Assert.AreEqual(422, error.Status);
        }

        private static DonationCampaignRequest CampaignRequest() => new DonationCampaignRequest
        {
            AccountHolderIds = new List<string> { "holder/1" },
            Name = "Test campaign",
            NonprofitCauseId = "cause/1",
            InPerson = new InPersonDonationSettings
            {
                DefaultAmount = new DonationAmount { Amounts = new List<long> { 100, 200 }, CurrencyCode = "EUR" },
                DisplayTextField = DisplayTextField.CauseName,
                DonationFlow = DonationFlow.TwoStep,
                DonationType = DonationType.FixedAmounts,
                MerchantAccounts = new List<string> { "merchant-1" },
                PresentCardTimeoutMs = 5000,
                PromptTimeoutMs = 15000,
                StoreIds = new List<string> { "store/1" }
            },
            Online = new OnlineDonationSettings
            {
                DefaultAmount = new DonationAmount { Amounts = new List<long> { 50, 100 }, CurrencyCode = "EUR" },
                DonationType = DonationType.FixedAmountsRoundup,
                MerchantAccounts = new List<string> { "merchant-1" },
                StoreIds = new List<string>()
            }
        };

        private static DonationCampaignUpdate CampaignUpdate(string updateCase)
        {
            switch (updateCase)
            {
                case "values":
                    return new DonationCampaignUpdate
                    {
                        AccountHolderIds = new List<string>(),
                        Name = "Updated campaign",
                        InPerson = new InPersonDonationSettingsUpdate
                        {
                            DefaultAmount = new DonationAmountUpdate { Amounts = new List<long>(), CurrencyCode = "USD" },
                            DisplayTextField = DisplayTextField.NonprofitName,
                            DonationFlow = DonationFlow.OneStep,
                            DonationType = DonationType.Roundup,
                            MerchantAccounts = new List<string>(),
                            PresentCardTimeoutMs = 15000,
                            PromptTimeoutMs = 5000,
                            StoreIds = new List<string>()
                        },
                        Online = new OnlineDonationSettingsUpdate
                        {
                            DefaultAmount = new DonationAmountUpdate(),
                            DonationType = DonationType.Roundup,
                            MerchantAccounts = new List<string>(),
                            StoreIds = new List<string>()
                        }
                    };
                case "nulls":
                    return new DonationCampaignUpdate
                    {
                        AccountHolderIds = null,
                        InPerson = new InPersonDonationSettingsUpdate
                        {
                            DefaultAmount = null,
                            DonationType = null,
                            MerchantAccounts = null,
                            PresentCardTimeoutMs = null,
                            PromptTimeoutMs = null,
                            StoreIds = null
                        },
                        Online = new OnlineDonationSettingsUpdate { DefaultAmount = null, DonationType = null, MerchantAccounts = null, StoreIds = null }
                    };
                case "channels-null":
                    return new DonationCampaignUpdate { InPerson = null, Online = null };
                case "omitted":
                    return new DonationCampaignUpdate();
                default:
                    throw new ArgumentOutOfRangeException(nameof(updateCase));
            }
        }
    }
}
