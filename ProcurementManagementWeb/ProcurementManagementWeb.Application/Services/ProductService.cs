using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using ProcurementManagementWeb.Application.Constants;
using ProcurementManagementWeb.Application.Dto.Input.Product;
using ProcurementManagementWeb.Application.Dto.Output;
using ProcurementManagementWeb.Application.Interfaces.Repositories;
using ProcurementManagementWeb.Application.Interfaces.Services;
using ProcurementManagementWeb.Domain.Entities;

namespace ProcurementManagementWeb.Application.Services;

/// <summary>
/// Класс реализует методы сервиса товаров.
/// </summary>
public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ILogger<ProductService> _logger;
    private readonly IMapper _mapper;
    private readonly ICurrentUserContext _currentUser;
    private readonly IValidator<CreateProductInput> _createProductValidator;
    private readonly IValidator<UpdateProductInput> _updateProductValidator;

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="productRepository"></param>
    /// <param name="logger"></param>
    public ProductService(IProductRepository productRepository,
        ILogger<ProductService> logger,
        IMapper mapper,
        ICurrentUserContext currentUser,
        IValidator<CreateProductInput> createProductValidator,
        IValidator<UpdateProductInput> updateProductValidator)
    {
        _productRepository = productRepository;
        _logger = logger;
        _mapper = mapper;
        _currentUser = currentUser;
        _createProductValidator = createProductValidator;
        _updateProductValidator = updateProductValidator;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ProductOutput>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            IReadOnlyList<ProductEntity> entities = await _productRepository.GetProductsAsync(cancellationToken);

            IReadOnlyList<ProductOutput> result = _mapper.Map<IReadOnlyList<ProductOutput>>(entities);

            return result;
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }

    /// <inheritdoc />
    public async Task<ProductOutput> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        try
        {
            ProductEntity? entity = await _productRepository.GetProductByIdAsync(productId, cancellationToken);

            if (entity is null)
            {
                throw new KeyNotFoundException("Ошибка при получении товара: " +
                                               $"товар не найден. ProductId: {productId}.");
            }

            ProductOutput result = _mapper.Map<ProductOutput>(entity);

            return result;
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }

    /// <inheritdoc />
    public async Task CreateProductAsync(CreateProductInput input, CancellationToken cancellationToken = default)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(input);

            CheckManagerRole();

            ValidationResult validationResult = await _createProductValidator.ValidateAsync(input, cancellationToken);

            if (!validationResult.IsValid)
            {
                throw new InvalidOperationException("Ошибка при создании товара: " +
                    string.Join(" ", validationResult.Errors.Select(e => e.ErrorMessage)));
            }

            input.Code = input.Code.Trim().ToUpperInvariant();

            bool existing = await _productRepository.CheckProductExistsByCodeAsync(
              input.Code, cancellationToken);

            if (existing)
            {
                throw new InvalidOperationException("Ошибка при создании товара: " +
                                                    $"код уже занят. Code: {input.Code}.");
            }

            ProductEntity entity = _mapper.Map<ProductEntity>(input);

            await _productRepository.CreateProductAsync(entity, cancellationToken);
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }

    /// <inheritdoc />
    public async Task UpdateProductAsync(UpdateProductInput input, CancellationToken cancellationToken = default)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(input);

            CheckManagerRole();

            ValidationResult validationResult = await _updateProductValidator.ValidateAsync(input, cancellationToken);

            if (!validationResult.IsValid)
            {
                throw new InvalidOperationException("Ошибка при обновлении товара: " +
                    string.Join(" ", validationResult.Errors.Select(e => e.ErrorMessage)));
            }

            ProductEntity entity = _mapper.Map<ProductEntity>(input);

            await _productRepository.UpdateProductAsync(entity, cancellationToken);
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }

    /// <inheritdoc />
    public async Task DeleteProductAsync(int productId, CancellationToken cancellationToken = default)
    {
        try
        {
            CheckManagerRole();

            await _productRepository.DeleteProductAsync(productId, cancellationToken);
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
            throw new UnauthorizedAccessException("Ошибка доступа: " +
                "операция доступна только менеджерам отделов.");
        }
    }
}