using Microsoft.Extensions.Logging;
using MPFT_Clinic_Space.Data.DBClient;
using MPFT_Clinic_Space.Data.Models;
using MPFT_Clinic_Space.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MPFT_Clinic_Space.Services.Services
{
    public class ClinicSpaceRequestService : IClinicSpaceRequestService
    {
        private readonly IClinicSpaceRequestDbClient _dbClient;
        private readonly IEmailService _emailService;
        private readonly ILogger<ClinicSpaceRequestService> _logger;
        private const string defaultErrorMessage = "Something went wrong. Please try again";
        public ClinicSpaceRequestService(IClinicSpaceRequestDbClient dbClient, IEmailService emailService, ILogger<ClinicSpaceRequestService> logger)
        {
            _dbClient = dbClient;
            _emailService = emailService;
            _logger = logger;
        }
        public async Task<ResultModel<string>> CreateNewRequest(CreateRequestDto dto, int requesterId, DateTime date)
        {
            var resultModel = new ResultModel<string>();
            if (!dto.TermsAccepted)
            {
                resultModel.Message = "You must accept the terms and conditions";
                return resultModel;
            }
            if (dto.EndDateTime <= dto.StartDateTime)
            {
                resultModel.Message = "End date and time must be after the start";
                return resultModel;
            }
            if (dto.StartDateTime < DateTime.Now)
            {
                resultModel.Message = "Start date and time cannot be in the past";
                return resultModel;
            }

            if (!await _dbClient.BuildingExists(dto.BuildingId!.Value))
            {
                resultModel.Message = "Selected building does not exist";
                return resultModel;
            }

            var request = new ClinicalSpaceRequest
            {
                RequesterId = requesterId,
                CostCode = dto.CostCode.Trim(),
                BudgetHolderName = dto.BudgetHolderName.Trim(),
                BudgetHolderEmail = dto.BudgetHolderEmail.Trim(),
                BuildingId = dto.BuildingId!.Value,
                StartDateTime = dto.StartDateTime!.Value,
                EndDateTime = dto.EndDateTime!.Value,
                SinkRequired = dto.SinkRequired,
                ClinicalCouchRequired = dto.ClinicalCouchRequired,
                AdditionalRequirements = dto.AdditionalRequirements?.Trim(),
                TermsAcceptedAt = date,
                Status = RequestStatus.Submitted,
                CreatedAt = date
            };

            var result = await _dbClient.CreateNewRequest(request);
            if(result > 0)
            {
                resultModel.IsSuccess = true;
                resultModel.Data = $"Request with request ID {result.ToString()} created";
                return resultModel;
            }

            resultModel.Message = defaultErrorMessage;
            return resultModel;

        }


        public async Task<ResultModel<List<RequestSummaryDto>>> GetRequestList(int requesterId, string role)
        {
            var resultModel = new ResultModel<List<RequestSummaryDto>>();
            //var requestList = new List<RequestSummaryDto>();
            var requestList = role == "Admin" 
                ? await _dbClient.GetAdminRequestList() 
                : await _dbClient.GetRequestList(requesterId);

            resultModel.IsSuccess = true;
            resultModel.Data = requestList;
            return resultModel;
        }

        public async Task<ResultModel<RequestDetailDto>> GetRequestById(int requestId, int userId, string role)
        {
            var resultModel = new ResultModel<RequestDetailDto>();
            var isAdmin = role == "Admin";
            var request = await _dbClient.GetRequestById(requestId, userId, isAdmin);

            if (request == null)
            {
                resultModel.Message = "Request not found";
                return resultModel;
            }

            resultModel.IsSuccess = true;
            resultModel.Data = request;
            return resultModel;
        }

        public async Task<ResultModel<string>> RequestApproval(RequestApprovalDto dto, int adminId)
        {
            var resultModel = new ResultModel<string>();
            if (dto.Status != RequestStatus.Accepted && dto.Status != RequestStatus.Rejected)
            {
                resultModel.Message = "Status must be Accepted or Rejected";
                return resultModel;
            }

            var rowsUpdated = await _dbClient.RequestApproval(dto.Id, dto.Status, adminId);

            if (rowsUpdated == 0)
            {
                resultModel.Message = "Request not found or already processed";
                return resultModel;
            }

            var request = await _dbClient.GetRequestById(dto.Id, adminId, true);
            if (request != null)
            {
                try
                {
                    var subject = $"Clinical space request {request.Id} {request.Status}";
                    var body =
                        $"Dear {request.RequesterName},\r\n\r\n" +
                        $"Your request for {request.BuildingName}, {request.SiteName} " +
                        $"from {request.StartDateTime:dd/MM/yyyy HH:mm} to {request.EndDateTime:dd/MM/yyyy HH:mm} " +
                        $"has been {request.Status.ToLower()}.\r\n\r\n" +
                        "MPFT Clinic Space";

                    await _emailService.SendAsync(request.RequesterEmail, subject, body);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send notification for request {RequestId}", request.Id);
                }
            }

            resultModel.IsSuccess = true;
            return resultModel;
        }
    }
}
