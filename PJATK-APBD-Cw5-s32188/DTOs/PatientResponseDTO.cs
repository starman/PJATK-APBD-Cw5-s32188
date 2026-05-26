namespace PJATK_APBD_Cw5_s32188.DTOs;

public record PatientResponseDTO(
    string Pesel,
    string FirstName,
    string LastName,
    int Age,
    string Sex,
    IEnumerable<AdmissionDTO> Admissions,
    IEnumerable<BedAssignmentDTO> BedAssignments
);