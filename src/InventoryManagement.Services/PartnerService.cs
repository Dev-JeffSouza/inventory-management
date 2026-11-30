
using InventoryManagement.Repositories;
using InventoryManagement.Services.Mappings;
using InventoryManagement.Services.Models.Partner;

namespace InventoryManagement.Services
{

    public interface IPartnerService
    {
        CreatePartnerResult Create(CreatePartnerRequest request);

        IList<PartnerResult>? List();
    }


    public class PartnerService : IPartnerService
    {
        private readonly IPartnerRepository _partnerRepository;

        public PartnerService(IPartnerRepository partnerRepository)
        {
            _partnerRepository = partnerRepository;
        }


        public CreatePartnerResult Create(CreatePartnerRequest request)
        {
            var result = new CreatePartnerResult();

            var affectedRows = _partnerRepository.Insert(request.MapToPartner());

            if(affectedRows == 0  || affectedRows ==  null)
            {   
                result.ErroMenssage = "Não foi possível cadastrar o Parceiro. Tente novamente mais tarde.";
                return result;
            }

            result.Sucess = true;
            return result;
        }

        public IList<PartnerResult>? List()
        {
            var listPartners = _partnerRepository.List();
            var resultList = listPartners?.Select(p => p.MapToPartnerResult()).ToList();
            return resultList;
        }
    }
}
