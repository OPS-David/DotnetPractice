using System.Net;
using DotnetPractice.Data;
using DotnetPractice.Models; // This using directive is correct and necessary
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DotnetPractice.Controllers
{

    [ApiController]
    [Route("api/product")]
    public class ProductControllers : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductControllers(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("getAll")]
        public async Task<ActionResult<BaseResponse<List<Product>>>> GetProducts(
            [FromQuery] int pageNum = 1, // Default pageNum to 1 if not provided
            [FromQuery] int pageSize = 10,
            [FromQuery] String? search = null) // Default pageSize to 10 if not provided
        {
            var query = _context.Products.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Name.ToLower().Contains(search.ToLower()));
            }

            var totalCount = await query.CountAsync();
            var skip = (pageNum - 1) * pageSize;

            // Ensure pageNum and pageSize are valid to prevent negative skips
            if (skip < 0) skip = 0;
            if (pageSize <= 0) pageSize = 10; // Prevent division by zero or infinite loop

            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            var hasNextPage = pageNum < totalPages; // True if current page is less than total pages

            // --- 3. Fetch the paginated products ---
            var products = await query
                .OrderBy(p => p.Id) // It's crucial to have a consistent order for pagination
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();

            // --- 4. Create the response with all pagination metadata ---
            var response = new BaseResponse<List<Product>>(
                (int)HttpStatusCode.OK,
                products.Any() ? "Products fetched successfully." : "No products found for this page.",
                products
            )
            {
                // Populate the new pagination properties
                TotalCount = totalCount,
                PageNumber = pageNum,
                PageSize = pageSize,
                TotalPages = totalPages,
                HasNextPage = hasNextPage
            };

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BaseResponse<Product>>> GetProductById(int id)
        {
            var productModel = await _context.Products.FindAsync(id);
            if (productModel == null)
            {
                var notFoundResponse = new BaseResponse<Product>(
                    (int)HttpStatusCode.NotFound,
                    $"Product with ID {id} not found."
                );
                return NotFound(notFoundResponse); 
            }
            var successResponse = new BaseResponse<Product>(
                (int)HttpStatusCode.OK,
                "Product retrieved successfully.",
                productModel
            );
            return Ok(successResponse);
        }

        [HttpPost]
        [Route("create")]
        public async Task<ActionResult<BaseResponse<Product>>> CreateProduct(Product product)
        {
            if (product == null)
            {
                // --- MODIFIED RESPONSE HERE ---
                var badRequestResponse = new BaseResponse<Product>(
                    (int)HttpStatusCode.BadRequest,
                    "Product cannot be null."
                );
                return BadRequest(badRequestResponse);
            }

            // Optional: Add basic validation
            if (string.IsNullOrWhiteSpace(product.Name))
            {
                var badRequestResponse = new BaseResponse<Product>(
                    (int)HttpStatusCode.BadRequest,
                    "Product name cannot be empty."
                );
                return BadRequest(badRequestResponse);
            }


            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // --- MODIFIED RESPONSE HERE ---
            var successResponse = new BaseResponse<Product>(
                (int)HttpStatusCode.Created, // 201 Created
                "Product created successfully.",
                product
            );
            // When using CreatedAtAction, the object passed as the 'value' parameter
            // will be serialized as the response body. So pass the BaseResponse.
            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, successResponse);
        }
    }
}