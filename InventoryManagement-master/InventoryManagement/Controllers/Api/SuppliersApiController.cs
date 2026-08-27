using Inventory.DataAccess.Repository.IRepository;
using Inventory.Models.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Controllers.Api
{
    /// <summary>
    /// REST API endpoints for managing suppliers.
    /// Base route: /api/suppliers
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class SuppliersApiController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public SuppliersApiController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/suppliers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Supplier>>> GetAll()
        {
            var suppliers = await _unitOfWork.Supplier.GetAllAsync();
            return Ok(suppliers);
        }

        // GET: api/suppliers/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Supplier>> GetById(int id)
        {
            var supplier = await _unitOfWork.Supplier.GetAsync(s => s.SupplierID == id);
            if (supplier == null)
            {
                return NotFound(new { message = $"Supplier with ID {id} was not found." });
            }
            return Ok(supplier);
        }

        // POST: api/suppliers
        [HttpPost]
        public async Task<ActionResult<Supplier>> Create([FromBody] Supplier supplier)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _unitOfWork.Supplier.AddAsync(supplier);
            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(GetById), new { id = supplier.SupplierID }, supplier);
        }

        // PUT: api/suppliers/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Supplier supplier)
        {
            if (id != supplier.SupplierID)
            {
                return BadRequest(new { message = "ID in URL does not match ID in request body." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _unitOfWork.Supplier.GetAsync(s => s.SupplierID == id, tracked: false);
            if (existing == null)
            {
                return NotFound(new { message = $"Supplier with ID {id} was not found." });
            }

            _unitOfWork.Supplier.Update(supplier);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        // DELETE: api/suppliers/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var supplier = await _unitOfWork.Supplier.GetAsync(s => s.SupplierID == id);
            if (supplier == null)
            {
                return NotFound(new { message = $"Supplier with ID {id} was not found." });
            }

            _unitOfWork.Supplier.Remove(supplier);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}
