using Inventory.DataAccess.Repository.IRepository;
using Inventory.Models.Models;
using Inventory.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventoryManagement.Areas.Admin.Controllers
{
    /// <summary>
    /// Controller for issuing/dispatching lab supplies out of inventory.
    /// Creating an issue order immediately reduces stock on hand, auto-capping
    /// the quantity to whatever is actually available.
    /// </summary>
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin_Manager_Employee)]
    public class IssueOrdersController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<IssueOrdersController> _logger;

        public IssueOrdersController(IUnitOfWork unitOfWork, ILogger<IssueOrdersController> logger)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Displays the list of all issue orders (most recent first).
        /// </summary>
        public async Task<IActionResult> Index()
        {
            try
            {
                var issueOrders = await _unitOfWork.IssueOrder.GetAllAsync(includeProperties: "LabSupply");
                var ordered = issueOrders.OrderByDescending(i => i.IssueDate).ToList();
                return View(ordered);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving issue orders");
                TempData["error"] = "An error occurred while loading issue orders.";
                return View(new List<IssueOrder>());
            }
        }

        /// <summary>
        /// Displays the form for creating a new issue order.
        /// </summary>
        public async Task<IActionResult> Create()
        {
            try
            {
                var labSupplies = await _unitOfWork.LabSupply.GetAllAsync();
                ViewData["SupplyID"] = new SelectList(labSupplies, "SupplyID", "SupplyName");
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading issue order create form");
                TempData["error"] = "An error occurred while loading the form.";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Handles the form submission for creating a new issue order.
        /// Checks current stock, auto-caps the quantity issued to what's available,
        /// deducts it from QuantityOnHand, and surfaces a low-stock / out-of-stock
        /// warning via TempData for the Index view to display as a popup.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IssueOrder issueOrder)
        {
            // QuantityIssued is calculated server-side, not bound from the form
            ModelState.Remove(nameof(IssueOrder.QuantityIssued));

            if (!ModelState.IsValid)
            {
                var labSupplies = await _unitOfWork.LabSupply.GetAllAsync();
                ViewData["SupplyID"] = new SelectList(labSupplies, "SupplyID", "SupplyName", issueOrder.SupplyID);
                return View(issueOrder);
            }

            try
            {
                var supply = await _unitOfWork.LabSupply.GetAsync(s => s.SupplyID == issueOrder.SupplyID);

                if (supply == null)
                {
                    TempData["error"] = "Selected supply was not found.";
                    var labSupplies = await _unitOfWork.LabSupply.GetAllAsync();
                    ViewData["SupplyID"] = new SelectList(labSupplies, "SupplyID", "SupplyName", issueOrder.SupplyID);
                    return View(issueOrder);
                }

                // Auto-cap the issued quantity to whatever is actually available
                int available = supply.QuantityOnHand;
                int quantityToIssue = Math.Min(issueOrder.QuantityRequested, available);

                issueOrder.QuantityIssued = quantityToIssue;
                issueOrder.IssueDate = DateTime.Now;

                supply.QuantityOnHand -= quantityToIssue;

                _unitOfWork.LabSupply.Update(supply);
                await _unitOfWork.IssueOrder.AddAsync(issueOrder);
                await _unitOfWork.SaveAsync();

                _logger.LogInformation(
                    "Issued {QuantityIssued} of SupplyID {SupplyID} (requested {QuantityRequested}). Remaining stock: {Remaining}",
                    quantityToIssue, issueOrder.SupplyID, issueOrder.QuantityRequested, supply.QuantityOnHand);

                // Build the popup/status message shown on the Index page after redirect
                if (quantityToIssue == 0)
                {
                    TempData["issueWarning"] = $"'{supply.SupplyName}' is OUT OF STOCK. No items could be issued.";
                }
                else if (issueOrder.WasCapped)
                {
                    TempData["issueWarning"] =
                        $"Only {quantityToIssue} of the requested {issueOrder.QuantityRequested} units of '{supply.SupplyName}' were available and have been issued. Stock is now depleted (0 remaining).";
                }
                else if (supply.QuantityOnHand <= supply.ReorderPoint)
                {
                    TempData["issueWarning"] =
                        $"Issued {quantityToIssue} units of '{supply.SupplyName}'. Stock is now LOW: {supply.QuantityOnHand} remaining (reorder point: {supply.ReorderPoint}).";
                }
                else
                {
                    TempData["success"] = $"Successfully issued {quantityToIssue} units of '{supply.SupplyName}'. {supply.QuantityOnHand} remaining in stock.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating issue order");
                TempData["error"] = "An error occurred while processing the issue order.";

                var labSupplies = await _unitOfWork.LabSupply.GetAllAsync();
                ViewData["SupplyID"] = new SelectList(labSupplies, "SupplyID", "SupplyName", issueOrder.SupplyID);
                return View(issueOrder);
            }
        }

        /// <summary>
        /// Displays the details of a specific issue order.
        /// </summary>
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                TempData["error"] = "Invalid issue order ID.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var issueOrder = await _unitOfWork.IssueOrder.GetAsync(
                    i => i.IssueOrderID == id,
                    includeProperties: "LabSupply");

                if (issueOrder == null)
                {
                    TempData["error"] = "Issue order not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(issueOrder);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading issue order details, ID: {Id}", id);
                TempData["error"] = "An error occurred while loading the issue order.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
