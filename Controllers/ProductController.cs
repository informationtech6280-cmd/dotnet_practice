using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using practice_webAPI.DTOs.Customer;
using practice_webAPI.DTOs.Product;
using practice_webAPI.Helper;
using practice_webAPI.Interface;
using practice_webAPI.Modals;

namespace practice_webAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        // [HttpGet]
        // public async Task<IActionResult> GetAll(int page = 1,int pageSize = 5)
        // {
        //     //var pro = await _unitOfWork.Products.GetAllAsync();
        //     var products = await _unitOfWork.Products
        //.GetPagedProductsAsync(page, pageSize);

        //     var result = _mapper.Map<List<ProductDto>>(products);
        //     return Ok(result);

        // }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ProductQueryParams queryParams)
        {
            var products = await _unitOfWork.Products.GetProductsAsync(queryParams);

            var result = _mapper.Map<List<ProductDto>>(products);

            return Ok(result);
        }
        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
                return NotFound("Product not found.");

            return Ok(_mapper.Map<ProductDto>(product));
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);

            product.IsActive = true;
            product.CreatedDate = DateTime.Now;

            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.CompleteAsync();

            return Ok("Product Created Successfully");
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateProductDto dto)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
                return NotFound("Product not found.");

            _mapper.Map(dto, product);

            product.UpdatedDate = DateTime.Now;

            _unitOfWork.Products.Update(product);
            await _unitOfWork.CompleteAsync();

            return Ok("Product Updated Successfully");
        }

        // DELETE (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
                return NotFound("Product not found.");

            product.IsActive = false;
            product.UpdatedDate = DateTime.Now;

            _unitOfWork.Products.Update(product);

            await _unitOfWork.CompleteAsync();

            return Ok("Product Deleted Successfully");
        }
        //Searching
        //[HttpGet("search")]
        //public async Task<IActionResult> Search(string search)
        //{
        //    var products = await _unitOfWork.Products.SearchProductsAsync(search);

        //    var result = _mapper.Map<List<ProductDto>>(products);

        //    return Ok(result);
        //}


    }
}
