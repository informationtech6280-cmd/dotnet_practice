using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using practice_webAPI.DTOs.Brand;
using practice_webAPI.DTOs.Category;
using practice_webAPI.Interface;
using practice_webAPI.Modals;
using practice_webAPI.Repository;

namespace practice_webAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public BrandController(
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var brands = await _unitOfWork.Brands.GetAllAsync();

            var result = _mapper.Map<List<BrandDto>>(brands);

            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var brands = await _unitOfWork.Brands.GetByIdAsync(id);

            if (brands == null)
                return NotFound();

            var result = _mapper.Map<BrandDto>(brands);

            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateBrandDto dto)
        {
            var brand = _mapper.Map<Brand>(dto);

            brand.IsActive = true;
            brand.CreatedDate = DateTime.UtcNow;

            await _unitOfWork.Brands.AddAsync(brand);

            await _unitOfWork.CompleteAsync();

            return Ok("Brand Created Successfully");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateBrandDto dto)
        {
            var brand = await _unitOfWork.Brands.GetByIdAsync(id);

            if (brand == null)
                return NotFound();

            _mapper.Map(dto, brand);

            brand.UpdatedDate = DateTime.Now;

            _unitOfWork.Brands.Update(brand);

            await _unitOfWork.CompleteAsync();

            return Ok("Brand Updated Successfully");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var brand = await _unitOfWork.Brands.GetByIdAsync(id);

            if (brand == null)
                return NotFound();

            brand.IsActive = false;
            brand.UpdatedDate = DateTime.Now;

            _unitOfWork.Brands.Update(brand);

            await _unitOfWork.CompleteAsync();

            return Ok("Brand Deleted Successfully");
        }
    }
}
