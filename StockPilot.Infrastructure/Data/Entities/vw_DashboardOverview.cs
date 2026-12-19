using System;
using System.Collections.Generic;

namespace StockPilot.Infrastructure.Data.Entities;

public partial class vw_DashboardOverview
{
    public long? TotalInventoryItems { get; set; }

    public int? AvailableItems { get; set; }

    public int? ReservedItems { get; set; }

    public int? ItemsUnderRepair { get; set; }

    public int? ReadyForSaleItems { get; set; }

    public int? ItemsOlderThan90Days { get; set; }

    public int? ItemsOlderThan180Days { get; set; }

    public int? ItemsWithPendingCost { get; set; }

    public decimal? KnownAcquisitionCost { get; set; }

    public int? TotalPostedSales { get; set; }

    public long? TotalItemsSold { get; set; }

    public decimal? AllTimeSalesBeforeTax { get; set; }

    public decimal? AllTimeSalesTax { get; set; }

    public decimal? AllTimeSalesIncludingTax { get; set; }

    public decimal? AverageSellingPrice { get; set; }

    public decimal? CurrentYearSalesBeforeTax { get; set; }

    public int? CurrentYearItemsSold { get; set; }

    public decimal? AllTimeNetRefunds { get; set; }

    public long? PostedExpenseCount { get; set; }

    public decimal? AllTimeExpenses { get; set; }

    public decimal? AllTimeExpenseTax { get; set; }

    public decimal? CurrentYearExpenses { get; set; }

    public decimal? NetPaymentsMade { get; set; }

    public decimal? OutstandingExpenseBalance { get; set; }

    public long? TotalRepairs { get; set; }

    public int? ActiveRepairs { get; set; }

    public int? CompletedRepairs { get; set; }

    public int? UnrepairableRepairs { get; set; }

    public decimal? TotalLabourHours { get; set; }

    public decimal? TotalPartsCost { get; set; }

    public decimal? TotalExternalRepairExpenses { get; set; }

    public decimal? TotalKnownRepairCosts { get; set; }

    public long? TotalSupplierCredits { get; set; }

    public int? OutstandingCreditCount { get; set; }

    public decimal? AvailableSupplierCredit { get; set; }

    public long? OutstandingSupplierReturns { get; set; }

    public decimal? TotalExpectedSettlement { get; set; }

    public decimal? TotalActualSettlement { get; set; }

    public decimal? RemainingSupplierSettlement { get; set; }
}
