using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Models.Models
{
    /// <summary>
    /// Represents an issue/dispatch of lab supplies out of inventory.
    /// Unlike a PurchaseOrder (which restocks supply from a vendor), creating an
    /// IssueOrder immediately reduces QuantityOnHand for the linked LabSupply.
    /// </summary>
    public class IssueOrder
    {
        /// <summary>
        /// Gets or sets the unique identifier for the issue order.
        /// </summary>
        [Key]
        public int IssueOrderID { get; set; }

        /// <summary>
        /// Gets or sets the date the items were issued.
        /// </summary>
        [Required(ErrorMessage = "Issue date is required")]
        [Display(Name = "Issue Date")]
        [DataType(DataType.Date)]
        public DateTime IssueDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Gets or sets the quantity that was originally requested by the admin.
        /// </summary>
        [Required(ErrorMessage = "Quantity requested is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity requested must be at least 1")]
        [Display(Name = "Quantity Requested")]
        public int QuantityRequested { get; set; }

        /// <summary>
        /// Gets or sets the quantity that was actually issued (may be less than requested
        /// if there was not enough stock on hand - the system auto-caps to available stock).
        /// </summary>
        [Display(Name = "Quantity Issued")]
        public int QuantityIssued { get; set; }

        /// <summary>
        /// Gets or sets an optional note (e.g. reason for issuing, department, recipient).
        /// </summary>
        [StringLength(250, ErrorMessage = "Notes cannot exceed 250 characters")]
        public string? Notes { get; set; }

        /// <summary>
        /// Gets or sets the foreign key to the associated lab supply.
        /// </summary>
        [Required(ErrorMessage = "Supply selection is required")]
        [Display(Name = "Supply")]
        public int SupplyID { get; set; }

        /// <summary>
        /// Gets or sets the navigation property to the associated lab supply.
        /// </summary>
        [ForeignKey("SupplyID")]
        public LabSupply? LabSupply { get; set; }

        /// <summary>
        /// Gets whether the requested quantity had to be capped due to insufficient stock.
        /// </summary>
        [NotMapped]
        public bool WasCapped => QuantityIssued < QuantityRequested;
    }
}
