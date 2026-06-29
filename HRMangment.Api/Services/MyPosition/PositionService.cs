using HRMangment.Api.Contract.Position;
using HRMangment.Api.DataBase;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Entities;

namespace HRMangment.Api.Services.MyPosition;

public class PositionService : IPositionService
{
    private readonly ApplicationDbContext _context;

    public PositionService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PositionResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Positions
            .Include(p => p.Department)
            .Select(p => new PositionResponse
            {
                Id = p.Id,
                Name = p.Name,
                Code = p.Code,
                DepartmentId = p.DepartmentId,
                DepartmentName = p.Department.Name,
                IsActive = p.IsActive,
                EmployeesCount = p.Employees.Count
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<PositionResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Positions
            .Include(p => p.Department)
            .Where(p => p.Id == id)
            .Select(p => new PositionResponse
            {
                Id = p.Id,
                Name = p.Name,
                Code = p.Code,
                DepartmentId = p.DepartmentId,
                DepartmentName = p.Department.Name,
                IsActive = p.IsActive,
                EmployeesCount = p.Employees.Count
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<PositionResponse> CreateAsync(CreatePositionRequest request, CancellationToken cancellationToken = default)
    {
        var position = new Position
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Code = request.Code,
            DepartmentId = request.DepartmentId
        };

        _context.Positions.Add(position);
        await _context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(position.Id, cancellationToken);
    }

    public async Task<PositionResponse> UpdateAsync(UpdatePositionRequest request, CancellationToken cancellationToken = default)
    {
        var position = await _context.Positions.FindAsync(new object[] { request.Id }, cancellationToken);
        if (position == null)
            throw new Exception("Position not found");

        position.Name = request.Name;
        position.Code = request.Code;
        position.DepartmentId = request.DepartmentId;
        position.IsActive = request.IsActive;

        await _context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(position.Id, cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var position = await _context.Positions.FindAsync(new object[] { id }, cancellationToken);
        if (position == null)
            return false;

        _context.Positions.Remove(position);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
