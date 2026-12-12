using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using ProcurementManagementWeb.Application.Constants;
using ProcurementManagementWeb.Application.Dto.Input.Department;
using ProcurementManagementWeb.Application.Dto.Output;
using ProcurementManagementWeb.Application.Interfaces.Repositories;
using ProcurementManagementWeb.Application.Interfaces.Services;
using ProcurementManagementWeb.Domain.Entities;

namespace ProcurementManagementWeb.Application.Services;

/// <summary>
/// Сервис управления подразделениями.
/// </summary>
public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly ILogger<DepartmentService> _logger;
    private readonly ICurrentUserContext _currentUser;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateDepartmentInput> _createValidator;
    private readonly IValidator<UpdateDepartmentInput> _updateValidator;

    /// <summary>
    /// Конструктор.
    /// </summary>
    public DepartmentService(
        IDepartmentRepository departmentRepository,
        ILogger<DepartmentService> logger,
        ICurrentUserContext currentUser,
        IMapper mapper,
        IValidator<CreateDepartmentInput> createValidator,
        IValidator<UpdateDepartmentInput> updateValidator)
    {
        _departmentRepository = departmentRepository;
        _logger = logger;
        _currentUser = currentUser;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DepartmentOutput>> GetDepartmentsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            IReadOnlyList<DepartmentEntity> entities = await _departmentRepository.GetDepartmentsAsync(cancellationToken);

            IReadOnlyList<DepartmentOutput> result = _mapper.Map<IReadOnlyList<DepartmentOutput>>(entities);

            return result;
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }

    /// <inheritdoc />
    public async Task<DepartmentOutput> GetDepartmentByIdAsync(int departmentId, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            DepartmentEntity? entity = await _departmentRepository.GetDepartmentByIdAsync(departmentId,
                cancellationToken);

            if (entity is null)
            {
                throw new KeyNotFoundException("Ошибка при получении подразделения: " +
                                               $"подразделение не найдено. DepartmentId: {departmentId}.");
            }

            DepartmentOutput result = _mapper.Map<DepartmentOutput>(entity);

            return result;
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }

    /// <inheritdoc />
    public async Task CreateDepartmentAsync(CreateDepartmentInput input, CancellationToken cancellationToken = default)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(input);

            CheckManagerRole();

            ValidationResult validationResult = await _createValidator.ValidateAsync(input, cancellationToken);

            if (!validationResult.IsValid)
            {
                throw new InvalidOperationException("Ошибка при создании подразделения: " +
                    string.Join(" ", validationResult.Errors.Select(e => e.ErrorMessage)));
            }

            DepartmentEntity entity = _mapper.Map<DepartmentEntity>(input);

            bool existing = await _departmentRepository.CheckDepartmentExistsByCodeAsync(
                entity.Code, cancellationToken);

            if (existing)
            {
                throw new InvalidOperationException("Ошибка при создании подразделения: " +
                                                    $"код уже занят. Code: {input.Code}.");
            }


            await _departmentRepository.CreateDepartmentAsync(entity, cancellationToken);
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }

    /// <inheritdoc />
    public async Task UpdateDepartmentAsync(UpdateDepartmentInput input, CancellationToken cancellationToken = default)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(input);

            CheckManagerRole();

            ValidationResult validationResult = await _updateValidator.ValidateAsync(input, cancellationToken);

            if (!validationResult.IsValid)
            {
                throw new InvalidOperationException("Ошибка при обновлении подразделения: " +
                    string.Join(" ", validationResult.Errors.Select(e => e.ErrorMessage)));
            }

            DepartmentEntity entity = _mapper.Map<DepartmentEntity>(input);

            await _departmentRepository.UpdateDepartmentAsync(entity, cancellationToken);
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }

    /// <inheritdoc />
    public async Task DeleteDepartmentAsync(int departmentId, CancellationToken cancellationToken = default)
    {
        try
        {
            CheckManagerRole();

            await _departmentRepository.DeleteDepartmentAsync(departmentId, cancellationToken);
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }

    /// <summary>
    ///  TODO: инкапсулировать в сервис или использовать внутри метода, подумать.
    /// </summary>
    private void CheckManagerRole()
    {
        if (!_currentUser.CheckRole(AppRoles.DepartmentManager))
        {
            throw new UnauthorizedAccessException("Ошибка доступа: операция доступна только менеджерам подразделений.");
        }
    }
}