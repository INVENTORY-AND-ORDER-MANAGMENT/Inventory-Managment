using Inventory.DataAccess.Repository.IRepository;
using Inventory.Models.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Controllers.Api
{
    /// <summary>
    /// REST API endpoints for managing purchase orders.
    /// Base route: /api/purchaseorders
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class PurchaseOrdersApiController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public PurchaseOrdersApiController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/purchaseorders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PurchaseOrder>>> GetAll()
        {
            var orders = await _unitOfWork.PurchaseOrder.GetAllAsync(includeProperties: "LabSupply");
            return Ok(orders);
        }

        // GET: api/purchaseorders/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<PurchaseOrder>> GetById(int id)
        {
            var order = await _unitOfWork.PurchaseOrder.GetAsync(o => o.OrderID == id, includeProperties: "LabSupply");
            if (order == null)
            {
                return NotFound(new { message = $"Purchase order with ID {id} was not found." });
            }
            return Ok(order);
        }

        // POST: api/purchaseorders
        [HttpPost]
        public async Task<ActionResult<PurchaseOrder>> Create([FromBody] PurchaseOrder purchaseOrder)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var supplyExists = await _unitOfWork.LabSupply.GetAsync(s => s.SupplyID == purchaseOrder.SupplyID);
            if (supplyExists == null)
            {
                return BadRequest(new { message = $"Lab supply with ID {purchaseOrder.SupplyID} does not exist." });
            }

            await _unitOfWork.PurchaseOrder.AddAsync(purchaseOrder);
            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(GetById), new { id = purchaseOrder.OrderID }, purchaseOrder);
        }

        // PUT: api/purchaseorders/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] PurchaseOrder purchaseOrder)
        {
            if (id != purchaseOrder.OrderID)
            {
                return BadRequest(new { message = "ID in URL does not match ID in request body." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _unitOfWork.PurchaseOrder.GetAsync(o => o.OrderID == id, tracked: false);
            if (existing == null)
            {
                return NotFound(new { message = $"Purchase order with ID {id} was not found." });
            }

            _unitOfWork.PurchaseOrder.Update(purchaseOrder);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        // DELETE: api/purchaseorders/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _unitOfWork.PurchaseOrder.GetAsync(o => o.OrderID == id);
            if (order == null)
            {
                return NotFound(new { message = $"Purchase order with ID {id} was not found." });
            }

            _unitOfWork.PurchaseOrder.Remove(order);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}
