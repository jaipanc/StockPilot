using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using StockPilot.Infrastructure.Data.Entities;

namespace StockPilot.Infrastructure.Data;

public partial class StockPilotDbContext : DbContext
{
    public StockPilotDbContext(DbContextOptions<StockPilotDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Brand> Brands { get; set; }

    public virtual DbSet<BusinessExpense> BusinessExpenses { get; set; }

    public virtual DbSet<BusinessExpenseLine> BusinessExpenseLines { get; set; }

    public virtual DbSet<BusinessExpensePayment> BusinessExpensePayments { get; set; }

    public virtual DbSet<CustomerRefund> CustomerRefunds { get; set; }

    public virtual DbSet<CustomerReturn> CustomerReturns { get; set; }

    public virtual DbSet<CustomerReturnLine> CustomerReturnLines { get; set; }

    public virtual DbSet<CustomerReturnStatusHistory> CustomerReturnStatusHistories { get; set; }

    public virtual DbSet<DismantledComponent> DismantledComponents { get; set; }

    public virtual DbSet<ExpenseCategory> ExpenseCategories { get; set; }

    public virtual DbSet<InspectionChecklistResult> InspectionChecklistResults { get; set; }

    public virtual DbSet<InventoryCostAllocation> InventoryCostAllocations { get; set; }

    public virtual DbSet<InventoryCostAllocationLine> InventoryCostAllocationLines { get; set; }

    public virtual DbSet<InventoryInspection> InventoryInspections { get; set; }

    public virtual DbSet<InventoryItem> InventoryItems { get; set; }

    public virtual DbSet<InventoryItemAttachment> InventoryItemAttachments { get; set; }

    public virtual DbSet<InventoryRepair> InventoryRepairs { get; set; }

    public virtual DbSet<InventoryRepairPart> InventoryRepairParts { get; set; }

    public virtual DbSet<InventoryRepairWorkLog> InventoryRepairWorkLogs { get; set; }

    public virtual DbSet<InventoryStatusHistory> InventoryStatusHistories { get; set; }

    public virtual DbSet<InventoryWorkflowHistory> InventoryWorkflowHistories { get; set; }

    public virtual DbSet<ItemDismantling> ItemDismantlings { get; set; }

    public virtual DbSet<ItemIdentifier> ItemIdentifiers { get; set; }

    public virtual DbSet<Party> Parties { get; set; }

    public virtual DbSet<PartyRole> PartyRoles { get; set; }

    public virtual DbSet<PaymentAccount> PaymentAccounts { get; set; }

    public virtual DbSet<PaymentMethod> PaymentMethods { get; set; }

    public virtual DbSet<ProductCategory> ProductCategories { get; set; }

    public virtual DbSet<ProductModel> ProductModels { get; set; }

    public virtual DbSet<PurchaseBatch> PurchaseBatches { get; set; }

    public virtual DbSet<PurchaseLine> PurchaseLines { get; set; }

    public virtual DbSet<PurchaseReceipt> PurchaseReceipts { get; set; }

    public virtual DbSet<PurchaseReceiptLine> PurchaseReceiptLines { get; set; }

    public virtual DbSet<Sale> Sales { get; set; }

    public virtual DbSet<SaleLine> SaleLines { get; set; }

    public virtual DbSet<SalePayment> SalePayments { get; set; }

    public virtual DbSet<SaleStatusHistory> SaleStatusHistories { get; set; }

    public virtual DbSet<SupplierCredit> SupplierCredits { get; set; }

    public virtual DbSet<SupplierCreditApplication> SupplierCreditApplications { get; set; }

    public virtual DbSet<SupplierRefund> SupplierRefunds { get; set; }

    public virtual DbSet<SupplierReturn> SupplierReturns { get; set; }

    public virtual DbSet<SupplierReturnLine> SupplierReturnLines { get; set; }

    public virtual DbSet<SupplierReturnSettlementAllocation> SupplierReturnSettlementAllocations { get; set; }

    public virtual DbSet<TaxCode> TaxCodes { get; set; }

    public virtual DbSet<VwCustomerOutstandingBalance> VwCustomerOutstandingBalances { get; set; }

    public virtual DbSet<VwCustomerRefundsMonthly> VwCustomerRefundsMonthlies { get; set; }

    public virtual DbSet<VwDashboardExpenseKpi> VwDashboardExpenseKpis { get; set; }

    public virtual DbSet<VwDashboardInventoryKpi> VwDashboardInventoryKpis { get; set; }

    public virtual DbSet<VwDashboardOverview> VwDashboardOverviews { get; set; }

    public virtual DbSet<VwDashboardRepairKpi> VwDashboardRepairKpis { get; set; }

    public virtual DbSet<VwDashboardSalesKpi> VwDashboardSalesKpis { get; set; }

    public virtual DbSet<VwDashboardSupplierKpi> VwDashboardSupplierKpis { get; set; }

    public virtual DbSet<VwExpensesByCategory> VwExpensesByCategories { get; set; }

    public virtual DbSet<VwExpensesSummaryMonthly> VwExpensesSummaryMonthlies { get; set; }

    public virtual DbSet<VwGrossProfitMonthly> VwGrossProfitMonthlies { get; set; }

    public virtual DbSet<VwInventoryAgeing> VwInventoryAgeings { get; set; }

    public virtual DbSet<VwInventoryOverview> VwInventoryOverviews { get; set; }

    public virtual DbSet<VwInventoryRepairSummary> VwInventoryRepairSummaries { get; set; }

    public virtual DbSet<VwInventorySummary> VwInventorySummaries { get; set; }

    public virtual DbSet<VwModelInventoryPerformance> VwModelInventoryPerformances { get; set; }

    public virtual DbSet<VwPopularModel> VwPopularModels { get; set; }

    public virtual DbSet<VwSalesSummaryMonthly> VwSalesSummaryMonthlies { get; set; }

    public virtual DbSet<VwSupplierCreditBalance> VwSupplierCreditBalances { get; set; }

    public virtual DbSet<VwSupplierReturnSummary> VwSupplierReturnSummaries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Brand>(entity =>
        {
            entity.ToTable("Brand");

            entity.HasIndex(e => e.BrandName, "UQ_Brand_BrandName").IsUnique();

            entity.Property(e => e.BrandName).HasMaxLength(100);
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Brand_CreatedAtUtc");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Brand_IsActive");
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.Website).HasMaxLength(500);
        });

        modelBuilder.Entity<BusinessExpense>(entity =>
        {
            entity.ToTable("BusinessExpense");

            entity.HasIndex(e => new { e.ExpenseDate, e.ExpenseStatus }, "IX_BusinessExpense_Date");

            entity.HasIndex(e => e.VendorPartyId, "IX_BusinessExpense_Vendor");

            entity.HasIndex(e => e.ExpenseNumber, "UX_BusinessExpense_Number")
                .IsUnique()
                .HasFilter("([ExpenseNumber] IS NOT NULL)");

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_BusinessExpense_CreatedAtUtc");
            entity.Property(e => e.DeletedAtUtc).HasPrecision(0);
            entity.Property(e => e.DeletedReason).HasMaxLength(500);
            entity.Property(e => e.ExpenseNumber).HasMaxLength(50);
            entity.Property(e => e.ExpenseStatus)
                .HasMaxLength(30)
                .HasDefaultValue("Draft", "DF_BusinessExpense_Status");
            entity.Property(e => e.ReferenceNumber).HasMaxLength(100);
            entity.Property(e => e.Remarks).HasMaxLength(2000);

            entity.HasOne(d => d.VendorParty).WithMany(p => p.BusinessExpenses)
                .HasForeignKey(d => d.VendorPartyId)
                .HasConstraintName("FK_BusinessExpense_Vendor");
        });

        modelBuilder.Entity<BusinessExpenseLine>(entity =>
        {
            entity.ToTable("BusinessExpenseLine");

            entity.HasIndex(e => e.ExpenseCategoryId, "IX_BusinessExpenseLine_Category");

            entity.HasIndex(e => e.BusinessExpenseId, "IX_BusinessExpenseLine_Expense");

            entity.HasIndex(e => e.InventoryRepairId, "IX_BusinessExpenseLine_Repair").HasFilter("([InventoryRepairId] IS NOT NULL)");

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_BusinessExpenseLine_CreatedAtUtc");
            entity.Property(e => e.DeletedAtUtc).HasPrecision(0);
            entity.Property(e => e.DeletedReason).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.LineTotal)
                .HasComputedColumnSql("(([Quantity]*[UnitCost]-[DiscountAmount])+[TaxAmount])", true)
                .HasColumnType("decimal(38, 7)");
            entity.Property(e => e.Quantity)
                .HasDefaultValue(1m, "DF_BusinessExpenseLine_Quantity")
                .HasColumnType("decimal(19, 4)");
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.UnitCost).HasColumnType("decimal(19, 4)");

            entity.HasOne(d => d.BusinessExpense).WithMany(p => p.BusinessExpenseLines)
                .HasForeignKey(d => d.BusinessExpenseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BusinessExpenseLine_Expense");

            entity.HasOne(d => d.ExpenseCategory).WithMany(p => p.BusinessExpenseLines)
                .HasForeignKey(d => d.ExpenseCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BusinessExpenseLine_Category");

            entity.HasOne(d => d.InventoryRepair).WithMany(p => p.BusinessExpenseLines)
                .HasForeignKey(d => d.InventoryRepairId)
                .HasConstraintName("FK_BusinessExpenseLine_Repair");

            entity.HasOne(d => d.TaxCode).WithMany(p => p.BusinessExpenseLines)
                .HasForeignKey(d => d.TaxCodeId)
                .HasConstraintName("FK_BusinessExpenseLine_TaxCode");
        });

        modelBuilder.Entity<BusinessExpensePayment>(entity =>
        {
            entity.ToTable("BusinessExpensePayment");

            entity.HasIndex(e => e.PaymentAccountId, "IX_BusinessExpensePayment_Account");

            entity.HasIndex(e => new { e.BusinessExpenseId, e.PaymentDate }, "IX_BusinessExpensePayment_Expense_Date");

            entity.HasIndex(e => e.ReversesExpensePaymentId, "UX_BusinessExpensePayment_Reversal")
                .IsUnique()
                .HasFilter("([ReversesExpensePaymentId] IS NOT NULL)");

            entity.Property(e => e.Amount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_BusinessExpensePayment_CreatedAtUtc");
            entity.Property(e => e.ReferenceNumber).HasMaxLength(100);
            entity.Property(e => e.Remarks).HasMaxLength(1000);

            entity.HasOne(d => d.BusinessExpense).WithMany(p => p.BusinessExpensePayments)
                .HasForeignKey(d => d.BusinessExpenseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BusinessExpensePayment_Expense");

            entity.HasOne(d => d.PaymentAccount).WithMany(p => p.BusinessExpensePayments)
                .HasForeignKey(d => d.PaymentAccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BusinessExpensePayment_Account");

            entity.HasOne(d => d.PaymentMethod).WithMany(p => p.BusinessExpensePayments)
                .HasForeignKey(d => d.PaymentMethodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BusinessExpensePayment_Method");

            entity.HasOne(d => d.ReversesExpensePayment).WithOne(p => p.InverseReversesExpensePayment)
                .HasForeignKey<BusinessExpensePayment>(d => d.ReversesExpensePaymentId)
                .HasConstraintName("FK_BusinessExpensePayment_Reverses");
        });

        modelBuilder.Entity<CustomerRefund>(entity =>
        {
            entity.ToTable("CustomerRefund");

            entity.HasIndex(e => e.PaymentAccountId, "IX_CustomerRefund_Account");

            entity.HasIndex(e => new { e.CustomerReturnId, e.RefundDate }, "IX_CustomerRefund_Return_Date");

            entity.HasIndex(e => e.ReversesCustomerRefundId, "UX_CustomerRefund_Reversal")
                .IsUnique()
                .HasFilter("([ReversesCustomerRefundId] IS NOT NULL)");

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_CustomerRefund_CreatedAtUtc");
            entity.Property(e => e.ReferenceNumber).HasMaxLength(100);
            entity.Property(e => e.RefundAmount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.Remarks).HasMaxLength(1000);

            entity.HasOne(d => d.CustomerReturn).WithMany(p => p.CustomerRefunds)
                .HasForeignKey(d => d.CustomerReturnId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CustomerRefund_Return");

            entity.HasOne(d => d.PaymentAccount).WithMany(p => p.CustomerRefunds)
                .HasForeignKey(d => d.PaymentAccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CustomerRefund_Account");

            entity.HasOne(d => d.PaymentMethod).WithMany(p => p.CustomerRefunds)
                .HasForeignKey(d => d.PaymentMethodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CustomerRefund_Method");

            entity.HasOne(d => d.ReversesCustomerRefund).WithOne(p => p.InverseReversesCustomerRefund)
                .HasForeignKey<CustomerRefund>(d => d.ReversesCustomerRefundId)
                .HasConstraintName("FK_CustomerRefund_Reverses");
        });

        modelBuilder.Entity<CustomerReturn>(entity =>
        {
            entity.ToTable("CustomerReturn");

            entity.HasIndex(e => new { e.SaleId, e.ReturnDate }, "IX_CustomerReturn_Sale_Date");

            entity.HasIndex(e => e.ReturnNumber, "UX_CustomerReturn_Number")
                .IsUnique()
                .HasFilter("([ReturnNumber] IS NOT NULL)");

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_CustomerReturn_CreatedAtUtc");
            entity.Property(e => e.Remarks).HasMaxLength(2000);
            entity.Property(e => e.ReturnNumber).HasMaxLength(50);
            entity.Property(e => e.ReturnReason).HasMaxLength(1000);
            entity.Property(e => e.ReturnStatus)
                .HasMaxLength(30)
                .HasDefaultValue("Draft", "DF_CustomerReturn_Status");

            entity.HasOne(d => d.Sale).WithMany(p => p.CustomerReturns)
                .HasForeignKey(d => d.SaleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CustomerReturn_Sale");
        });

        modelBuilder.Entity<CustomerReturnLine>(entity =>
        {
            entity.ToTable("CustomerReturnLine");

            entity.HasIndex(e => e.SaleLineId, "IX_CustomerReturnLine_SaleLine");

            entity.HasIndex(e => new { e.CustomerReturnId, e.SaleLineId }, "UX_CustomerReturnLine_Return_SaleLine").IsUnique();

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_CustomerReturnLine_CreatedAtUtc");
            entity.Property(e => e.LineStatus)
                .HasMaxLength(30)
                .HasDefaultValue("Pending", "DF_CustomerReturnLine_Status");
            entity.Property(e => e.Reason).HasMaxLength(1000);
            entity.Property(e => e.Remarks).HasMaxLength(1000);
            entity.Property(e => e.ReturnDisposition)
                .HasMaxLength(30)
                .HasDefaultValue("PendingInspection", "DF_CustomerReturnLine_Disposition");
            entity.Property(e => e.ReturnedCondition).HasMaxLength(30);

            entity.HasOne(d => d.CustomerReturn).WithMany(p => p.CustomerReturnLines)
                .HasForeignKey(d => d.CustomerReturnId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CustomerReturnLine_Return");

            entity.HasOne(d => d.SaleLine).WithMany(p => p.CustomerReturnLines)
                .HasForeignKey(d => d.SaleLineId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CustomerReturnLine_SaleLine");
        });

        modelBuilder.Entity<CustomerReturnStatusHistory>(entity =>
        {
            entity.ToTable("CustomerReturnStatusHistory");

            entity.HasIndex(e => new { e.CustomerReturnId, e.ChangedAtUtc }, "IX_CustomerReturnStatusHistory_Return_Date");

            entity.Property(e => e.ChangedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_CustomerReturnStatusHistory_ChangedAtUtc");
            entity.Property(e => e.NewStatus).HasMaxLength(30);
            entity.Property(e => e.PreviousStatus).HasMaxLength(30);
            entity.Property(e => e.Reason).HasMaxLength(1000);

            entity.HasOne(d => d.CustomerReturn).WithMany(p => p.CustomerReturnStatusHistories)
                .HasForeignKey(d => d.CustomerReturnId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CustomerReturnStatusHistory_Return");
        });

        modelBuilder.Entity<DismantledComponent>(entity =>
        {
            entity.ToTable("DismantledComponent");

            entity.HasIndex(e => e.ItemDismantlingId, "IX_DismantledComponent_Dismantling");

            entity.HasIndex(e => e.RecoveredInventoryItemId, "UQ_DismantledComponent_RecoveredItem").IsUnique();

            entity.Property(e => e.ComponentCategory).HasMaxLength(100);
            entity.Property(e => e.ComponentCondition)
                .HasMaxLength(30)
                .HasDefaultValue("Used", "DF_DismantledComponent_Condition");
            entity.Property(e => e.ComponentName).HasMaxLength(200);
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_DismantledComponent_CreatedAtUtc");
            entity.Property(e => e.Remarks).HasMaxLength(1000);

            entity.HasOne(d => d.ItemDismantling).WithMany(p => p.DismantledComponents)
                .HasForeignKey(d => d.ItemDismantlingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DismantledComponent_Dismantling");

            entity.HasOne(d => d.RecoveredInventoryItem).WithOne(p => p.DismantledComponent)
                .HasForeignKey<DismantledComponent>(d => d.RecoveredInventoryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DismantledComponent_RecoveredItem");
        });

        modelBuilder.Entity<ExpenseCategory>(entity =>
        {
            entity.ToTable("ExpenseCategory");

            entity.HasIndex(e => new { e.ParentCategoryId, e.CategoryName }, "UQ_ExpenseCategory_NameParent").IsUnique();

            entity.Property(e => e.CategoryName).HasMaxLength(120);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_ExpenseCategory_IsActive");

            entity.HasOne(d => d.ParentCategory).WithMany(p => p.InverseParentCategory)
                .HasForeignKey(d => d.ParentCategoryId)
                .HasConstraintName("FK_ExpenseCategory_Parent");
        });

        modelBuilder.Entity<InspectionChecklistResult>(entity =>
        {
            entity.ToTable("InspectionChecklistResult");

            entity.HasIndex(e => e.CheckName, "IX_InspectionChecklistResult_CheckName");

            entity.HasIndex(e => e.InventoryInspectionId, "IX_InspectionChecklistResult_Inspection");

            entity.Property(e => e.CheckCategory).HasMaxLength(100);
            entity.Property(e => e.CheckName).HasMaxLength(150);
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_InspectionChecklistResult_CreatedAtUtc");
            entity.Property(e => e.Details).HasMaxLength(1000);
            entity.Property(e => e.Result).HasMaxLength(30);

            entity.HasOne(d => d.InventoryInspection).WithMany(p => p.InspectionChecklistResults)
                .HasForeignKey(d => d.InventoryInspectionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InspectionChecklistResult_Inspection");
        });

        modelBuilder.Entity<InventoryCostAllocation>(entity =>
        {
            entity.ToTable("InventoryCostAllocation");

            entity.HasIndex(e => e.AllocationDate, "IX_InventoryCostAllocation_Date");

            entity.HasIndex(e => e.SourceInventoryItemId, "IX_InventoryCostAllocation_SourceItem");

            entity.HasIndex(e => e.ReversesAllocationId, "UX_InventoryCostAllocation_Reverses")
                .IsUnique()
                .HasFilter("([ReversesAllocationId] IS NOT NULL)");

            entity.Property(e => e.AllocationStatus)
                .HasMaxLength(30)
                .HasDefaultValue("Draft", "DF_InventoryCostAllocation_Status");
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_InventoryCostAllocation_CreatedAtUtc");
            entity.Property(e => e.Remarks).HasMaxLength(2000);
            entity.Property(e => e.TotalAllocatedAmount).HasColumnType("decimal(19, 4)");

            entity.HasOne(d => d.ReversesAllocation).WithOne(p => p.InverseReversesAllocation)
                .HasForeignKey<InventoryCostAllocation>(d => d.ReversesAllocationId)
                .HasConstraintName("FK_InventoryCostAllocation_Reverses");

            entity.HasOne(d => d.SourceInventoryItem).WithMany(p => p.InventoryCostAllocations)
                .HasForeignKey(d => d.SourceInventoryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryCostAllocation_SourceItem");
        });

        modelBuilder.Entity<InventoryCostAllocationLine>(entity =>
        {
            entity.ToTable("InventoryCostAllocationLine");

            entity.HasIndex(e => e.RecoveredInventoryItemId, "IX_InventoryCostAllocationLine_RecoveredItem");

            entity.HasIndex(e => new { e.InventoryCostAllocationId, e.RecoveredInventoryItemId }, "UQ_InventoryCostAllocationLine_Item").IsUnique();

            entity.HasIndex(e => e.ReversesAllocationLineId, "UX_InventoryCostAllocationLine_Reverses")
                .IsUnique()
                .HasFilter("([ReversesAllocationLineId] IS NOT NULL)");

            entity.Property(e => e.AllocatedAmount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_InventoryCostAllocationLine_CreatedAtUtc");
            entity.Property(e => e.Remarks).HasMaxLength(1000);

            entity.HasOne(d => d.InventoryCostAllocation).WithMany(p => p.InventoryCostAllocationLines)
                .HasForeignKey(d => d.InventoryCostAllocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryCostAllocationLine_Allocation");

            entity.HasOne(d => d.RecoveredInventoryItem).WithMany(p => p.InventoryCostAllocationLines)
                .HasForeignKey(d => d.RecoveredInventoryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryCostAllocationLine_RecoveredItem");

            entity.HasOne(d => d.ReversesAllocationLine).WithOne(p => p.InverseReversesAllocationLine)
                .HasForeignKey<InventoryCostAllocationLine>(d => d.ReversesAllocationLineId)
                .HasConstraintName("FK_InventoryCostAllocationLine_Reverses");
        });

        modelBuilder.Entity<InventoryInspection>(entity =>
        {
            entity.ToTable("InventoryInspection");

            entity.HasIndex(e => new { e.InventoryItemId, e.InspectionDate }, "IX_InventoryInspection_Item_Date");

            entity.Property(e => e.BatteryHealthPercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_InventoryInspection_CreatedAtUtc");
            entity.Property(e => e.Defects).HasMaxLength(2000);
            entity.Property(e => e.FunctionalCondition).HasMaxLength(30);
            entity.Property(e => e.InspectionDate)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_InventoryInspection_Date");
            entity.Property(e => e.InspectionResult).HasMaxLength(30);
            entity.Property(e => e.InspectionType)
                .HasMaxLength(30)
                .HasDefaultValue("Initial", "DF_InventoryInspection_Type");
            entity.Property(e => e.Observations).HasMaxLength(2000);
            entity.Property(e => e.PhysicalCondition).HasMaxLength(30);
            entity.Property(e => e.RecommendedAction).HasMaxLength(500);
            entity.Property(e => e.Remarks).HasMaxLength(2000);

            entity.HasOne(d => d.InventoryItem).WithMany(p => p.InventoryInspections)
                .HasForeignKey(d => d.InventoryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryInspection_InventoryItem");
        });

        modelBuilder.Entity<InventoryItem>(entity =>
        {
            entity.ToTable("InventoryItem");

            entity.HasIndex(e => e.PurchaseLineId, "IX_InventoryItem_PurchaseLine");

            entity.HasIndex(e => e.PurchaseReceiptLineId, "IX_InventoryItem_PurchaseReceiptLine");

            entity.HasIndex(e => new { e.InventoryStatus, e.ItemCondition }, "IX_InventoryItem_Status");

            entity.HasIndex(e => e.InternalAssetTag, "UX_InventoryItem_AssetTag")
                .IsUnique()
                .HasFilter("([InternalAssetTag] IS NOT NULL)");

            entity.Property(e => e.AcquisitionCost).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.AcquisitionCostStatus)
                .HasMaxLength(30)
                .HasDefaultValue("Pending", "DF_InventoryItem_AcquisitionCostStatus");
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_InventoryItem_CreatedAtUtc");
            entity.Property(e => e.DeletedAtUtc).HasPrecision(0);
            entity.Property(e => e.DeletedReason).HasMaxLength(500);
            entity.Property(e => e.InternalAssetTag).HasMaxLength(100);
            entity.Property(e => e.InventoryStatus)
                .HasMaxLength(30)
                .HasDefaultValue("Available", "DF_InventoryItem_Status");
            entity.Property(e => e.ItemCondition).HasMaxLength(30);
            entity.Property(e => e.Notes).HasMaxLength(2000);
            entity.Property(e => e.WorkflowStage)
                .HasMaxLength(30)
                .HasDefaultValue("Received", "DF_InventoryItem_WorkflowStage");

            entity.HasOne(d => d.PurchaseLine).WithMany(p => p.InventoryItems)
                .HasForeignKey(d => d.PurchaseLineId)
                .HasConstraintName("FK_InventoryItem_PurchaseLine");

            entity.HasOne(d => d.PurchaseReceiptLine).WithMany(p => p.InventoryItems)
                .HasForeignKey(d => d.PurchaseReceiptLineId)
                .HasConstraintName("FK_InventoryItem_PurchaseReceiptLine");
        });

        modelBuilder.Entity<InventoryItemAttachment>(entity =>
        {
            entity.ToTable("InventoryItemAttachment");

            entity.HasIndex(e => e.InventoryInspectionId, "IX_InventoryItemAttachment_Inspection").HasFilter("([InventoryInspectionId] IS NOT NULL)");

            entity.HasIndex(e => new { e.InventoryItemId, e.IsDeleted }, "IX_InventoryItemAttachment_Item");

            entity.Property(e => e.AttachmentCategory)
                .HasMaxLength(30)
                .HasDefaultValue("General", "DF_InventoryItemAttachment_Category");
            entity.Property(e => e.Caption).HasMaxLength(500);
            entity.Property(e => e.ContentType).HasMaxLength(150);
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_InventoryItemAttachment_CreatedAtUtc");
            entity.Property(e => e.DeletedAtUtc).HasPrecision(0);
            entity.Property(e => e.DeletedReason).HasMaxLength(500);
            entity.Property(e => e.FileName).HasMaxLength(255);
            entity.Property(e => e.StorageKey).HasMaxLength(1000);
            entity.Property(e => e.StorageProvider)
                .HasMaxLength(30)
                .HasDefaultValue("AzureBlob", "DF_InventoryItemAttachment_Provider");

            entity.HasOne(d => d.InventoryInspection).WithMany(p => p.InventoryItemAttachments)
                .HasForeignKey(d => d.InventoryInspectionId)
                .HasConstraintName("FK_InventoryItemAttachment_Inspection");

            entity.HasOne(d => d.InventoryItem).WithMany(p => p.InventoryItemAttachments)
                .HasForeignKey(d => d.InventoryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryItemAttachment_InventoryItem");
        });

        modelBuilder.Entity<InventoryRepair>(entity =>
        {
            entity.ToTable("InventoryRepair");

            entity.HasIndex(e => new { e.InventoryItemId, e.RepairStatus }, "IX_InventoryRepair_Item");

            entity.HasIndex(e => e.ServiceProviderPartyId, "IX_InventoryRepair_ServiceProvider");

            entity.HasIndex(e => e.RepairNumber, "UX_InventoryRepair_RepairNumber")
                .IsUnique()
                .HasFilter("([RepairNumber] IS NOT NULL)");

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_InventoryRepair_CreatedAtUtc");
            entity.Property(e => e.DeletedAtUtc).HasPrecision(0);
            entity.Property(e => e.DeletedReason).HasMaxLength(500);
            entity.Property(e => e.Diagnosis).HasMaxLength(2000);
            entity.Property(e => e.ExternalReferenceNumber).HasMaxLength(100);
            entity.Property(e => e.Remarks).HasMaxLength(2000);
            entity.Property(e => e.RepairNumber).HasMaxLength(50);
            entity.Property(e => e.RepairStatus)
                .HasMaxLength(30)
                .HasDefaultValue("Draft", "DF_InventoryRepair_Status");
            entity.Property(e => e.RepairType)
                .HasMaxLength(30)
                .HasDefaultValue("Internal", "DF_InventoryRepair_Type");
            entity.Property(e => e.ReportedIssue).HasMaxLength(2000);
            entity.Property(e => e.Resolution).HasMaxLength(2000);

            entity.HasOne(d => d.InventoryItem).WithMany(p => p.InventoryRepairs)
                .HasForeignKey(d => d.InventoryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryRepair_InventoryItem");

            entity.HasOne(d => d.ServiceProviderParty).WithMany(p => p.InventoryRepairs)
                .HasForeignKey(d => d.ServiceProviderPartyId)
                .HasConstraintName("FK_InventoryRepair_ServiceProvider");
        });

        modelBuilder.Entity<InventoryRepairPart>(entity =>
        {
            entity.ToTable("InventoryRepairPart");

            entity.HasIndex(e => e.InventoryRepairId, "IX_InventoryRepairPart_Repair");

            entity.HasIndex(e => e.PartInventoryItemId, "UX_InventoryRepairPart_OriginalUsage")
                .IsUnique()
                .HasFilter("([ReversesRepairPartId] IS NULL)");

            entity.HasIndex(e => e.ReversesRepairPartId, "UX_InventoryRepairPart_Reversal")
                .IsUnique()
                .HasFilter("([ReversesRepairPartId] IS NOT NULL)");

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_InventoryRepairPart_CreatedAtUtc");
            entity.Property(e => e.PartCostAtUse).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.Remarks).HasMaxLength(1000);
            entity.Property(e => e.UsedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_InventoryRepairPart_UsedAtUtc");

            entity.HasOne(d => d.InventoryRepair).WithMany(p => p.InventoryRepairParts)
                .HasForeignKey(d => d.InventoryRepairId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryRepairPart_Repair");

            entity.HasOne(d => d.PartInventoryItem).WithOne(p => p.InventoryRepairPart)
                .HasForeignKey<InventoryRepairPart>(d => d.PartInventoryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryRepairPart_InventoryItem");

            entity.HasOne(d => d.ReversesRepairPart).WithOne(p => p.InverseReversesRepairPart)
                .HasForeignKey<InventoryRepairPart>(d => d.ReversesRepairPartId)
                .HasConstraintName("FK_InventoryRepairPart_Reverses");
        });

        modelBuilder.Entity<InventoryRepairWorkLog>(entity =>
        {
            entity.ToTable("InventoryRepairWorkLog");

            entity.HasIndex(e => new { e.InventoryRepairId, e.WorkDate }, "IX_InventoryRepairWorkLog_Repair_Date");

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_InventoryRepairWorkLog_CreatedAtUtc");
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.Remarks).HasMaxLength(1000);
            entity.Property(e => e.WorkDate)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_InventoryRepairWorkLog_WorkDate");
            entity.Property(e => e.WorkType).HasMaxLength(30);

            entity.HasOne(d => d.InventoryRepair).WithMany(p => p.InventoryRepairWorkLogs)
                .HasForeignKey(d => d.InventoryRepairId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryRepairWorkLog_Repair");

            entity.HasOne(d => d.PerformedByParty).WithMany(p => p.InventoryRepairWorkLogs)
                .HasForeignKey(d => d.PerformedByPartyId)
                .HasConstraintName("FK_InventoryRepairWorkLog_PerformedBy");
        });

        modelBuilder.Entity<InventoryStatusHistory>(entity =>
        {
            entity.ToTable("InventoryStatusHistory");

            entity.HasIndex(e => new { e.InventoryItemId, e.ChangedAtUtc }, "IX_InventoryStatusHistory_Item_Date").IsDescending(false, true);

            entity.Property(e => e.ChangedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_InventoryStatusHistory_ChangedAtUtc");
            entity.Property(e => e.NewStatus).HasMaxLength(30);
            entity.Property(e => e.PreviousStatus).HasMaxLength(30);
            entity.Property(e => e.Reason).HasMaxLength(500);

            entity.HasOne(d => d.InventoryItem).WithMany(p => p.InventoryStatusHistories)
                .HasForeignKey(d => d.InventoryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryStatusHistory_Item");
        });

        modelBuilder.Entity<InventoryWorkflowHistory>(entity =>
        {
            entity.ToTable("InventoryWorkflowHistory");

            entity.HasIndex(e => new { e.InventoryItemId, e.ChangedAtUtc }, "IX_InventoryWorkflowHistory_Item_Date");

            entity.Property(e => e.ChangedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_InventoryWorkflowHistory_ChangedAtUtc");
            entity.Property(e => e.NewStage).HasMaxLength(30);
            entity.Property(e => e.PreviousStage).HasMaxLength(30);
            entity.Property(e => e.Reason).HasMaxLength(1000);
            entity.Property(e => e.Remarks).HasMaxLength(2000);

            entity.HasOne(d => d.InventoryItem).WithMany(p => p.InventoryWorkflowHistories)
                .HasForeignKey(d => d.InventoryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryWorkflowHistory_InventoryItem");
        });

        modelBuilder.Entity<ItemDismantling>(entity =>
        {
            entity.ToTable("ItemDismantling");

            entity.HasIndex(e => e.SourceInventoryItemId, "IX_ItemDismantling_SourceItem");

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_ItemDismantling_CreatedAtUtc");
            entity.Property(e => e.DismantlingReason).HasMaxLength(1000);
            entity.Property(e => e.DismantlingStatus)
                .HasMaxLength(30)
                .HasDefaultValue("Completed", "DF_ItemDismantling_Status");
            entity.Property(e => e.LabourCost).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.Remarks).HasMaxLength(2000);

            entity.HasOne(d => d.SourceInventoryItem).WithMany(p => p.ItemDismantlings)
                .HasForeignKey(d => d.SourceInventoryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ItemDismantling_SourceInventoryItem");
        });

        modelBuilder.Entity<ItemIdentifier>(entity =>
        {
            entity.ToTable("ItemIdentifier");

            entity.HasIndex(e => e.InventoryItemId, "IX_ItemIdentifier_InventoryItem");

            entity.HasIndex(e => e.InventoryItemId, "UX_ItemIdentifier_OnePrimary")
                .IsUnique()
                .HasFilter("([IsPrimary]=(1))");

            entity.HasIndex(e => new { e.IdentifierType, e.IdentifierValue }, "UX_ItemIdentifier_Type_Value")
                .IsUnique();

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_ItemIdentifier_CreatedAtUtc");

            entity.Property(e => e.DeletedAtUtc).HasPrecision(0);
            entity.Property(e => e.DeletedReason).HasMaxLength(500);
            entity.Property(e => e.IdentifierType).HasMaxLength(40);
            entity.Property(e => e.IdentifierValue).HasMaxLength(150);
            entity.Property(e => e.Notes).HasMaxLength(500);

            entity.HasOne(d => d.InventoryItem)
                .WithMany(p => p.ItemIdentifiers)
                .HasForeignKey(d => d.InventoryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ItemIdentifier_InventoryItem");
        });

        modelBuilder.Entity<Party>(entity =>
        {
            entity.ToTable("Party");

            entity.HasIndex(e => e.DisplayName, "IX_Party_DisplayName");

            entity.Property(e => e.AddressLine1).HasMaxLength(200);
            entity.Property(e => e.AddressLine2).HasMaxLength(200);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.CompanyName).HasMaxLength(200);
            entity.Property(e => e.ContactName).HasMaxLength(200);
            entity.Property(e => e.CountryCode)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Party_CreatedAtUtc");
            entity.Property(e => e.DisplayName).HasMaxLength(200);
            entity.Property(e => e.Email).HasMaxLength(254);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Party_IsActive");
            entity.Property(e => e.Notes).HasMaxLength(2000);
            entity.Property(e => e.PartyType).HasMaxLength(20);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.PostalCode).HasMaxLength(20);
            entity.Property(e => e.Province).HasMaxLength(100);

            entity.HasMany(d => d.RoleCodes).WithMany(p => p.Parties)
                .UsingEntity<Dictionary<string, object>>(
                    "PartyPartyRole",
                    r => r.HasOne<PartyRole>().WithMany()
                        .HasForeignKey("RoleCode")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_PartyPartyRole_Role"),
                    l => l.HasOne<Party>().WithMany()
                        .HasForeignKey("PartyId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_PartyPartyRole_Party"),
                    j =>
                    {
                        j.HasKey("PartyId", "RoleCode");
                        j.ToTable("PartyPartyRole");
                        j.IndexerProperty<string>("RoleCode").HasMaxLength(30);
                    });
        });

        modelBuilder.Entity<PartyRole>(entity =>
        {
            entity.HasKey(e => e.RoleCode);

            entity.ToTable("PartyRole");

            entity.HasIndex(e => e.RoleName, "UQ_PartyRole_RoleName").IsUnique();

            entity.Property(e => e.RoleCode).HasMaxLength(30);
            entity.Property(e => e.RoleName).HasMaxLength(100);
        });

        modelBuilder.Entity<PaymentAccount>(entity =>
        {
            entity.ToTable("PaymentAccount");

            entity.Property(e => e.AccountName).HasMaxLength(150);
            entity.Property(e => e.AccountType).HasMaxLength(30);
            entity.Property(e => e.InstitutionName).HasMaxLength(150);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_PaymentAccount_IsActive");
            entity.Property(e => e.Notes).HasMaxLength(500);
        });

        modelBuilder.Entity<PaymentMethod>(entity =>
        {
            entity.ToTable("PaymentMethod");

            entity.HasIndex(e => e.MethodName, "UQ_PaymentMethod_MethodName").IsUnique();

            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_PaymentMethod_IsActive");
            entity.Property(e => e.MethodName).HasMaxLength(100);
        });

        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.ToTable("ProductCategory");

            entity.HasIndex(e => new { e.ParentCategoryId, e.CategoryName }, "UQ_ProductCategory_NameParent").IsUnique();

            entity.Property(e => e.CategoryName).HasMaxLength(100);
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_ProductCategory_CreatedAtUtc");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_ProductCategory_IsActive");

            entity.HasOne(d => d.ParentCategory).WithMany(p => p.InverseParentCategory)
                .HasForeignKey(d => d.ParentCategoryId)
                .HasConstraintName("FK_ProductCategory_Parent");
        });

        modelBuilder.Entity<ProductModel>(entity =>
        {
            entity.ToTable("ProductModel");

            entity.HasIndex(e => new { e.BrandId, e.ProductCategoryId }, "IX_ProductModel_Brand_Category");

            entity.HasIndex(e => e.ModelName, "IX_ProductModel_ModelName");

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_ProductModel_CreatedAtUtc");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_ProductModel_IsActive");
            entity.Property(e => e.ModelName).HasMaxLength(200);
            entity.Property(e => e.ModelNumber).HasMaxLength(150);
            entity.Property(e => e.Notes).HasMaxLength(2000);
            entity.Property(e => e.ProductWebsite).HasMaxLength(1000);

            entity.HasOne(d => d.Brand).WithMany(p => p.ProductModels)
                .HasForeignKey(d => d.BrandId)
                .HasConstraintName("FK_ProductModel_Brand");

            entity.HasOne(d => d.ProductCategory).WithMany(p => p.ProductModels)
                .HasForeignKey(d => d.ProductCategoryId)
                .HasConstraintName("FK_ProductModel_Category");
        });

        modelBuilder.Entity<PurchaseBatch>(entity =>
        {
            entity.ToTable("PurchaseBatch");

            entity.HasIndex(e => e.PurchaseDate, "IX_PurchaseBatch_PurchaseDate");

            entity.HasIndex(e => e.BatchNumber, "UX_PurchaseBatch_BatchNumber")
                .IsUnique()
                .HasFilter("([BatchNumber] IS NOT NULL)");

            entity.Property(e => e.BatchNumber).HasMaxLength(50);
            entity.Property(e => e.BatchStatus)
                .HasMaxLength(30)
                .HasDefaultValue("Draft", "DF_PurchaseBatch_Status");
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_PurchaseBatch_CreatedAtUtc");
            entity.Property(e => e.DeletedAtUtc).HasPrecision(0);
            entity.Property(e => e.DeletedReason).HasMaxLength(500);
            entity.Property(e => e.ReferenceNumber).HasMaxLength(100);
            entity.Property(e => e.Remarks).HasMaxLength(2000);
            entity.Property(e => e.Source).HasMaxLength(200);

            entity.HasOne(d => d.SupplierParty).WithMany(p => p.PurchaseBatches)
                .HasForeignKey(d => d.SupplierPartyId)
                .HasConstraintName("FK_PurchaseBatch_Supplier");
        });

        modelBuilder.Entity<PurchaseLine>(entity =>
        {
            entity.ToTable("PurchaseLine");

            entity.HasIndex(e => e.PurchaseBatchId, "IX_PurchaseLine_Batch");

            entity.HasIndex(e => new { e.PurchaseBatchId, e.LineNumber }, "UQ_PurchaseLine_Batch_Line").IsUnique();

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_PurchaseLine_CreatedAtUtc");
            entity.Property(e => e.DeletedAtUtc).HasPrecision(0);
            entity.Property(e => e.DeletedReason).HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.LineTotal)
                .HasComputedColumnSql("(CONVERT([decimal](19,4),([Quantity]*[UnitCost]-[DiscountAmount])+[TaxAmount]))", true)
                .HasColumnType("decimal(19, 4)");
            entity.Property(e => e.Remarks).HasMaxLength(1000);
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.UnitCost).HasColumnType("decimal(19, 4)");

            entity.HasOne(d => d.ProductModel).WithMany(p => p.PurchaseLines)
                .HasForeignKey(d => d.ProductModelId)
                .HasConstraintName("FK_PurchaseLine_ProductModel");

            entity.HasOne(d => d.PurchaseBatch).WithMany(p => p.PurchaseLines)
                .HasForeignKey(d => d.PurchaseBatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseLine_Batch");

            entity.HasOne(d => d.TaxCode).WithMany(p => p.PurchaseLines)
                .HasForeignKey(d => d.TaxCodeId)
                .HasConstraintName("FK_PurchaseLine_TaxCode");
        });

        modelBuilder.Entity<PurchaseReceipt>(entity =>
        {
            entity.ToTable("PurchaseReceipt");

            entity.HasIndex(e => e.PurchaseBatchId, "IX_PurchaseReceipt_PurchaseBatch");

            entity.HasIndex(e => e.ReceivedDate, "IX_PurchaseReceipt_ReceivedDate");

            entity.HasIndex(e => e.ReceiptNumber, "UX_PurchaseReceipt_ReceiptNumber")
                .IsUnique()
                .HasFilter("([ReceiptNumber] IS NOT NULL)");

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_PurchaseReceipt_CreatedAtUtc");
            entity.Property(e => e.DeletedAtUtc).HasPrecision(0);
            entity.Property(e => e.DeletedReason).HasMaxLength(1000);
            entity.Property(e => e.ReceiptNumber).HasMaxLength(100);
            entity.Property(e => e.Remarks).HasMaxLength(4000);
            entity.Property(e => e.SupplierReference).HasMaxLength(200);

            entity.HasOne(d => d.PurchaseBatch).WithMany(p => p.PurchaseReceipts)
                .HasForeignKey(d => d.PurchaseBatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseReceipt_PurchaseBatch");
        });

        modelBuilder.Entity<PurchaseReceiptLine>(entity =>
        {
            entity.ToTable("PurchaseReceiptLine");

            entity.HasIndex(e => e.PurchaseLineId, "IX_PurchaseReceiptLine_PurchaseLine");

            entity.HasIndex(e => e.PurchaseReceiptId, "IX_PurchaseReceiptLine_Receipt");

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_PurchaseReceiptLine_CreatedAtUtc");
            entity.Property(e => e.DeletedAtUtc).HasPrecision(0);
            entity.Property(e => e.DeletedReason).HasMaxLength(1000);
            entity.Property(e => e.Remarks).HasMaxLength(2000);

            entity.HasOne(d => d.PurchaseLine).WithMany(p => p.PurchaseReceiptLines)
                .HasForeignKey(d => d.PurchaseLineId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseReceiptLine_PurchaseLine");

            entity.HasOne(d => d.PurchaseReceipt).WithMany(p => p.PurchaseReceiptLines)
                .HasForeignKey(d => d.PurchaseReceiptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchaseReceiptLine_Receipt");
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.ToTable("Sale");

            entity.HasIndex(e => new { e.BuyerPartyId, e.SaleDate }, "IX_Sale_Buyer_Date");

            entity.HasIndex(e => new { e.SaleDate, e.SaleStatus }, "IX_Sale_Date_Status");

            entity.HasIndex(e => e.SaleNumber, "UX_Sale_Number")
                .IsUnique()
                .HasFilter("([SaleNumber] IS NOT NULL)");

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Sale_CreatedAtUtc");
            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasDefaultValue("CAD", "DF_Sale_Currency");
            entity.Property(e => e.DeletedAtUtc).HasPrecision(0);
            entity.Property(e => e.DeletedReason).HasMaxLength(500);
            entity.Property(e => e.ReferenceNumber).HasMaxLength(100);
            entity.Property(e => e.Remarks).HasMaxLength(2000);
            entity.Property(e => e.SaleNumber).HasMaxLength(50);
            entity.Property(e => e.SaleStatus)
                .HasMaxLength(30)
                .HasDefaultValue("Draft", "DF_Sale_Status");

            entity.HasOne(d => d.BuyerParty).WithMany(p => p.Sales)
                .HasForeignKey(d => d.BuyerPartyId)
                .HasConstraintName("FK_Sale_Buyer");
        });

        modelBuilder.Entity<SaleLine>(entity =>
        {
            entity.ToTable("SaleLine");

            entity.HasIndex(e => e.InventoryItemId, "IX_SaleLine_InventoryItem");

            entity.HasIndex(e => e.SaleId, "IX_SaleLine_Sale");

            entity.HasIndex(e => e.TaxCodeId, "IX_SaleLine_TaxCode");

            entity.Property(e => e.CostOfGoodsSoldAtSale).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.CostOfGoodsSoldStatus)
                .HasMaxLength(30)
                .HasDefaultValue("Pending", "DF_SaleLine_CostOfGoodsSoldStatus");
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_SaleLine_CreatedAtUtc");
            entity.Property(e => e.DeletedAtUtc).HasPrecision(0);
            entity.Property(e => e.DeletedReason).HasMaxLength(500);
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.LineTotal)
                .HasComputedColumnSql("(([SellingPrice]-[DiscountAmount])+[TaxAmount])", true)
                .HasColumnType("decimal(21, 4)");
            entity.Property(e => e.Remarks).HasMaxLength(1000);
            entity.Property(e => e.SellingPrice).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.TaxRateApplied).HasColumnType("decimal(9, 4)");

            entity.HasOne(d => d.InventoryItem).WithMany(p => p.SaleLines)
                .HasForeignKey(d => d.InventoryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SaleLine_InventoryItem");

            entity.HasOne(d => d.Sale).WithMany(p => p.SaleLines)
                .HasForeignKey(d => d.SaleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SaleLine_Sale");

            entity.HasOne(d => d.TaxCode).WithMany(p => p.SaleLines)
                .HasForeignKey(d => d.TaxCodeId)
                .HasConstraintName("FK_SaleLine_TaxCode");
        });

        modelBuilder.Entity<SalePayment>(entity =>
        {
            entity.ToTable("SalePayment");

            entity.HasIndex(e => e.PaymentAccountId, "IX_SalePayment_Account");

            entity.HasIndex(e => new { e.SaleId, e.PaymentDate }, "IX_SalePayment_Sale_Date");

            entity.HasIndex(e => e.ReversesSalePaymentId, "UX_SalePayment_Reversal")
                .IsUnique()
                .HasFilter("([ReversesSalePaymentId] IS NOT NULL)");

            entity.Property(e => e.Amount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_SalePayment_CreatedAtUtc");
            entity.Property(e => e.ReferenceNumber).HasMaxLength(100);
            entity.Property(e => e.Remarks).HasMaxLength(1000);

            entity.HasOne(d => d.PaymentAccount).WithMany(p => p.SalePayments)
                .HasForeignKey(d => d.PaymentAccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalePayment_Account");

            entity.HasOne(d => d.PaymentMethod).WithMany(p => p.SalePayments)
                .HasForeignKey(d => d.PaymentMethodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalePayment_Method");

            entity.HasOne(d => d.ReversesSalePayment).WithOne(p => p.InverseReversesSalePayment)
                .HasForeignKey<SalePayment>(d => d.ReversesSalePaymentId)
                .HasConstraintName("FK_SalePayment_Reverses");

            entity.HasOne(d => d.Sale).WithMany(p => p.SalePayments)
                .HasForeignKey(d => d.SaleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SalePayment_Sale");
        });

        modelBuilder.Entity<SaleStatusHistory>(entity =>
        {
            entity.ToTable("SaleStatusHistory");

            entity.HasIndex(e => new { e.SaleId, e.ChangedAtUtc }, "IX_SaleStatusHistory_Sale_Date");

            entity.Property(e => e.ChangedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_SaleStatusHistory_ChangedAtUtc");
            entity.Property(e => e.NewStatus).HasMaxLength(30);
            entity.Property(e => e.PreviousStatus).HasMaxLength(30);
            entity.Property(e => e.Reason).HasMaxLength(1000);

            entity.HasOne(d => d.Sale).WithMany(p => p.SaleStatusHistories)
                .HasForeignKey(d => d.SaleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SaleStatusHistory_Sale");
        });

        modelBuilder.Entity<SupplierCredit>(entity =>
        {
            entity.ToTable("SupplierCredit");

            entity.HasIndex(e => e.SupplierReturnId, "IX_SupplierCredit_Return");

            entity.HasIndex(e => new { e.SupplierPartyId, e.CreditStatus }, "IX_SupplierCredit_Supplier_Status");

            entity.HasIndex(e => new { e.SupplierPartyId, e.CreditNumber }, "UX_SupplierCredit_Supplier_CreditNumber")
                .IsUnique()
                .HasFilter("([CreditNumber] IS NOT NULL)");

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_SupplierCredit_CreatedAtUtc");
            entity.Property(e => e.CreditNumber).HasMaxLength(100);
            entity.Property(e => e.CreditStatus)
                .HasMaxLength(30)
                .HasDefaultValue("Available", "DF_SupplierCredit_Status");
            entity.Property(e => e.DeletedAtUtc).HasPrecision(0);
            entity.Property(e => e.DeletedReason).HasMaxLength(500);
            entity.Property(e => e.OriginalAmount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.Remarks).HasMaxLength(2000);

            entity.HasOne(d => d.SupplierParty).WithMany(p => p.SupplierCredits)
                .HasForeignKey(d => d.SupplierPartyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierCredit_Supplier");

            entity.HasOne(d => d.SupplierReturn).WithMany(p => p.SupplierCredits)
                .HasForeignKey(d => d.SupplierReturnId)
                .HasConstraintName("FK_SupplierCredit_Return");
        });

        modelBuilder.Entity<SupplierCreditApplication>(entity =>
        {
            entity.ToTable("SupplierCreditApplication");

            entity.HasIndex(e => new { e.SupplierCreditId, e.ApplicationDate }, "IX_SupplierCreditApplication_Credit");

            entity.HasIndex(e => e.PurchaseBatchId, "IX_SupplierCreditApplication_PurchaseBatch");

            entity.Property(e => e.AppliedAmount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_SupplierCreditApplication_CreatedAtUtc");
            entity.Property(e => e.DeletedAtUtc).HasPrecision(0);
            entity.Property(e => e.DeletedReason).HasMaxLength(500);
            entity.Property(e => e.Remarks).HasMaxLength(1000);

            entity.HasOne(d => d.PurchaseBatch).WithMany(p => p.SupplierCreditApplications)
                .HasForeignKey(d => d.PurchaseBatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierCreditApplication_PurchaseBatch");

            entity.HasOne(d => d.SupplierCredit).WithMany(p => p.SupplierCreditApplications)
                .HasForeignKey(d => d.SupplierCreditId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierCreditApplication_Credit");
        });

        modelBuilder.Entity<SupplierRefund>(entity =>
        {
            entity.ToTable("SupplierRefund");

            entity.HasIndex(e => new { e.SupplierReturnId, e.RefundDate }, "IX_SupplierRefund_Return");

            entity.HasIndex(e => new { e.SupplierPartyId, e.RefundDate }, "IX_SupplierRefund_Supplier");

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_SupplierRefund_CreatedAtUtc");
            entity.Property(e => e.DeletedAtUtc).HasPrecision(0);
            entity.Property(e => e.DeletedReason).HasMaxLength(500);
            entity.Property(e => e.ReferenceNumber).HasMaxLength(100);
            entity.Property(e => e.RefundAmount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.Remarks).HasMaxLength(1000);

            entity.HasOne(d => d.PaymentAccount).WithMany(p => p.SupplierRefunds)
                .HasForeignKey(d => d.PaymentAccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierRefund_PaymentAccount");

            entity.HasOne(d => d.SupplierParty).WithMany(p => p.SupplierRefunds)
                .HasForeignKey(d => d.SupplierPartyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierRefund_Supplier");

            entity.HasOne(d => d.SupplierReturn).WithMany(p => p.SupplierRefunds)
                .HasForeignKey(d => d.SupplierReturnId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierRefund_Return");
        });

        modelBuilder.Entity<SupplierReturn>(entity =>
        {
            entity.ToTable("SupplierReturn");

            entity.HasIndex(e => new { e.SupplierPartyId, e.ReturnDate }, "IX_SupplierReturn_Supplier_Date");

            entity.HasIndex(e => e.ReturnNumber, "UX_SupplierReturn_ReturnNumber")
                .IsUnique()
                .HasFilter("([ReturnNumber] IS NOT NULL)");

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_SupplierReturn_CreatedAtUtc");
            entity.Property(e => e.DeletedAtUtc).HasPrecision(0);
            entity.Property(e => e.DeletedReason).HasMaxLength(500);
            entity.Property(e => e.Remarks).HasMaxLength(2000);
            entity.Property(e => e.ReturnNumber).HasMaxLength(50);
            entity.Property(e => e.ReturnReason).HasMaxLength(1000);
            entity.Property(e => e.ReturnStatus)
                .HasMaxLength(30)
                .HasDefaultValue("Draft", "DF_SupplierReturn_Status");
            entity.Property(e => e.SupplierReferenceNumber).HasMaxLength(100);

            entity.HasOne(d => d.SupplierParty).WithMany(p => p.SupplierReturns)
                .HasForeignKey(d => d.SupplierPartyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierReturn_SupplierParty");
        });

        modelBuilder.Entity<SupplierReturnLine>(entity =>
        {
            entity.ToTable("SupplierReturnLine");

            entity.HasIndex(e => e.InventoryItemId, "IX_SupplierReturnLine_InventoryItem");

            entity.HasIndex(e => new { e.SupplierReturnId, e.InventoryItemId }, "UX_SupplierReturnLine_Return_Item")
                .IsUnique()
                .HasFilter("([IsDeleted]=(0))");

            entity.Property(e => e.ActualCreditAmount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.ActualRefundAmount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_SupplierReturnLine_CreatedAtUtc");
            entity.Property(e => e.DeletedAtUtc).HasPrecision(0);
            entity.Property(e => e.DeletedReason).HasMaxLength(500);
            entity.Property(e => e.ExpectedCreditAmount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.ExpectedRefundAmount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.LineStatus)
                .HasMaxLength(30)
                .HasDefaultValue("Pending", "DF_SupplierReturnLine_Status");
            entity.Property(e => e.Remarks).HasMaxLength(1000);
            entity.Property(e => e.ReturnReason).HasMaxLength(1000);

            entity.HasOne(d => d.InventoryItem).WithMany(p => p.SupplierReturnLines)
                .HasForeignKey(d => d.InventoryItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierReturnLine_InventoryItem");

            entity.HasOne(d => d.SupplierReturn).WithMany(p => p.SupplierReturnLines)
                .HasForeignKey(d => d.SupplierReturnId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierReturnLine_Return");
        });

        modelBuilder.Entity<SupplierReturnSettlementAllocation>(entity =>
        {
            entity.ToTable("SupplierReturnSettlementAllocation");

            entity.HasIndex(e => e.SupplierCreditId, "IX_SupplierReturnSettlementAllocation_Credit").HasFilter("([SupplierCreditId] IS NOT NULL)");

            entity.HasIndex(e => e.SupplierRefundId, "IX_SupplierReturnSettlementAllocation_Refund").HasFilter("([SupplierRefundId] IS NOT NULL)");

            entity.HasIndex(e => e.SupplierReturnLineId, "IX_SupplierReturnSettlementAllocation_ReturnLine");

            entity.Property(e => e.AllocatedAmount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_SupplierReturnSettlementAllocation_CreatedAtUtc");
            entity.Property(e => e.Remarks).HasMaxLength(1000);
            entity.Property(e => e.SettlementType).HasMaxLength(20);

            entity.HasOne(d => d.SupplierCredit).WithMany(p => p.SupplierReturnSettlementAllocations)
                .HasForeignKey(d => d.SupplierCreditId)
                .HasConstraintName("FK_SupplierReturnSettlementAllocation_Credit");

            entity.HasOne(d => d.SupplierRefund).WithMany(p => p.SupplierReturnSettlementAllocations)
                .HasForeignKey(d => d.SupplierRefundId)
                .HasConstraintName("FK_SupplierReturnSettlementAllocation_Refund");

            entity.HasOne(d => d.SupplierReturnLine).WithMany(p => p.SupplierReturnSettlementAllocations)
                .HasForeignKey(d => d.SupplierReturnLineId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierReturnSettlementAllocation_ReturnLine");
        });

        modelBuilder.Entity<TaxCode>(entity =>
        {
            entity.ToTable("TaxCode");

            entity.HasIndex(e => e.TaxCode1, "UQ_TaxCode_Code").IsUnique();

            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_TaxCode_IsActive");
            entity.Property(e => e.TaxCode1)
                .HasMaxLength(30)
                .HasColumnName("TaxCode");
            entity.Property(e => e.TaxName).HasMaxLength(100);
            entity.Property(e => e.TaxRate).HasColumnType("decimal(9, 4)");
        });

        modelBuilder.Entity<VwCustomerOutstandingBalance>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_CustomerOutstandingBalances");

            entity.Property(e => e.BuyerName).HasMaxLength(200);
            entity.Property(e => e.NetPaymentsReceived).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.OriginalPayments).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.OutstandingBalance).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.ReversedPayments).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.SaleNumber).HasMaxLength(50);
            entity.Property(e => e.SaleTotal).HasColumnType("decimal(38, 4)");
        });

        modelBuilder.Entity<VwCustomerRefundsMonthly>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_CustomerRefundsMonthly");

            entity.Property(e => e.NetRefundAmount).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.OriginalRefundAmount).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.ReversedRefundAmount).HasColumnType("decimal(38, 4)");
        });

        modelBuilder.Entity<VwDashboardExpenseKpi>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_DashboardExpenseKpis");

            entity.Property(e => e.AllTimeExpenseTax).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.AllTimeExpenses).HasColumnType("decimal(38, 7)");
            entity.Property(e => e.CurrentYearExpenses).HasColumnType("decimal(38, 7)");
            entity.Property(e => e.NetPaymentsMade).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.OutstandingExpenseBalance).HasColumnType("decimal(38, 4)");
        });

        modelBuilder.Entity<VwDashboardInventoryKpi>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_DashboardInventoryKpis");

            entity.Property(e => e.KnownAcquisitionCost).HasColumnType("decimal(38, 4)");
        });

        modelBuilder.Entity<VwDashboardOverview>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_DashboardOverview");

            entity.Property(e => e.AllTimeExpenseTax).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.AllTimeExpenses).HasColumnType("decimal(38, 7)");
            entity.Property(e => e.AllTimeNetRefunds).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.AllTimeSalesBeforeTax).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.AllTimeSalesIncludingTax).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.AllTimeSalesTax).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.AvailableSupplierCredit).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.AverageSellingPrice).HasColumnType("decimal(38, 6)");
            entity.Property(e => e.CurrentYearExpenses).HasColumnType("decimal(38, 7)");
            entity.Property(e => e.CurrentYearSalesBeforeTax).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.KnownAcquisitionCost).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.NetPaymentsMade).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.OutstandingExpenseBalance).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.RemainingSupplierSettlement).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.TotalActualSettlement).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.TotalExpectedSettlement).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.TotalExternalRepairExpenses).HasColumnType("decimal(38, 7)");
            entity.Property(e => e.TotalKnownRepairCosts).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.TotalLabourHours).HasColumnType("decimal(19, 2)");
            entity.Property(e => e.TotalPartsCost).HasColumnType("decimal(38, 4)");
        });

        modelBuilder.Entity<VwDashboardRepairKpi>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_DashboardRepairKpis");

            entity.Property(e => e.TotalExternalRepairExpenses).HasColumnType("decimal(38, 7)");
            entity.Property(e => e.TotalKnownRepairCosts).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.TotalLabourHours).HasColumnType("decimal(19, 2)");
            entity.Property(e => e.TotalPartsCost).HasColumnType("decimal(38, 4)");
        });

        modelBuilder.Entity<VwDashboardSalesKpi>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_DashboardSalesKpis");

            entity.Property(e => e.AllTimeNetRefunds).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.AllTimeSalesBeforeTax).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.AllTimeSalesIncludingTax).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.AllTimeSalesTax).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.AverageSellingPrice).HasColumnType("decimal(38, 6)");
            entity.Property(e => e.CurrentYearNetRefunds).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.CurrentYearSalesBeforeTax).HasColumnType("decimal(38, 4)");
        });

        modelBuilder.Entity<VwDashboardSupplierKpi>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_DashboardSupplierKpis");

            entity.Property(e => e.AvailableSupplierCredit).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.RemainingSupplierSettlement).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.TotalActualSettlement).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.TotalExpectedSettlement).HasColumnType("decimal(38, 4)");
        });

        modelBuilder.Entity<VwExpensesByCategory>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_ExpensesByCategory");

            entity.Property(e => e.CategoryName).HasMaxLength(120);
            entity.Property(e => e.GrossExpenseAmount).HasColumnType("decimal(38, 7)");
            entity.Property(e => e.ParentCategoryName).HasMaxLength(120);
            entity.Property(e => e.TotalDiscount).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.TotalExpenseAmount).HasColumnType("decimal(38, 7)");
            entity.Property(e => e.TotalTax).HasColumnType("decimal(38, 4)");
        });

        modelBuilder.Entity<VwExpensesSummaryMonthly>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_ExpensesSummaryMonthly");

            entity.Property(e => e.GrossExpenseAmount).HasColumnType("decimal(38, 7)");
            entity.Property(e => e.TotalDiscount).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.TotalExpenseAmount).HasColumnType("decimal(38, 7)");
            entity.Property(e => e.TotalTax).HasColumnType("decimal(38, 4)");
        });

        modelBuilder.Entity<VwGrossProfitMonthly>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_GrossProfitMonthly");

            entity.Property(e => e.KnownCostOfGoodsSold).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.KnownGrossProfit).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.NetSalesBeforeTax).HasColumnType("decimal(38, 4)");
        });

        modelBuilder.Entity<VwInventoryAgeing>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_InventoryAgeing");

            entity.Property(e => e.AcquisitionCost).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.AcquisitionCostStatus).HasMaxLength(30);
            entity.Property(e => e.AgeCategory)
                .HasMaxLength(13)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAtUtc).HasPrecision(0);
            entity.Property(e => e.InventoryItemId).ValueGeneratedOnAdd();
            entity.Property(e => e.InventoryStatus).HasMaxLength(30);
            entity.Property(e => e.ItemCondition).HasMaxLength(30);
            entity.Property(e => e.WorkflowStage).HasMaxLength(30);
        });

        modelBuilder.Entity<VwInventoryOverview>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_InventoryOverview");

            entity.Property(e => e.AcquisitionCost).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.AcquisitionCostStatus).HasMaxLength(30);
            entity.Property(e => e.BrandName).HasMaxLength(100);
            entity.Property(e => e.CreatedAtUtc).HasPrecision(0);
            entity.Property(e => e.InventoryOrigin)
                .HasMaxLength(9)
                .IsUnicode(false);
            entity.Property(e => e.InventoryStatus).HasMaxLength(30);
            entity.Property(e => e.ItemCondition).HasMaxLength(30);
            entity.Property(e => e.ItemName).HasMaxLength(500);
            entity.Property(e => e.PrimaryIdentifier).HasMaxLength(150);
            entity.Property(e => e.PrimaryIdentifierType).HasMaxLength(40);
            entity.Property(e => e.WorkflowStage).HasMaxLength(30);
        });

        modelBuilder.Entity<VwInventoryRepairSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_InventoryRepairSummary");

            entity.Property(e => e.CreatedAtUtc).HasPrecision(0);
            entity.Property(e => e.ExternalRepairExpenses).HasColumnType("decimal(38, 7)");
            entity.Property(e => e.PartsCost).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.RepairNumber).HasMaxLength(50);
            entity.Property(e => e.RepairStatus).HasMaxLength(30);
            entity.Property(e => e.RepairType).HasMaxLength(30);
            entity.Property(e => e.TotalKnownRepairCost).HasColumnType("decimal(38, 4)");
        });

        modelBuilder.Entity<VwInventorySummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_InventorySummary");

            entity.Property(e => e.AcquisitionCostStatus).HasMaxLength(30);
            entity.Property(e => e.InventoryStatus).HasMaxLength(30);
            entity.Property(e => e.ItemCondition).HasMaxLength(30);
            entity.Property(e => e.KnownAcquisitionCost).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.WorkflowStage).HasMaxLength(30);
        });

        modelBuilder.Entity<VwModelInventoryPerformance>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_ModelInventoryPerformance");

            entity.Property(e => e.AverageDaysToSell).HasColumnType("decimal(38, 6)");
            entity.Property(e => e.AverageSellingPrice).HasColumnType("decimal(38, 6)");
            entity.Property(e => e.BrandName).HasMaxLength(100);
            entity.Property(e => e.ModelName).HasMaxLength(200);
            entity.Property(e => e.ModelNumber).HasMaxLength(150);
        });

        modelBuilder.Entity<VwPopularModel>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_PopularModels");

            entity.Property(e => e.AverageSellingPrice).HasColumnType("decimal(38, 6)");
            entity.Property(e => e.BrandName).HasMaxLength(100);
            entity.Property(e => e.ModelName).HasMaxLength(200);
            entity.Property(e => e.ModelNumber).HasMaxLength(150);
            entity.Property(e => e.NetSalesBeforeTax).HasColumnType("decimal(38, 4)");
        });

        modelBuilder.Entity<VwSalesSummaryMonthly>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_SalesSummaryMonthly");

            entity.Property(e => e.GrossSellingAmount).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.TotalDiscount).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.TotalSalesRevenue).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.TotalTax).HasColumnType("decimal(38, 4)");
        });

        modelBuilder.Entity<VwSupplierCreditBalance>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_SupplierCreditBalances");

            entity.Property(e => e.AppliedAmount).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.CreatedAtUtc).HasPrecision(0);
            entity.Property(e => e.CreditNumber).HasMaxLength(100);
            entity.Property(e => e.CreditStatus).HasMaxLength(30);
            entity.Property(e => e.OriginalAmount).HasColumnType("decimal(19, 4)");
            entity.Property(e => e.RemainingCredit).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.SupplierName).HasMaxLength(200);
        });

        modelBuilder.Entity<VwSupplierReturnSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_SupplierReturnSummary");

            entity.Property(e => e.ActualCredit).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.ActualRefund).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.ExpectedCredit).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.ExpectedRefund).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.RemainingSettlement).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.ReturnNumber).HasMaxLength(50);
            entity.Property(e => e.ReturnStatus).HasMaxLength(30);
            entity.Property(e => e.SupplierName).HasMaxLength(200);
            entity.Property(e => e.TotalActualSettlement).HasColumnType("decimal(38, 4)");
            entity.Property(e => e.TotalExpectedSettlement).HasColumnType("decimal(38, 4)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
