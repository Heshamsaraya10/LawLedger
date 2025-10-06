using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Contracts;
using Domain.Entities;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using Services.Abstractions;
using Shared.ClientDtos;
using Shared.LawyerDtos;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class LawyerService(IUnitOfWork unitOfWork,
        IMapper mapper,
        IMessageService messageService,
        ILawyerRepository lawyerRepository,
        ILawyerRatingRepository lawyerRatingRepository
        )
        : ILawyerService
    {
        public async Task<ServiceResult> CreateLawyerAsync(LawyerDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.NameArabic))
                return ServiceResult.Failure(messageService.GetMessage("EmptyValue"));

            var isExists = await lawyerRepository.GetAsync(c => c.NameArabic == request.NameArabic && c.IsDeleted == false);

            if (isExists != null)
                return ServiceResult.Failure(messageService.GetMessage("LawyerExists"));

            var lawyer = mapper.Map<Lawyer>(request);

            await lawyerRepository.AddAsync(lawyer);

            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(messageService.GetMessage("RegisterSuccessfully"));

        }

        public async Task<ServiceResult> DeleteLawyerAsync(int lawyerId)
        {
            if (lawyerId != 0)
            {
                var lawyer = await lawyerRepository.GetAsync(ic => ic.Id == lawyerId && ic.IsDeleted == false);

                if (lawyer != null)
                {
                    lawyer.IsDeleted = true;
                    lawyerRepository.Update(lawyer);
                    await unitOfWork.SaveChangesAsync();

                    return ServiceResult.Success(messageService.GetMessage("DeleteSuccessfully"));
                }
            }

            return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));
        }

        public async Task<PaginatedResult<LawyerDto>> GetAllLawyersAsync(int pageIndex)
        {
            var query = lawyerRepository.GetAll()
                      .Where(c => c.IsDeleted == false)
                      .Include(c => c.Cases)
                      .OrderBy(c => c.NameArabic)
                      .ProjectTo<LawyerDto>(mapper.ConfigurationProvider);

            return await PaginationHelper.CreateAsync(query, pageIndex);
        }

        public async Task<double> GetLawyerAverageRatingAsync(int lawyerId)
        {
            var ratings = lawyerRatingRepository.AsQueryable(r => r.LawyerId == lawyerId);
            if (!ratings.Any())
                return 0;

            return await ratings.AverageAsync(r => r.Score);
        }

        public async Task<List<LawyerRatingDto>> GetLawyerRatingsAsync(int lawyerId)
        {
            var ratings = lawyerRatingRepository.AsQueryable(r => r.LawyerId == lawyerId);

            return await ratings
                .OrderByDescending(r => r.CreatedAt)
                .ProjectTo<LawyerRatingDto>(mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<LawyerDto> GetLawyersByIdAsync(int lawyerId)
        {
            var lawyer = await lawyerRepository.GetAsync(c => c.Id == lawyerId && c.IsDeleted == false
                , include: c => c.Include(cl => cl.Cases).Include(cl => cl.Ratings));

            if (lawyer != null)
            {
                var lawyerRes = mapper.Map<LawyerDto>(lawyer);
                return lawyerRes;
            }
            return null;
        }

        public async Task<LawyerWithCasesDto> GetLawyerWithCasesAsync(int lawyerId)
        {
            var lawyer = await lawyerRepository.GetAll().AsNoTracking()
                .Where(c => c.Id == lawyerId && !c.IsDeleted)
                .Include(c => c.Cases)
                .FirstOrDefaultAsync();

            if (lawyer == null)
                return null;

            return mapper.Map<LawyerWithCasesDto>(lawyer);
        }

        public async Task<ServiceResult> RateLawyerAsync(int lawyerId, int clientId, int score, string comment)
        {
            if (lawyerId == 0 || clientId == 0)
                return ServiceResult.Failure(messageService.GetMessage("InvalidId"));

            if (score < 1 || score > 5)
                return ServiceResult.Failure(messageService.GetMessage("InvalidRating"));

            var lawyer = await lawyerRepository.GetAsync(l => l.Id == lawyerId && !l.IsDeleted);
            if (lawyer == null)
                return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));

            //Prevent duplicate rating
            var existingRating = await lawyerRatingRepository.GetAsync(r => r.LawyerId == lawyerId && r.ClientId == clientId);

            if (existingRating != null)
            {
                existingRating.Score = score;
                existingRating.Comment = comment;
                lawyerRatingRepository.Update(existingRating);
            }

            else
            {
                var rating = new LawyerRating
                {
                    LawyerId = lawyerId,
                    ClientId = clientId,
                    Score = score,
                    Comment = comment
                };
                await lawyerRatingRepository.AddAsync(rating);
            }

            await unitOfWork.SaveChangesAsync();
            //await CheckAndSendWarningAsync(lawyer);

            return ServiceResult.Success(messageService.GetMessage("RatingSubmittedSuccessfully"));
        }

        public async Task<ServiceResult> RestoreLawyerAsync(int lawyerId)
        {
            if (lawyerId == 0)
            {
                return ServiceResult.Failure(messageService.GetMessage("InvalidId"));
            }

            var lawyer = await lawyerRepository.GetAsync(c => c.Id == lawyerId && c.IsDeleted == true);

            if (lawyer == null)
            {
                return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));
            }

            lawyer.IsDeleted = false;
            lawyerRepository.Update(lawyer);

            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(messageService.GetMessage("RestoreSuccessfully"));
        }

        public async Task<PaginatedResult<LawyerDto>> SearchLawyersAsync(string input, int pageIndex)
        {
            if (!string.IsNullOrEmpty(input))
            {
                int.TryParse(input, out int id);

                var lawters = lawyerRepository.AsQueryable(ic =>
                    (ic.Id == id || ic.NameArabic.Contains(input) || ic.NameEnglish.Contains(input)) && ic.IsDeleted == false);

                if (lawters.Any())
                {
                    var res = lawters.OrderBy(i => i.Id)
                        .ProjectTo<LawyerDto>(mapper.ConfigurationProvider);

                    return await PaginationHelper.CreateAsync(res, pageIndex);
                }
            }
            return null;
        }

        public async Task<ServiceResult> UpdateLawyersAsync(int lawyerId, LawyerDto request)
        {
            if (lawyerId == 0)
            {
                return ServiceResult.Failure(messageService.GetMessage("InvalidId"));
            }

            if (request == null || string.IsNullOrWhiteSpace(request.NameArabic))
            {
                return ServiceResult.Failure(messageService.GetMessage("EmptyValue"));
            }

            var layer = await lawyerRepository.GetAsync(c => c.Id == lawyerId && c.IsDeleted == false);

            if (layer == null)
            {
                return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));
            }

            mapper.Map(request, layer);
            lawyerRepository.Update(layer);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(messageService.GetMessage("UpdateSuccessfully"));
        }

        private async Task CheckAndSendWarningAsync(Lawyer lawyer)
        {
            var average = await GetLawyerAverageRatingAsync(lawyer.Id);

            if (average < 2.5 && !string.IsNullOrWhiteSpace(lawyer.Email))
            {
                var email = new MimeMessage();
                email.From.Add(MailboxAddress.Parse("te654011@gmail.com"));
                email.To.Add(MailboxAddress.Parse(lawyer.Email));
                email.Subject = "Performance Warning";
                email.Body = new TextPart(MimeKit.Text.TextFormat.Plain)
                {
                    Text = $"عزيزي {lawyer.NameArabic}، متوسط تقييمك الحالي هو {average:F1}، وهو أقل من المستوى المقبول. يرجى العمل على تحسين أدائك."
                };

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync("localhost", 25, SecureSocketOptions.None);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
            }
        }
    }
}
