namespace PJATK_APBD_Cw5_s32188.DTOs;

public record AdmissionDTO(
    int Id,
    DateTime AdmissionDate,
    DateTime? DischargeDate,
    WardDTO Ward
);