using PJATK_APBD_Cw5_s32188.DTOs;

namespace PJATK_APBD_Cw5_s32188.Services;

public interface IPatientService
{
    Task<IEnumerable<PatientResponseDTO>> GetAllAsync(string search);
    Task AssignBedAsync(string pesel, BedAssignmentRequestDTO request);
}