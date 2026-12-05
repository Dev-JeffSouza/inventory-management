
using InventoryManagement.Repositories;
using InventoryManagement.Services.Mappings;
using InventoryManagement.Services.Models.Partner;

namespace InventoryManagement.Services
{

    public interface IPartnerService
    {
        CreatePartnerResult Create(CreatePartnerRequest request);

        EditPartnerResult Edit(EditPartnerRequest request);

        EditPartnerResult Delete(int codParc);

        PartnerResult? GetById(int codParc);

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

            if (affectedRows == 0 || affectedRows == null)
            {
                result.ErroMenssage = "Não foi possível cadastrar o Parceiro. Tente novamente mais tarde.";
                return result;
            }

            result.Sucess = true;
            return result;
        }

        public EditPartnerResult Edit(EditPartnerRequest request)
        {
            var result = new EditPartnerResult();

            var exists = _partnerRepository.GetById(request.CodParc);

            if (exists == null)
            {
                result.ErroMenssage = "Não foi possível localizar o Parceiro. Tente novamente mais tarde.";
                return result;
            }

            var affectedRows = _partnerRepository.Update(request.MaptToPartner());

            if (affectedRows == 0)
            {
                result.ErroMenssage = "Não foi possível atualizar o Parceiro. Tente novamente mais tarde.";
                return result;
            }

            result.Sucess = true;
            return result;
        }

        public EditPartnerResult Delete(int codParc)
        {
            var result = new EditPartnerResult();

            var exists = _partnerRepository.GetById(codParc);

            if (exists == null)
            {
                result.ErroMenssage = "Não foi possível localizar o Parceiro. Tente novamente mais tarde.";
                return result;
            }

            var constr = _partnerRepository.GetConstraints(codParc);

            if (constr > 0)
            {
                result.ErroMenssage = "Não é possível excluir este Parceiro porque ele possui vínculos de fornecimento com produtos.";
                return result;
            }

            var affectedRows = _partnerRepository.Delete(codParc);

            if (affectedRows == 0)
            {
                result.ErroMenssage = "Não foi possível excluir o Parceiro. Tente novamente mais tarde.";
                return result;
            }

            result.Sucess = true;
            return result;
        }

        public PartnerResult? GetById(int codParc)
        {
            var partner = _partnerRepository.GetById(codParc);
            return partner?.MapToPartnerResult();
        }

        public IList<PartnerResult>? List()
        {
            var listPartners = _partnerRepository.List();
            var resultList = listPartners?.Select(p => p.MapToPartnerResult()).ToList();
            return resultList;
        }
    }
}
