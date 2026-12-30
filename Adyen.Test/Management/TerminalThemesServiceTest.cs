using System.Net;
using Adyen.Core;
using Adyen.Core.Client;
using Adyen.Management.Models;
using Adyen.Management.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Adyen.Test.Management
{
    [TestClass]
    public class TerminalThemesServiceTest
    {
        private const string OwnerId = "owner/1";
        private const string ThemeId = "theme/1";
        private const string CompanyPath = "/v3/companies/owner%2F1/terminalThemes";
        private const string MerchantPath = "/v3/merchants/owner%2F1/terminalThemes";
        private const string StorePath = "/v3/stores/owner%2F1/terminalThemes";
        private const string TerminalPath = "/v3/terminals/owner%2F1/terminalThemes";
        private const string ThemeSuffix = "/theme%2F1";

        private static string ThemeAssetJson => Mock("theme-asset.json");
        private static string CreateThemeResponseJson => Mock("create-response.json");
        private static string UpdateThemeResponseJson => Mock("update-response.json");
        private static string ThemeWithAssetsJson => Mock("theme-with-assets.json");
        private static string ListThemesResponseJson => Mock("list-response.json");
        private static string ErrorJson => Mock("error-404.json");

        private static string Mock(string name) => ManagementMocks.Read("terminal-themes/" + name);

        [TestMethod]
        [DataRow(CompanyPath)]
        [DataRow(MerchantPath)]
        public async Task Given_ThemeRequest_When_Create_Then_SendsModeAndName(string path)
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.Created, CreateThemeResponseJson);

            // Act
            var body = new CreateThemeRequest { Mode = ThemeMode.Dark, Name = "Night theme" };
            ICreated<CreateThemeResponse> response = path == CompanyPath
                ? await mock.Service<ITerminalThemesCompanyLevelService>().CreateTerminalThemeForCompanyAsync(OwnerId, body)
                : await mock.Service<ITerminalThemesMerchantLevelService>().CreateTerminalThemeForMerchantAsync(OwnerId, body);

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Post, path, Mock("create-request.json"));
            Assert.IsTrue(response.TryDeserializeCreatedResponse(out var theme));
            Assert.AreEqual(ThemeMode.Dark, theme.Mode);
            ManagementAssert.Json(CreateThemeResponseJson, mock.Serialize(theme));
        }

        [TestMethod]
        [DataRow(CompanyPath)]
        [DataRow(MerchantPath)]
        public async Task Given_ThemeWithAssets_When_Get_Then_ReturnsNestedAssets(string path)
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, ThemeWithAssetsJson);

            // Act
            IOk<ThemeWithAssetDetails> response = path == CompanyPath
                ? await mock.Service<ITerminalThemesCompanyLevelService>().GetTerminalThemeByIdForCompanyAsync(OwnerId, ThemeId)
                : await mock.Service<ITerminalThemesMerchantLevelService>().GetTerminalThemeByIdForMerchantAsync(OwnerId, ThemeId);

            // Assert
            var request = mock.SingleRequest();
            ManagementAssert.Request(request, HttpMethod.Get, path + ThemeSuffix);
            ManagementAssert.NoBody(request);
            Assert.IsTrue(response.TryDeserializeOkResponse(out var theme));
            Assert.AreEqual("homeScreen", theme.Assets[0].Type);
            ManagementAssert.Json(ThemeWithAssetsJson, mock.Serialize(theme));
        }

        [TestMethod]
        [DataRow(CompanyPath)]
        [DataRow(MerchantPath)]
        public async Task Given_PaginationAndSearchTerm_When_List_Then_SendsEscapedQuery(string path)
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, ListThemesResponseJson);

            // Act
            IOk<ListThemesResponse> response = path == CompanyPath
                ? await mock.Service<ITerminalThemesCompanyLevelService>().ListTerminalThemesForCompanyAsync(OwnerId, 3, 2, "Night & light")
                : await mock.Service<ITerminalThemesMerchantLevelService>().ListTerminalThemesForMerchantAsync(OwnerId, 3, 2, "Night & light");

            // Assert
            var request = mock.SingleRequest();
            ManagementAssert.Request(request, HttpMethod.Get, path);
            Assert.AreEqual(3, request.Query.Count);
            Assert.AreEqual("3", request.Query["pageSize"]);
            Assert.AreEqual("2", request.Query["page"]);
            Assert.AreEqual("Night & light", request.Query["search"]);
            Assert.IsTrue(response.TryDeserializeOkResponse(out var themes));
            Assert.AreEqual("theme/1", themes.Data[0].Id);
            ManagementAssert.Json(ListThemesResponseJson, mock.Serialize(themes));
        }

        [TestMethod]
        [DataRow(CompanyPath)]
        [DataRow(MerchantPath)]
        public async Task Given_NoFilters_When_List_Then_OmitsQueryAndPreservesEmptyLastPage(string path)
        {
            // Arrange
            string emptyPage = Mock("list-empty.json");
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, emptyPage);

            // Act
            IOk<ListThemesResponse> response = path == CompanyPath
                ? await mock.Service<ITerminalThemesCompanyLevelService>().ListTerminalThemesForCompanyAsync(OwnerId)
                : await mock.Service<ITerminalThemesMerchantLevelService>().ListTerminalThemesForMerchantAsync(OwnerId);

            // Assert
            var request = mock.SingleRequest();
            ManagementAssert.Request(request, HttpMethod.Get, path);
            ManagementAssert.NoQuery(request);
            Assert.IsTrue(response.TryDeserializeOkResponse(out var themes));
            ManagementAssert.Json(emptyPage, mock.Serialize(themes));
        }

        [TestMethod]
        [DataRow(CompanyPath)]
        [DataRow(MerchantPath)]
        public async Task Given_ModeAndEmptyName_When_Update_Then_EmptyNameIsRetained(string path)
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, UpdateThemeResponseJson);

            // Act
            var body = new ThemeUpdateRequest { Mode = ThemeUpdateRequest.ModeEnum.Light, Name = "" };
            IOk<UpdateThemeResponse> response = path == CompanyPath
                ? await mock.Service<ITerminalThemesCompanyLevelService>().UpdateTerminalThemeForCompanyAsync(OwnerId, ThemeId, body)
                : await mock.Service<ITerminalThemesMerchantLevelService>().UpdateTerminalThemeForMerchantAsync(OwnerId, ThemeId, body);

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Patch, path + ThemeSuffix, Mock("update-request.json"));
            Assert.IsTrue(response.TryDeserializeOkResponse(out var theme));
            ManagementAssert.Json(UpdateThemeResponseJson, mock.Serialize(theme));
        }

        [TestMethod]
        [DataRow(CompanyPath, "renamed")]
        [DataRow(CompanyPath, "null")]
        [DataRow(CompanyPath, "omitted")]
        [DataRow(MerchantPath, "renamed")]
        [DataRow(MerchantPath, "null")]
        [DataRow(MerchantPath, "omitted")]
        public async Task Given_UpdateName_When_Update_Then_NameIsSerializedAsGiven(string path, string nameCase)
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, UpdateThemeResponseJson);
            var request = new ThemeUpdateRequest();
            if (nameCase == "renamed")
                request.Name = "Renamed theme";
            else if (nameCase == "null")
                request.Name = null;

            // Act
            if (path == CompanyPath)
                await mock.Service<ITerminalThemesCompanyLevelService>().UpdateTerminalThemeForCompanyAsync(OwnerId, ThemeId, request);
            else
                await mock.Service<ITerminalThemesMerchantLevelService>().UpdateTerminalThemeForMerchantAsync(OwnerId, ThemeId, request);

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Patch, path + ThemeSuffix, Mock($"update-name-{nameCase}.json"));
        }

        [TestMethod]
        [DataRow(CompanyPath)]
        [DataRow(MerchantPath)]
        public async Task Given_Theme_When_Delete_Then_SendsNoBody(string path)
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.NoContent);

            // Act
            IApiResponse response = path == CompanyPath
                ? await mock.Service<ITerminalThemesCompanyLevelService>().DeleteTerminalThemeForCompanyAsync(OwnerId, ThemeId)
                : await mock.Service<ITerminalThemesMerchantLevelService>().DeleteTerminalThemeForMerchantAsync(OwnerId, ThemeId);

            // Assert
            var request = mock.SingleRequest();
            ManagementAssert.Request(request, HttpMethod.Delete, path + ThemeSuffix);
            ManagementAssert.NoBody(request);
            Assert.AreEqual(HttpStatusCode.NoContent, response.StatusCode);
        }

        [TestMethod]
        [DataRow(CompanyPath)]
        [DataRow(MerchantPath)]
        [DataRow(StorePath)]
        [DataRow(TerminalPath)]
        public async Task Given_Theme_When_ApplyAndUnapply_Then_SendNoBody(string path)
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.OK);

            // Act
            var applied = await ApplyTheme(mock, path);
            IApiResponse unapplied = path switch
            {
                CompanyPath => await mock.Service<ITerminalThemesCompanyLevelService>().UnapplyTerminalThemeForCompanyAsync(OwnerId),
                MerchantPath => await mock.Service<ITerminalThemesMerchantLevelService>().UnapplyTerminalThemeForMerchantAsync(OwnerId),
                StorePath => await mock.Service<ITerminalThemesStoreLevelService>().UnapplyTerminalThemeForStoreAsync(OwnerId),
                TerminalPath => await mock.Service<ITerminalThemesTerminalLevelService>().UnapplyTerminalThemeForTerminalAsync(OwnerId),
                _ => throw new ArgumentOutOfRangeException(nameof(path))
            };

            // Assert
            Assert.AreEqual(2, mock.Requests.Count);
            ManagementAssert.Request(mock.Requests[0], HttpMethod.Post, path + ThemeSuffix + "/apply");
            ManagementAssert.NoBody(mock.Requests[0]);
            ManagementAssert.Request(mock.Requests[1], HttpMethod.Post, path + "/unapply");
            ManagementAssert.NoBody(mock.Requests[1]);
            Assert.AreEqual(HttpStatusCode.OK, applied.StatusCode);
            Assert.AreEqual(HttpStatusCode.OK, unapplied.StatusCode);
        }

        [TestMethod]
        [DataRow(CompanyPath)]
        [DataRow(MerchantPath)]
        public async Task Given_TypeAndModel_When_DeleteAsset_Then_SelectsAssetByQuery(string path)
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.NoContent);

            // Act
            IApiResponse response = path == CompanyPath
                ? await mock.Service<ITerminalThemesCompanyLevelService>().DeleteTerminalThemeAssetForCompanyAsync(OwnerId, ThemeId, "homeScreen", "AMS1")
                : await mock.Service<ITerminalThemesMerchantLevelService>().DeleteTerminalThemeAssetForMerchantAsync(OwnerId, ThemeId, "homeScreen", "AMS1");

            // Assert
            var request = mock.SingleRequest();
            ManagementAssert.Request(request, HttpMethod.Delete, path + ThemeSuffix + "/assets");
            ManagementAssert.NoBody(request);
            Assert.AreEqual(2, request.Query.Count);
            Assert.AreEqual("homeScreen", request.Query["type"]);
            Assert.AreEqual("AMS1", request.Query["model"]);
            Assert.AreEqual(HttpStatusCode.NoContent, response.StatusCode);
        }

        [TestMethod]
        [DataRow(CompanyPath, false)]
        [DataRow(CompanyPath, true)]
        [DataRow(MerchantPath, false)]
        [DataRow(MerchantPath, true)]
        public async Task Given_BinaryFile_When_AddOrReplaceAsset_Then_SendsUnchangedMultipartData(string path, bool replace)
        {
            // Arrange
            byte[] fileBytes = { 0x89, 0x50, 0x4e, 0x47, 0x00, 0xff, 0x80 };
            using var mock = new ManagementHttpMock(replace ? HttpStatusCode.OK : HttpStatusCode.Created, ThemeAssetJson);
            var options = new RequestOptions().AddAdditionalHeaders(new Dictionary<string, string> { { "X-Custom-Header", "theme-upload" } });
            using var file = new MemoryStream(fileBytes);

            // Act
            var response = await UploadAsset(mock, path, replace, file, options);

            // Assert
            var request = mock.SingleRequest();
            ManagementAssert.Request(request, HttpMethod.Post, path + ThemeSuffix + (replace ? "/assets/replace" : "/assets"));
            Assert.AreEqual("theme-upload", request.Headers["X-Custom-Header"]);
            Assert.AreEqual("homeScreen", request.Query["type"]);
            Assert.AreEqual("AMS1", request.Query["model"]);
            Assert.AreEqual("multipart/form-data", request.ContentType.MediaType);
            var part = request.Parts.Single();
            Assert.AreEqual("file", part.Name);
            Assert.AreEqual("theme.png", part.FileName);
            Assert.AreEqual("image/png", part.MediaType);
            CollectionAssert.AreEqual(fileBytes, part.Content);
            ThemeAsset asset;
            if (replace)
                Assert.IsTrue(((IOk<ThemeAsset>)response).TryDeserializeOkResponse(out asset));
            else
                Assert.IsTrue(((ICreated<ThemeAsset>)response).TryDeserializeCreatedResponse(out asset));
            ManagementAssert.Json(ThemeAssetJson, mock.Serialize(asset));
        }

        [TestMethod]
        [DataRow(CompanyPath, false)]
        [DataRow(CompanyPath, true)]
        [DataRow(MerchantPath, false)]
        [DataRow(MerchantPath, true)]
        public async Task Given_NullFile_When_AddOrReplaceAsset_Then_ThrowsBeforeSending(string path, bool replace)
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.Created, ThemeAssetJson);

            // Act
            var exception = await Assert.ThrowsExactlyAsync<ArgumentNullException>(() =>
                UploadAsset(mock, path, replace, null, null));

            // Assert
            Assert.AreEqual("file", exception.ParamName);
            Assert.AreEqual(0, mock.Requests.Count);
        }

        [TestMethod]
        [DataRow(CompanyPath)]
        [DataRow(MerchantPath)]
        public async Task Given_ErrorResponse_When_Get_Then_StatusAndBodyArePreserved(string path)
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.NotFound, ErrorJson);

            // Act
            IOk<ThemeWithAssetDetails> response = path == CompanyPath
                ? await mock.Service<ITerminalThemesCompanyLevelService>().GetTerminalThemeByIdForCompanyAsync(OwnerId, ThemeId)
                : await mock.Service<ITerminalThemesMerchantLevelService>().GetTerminalThemeByIdForMerchantAsync(OwnerId, ThemeId);

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Get, path + ThemeSuffix);
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
            Assert.AreEqual(ErrorJson, response.RawContent);
            Assert.IsFalse(response.TryDeserializeOkResponse(out _));
        }

        [TestMethod]
        [DataRow(StorePath)]
        [DataRow(TerminalPath)]
        public async Task Given_ErrorResponse_When_ApplyAtStoreOrTerminal_Then_StatusAndBodyArePreserved(string path)
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.NotFound, ErrorJson);

            // Act
            var response = await ApplyTheme(mock, path);

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Post, path + ThemeSuffix + "/apply");
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
            Assert.AreEqual(ErrorJson, response.RawContent);
        }

        [TestMethod]
        [DataRow("apply")]
        [DataRow("unapply")]
        public async Task Given_UnprocessableContent_When_ApplyOrUnapplyAtTerminal_Then_StatusAndBodyArePreserved(string operation)
        {
            // Arrange
            string errorJson = Mock("error-422.json");
            using var mock = new ManagementHttpMock(HttpStatusCode.UnprocessableEntity, errorJson);
            var service = mock.Service<ITerminalThemesTerminalLevelService>();

            // Act
            bool isUnprocessableContent;
            IApiResponse response;
            if (operation == "apply")
            {
                var applied = await service.ApplyTerminalThemeForTerminalAsync(OwnerId, ThemeId);
                isUnprocessableContent = applied.IsUnprocessableContent;
                response = applied;
            }
            else
            {
                var unapplied = await service.UnapplyTerminalThemeForTerminalAsync(OwnerId);
                isUnprocessableContent = unapplied.IsUnprocessableContent;
                response = unapplied;
            }

            // Assert
            string expectedPath = operation == "apply" ? TerminalPath + ThemeSuffix + "/apply" : TerminalPath + "/unapply";
            var request = mock.SingleRequest();
            ManagementAssert.Request(request, HttpMethod.Post, expectedPath);
            ManagementAssert.NoBody(request);
            Assert.IsTrue(isUnprocessableContent);
            Assert.AreEqual(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.IsFalse(response.IsSuccessStatusCode);
            Assert.AreEqual(errorJson, response.RawContent);
        }

        private static async Task<IApiResponse> ApplyTheme(ManagementHttpMock mock, string path) => path switch
        {
            CompanyPath => await mock.Service<ITerminalThemesCompanyLevelService>().ApplyTerminalThemeForCompanyAsync(OwnerId, ThemeId),
            MerchantPath => await mock.Service<ITerminalThemesMerchantLevelService>().ApplyTerminalThemeForMerchantAsync(OwnerId, ThemeId),
            StorePath => await mock.Service<ITerminalThemesStoreLevelService>().ApplyTerminalThemeForStoreAsync(OwnerId, ThemeId),
            TerminalPath => await mock.Service<ITerminalThemesTerminalLevelService>().ApplyTerminalThemeForTerminalAsync(OwnerId, ThemeId),
            _ => throw new ArgumentOutOfRangeException(nameof(path))
        };

        private static async Task<IApiResponse> UploadAsset(ManagementHttpMock mock, string path, bool replace, Stream file, RequestOptions options)
        {
            if (path == CompanyPath)
            {
                var service = mock.Service<ITerminalThemesCompanyLevelService>();
                return replace
                    ? await service.EditTerminalThemeAssetForCompanyAsync(OwnerId, ThemeId, "homeScreen", "AMS1", file, "theme.png", "image/png", options)
                    : await service.AddTerminalThemeAssetForCompanyAsync(OwnerId, ThemeId, "homeScreen", "AMS1", file, "theme.png", "image/png", options);
            }

            var merchant = mock.Service<ITerminalThemesMerchantLevelService>();
            return replace
                ? await merchant.EditTerminalThemeAssetForMerchantAsync(OwnerId, ThemeId, "homeScreen", "AMS1", file, "theme.png", "image/png", options)
                : await merchant.AddTerminalThemeAssetForMerchantAsync(OwnerId, ThemeId, "homeScreen", "AMS1", file, "theme.png", "image/png", options);
        }
    }
}
