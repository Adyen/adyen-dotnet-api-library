using System.Net;
using Adyen.Management.Models;
using Adyen.Management.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Adyen.Test.Management
{
    [TestClass]
    public class UsersMerchantLevelServiceTest
    {
        [TestMethod]
        public async Task Given_Conflict_When_UpdateUser_Then_TypedErrorIsDeserialized()
        {
            // Arrange
            string errorJson = ManagementMocks.Read("users/update-user-error-409.json");
            using var mock = new ManagementHttpMock(HttpStatusCode.Conflict, errorJson);
            var service = mock.Service<IUsersMerchantLevelService>();
            var request = new UpdateMerchantUserRequest { Email = "user@example.com" };

            // Act
            var response = await service.UpdateUserAsync("merchant 1", "user-1", request);

            // Assert
            ManagementAssert.Request(mock.SingleRequest(), HttpMethod.Patch, "/v3/merchants/merchant%201/users/user-1", """{"email":"user@example.com"}""");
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
    }
}
