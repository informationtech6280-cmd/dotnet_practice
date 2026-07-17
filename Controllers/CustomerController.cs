using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using practice_webAPI.DTOs.Brand;
using practice_webAPI.DTOs.Customer;
using practice_webAPI.Interface;
using practice_webAPI.Modals;

namespace practice_webAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CustomerController(
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var custm = await _unitOfWork.Customers.GetAllAsync();

            var result = _mapper.Map<List<CustomerDto>>(custm);

            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var custm = await _unitOfWork.Customers.GetByIdAsync(id);

            if (custm == null)
                return NotFound();

            var result = _mapper.Map<CustomerDto>(custm);

            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateCustomerDto dto)
        {
            var custm = _mapper.Map<Customer>(dto);

            custm.IsActive = true;
            custm.CreatedDate = DateTime.UtcNow;

            await _unitOfWork.Customers.AddAsync(custm);

            await _unitOfWork.CompleteAsync();

            return Ok("Customer Created Successfully");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateCustomerDto dto)
        {
            var custm = await _unitOfWork.Customers.GetByIdAsync(id);

            if (custm == null)
                return NotFound();

            _mapper.Map(dto, custm);

            custm.UpdatedDate = DateTime.Now;

            _unitOfWork.Customers.Update(custm);

            await _unitOfWork.CompleteAsync();

            return Ok("Customer Updated Successfully");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var custm = await _unitOfWork.Customers.GetByIdAsync(id);

            if (custm == null)
                return NotFound();

            custm.IsActive = false;
            custm.UpdatedDate = DateTime.Now;

            _unitOfWork.Customers.Update(custm);

            await _unitOfWork.CompleteAsync();

            return Ok("Customer Deleted Successfully");
        }
    }
}
