namespace PJATK_APBD_Cw5_s32188.DTOs;

public record BedAssignmentDTO(
    int Id,
    DateTime From,
    DateTime? To,
    BedDTO Bed
);