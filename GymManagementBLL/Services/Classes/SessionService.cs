using AutoMapper;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.SessionViewModel;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace GymManagementBLL.Services.Classes
{
    internal class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
           _mapper = mapper;
        }

        public bool CreateSession(SessionViewModel CREATEsession)
        {
            if(!IsTrainerExists (CREATEsession.Id))return false;
            if(!IsCategoryTrainerExists (CREATEsession.Id))return false;
            if(IsValidDate(CREATEsession.StartDate,CREATEsession.EndDate)) return false;

            var mappedsesstions = _mapper.Map<SessionViewModel,Session>(CREATEsession);
            _unitOfWork.SessionRepository.Add(mappedsesstions);
            return _unitOfWork.SavaChanges() > 0;

        }

        #region hELPERS
        private bool IsTrainerExists(int TrainerId)
        {
            return _unitOfWork.GetRepository<Trainer>().GetById(TrainerId) is not null;
        }
        private bool IsCategoryTrainerExists(int categoryid)
        {
            return _unitOfWork.GetRepository<Trainer>().GetById(categoryid) is not null;
        }

        private bool IsValidDate(DateTime StartDate, DateTime EndDate)
        { 
            return StartDate< EndDate;
        
        }


        private bool Issstionavialbletoupdate(Session session)
        { 
            if(session == null) return false;
            if(session.EndDate<DateTime.Now) return false;
            if(session.StartDate<=DateTime.Now) return false;

            var hasactivebook = _unitOfWork.SessionRepository.GetcountOfBookedSlots(session.Id) > 0;
            if(hasactivebook) return false;
            return true;
        }
        #endregion

        public IEnumerable<SessionViewModel> GetAllSessions()
        {
            var Sessions = _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategories();
            if (Sessions is null || !Sessions.Any()) return [];

            #region Manual
            //return Sessions.Select(X => new SessionViewModel()
            //{
            //    Id = X.Id,
            //    Capaicty = X.Capacity,
            //    Description = X.Description,
            //    StartDate = X.StartDate,
            //    EndDate = X.EndDate,
            //    TrainerName = X.SessionTrainer.Name,
            //    CategoryName = X.category.CategoryName,
            //    AvailableSlots = X.Capacity - _unitOfWork.SessionRepository.GetcountOfBookedSlots(X.Id)
            //}); 
            #endregion


            var MapperSesstion = _mapper.Map<IEnumerable<SessionViewModel>>(Sessions);
            return MapperSesstion;
        }

        public SessionViewModel? GetSessionById(int id)
        {
            var Session = _unitOfWork.SessionRepository.GetSessionByIdWithTrainerAndCategories(id);
            if(Session is null) return null;
            #region manual
            //return new SessionViewModel()
            //{ 
            //    Capaicty = Session.Capacity,
            //    Description = Session.Description,
            //    StartDate = Session.StartDate,
            //    EndDate = Session.EndDate,
            //    CategoryName = Session.category.CategoryName,
            //    TrainerName = Session.SessionTrainer.Name,
            //    AvailableSlots = Session.Capacity - _unitOfWork.SessionRepository.GetcountOfBookedSlots(Session.Id)
            //}; 
            #endregion

            var Mappedsesstion = _mapper.Map<Session, SessionViewModel>(Session);
            return Mappedsesstion;
        }

        public UpdateSessionViewModel? GetSesstionToUpdate(int SesstionID)
        {
            var Sesstion =_unitOfWork.SessionRepository.GetById(SesstionID);
            if(!Issstionavialbletoupdate(Sesstion!)) return null;
            return _mapper.Map<UpdateSessionViewModel>(Sesstion);
        }

        public bool UPdateSesstion(UpdateSessionViewModel updatesession, int SesstionID)
        {
            var sesstions = _unitOfWork.SessionRepository.GetById(SesstionID);
            if (!Issstionavialbletoupdate(sesstions!)) return false;
            if(!IsTrainerExists (updatesession.TrainerId)) return false;
            if(!IsValidDate(updatesession.StartDate,updatesession.EndDate)) return false;

            _mapper.Map(updatesession,sesstions);
            sesstions.UpdatedAt= DateTime.Now;
            return _unitOfWork.SavaChanges()>0;
        }
    }
}
