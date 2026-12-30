using System.Net;
using Adyen.Management.Models;
using Adyen.Management.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Adyen.Test.Management
{
    [TestClass]
    public class UsersCompanyLevelServiceTest
    {
        private const string UsersPath = "/v3/companies/company%201/users";

        private static string Mock(string name) => ManagementMocks.Read("users/" + name);

        [TestMethod]
        public async Task Given_AccountAccess_When_CreateNewUser_Then_SendsAndReturnsAccountAccess()
        {
            // Arrange
            string userJson = Mock("company-user.json");
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, userJson);
            var service = mock.Service<IUsersCompanyLevelService>();

            // Act
            var response = await service.CreateNewUserAsync("company 1", NewUserRequest());

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Post, UsersPath, Mock("create-user-request.json"));
            Assert.IsTrue(response.TryDeserializeOkResponse(out var user));
            Assert.IsFalse(user.AccountAccess.Company);
            CollectionAssert.AreEqual(new[] { "merchant-1" }, user.AccountAccess.MerchantAccounts);
            ManagementAssert.Json(userJson, mock.Serialize(user));
        }

        [TestMethod]
        public async Task Given_ValidationError_When_CreateNewUser_Then_ErrorIsPreserved()
        {
            // Arrange
            string errorJson = Mock("create-user-error-422.json");
            using var mock = new ManagementHttpMock(HttpStatusCode.UnprocessableEntity, errorJson);
            var service = mock.Service<IUsersCompanyLevelService>();

            // Act
            var response = await service.CreateNewUserAsync("company 1", NewUserRequest());

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Post, UsersPath);
            Assert.IsTrue(response.IsUnprocessableContent);
            Assert.AreEqual(errorJson, response.RawContent);
            Assert.IsTrue(response.TryDeserializeUnprocessableContentResponse(out var error));
            Assert.AreEqual("31_007", error.ErrorCode);
            Assert.AreEqual(422, error.Status);
        }

        [TestMethod]
        public async Task Given_Conflict_When_UpdateUserDetails_Then_TypedErrorIsDeserialized()
        {
            // Arrange
            string errorJson = Mock("update-user-error-409.json");
            using var mock = new ManagementHttpMock(HttpStatusCode.Conflict, errorJson);
            var service = mock.Service<IUsersCompanyLevelService>();
            var request = new UpdateCompanyUserRequest { AccountAccess = MerchantOnlyAccess() };

            // Act
            var response = await service.UpdateUserDetailsAsync("company 1", "user-1", request);

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Patch, UsersPath + "/user-1", Mock("update-user-account-access-request.json"));
            Assert.IsTrue(response.IsConflict);
            Assert.IsFalse(response.IsSuccessStatusCode);
            Assert.AreEqual(errorJson, response.RawContent);
            Assert.IsFalse(response.TryDeserializeOkResponse(out _));
            Assert.IsTrue(response.TryDeserializeConflictResponse(out var error));
            Assert.AreEqual("TEST_CONFLICT", error.ErrorCode);
            Assert.AreEqual(409, error.Status);
            Assert.AreEqual("The user was modified by another request.", error.Detail);
            Assert.AreEqual("test-request", error.RequestId);
        }

        [TestMethod]
        public async Task Given_AccountAccess_When_UpdateUserDetails_Then_SendsOnlyAccountAccess()
        {
            // Arrange
            string userJson = Mock("company-user.json");
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, userJson);
            var service = mock.Service<IUsersCompanyLevelService>();
            var request = new UpdateCompanyUserRequest { AccountAccess = MerchantOnlyAccess() };

            // Act
            var response = await service.UpdateUserDetailsAsync("company 1", "user-1", request);

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Patch, UsersPath + "/user-1", Mock("update-user-account-access-request.json"));
            Assert.IsTrue(response.TryDeserializeOkResponse(out var user));
            ManagementAssert.Json(userJson, mock.Serialize(user));
        }

        [TestMethod]
        public async Task Given_UserWithAccountAccess_When_GetUserDetails_Then_ReturnsAccountAccess()
        {
            // Arrange
            using var mock = new ManagementHttpMock(HttpStatusCode.OK, Mock("company-user.json"));
            var service = mock.Service<IUsersCompanyLevelService>();

            // Act
            var response = await service.GetUserDetailsAsync("company 1", "user-1");

            // Assert
            var request = mock.SingleRequest();
            ManagementAssert.Request(request, HttpMethod.Get, UsersPath + "/user-1");
            ManagementAssert.NoBody(request);
            Assert.IsTrue(response.TryDeserializeOkResponse(out var user));
            Assert.AreEqual(0, user.AccountAccess.AccountGroups.Count);
            Assert.IsFalse(user.AccountAccess.Company);
            CollectionAssert.AreEqual(new[] { "merchant-1" }, user.AccountAccess.MerchantAccounts);
        }

        private static CreateCompanyUserRequest NewUserRequest() => new CreateCompanyUserRequest
        {
            Email = "user@example.com",
            Name = new Name { FirstName = "Test", LastName = "User" },
            Username = "testUser",
            AccountAccess = MerchantOnlyAccess()
        };

        private static AccountAccess MerchantOnlyAccess() => new AccountAccess
        {
            AccountGroups = new List<string>(),
            Company = false,
            MerchantAccounts = new List<string> { "merchant-1" }
        };
    }
}
