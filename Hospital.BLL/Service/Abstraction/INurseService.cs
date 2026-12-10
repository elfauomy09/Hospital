namespace Hospital.BLL.Service.Abstraction
{
    public interface INurseService
    {
        public (bool, string?) Create(CreateNurseVM createNurseVM);
        public (bool, string?, EditNurseVM?) Edit(EditNurseVM editNurseVM);
        public (bool, string?, NurseVM?) Delete(string nurseId);
        public (bool, string?, List<GetAllNurseVM>?) GetAll();
        public (bool, string?, NurseVM?) Save(NurseVM nurseVM);
    }
}