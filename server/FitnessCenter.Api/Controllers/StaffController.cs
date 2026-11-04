using FitnessCenter.Api.Database;
using FitnessCenter.Api.Dto.Staff;
using FitnessCenter.Api.Services;

namespace FitnessCenter.Api.Controllers;

public static class StaffController
{
    public static void MapStaffEndpoints(this WebApplication app)
    {
        var staff = app.MapGroup("/api/staff").RequireAuthorization(policy => policy.RequireRole(DemoData.StaffRole));
        staff.MapGet("/clients", (StaffService service) => service.Clients());
        staff.MapGet("/visit-board", (StaffService service) => service.VisitBoard());
        staff.MapGet("/visits/{slotId}", (string slotId, StaffService service) => service.Visits(slotId));
        staff.MapPost("/visits", (VisitInput input, StaffService service) => service.MarkVisit(input));
        staff.MapGet("/statistics", (StaffService service) => service.Statistics());
    }
}
