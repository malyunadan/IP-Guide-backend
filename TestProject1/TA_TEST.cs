using IP_Guide_backend.Model.TrademarkApplication;
using IP_Guide_backend.Model.TrademarkApplication;
// Tilpas namespace til den mappe, hvor jeres service ligger:
using IP_Guide_backend.Services;
using Microsoft.AspNetCore.SignalR;
using Xunit;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace IP_Guide_backend.Tests
{
    public class TrademarkApplicationServiceTests
    {
        private readonly TrademarkApplicationService _service;

        public TrademarkApplicationServiceTests()
        {
            // En ny service til hver test, så testene ikke påvirker hinanden.
            _service = new TrademarkApplicationService();
        }

        private TrademarkApplication CreateValidApplication()
        {
            return new TrademarkApplication
            {
                ApplicantId = 1,
                TrademarkName = "NORDLYS",
                TrademarkType = "Ordmærke"
            };
        }

        [Fact]
        public void Create_ShouldAssignIdAndDefaultStatus()
        {
            // Arrange
            var application = CreateValidApplication();

            // Act
            var result = _service.Create(application);

            // Assert
            Assert.True(result.Id > 0);
            Assert.Equal("Under udarbejdelse", result.Status);
        }

        [Fact]
        public void GetById_ShouldReturnCorrectApplication()
        {
            // Arrange
            var application = _service.Create(CreateValidApplication());

            // Act
            var result = _service.GetById(application.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("NORDLYS", result.TrademarkName);
        }

        [Fact]
        public void GetById_ShouldReturnNullWhenApplicationDoesNotExist()
        {
            // Act
            var result = _service.GetById(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetAll_ShouldReturnAllApplications()
        {
            // Arrange
            _service.Create(CreateValidApplication());
            _service.Create(CreateValidApplication());

            // Act
            var result = _service.GetAll();

            // Assert
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void GetByApplicantId_ShouldReturnApplicationsForApplicant()
        {
            // Arrange
            var first = CreateValidApplication();
            first.ApplicantId = 1;

            var second = CreateValidApplication();
            second.ApplicantId = 2;

            _service.Create(first);
            _service.Create(second);

            // Act
            var result = _service.GetByApplicantId(1);

            // Assert
            Assert.Single(result);
            Assert.Equal(1, result[0].ApplicantId);
        }

        [Fact]
        public void Update_ShouldUpdateExistingApplication()
        {
            // Arrange
            var application = _service.Create(CreateValidApplication());

            application.TrademarkName = "NORDLYS DESIGN";
            application.TrademarkType = "Figurmærke";

            // Act
            var result = _service.Update(application);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("NORDLYS DESIGN", result.TrademarkName);
            Assert.Equal("Figurmærke", result.TrademarkType);
        }

        [Fact]
        public void Update_ShouldReturnNullWhenApplicationDoesNotExist()
        {
            // Arrange
            var application = CreateValidApplication();
            application.Id = 999;

            // Act
            var result = _service.Update(application);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void SaveDraft_ShouldKeepApplicationAsDraft()
        {
            // Arrange
            var application = _service.Create(CreateValidApplication());

            // Act
            var result = _service.SaveDraft(application.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Under udarbejdelse", result.Status);
        }

        [Fact]
        public void UpdateStatus_ShouldUpdateStatus()
        {
            // Arrange
            var application = _service.Create(CreateValidApplication());

            // Act
            var result = _service.UpdateStatus(application.Id, "Klar til eksport");

            // Assert
            Assert.True(result);
            Assert.Equal("Klar til eksport",
                _service.GetById(application.Id)!.Status);
        }

        [Fact]
        public void Delete_ShouldRemoveApplication()
        {
            // Arrange
            var application = _service.Create(CreateValidApplication());

            // Act
            var result = _service.Delete(application.Id);

            // Assert
            Assert.True(result);
            Assert.Null(_service.GetById(application.Id));
        }

        [Fact]
        public void ValidateApplication_ShouldReturnFalseWhenNameIsMissing()
        {
            // Arrange
            var application = CreateValidApplication();
            application.TrademarkName = "";

            var created = _service.Create(application);

            // Act
            var result = _service.ValidateApplication(created.Id);

            // Assert
            Assert.False(result);
        }
    }
}
