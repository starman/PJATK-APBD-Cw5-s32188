using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw5_s32188.DTOs;
using PJATK_APBD_Cw5_s32188.Exceptions;
using PJATK_APBD_Cw5_s32188.Infrastructure;
using PJATK_APBD_Cw5_s32188.Models;

namespace PJATK_APBD_Cw5_s32188.Services;

public class PatientService(MasterContext ctx) : IPatientService
{
    public async Task<IEnumerable<PatientResponseDTO>> GetAllAsync(string search)
    {
        var query = ctx.Patients.AsQueryable();
        
        if (!string.IsNullOrWhiteSpace(search))
        {
            string likePattern = $"%{search}%";
            query = query.Where(p => 
                EF.Functions.Like(p.FirstName, likePattern) || 
                EF.Functions.Like(p.LastName, likePattern));
        }
        
        return await query.Select(p => new PatientResponseDTO(
            p.Pesel.Trim(),
            p.FirstName,
            p.LastName,
            p.Age,
            p.Sex ? "Male" : "Female",
            p.Admissions.Select(a => new AdmissionDTO(
                a.Id,
                a.AdmissionDate,
                a.DischargeDate,
                new WardDTO(
                    a.Ward.Id,
                    a.Ward.Name,
                    a.Ward.Description
                )
            )).ToList(),
            p.BedAssignments.Select(ba => new BedAssignmentDTO(
                ba.Id,
                ba.From,
                ba.To,
                new BedDTO(
                    ba.Bed.Id,
                    new BedTypeDTO(
                        ba.Bed.BedType.Id,
                        ba.Bed.BedType.Name,
                        ba.Bed.BedType.Description
                    ),
                    new RoomDTO(
                        ba.Bed.Room.Id,
                        ba.Bed.Room.HasTv,
                        new WardDTO(
                            ba.Bed.Room.Ward.Id,
                            ba.Bed.Room.Ward.Name,
                            ba.Bed.Room.Ward.Description
                        )
                    )
                )
            )).ToList()
        )).ToListAsync();
    }

    public async Task AssignBedAsync(string pesel, BedAssignmentRequestDTO request)
    {
        var patientExists = await ctx.Patients.AnyAsync(p => p.Pesel == pesel);
        if (!patientExists)
        {
            throw new NotFoundException($"Patient with PESEL {pesel} does not exist.");
        }
        
        var beds = await ctx.Beds
            .Where(b => b.BedType.Name == request.BedType && b.Room.Ward.Name == request.Ward)
            .ToListAsync();

        if (beds.Count == 0)
        {
            throw new NotFoundException($"Bed with type {request.BedType} not found in Ward: {request.Ward}.");
        }
        
        Bed? availableBed = null;

        foreach (var bed in beds)
        {
            var assignments = await ctx.BedAssignments
                .Where(ba => ba.BedId == bed.Id)
                .ToListAsync();

            bool isOccupied = assignments.Any(ba => 
                request.From < (ba.To ?? DateTime.MaxValue) && 
                (request.To ?? DateTime.MaxValue) > ba.From
            );

            if (!isOccupied)
            {
                availableBed = bed;
                break;
            }
        }

        if (availableBed == null)
        {
            throw new NotFoundException($"All beds of type: {request.BedType} in ward: {request.Ward} are occupied in given timeframe.");
        }
        
        var newAssignment = new BedAssignment
        {
            PatientPesel = pesel,
            BedId = availableBed.Id,
            From = request.From,
            To = request.To
        };

        ctx.BedAssignments.Add(newAssignment);
        await ctx.SaveChangesAsync();
    }
}