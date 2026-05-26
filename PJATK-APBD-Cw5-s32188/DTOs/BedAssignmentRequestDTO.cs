namespace PJATK_APBD_Cw5_s32188.DTOs;

public record BedAssignmentRequestDTO(
    DateTime From,
    DateTime? To,
    string BedType,
    string Ward
);