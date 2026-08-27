using Inventory.DataAccess.Repository.IRepository;
using Inventory.Models.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Controllers.Api
{
    /// <summary>
    /// REST API endpoints for managing lab supplies (inventory items).
    /// Base route: /api/labsupplies
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class LabSuppliesApiController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public LabSuppliesApiController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/labsupplies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LabSupply>>> GetAll()
        {
            var supplies = await _unitOfWork.LabSupply.GetAllAsync(includeProperties: "Supplier");
            return Ok(supplies);
        }

        // GET: api/labsupplies/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<LabSupply>> GetById(int id)
        {
            var supply = await _unitOfWork.LabSupply.GetAsync(s => s.SupplyID == id, includeProperties: "Supplier");
            if (supply == null)
            {
                return NotFound(new { message = $"Lab supply with ID {id} was not found." });
            }
            return Ok(supply);
        }

        // GET: api/labsupplies/reorder-needed
        [HttpGet("reorder-needed")]
        public async Task<ActionResult<IEnumerable<LabSupply>>> GetNeedingReorder()
        {
            var supplies = await _unitOfWork.LabSupply.GetAllAsync(includeProperties: "Supplier");
            var needingReorder = supplies.Where(s => s.NeedsReorder);
            return Ok(needingReorder);
        }

        // POST: api/labsupplies
        [HttpPost]
        public async Task<ActionResult<LabSupply>> Create([FromBody] LabSupply labSupply)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var supplierExists = await _unitOfWork.Supplier.GetAsync(s => s.SupplierID == labSupply.SupplierID);
            if (supplierExists == null)
            {
                return BadRequest(new { message = $"Supplier with ID {labSupply.SupplierID} does not exist." });
            }

            await _unitOfWork.LabSupply.AddAsync(labSupply);
            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(GetById), new { id = labSupply.SupplyID }, labSupply);
        }

        // PUT: api/labsupplies/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] LabSupply labSupply)
        {
            if (id != labSupply.SupplyID)
            {
                return BadRequest(new { message = "ID in URL does not match ID in request body." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _unitOfWork.LabSupply.GetAsync(s => s.SupplyID == id, tracked: false);
            if (existing == null)
            {
                return NotFound(new { message = $"Lab supply with ID {id} was not found." });
            }

            _unitOfWork.LabSupply.Update(labSupply);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        // DELETE: api/labsupplies/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var supply = await _unitOfWork.LabSupply.GetAsync(s => s.SupplyID == id);
            if (supply == null)
            {
                return NotFound(new { message = $"Lab supply with ID {id} was not found." });
            }

            _unitOfWork.LabSupply.Remove(supply);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}
