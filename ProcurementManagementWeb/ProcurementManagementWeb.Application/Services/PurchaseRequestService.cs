using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using ProcurementManagementWeb.Application.Constants;
using ProcurementManagementWeb.Application.Dto.Input.PurchaseRequest;
using ProcurementManagementWeb.Application.Dto.Output;
using ProcurementManagementWeb.Application.Interfaces.Repositories;
using ProcurementManagementWeb.Application.Interfaces.Services;
using ProcurementManagementWeb.Domain.Entities;
using ProcurementManagementWeb.Domain.Enums;
using ProcurementManagementWeb.Domain.Interfaces;

namespace ProcurementManagementWeb.Application.Services;

/// <summary>
/// Класс реализует методы сервиса заявок на закупку.
/// </summary>
public class PurchaseRequestService : IPurchaseRequestService
{
    private readonly IPurchaseRequestRepository _purchaseRequestRepository;
    private readonly IProductRepository _productRepository;
    private readonly IApprovalRoutingPolicy _routingPolicy;
    private readonly ICurrentUserContext _currentUser;
    private readonly IMapper _mapper;
    private readonly IValidator<CreatePurchaseRequestInput> _createValidator;
    private readonly ILogger<PurchaseRequestService> _logger;

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="purchaseRequestRepository">Репозиторий заявок.</param>
    /// <param name="productRepository">Репозиторий товаров.</param>
    /// <param name="routingPolicy">Политика маршрутизации.</param>
    /// <param name="currentUser">Контекст текущего пользователя.</param>
    /// <param name="mapper">Маппер.</param>
    /// <param name="createValidator">Валидатор создания заявки.</param>
    /// <param name="logger">Логгер.</param>
    public PurchaseRequestService(
        IPurchaseRequestRepository purchaseRequestRepository,
        IProductRepository productRepository,
        IApprovalRoutingPolicy routingPolicy,
        ICurrentUserContext currentUser,
        IMapper mapper,
        IValidator<CreatePurchaseRequestInput> createValidator,
        ILogger<PurchaseRequestService> logger)
    {
        _purchaseRequestRepository = purchaseRequestRepository;
        _productRepository = productRepository;
        _routingPolicy = routingPolicy;
        _currentUser = currentUser;
        _mapper = mapper;
        _createValidator = createValidator;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PurchaseRequestOutput>> GetPurchaseRequestsByDepartmentAsync(
        PurchaseRequestStatusEnum? statusEnum = null, CancellationToken cancellationToken = default)
    {
        try
        {
            IReadOnlyList<PurchaseRequestEntity> entities = await _purchaseRequestRepository
                .GetPurchaseRequestsByDepartmentAsync(_currentUser.DepartmentId, statusEnum, cancellationToken);

            IReadOnlyList<PurchaseRequestOutput> result =
                _mapper.Map<IReadOnlyList<PurchaseRequestOutput>>(entities);

            return result;
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }

    /// <inheritdoc />
    public async Task<PurchaseRequestOutput> GetPurchaseRequestByIdAsync(int purchaseRequestId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            PurchaseRequestEntity? entity = await _purchaseRequestRepository.GetPurchaseRequestByIdAsync(
                purchaseRequestId, _currentUser.DepartmentId, cancellationToken);

            if (entity is null)
            {
                throw new KeyNotFoundException("Ошибка при получении заявки: " +
                                               $"заявка не найдена. PurchaseRequestId: {purchaseRequestId}.");
            }

            if (entity.CreatorDepartmentId != _currentUser.DepartmentId)
            {
                throw new UnauthorizedAccessException("Ошибка доступа: " +
                        $"заявка другого отдела. PurchaseRequestId: {purchaseRequestId}.");
            }

            PurchaseRequestOutput result = _mapper.Map<PurchaseRequestOutput>(entity);

            return result;
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }

    /// <inheritdoc />
    public async Task CreatePurchaseRequestByEmployeeAsync(CreatePurchaseRequestInput input,
        CancellationToken cancellationToken = default)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(input);

            CheckEmployeeRole();

            ValidationResult validationResult = await _createValidator.ValidateAsync(input, cancellationToken);

            if (!validationResult.IsValid)
            {
                throw new InvalidOperationException("Ошибка при создании заявки: " +
                    string.Join(" ", validationResult.Errors.Select(e => e.ErrorMessage)));
            }

            int departmentId = _currentUser.DepartmentId;

            bool hasApprovers = await _routingPolicy.HasApproversAsync(departmentId, cancellationToken);

            if (!hasApprovers)
            {
                throw new InvalidOperationException("Ошибка при создании заявки: " +
                                                    $"в отделе нет менеджера. DepartmentId: {departmentId}.");
            }

            int[] productIds = input.Items.Select(i => i.ProductId).Distinct().ToArray();

            IReadOnlyList<ProductEntity> products = await _productRepository.GetProductByIdsAsync(productIds,
                cancellationToken);

            Dictionary<int, decimal> prices = products.ToDictionary(p => p.Id, p => p.Price);

            foreach (var p in input.Items)
            {
                if (prices[p.ProductId] != p.ProductUnitPrice)
                {
                    throw new InvalidOperationException(
                        $"Цена товара изменилась. ProductId: {p.ProductId}. " +
                        $"Ожидалось: {p.ProductUnitPrice}, актуальная: {prices[p.ProductId]}. " +
                        "Обновите страницу.");
                }
            }

            PurchaseRequestEntity request = new PurchaseRequestEntity
            {
                CreatorDepartmentId = departmentId,
                CreatedBy = _currentUser.UserId,
                CreatorFullName = _currentUser.UserFullName,
                Status = PurchaseRequestStatusEnum.PendingApproval,
                CreatedAt = DateTime.UtcNow
            };

            List<PurchaseRequestItemEntity> requestItems = input.Items
                .Select(i => new PurchaseRequestItemEntity
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    ProductUnitPrice = i.ProductUnitPrice
                })
                .ToList();

            await _purchaseRequestRepository.CreatePurchaseRequestAsync(request, requestItems,
                cancellationToken);
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }

    /// <summary>
    /// Метод проверяет, что текущий пользователь - сотрудник.
    /// </summary>
    private void CheckEmployeeRole()
    {
        if (!_currentUser.CheckRole(AppRoles.Employee))
        {
            throw new UnauthorizedAccessException("Ошибка доступа: " +
                "создание заявок доступно только сотрудникам.");
        }
    }
}