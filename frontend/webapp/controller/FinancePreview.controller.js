sap.ui.define(["sap/ui/core/mvc/Controller"], function (Controller) {
  "use strict";
  return Controller.extend("brgaap.sga.controller.FinancePreview", {
    onHome: function () { this.getOwnerComponent().getRouter().navTo("financeDashboard"); },
    onPersonal: function () { this.getOwnerComponent().getRouter().navTo("financePersonal"); },
    onBusiness: function () { this.getOwnerComponent().getRouter().navTo("financeBusiness"); },
    onAccounts: function () { this.getOwnerComponent().getRouter().navTo("financeAccountsPersonal"); }
  });
});