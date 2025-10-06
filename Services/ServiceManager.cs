using AutoMapper;
using Domain.Contracts;
using Services.Abstraction;
using Services.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ServiceManager : IServiceManager
    {
        private readonly Lazy<IClientService> _clientService;
        private readonly Lazy<ICaseService> _caseService;
        private readonly Lazy<ILawyerService> _lawyerService;
        private readonly Lazy<IDocumentService> _documentService;
        private readonly Lazy<ICourtService> _courtService;
        private readonly Lazy<IHearingService> _hearingService;
        private readonly Lazy<IConsultationBookingService> _consultationBookingService;
        private readonly Lazy<ILawyerAvailabilityService> _lawyerAvailabilityService;





        public ServiceManager(IUnitOfWork unitOfWork,
            IMapper mapper,
            IMessageService messageService,
            IClientRepository clientRepository,
            ICaseRepository caseRepository,
            ILawyerRepository lawyerRepository,
            ILawyerRatingRepository lawyerRatingRepository,
           IDocumentRepository documentRepository,
           ICourtRepository courtRepository,
           IHearingRepository hearingRepository,
           IConsultationBookingRepository consultationBookingRepository,
           ILawyerAvailabilityRepository lawyerAvailabilityRepository
            
            )
        {
            _clientService = new Lazy<IClientService>(() => new ClientService(unitOfWork, mapper, messageService, clientRepository));
            _caseService = new Lazy<ICaseService>(() => new CaseService(unitOfWork, mapper, messageService, caseRepository));
            _lawyerService = new Lazy<ILawyerService>(() => new LawyerService(unitOfWork, mapper, messageService, lawyerRepository , lawyerRatingRepository));
            _documentService = new Lazy<IDocumentService>(() => new DocumentService(unitOfWork, mapper, messageService, documentRepository));
            _courtService = new Lazy<ICourtService>(() => new CourtService(unitOfWork, mapper, messageService, courtRepository , hearingRepository));
            _hearingService = new Lazy<IHearingService>(() => new HearingService(unitOfWork, mapper, messageService, hearingRepository));
            _consultationBookingService = new Lazy<IConsultationBookingService>(() => new ConsultationBookingService(unitOfWork, mapper, messageService, consultationBookingRepository, lawyerAvailabilityRepository));
            _lawyerAvailabilityService = new Lazy<ILawyerAvailabilityService>(() => new LawyerAvailabilityService(unitOfWork, mapper, messageService,lawyerAvailabilityRepository));



        }
        public IClientService ClientService => _clientService.Value;
        public ICaseService CaseService => _caseService.Value;
        public ILawyerService LawyerService => _lawyerService.Value;
        public IDocumentService DocumentService => _documentService.Value;
        public ICourtService CourtService => _courtService.Value;
        public IHearingService HearingService => _hearingService.Value;

        public IConsultationBookingService ConsultationBookingService => _consultationBookingService.Value;

        public ILawyerAvailabilityService lawyerAvailabilityService => _lawyerAvailabilityService.Value;
    }
}
