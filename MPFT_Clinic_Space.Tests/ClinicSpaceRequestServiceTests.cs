using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using MPFT_Clinic_Space.Data.DBClient;
using MPFT_Clinic_Space.Data.Models;
using MPFT_Clinic_Space.Services.Interfaces;
using MPFT_Clinic_Space.Services.Services;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace MPFT_Clinic_Space.Tests
{
    public class ClinicSpaceRequestServiceTests
    {
        private readonly Mock<IClinicSpaceRequestDbClient> _dbClient = new();
        private readonly Mock<IEmailService> _emailService = new();
        private readonly ClinicSpaceRequestService _service;
        public ClinicSpaceRequestServiceTests()
        {
            _service = new ClinicSpaceRequestService(_dbClient.Object, _emailService.Object, NullLogger<ClinicSpaceRequestService>.Instance);
        }

        private static CreateRequestDto ValidDto() => new()
        {
            CostCode = "CC-10234",
            BudgetHolderName = "Pat Jones",
            BudgetHolderEmail = "pat.jones@example.nhs.uk",
            BuildingId = 1,
            StartDateTime = DateTime.Now.AddDays(7),
            EndDateTime = DateTime.Now.AddDays(7).AddHours(3),
            SinkRequired = true,
            ClinicalCouchRequired = false,
            TermsAccepted = true
        };

        private static RequestApprovalDto RequestApprovalValidDto() => new()
        {
            Id = 1,
            Status = RequestStatus.Submitted
        };

        [Fact]
        public async Task CreateNewRequest_TermsNotAccepted_ReturnsFailureAndDoesNotSave()
        {
            var dto = ValidDto();
            dto.TermsAccepted = false;

            var result = await _service.CreateNewRequest(dto, requesterId: 5, DateTime.UtcNow);

            Assert.False(result.IsSuccess);
            Assert.Equal("You must accept the terms and conditions", result.Message);
            _dbClient.Verify(d => d.CreateNewRequest(It.IsAny<ClinicalSpaceRequest>()), Times.Never);
        }

        [Fact]
        public async Task CreateNewRequest_Valid_SavesWithSubmittedStatusAndRequesterId()
        {
            ClinicalSpaceRequest? saved = null;
            _dbClient.Setup(d => d.BuildingExists(1)).ReturnsAsync(true);
            _dbClient.Setup(d => d.CreateNewRequest(It.IsAny<ClinicalSpaceRequest>()))
                .Callback<ClinicalSpaceRequest>(r=> saved = r)
                .ReturnsAsync(42);

            var result = await _service.CreateNewRequest(ValidDto(), requesterId: 5, DateTime.UtcNow);

            Assert.True(result.IsSuccess);
            Assert.NotNull(saved);
            Assert.Equal(5, saved!.RequesterId);
            Assert.Equal(RequestStatus.Submitted, saved.Status);
        }

        [Fact]
        public async Task RequestApproval_AlreadyProcessed_ReturnsFailureAndSendsNoEmail()
        {
            _dbClient.Setup(d => d.RequestApproval(10, RequestStatus.Accepted, 1)).ReturnsAsync(0);
            var dto = new RequestApprovalDto { Id = 10, Status = RequestStatus.Accepted };

            var result = await _service.RequestApproval(dto, adminId: 1);

            Assert.False(result.IsSuccess);
            _emailService.Verify(
                e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()),
                Times.Never);
        }

        [Fact]
        public async Task CreateNewRequest_EndBeforeStart_ReturnsFailure()
        {
            var dto = ValidDto();
            dto.EndDateTime = dto.StartDateTime!.Value.AddHours(-1);

            var result = await _service.CreateNewRequest(dto, requesterId: 5, DateTime.UtcNow);

            Assert.False(result.IsSuccess);
            Assert.Equal("End date and time must be after the start", result.Message);
            _dbClient.Verify(d => d.CreateNewRequest(It.IsAny<ClinicalSpaceRequest>()), Times.Never);

        }

        [Fact]
        public async Task CreateNewRequest_StartInPast_ReturnsFailure()
        {
            var dto = ValidDto();
            dto.StartDateTime = DateTime.Now.AddDays(-10);

            var result = await _service.CreateNewRequest(dto, requesterId: 5, DateTime.UtcNow);

            Assert.False(result.IsSuccess);
            Assert.Equal("Start date and time cannot be in the past", result.Message);
            _dbClient.Verify(d => d.CreateNewRequest(It.IsAny<ClinicalSpaceRequest>()), Times.Never);
        }

        [Fact]
        public async Task CreateNewRequest_BuildingDoesNotExist_ReturnsFailure()
        {
            var dto = ValidDto();
            dto.BuildingId = 999;
            _dbClient.Setup(d => d.BuildingExists(999)).ReturnsAsync(false);

            var result = await _service.CreateNewRequest(dto, requesterId: 5, DateTime.UtcNow);

            Assert.False(result.IsSuccess);
            Assert.Equal("Selected building does not exist", result.Message);
            _dbClient.Verify(d => d.CreateNewRequest(It.IsAny<ClinicalSpaceRequest>()), Times.Never);
        }

        [Fact]
        public async Task RequestApproval_StatusSubmitted_ReturnsFailure()
        {
            var dto = RequestApprovalValidDto();
            dto.Status = RequestStatus.Submitted;

            var result = await _service.RequestApproval(dto, adminId: 2);

            Assert.False(result.IsSuccess);
            Assert.Equal("Status must be Accepted or Rejected", result.Message);
            _dbClient.Verify(d => d.RequestApproval(It.IsAny<int>(), It.IsAny<RequestStatus>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task RequestApproval_Valid_SendsEmailToRequester()
        {
            var requestApprovalDto = new RequestApprovalDto { Id = 11, Status = RequestStatus.Accepted };
            var requestDetailDto = new RequestDetailDto { RequesterEmail = "morgan.wood@example.nhs.uk" };
            _dbClient.Setup(d => d.RequestApproval(11, RequestStatus.Accepted, 2)).ReturnsAsync(1);
            _dbClient.Setup(d => d.GetRequestById(requestApprovalDto.Id, 2, true)).ReturnsAsync(requestDetailDto);

            var result = await _service.RequestApproval(requestApprovalDto, adminId: 2);


            Assert.True(result.IsSuccess);
            _emailService.Verify(
                e => e.SendAsync(requestDetailDto.RequesterEmail, It.IsAny<string>(), It.IsAny<string>()), Times.Once);

        }

        [Fact]
        public async Task RequestApproval_EmailFails_StillReturnsSuccess()
        {
            var requestApprovalDto = new RequestApprovalDto { Id = 11, Status = RequestStatus.Accepted };
            var requestDetailDto = new RequestDetailDto { RequesterEmail = "morgan.wood@example.nhs.uk" };
            _dbClient.Setup(d => d.RequestApproval(11, RequestStatus.Accepted, 2)).ReturnsAsync(1);
            _dbClient.Setup(d => d.GetRequestById(requestApprovalDto.Id, 2, true)).ReturnsAsync(requestDetailDto);
            _emailService.Setup(e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ThrowsAsync(new Exception("SMTP down"));
            var result = await _service.RequestApproval(requestApprovalDto, adminId: 2);


            Assert.True(result.IsSuccess);
            _emailService.Verify(e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task GetRequestById_NotFound_ReturnsFailure()
        {
            _dbClient.Setup(d => d.GetRequestById(99, 2, true)).ReturnsAsync((RequestDetailDto?)null);

            var result = await _service.GetRequestById(99, 2, "Admin");

            Assert.False(result.IsSuccess);
            Assert.Equal("Request not found", result.Message);
        }
    }
}
