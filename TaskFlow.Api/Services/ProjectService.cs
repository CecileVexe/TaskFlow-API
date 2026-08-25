using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.Dtos;
using TaskFlow.Api.Models;

namespace TaskFlow.Api.Services;

public class ProjectService : IProjectService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    public ProjectService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<ProjectResponseDto>> GetAllForUserAsync(string userId)
    {
        var projects = await _context.Projects
            .Include(p => p.Tasks)
            .Where(p => p.OwnerId == userId)
            .ToListAsync();

        return _mapper.Map<List<ProjectResponseDto>>(projects);
    }

    public async Task<ProjectResponseDto?> GetByIdAsync(int id, string userId)
    {
        var project = await _context.Projects
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == userId);

        return project is null ? null : _mapper.Map<ProjectResponseDto>(project);
    }

    public async Task<ProjectResponseDto> CreateAsync(CreateProjectDto dto, string userId)
    {
        var project = new ProjectEntity
        {
            Name = dto.Name,
            Description = dto.Description,
            OwnerId = userId
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        return _mapper.Map<ProjectResponseDto>(project);
    }

    public async Task<bool> UpdateAsync(int id, UpdateProjectDto dto, string userId)
    {
        var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == userId);
        if (project is null) return false;

        if (dto.Name is not null) project.Name = dto.Name;
        if (dto.Description is not null)project.Description = dto.Description;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id, string userId)
    {
        var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == userId);
        if (project is null) return false;

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
        return true;
    }
}