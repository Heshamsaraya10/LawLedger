using Services.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstractions
{
    public interface IServiceManager
    {
        public IClientService ClientService { get; }
        public ICaseService CaseService { get; }
        public ILawyerService LawyerService { get; }
        public IDocumentService DocumentService { get; }
        public ICourtService CourtService { get; }
        public IHearingService HearingService { get; }
        public IConsultationBookingService ConsultationBookingService { get; }
        public ILawyerAvailabilityService lawyerAvailabilityService { get; }




    }
}
