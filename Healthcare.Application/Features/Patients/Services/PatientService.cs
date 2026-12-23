using Healthcare.Application.DTOs.Common;
using Healthcare.Application.DTOs.Patients;
using Healthcare.Application.Features.Patients.DTOs;
using Healthcare.Application.Interfaces;
using Healthcare.Application.Interfaces.Repositories;
using Healthcare.Application.Mappings;
using Healthcare.Domain.Entities;


using System.Text;

namespace Healthcare.Application.Features.Patients.Services;

public class PatientService : IPatientService
{
    private readonly IPatientRepository _patientRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;

    public PatientService(
        IPatientRepository patientRepository,
        IUserRepository userRepository,
        IPasswordService passwordService)
    {
        _patientRepository = patientRepository;
        _userRepository = userRepository;
        _passwordService = passwordService;
    }

    public async Task<IEnumerable<PatientResponseDto>> GetAllAsync()
    {
        var patients = await _patientRepository.GetAllAsync();

        return patients.Select(p => p.ToResponseDto());
    }

    public async Task<PagedResponseDto<PatientResponseDto>> GetPagedAsync(
        int pageNumber,
        int pageSize)
    {
        if (pageNumber < 1)
        {
            throw new ArgumentException("Page number must be at least 1.");
        }

        if (pageSize < 1 || pageSize > 100)
        {
            throw new ArgumentException(
                "Page size must be between 1 and 100.");
        }

        var result = await _patientRepository.GetPagedAsync(
            pageNumber,
            pageSize);

        var totalPages = (int)Math.Ceiling(
            result.TotalCount / (double)pageSize);

        return new PagedResponseDto<PatientResponseDto>
        {
            Items = result.Items.Select(p => p.ToResponseDto()),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = result.TotalCount,
            TotalPages = totalPages
        };
    }

    public async Task<PatientResponseDto?> GetByIdAsync(int patientId)
    {
        var patient = await _patientRepository.GetByIdAsync(patientId);

        return patient?.ToResponseDto();
    }

    public async Task<PatientResponseDto?> GetByUserIdAsync(int userId)
    {
        var patient = await _patientRepository.GetByUserIdAsync(userId);

        return patient?.ToResponseDto();
    }

    public async Task<PatientResponseDto> CreateAsync(
        CreatePatientRequestDto request,
        int createdBy)
    {
        if (string.IsNullOrWhiteSpace(request.FirstName) ||
            string.IsNullOrWhiteSpace(request.LastName))
        {
            throw new ArgumentException(
                "First name and last name are required.");
        }

        if (request.DateOfBirth.Date > DateTime.UtcNow.Date)
        {
            throw new ArgumentException(
                "Date of birth cannot be in the future.");
        }

        var patient = request.ToEntity(createdBy);

        await _patientRepository.AddAsync(patient);
        await _patientRepository.SaveChangesAsync();

        return patient.ToResponseDto();
    }

    public async Task<PatientResponseDto> CreateAccountAsync(
        CreatePatientAccountRequestDto request,
        int createdBy)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password) ||
            string.IsNullOrWhiteSpace(request.FirstName) ||
            string.IsNullOrWhiteSpace(request.LastName))
        {
            throw new ArgumentException(
                "All required fields must be provided.");
        }

        var email = request.Email.Trim().ToLowerInvariant();

        if (await _userRepository.EmailExistsAsync(email))
        {
            throw new InvalidOperationException("Email already exists.");
        }

        if (Encoding.UTF8.GetByteCount(request.Password) > 72)
        {
            throw new ArgumentException(
                "Password cannot exceed 72 UTF-8 bytes.");
        }

        if (request.DateOfBirth.Date > DateTime.UtcNow.Date)
        {
            throw new ArgumentException(
                "Date of birth cannot be in the future.");
        }

        var roleId = await _userRepository.GetRoleIdByNameAsync("Patient");

        if (roleId == null)
        {
            throw new InvalidOperationException(
                "Patient role was not found.");
        }

        var user = new User
        {
            RoleId = roleId.Value,
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = _passwordService.HashPassword(request.Password),
            Phone = request.Phone,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var patient = new Patient
        {
            User = user,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            DateOfBirth = request.DateOfBirth,
            Gender = request.Gender,
            BloodGroup = request.BloodGroup,
            Phone = request.Phone,
            Email = email,
            Address = request.Address,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        await _patientRepository.AddAsync(patient);
        await _patientRepository.SaveChangesAsync();

        return patient.ToResponseDto();
    }

    public async Task<PatientResponseDto?> UpdateAsync(
        int patientId,
        CreatePatientRequestDto request)
    {
        var patient = await _patientRepository.GetByIdAsync(patientId);

        if (patient == null)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(request.FirstName) ||
            string.IsNullOrWhiteSpace(request.LastName))
        {
            throw new ArgumentException(
                "First name and last name are required.");
        }

        if (request.DateOfBirth.Date > DateTime.UtcNow.Date)
        {
            throw new ArgumentException(
                "Date of birth cannot be in the future.");
        }

        patient.FirstName = request.FirstName.Trim();
        patient.LastName = request.LastName.Trim();
        patient.DateOfBirth = request.DateOfBirth;
        patient.Gender = request.Gender;
        patient.BloodGroup = request.BloodGroup;
        patient.Phone = request.Phone;
        patient.Email = request.Email;
        patient.Address = request.Address;
        patient.ModifiedAt = DateTime.UtcNow;

        await _patientRepository.UpdateAsync(patient);
        await _patientRepository.SaveChangesAsync();

        return patient.ToResponseDto();
    }

    public async Task<bool> ExistsAsync(int patientId)
    {
        return await _patientRepository.ExistsAsync(patientId);
    }
}