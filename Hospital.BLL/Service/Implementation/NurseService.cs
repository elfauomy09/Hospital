using Hospital.DAL.Repo.Abstraction;

namespace Hospital.BLL.Service.Implementation
{
    public class NurseService : INurseService
    {
        private INurseRepo nurseRepo;

        public NurseService(INurseRepo nurseRepo)
        {
            this.nurseRepo = nurseRepo;
        }

        (bool, string?) INurseService.Create(CreateNurseVM createNurseVM)
        {
            try
            {
                if (createNurseVM is null)
                    return (false, "Invalid nurse data");

                if (string.IsNullOrWhiteSpace(createNurseVM.Shift))
                    return (false, "Shift is required");

                if (string.IsNullOrWhiteSpace(createNurseVM.Department))
                    return (false, "Department is required");

                if (string.IsNullOrWhiteSpace(createNurseVM.LicenseNumber))
                    return (false, "License number is required");

                var newNurse = new Nurse
                {
                    Shift = createNurseVM.Shift,
                    Department = createNurseVM.Department,
                    LicenseNumber = createNurseVM.LicenseNumber
                };

                nurseRepo.Create(newNurse);
                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        (bool, string?, NurseVM?) INurseService.Delete(string nurseId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nurseId))
                    return (false, "Invalid nurse ID", null);

                var result = nurseRepo.GetAll(n => n.NurseId == nurseId);
                var nurseEntity = result.Item3?.FirstOrDefault();

                var deletedNurseVM = new NurseVM
                {
                    NurseId = nurseEntity?.NurseId ?? string.Empty,
                    Shift = nurseEntity?.Shift,
                    Department = nurseEntity?.Department,
                    LicenseNumber = nurseEntity?.LicenseNumber
                };

                nurseRepo.Delete(nurseId);
                return (true, null, deletedNurseVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        (bool, string?, EditNurseVM?) INurseService.Edit(EditNurseVM editNurseVM)
        {
            try
            {
                if (editNurseVM is null)
                    return (false, "Invalid nurse data", null);

                if (string.IsNullOrWhiteSpace(editNurseVM.NurseId))
                    return (false, "Invalid nurse ID", null);

                if (string.IsNullOrWhiteSpace(editNurseVM.Shift))
                    return (false, "Shift is required", null);

                if (string.IsNullOrWhiteSpace(editNurseVM.Department))
                    return (false, "Department is required", null);

                if (string.IsNullOrWhiteSpace(editNurseVM.LicenseNumber))
                    return (false, "License number is required", null);

                var oldNurseResult = nurseRepo.GetAll(n => n.NurseId == editNurseVM.NurseId);
                var oldNurse = oldNurseResult.Item3?.FirstOrDefault();

                var newEditNurse = new Nurse
                {
                    NurseId = editNurseVM.NurseId,
                    Shift = editNurseVM.Shift,
                    Department = editNurseVM.Department,
                    LicenseNumber = editNurseVM.LicenseNumber
                };

                nurseRepo.Edit(newEditNurse, oldNurse?.NurseId ?? editNurseVM.NurseId);
                return (true, null, editNurseVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        (bool, string?, List<GetAllNurseVM>?) INurseService.GetAll()
        {
            try
            {
                var result = nurseRepo.GetAll(n => true);
                if (result.Item1)
                    return (false, result.Item2 ?? "No nurses found", new List<GetAllNurseVM>());

                var getAllNurseVm = result.Item3
                    .Select(n => new GetAllNurseVM
                    {
                        NurseId = n.NurseId,
                        Shift = n.Shift,
                        Department = n.Department,
                        LicenseNumber = n.LicenseNumber
                    })
                    .ToList();

                return (true, null, getAllNurseVm);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new List<GetAllNurseVM>());
            }
        }

        (bool, string?, NurseVM?) INurseService.Save(NurseVM nurseVM)
        {
            try
            {
                if (nurseVM is null)
                    return (false, "Invalid nurse data", new NurseVM());

                if (string.IsNullOrWhiteSpace(nurseVM.Shift))
                    return (false, "Shift is required", new NurseVM());

                if (string.IsNullOrWhiteSpace(nurseVM.Department))
                    return (false, "Department is required", new NurseVM());

                var existingNurseResult = nurseRepo.GetAll(n => n.NurseId == nurseVM.NurseId);
                var existingNurse = existingNurseResult.Item3?.FirstOrDefault();

                if (existingNurse is not null)
                {
                    var updatedNurse = new Nurse
                    {
                        NurseId = existingNurse.NurseId,
                        Shift = nurseVM.Shift,
                        Department = nurseVM.Department,
                        LicenseNumber = nurseVM.LicenseNumber
                    };

                    nurseRepo.Edit(updatedNurse, existingNurse.NurseId);
                }
                else
                {
                    var newNurse = new Nurse
                    {
                        Shift = nurseVM.Shift,
                        Department = nurseVM.Department,
                        LicenseNumber = nurseVM.LicenseNumber
                    };

                    nurseRepo.Create(newNurse);
                }

                return (true, null, nurseVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new NurseVM());
            }
        }
    }
}