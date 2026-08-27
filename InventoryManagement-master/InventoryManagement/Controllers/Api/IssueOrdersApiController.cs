using Inventory.DataAccess.Repository.IRepository;
using Inventory.Models.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Controllers.Api
{
    /// <summary>
    /// REST API endpoints for issuing/dispatching lab supplies out of inventory.
    /// Base route: /api/issueorders
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class IssueOrdersApiController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public IssueOrdersApiController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/issueorders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<IssueOrder>>> GetAll()
        {
            var orders = await _unitOfWork.IssueOrder.GetAllAsync(includeProperties: "LabSupply");
            return Ok(orders);
        }

        // GET: api/issueorders/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<IssueOrder>> GetById(int id)
        {
            var order = await _unitOfWork.IssueOrder.GetAsync(i => i.IssueOrderID == id, includeProperties: "LabSupply");
            if (order == null)
            {
                return NotFound(new { message = $"Issue order with ID {id} was not found." });
            }
            return Ok(order);
        }

        // POST: api/issueorders
        // Checks current stock, auto-caps QuantityIssued to what's available, and deducts it.
        [HttpPost]
        public async Task<ActionResult<IssueOrder>> Create([FromBody] IssueOrder issueOrder)
        {
            ModelState.Remove(nameof(IssueOrder.QuantityIssued));

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var supply = await _unitOfWork.LabSupply.GetAsync(s => s.SupplyID == issueOrder.SupplyID);
            if (supply == null)
            {
                return BadRequest(new { message = $"Lab supply with ID {issueOrder.SupplyID} does not exist." });
            }

            int available = supply.QuantityOnHand;
            int quantityToIssue = Math.Min(issueOrder.QuantityRequested, available);

            issueOrder.QuantityIssued = quantityToIssue;
            issueOrder.IssueDate = DateTime.Now;
            supply.QuantityOnHand -= quantityToIssue;

            _unitOfWork.LabSupply.Update(supply);
            await _unitOfWork.IssueOrder.AddAsync(issueOrder);
            await _unitOfWork.SaveAsync();

            string? warning = null;
            if (quantityToIssue == 0)
            {
                warning = $"'{supply.SupplyName}' is out of stock. No items were issued.";
            }
            else if (issueOrder.WasCapped)
            {
                warning = $"Only {quantityToIssue} of the requested {issueOrder.QuantityRequested} units were available. Stock is now depleted.";
            }
            else if (supply.QuantityOnHand <= supply.ReorderPoint)
            {
                warning = $"Stock is now low: {supply.QuantityOnHand} remaining (reorder point: {supply.ReorderPoint}).";
            }

            return CreatedAtAction(nameof(GetById), new { id = issueOrder.IssueOrderID }, new
            {
                issueOrder,
                remainingStock = supply.QuantityOnHand,
                warning
            });
        }
    }
}
