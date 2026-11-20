sap.ui.define([
  "sap/ui/core/mvc/Controller",
  "sap/ui/model/json/JSONModel",
  "sap/m/MessageToast",
  "sap/m/MessageBox"
], function (Controller, JSONModel, MessageToast, MessageBox) {
  "use strict";

  function today() {
    var d = new Date();
    return d.getFullYear() + "-" + String(d.getMonth() + 1).padStart(2, "0") + "-" + String(d.getDate()).padStart(2, "0");
  }
  function money(cents) {
    return (cents / 100).toLocaleString("pt-BR", { style: "currency", currency: "BRL" });
  }
  function parseCents(value) {
    var normalized = String(value || "").trim().replace(/\s/g, "").replace(/^R\$/, "");
    if (!normalized) { return null; }
    if (normalized.indexOf(",") >= 0) {
      normalized = normalized.replace(/\./g, "").replace(",", ".");
    }
    if (!/^\d+(\.\d{1,2})?$/.test(normalized)) { return null; }
    var cents = Math.round(Number(normalized) * 100);
    return Number.isSafeInteger(cents) && cents > 0 ? cents : null;
  }
  return Controller.extend("brgaap.sga.controller.FinanceTransactions", {
    onInit: function () {
      this._entries = [];
      this._nextId = 1;
      this._editingId = null;
      this.getView().setModel(new JSONModel({
        rows: [], filterType: "all", search: "", totalIncome: money(0),
        totalExpense: money(0), projectedBalance: money(0),
        count: 0, dialogTitle: "Novo lançamento"
      }), "financeTx");
      this._refresh();
    },
    onBack: function () {
      this.getOwnerComponent().getRouter().navTo("financePersonal");
    },
    onTypeFilterChange: function (event) {
      this.getView().getModel("financeTx").setProperty("/filterType", event.getSource().getSelectedKey());
      this._refresh();
    },
    onSearch: function (event) {
      this.getView().getModel("financeTx").setProperty("/search", event.getParameter("newValue") || "");
      this._refresh();
    },
    onNew: function () {
      this._editingId = null;
      this.getView().getModel("financeTx").setProperty("/dialogTitle", "Novo lançamento");
      this.byId("txDate").setValue(today());
      this.byId("txDescription").setValue("");
      this.byId("txType").setSelectedKey("expense");
      this.byId("txCategory").setSelectedKey("other");
      this.byId("txAccount").setValue("");
      this.byId("txAmount").setValue("");
      this.byId("txStatus").setSelectedKey("planned");
      this.byId("txEditor").open();
    },
    onEdit: function (event) {
      var item = event.getSource().getBindingContext("financeTx").getObject();
      var entry = this._entries.find(function (x) { return x.id === item.id; });
      if (!entry) { return; }
      this._editingId = entry.id;
      this.getView().getModel("financeTx").setProperty("/dialogTitle", "Editar lançamento");
      this.byId("txDate").setValue(entry.date);
      this.byId("txDescription").setValue(entry.description);
      this.byId("txType").setSelectedKey(entry.type);
      this.byId("txCategory").setSelectedKey(entry.category);
      this.byId("txAccount").setValue(entry.account);
      this.byId("txAmount").setValue((entry.amountCents / 100).toFixed(2).replace(".", ","));
      this.byId("txStatus").setSelectedKey(entry.status);
      this.byId("txEditor").open();
    },
    onCancel: function () { this.byId("txEditor").close(); },
    onSave: function () {
      var date = this.byId("txDate").getValue();
      var description = this.byId("txDescription").getValue().trim();
      var type = this.byId("txType").getSelectedKey();
      var category = this.byId("txCategory").getSelectedKey();
      var account = this.byId("txAccount").getValue().trim();
      var amountCents = parseCents(this.byId("txAmount").getValue());
      var status = this.byId("txStatus").getSelectedKey();
      if (!/^\d{4}-\d{2}-\d{2}$/.test(date) || !this.byId("txDate").getDateValue()) {
        MessageBox.warning("Informe uma data válida."); return;
      }
      if (description.length < 2 || description.length > 150) {
        MessageBox.warning("Informe uma descrição entre 2 e 150 caracteres."); return;
      }
      if (!amountCents) {
        MessageBox.warning("Informe um valor positivo, com até duas casas decimais."); return;
      }
      if (account.length > 150) {
        MessageBox.warning("O nome da conta deve ter até 150 caracteres."); return;
      }
      var entry = { id: this._editingId || this._nextId++, date: date,
        description: description, type: type, category: category, account: account,
        amountCents: amountCents, status: status };
      if (this._editingId) {
        this._entries = this._entries.map(function (x) { return x.id === entry.id ? entry : x; });
      } else { this._entries.push(entry); }
      this.byId("txEditor").close();
      this._refresh();
      MessageToast.show("Lançamento atualizado apenas nesta prévia.");
    },
    onDelete: function (event) {
      var id = event.getSource().getBindingContext("financeTx").getObject().id;
      var that = this;
      MessageBox.confirm("Excluir este lançamento temporário?", {
        onClose: function (action) {
          if (action === MessageBox.Action.OK) {
            that._entries = that._entries.filter(function (x) { return x.id !== id; });
            that._refresh();
          }
        }
      });
    },
    _refresh: function () {
      var model = this.getView().getModel("financeTx");
      var filter = model.getProperty("/filterType");
      var term = (model.getProperty("/search") || "").toLocaleLowerCase("pt-BR");
      var income = 0, expense = 0;
      this._entries.forEach(function (item) {
        if (item.type === "income") { income += item.amountCents; }
        else { expense += item.amountCents; }
      });
      var rows = this._entries.filter(function (item) {
        return (filter === "all" || item.type === filter) &&
          (item.description + " " + item.account).toLocaleLowerCase("pt-BR").indexOf(term) !== -1;
      }).sort(function (a, b) { return b.date.localeCompare(a.date) || b.id - a.id; })
        .map(function (item) {
          return Object.assign({}, item, {
            amountLabel: money(item.amountCents),
            typeLabel: item.type === "income" ? "Receita" : "Despesa",
            typeState: item.type === "income" ? "Success" : "Error",
            statusLabel: item.status === "settled" ? "Efetivado" : "Previsto",
            categoryLabel: ({ salary: "Salário", food: "Alimentação", housing: "Moradia",
              transport: "Transporte", health: "Saúde", leisure: "Lazer", other: "Outros" })[item.category] || "Outros"
          });
        });
      model.setProperty("/rows", rows);
      model.setProperty("/totalIncome", money(income));
      model.setProperty("/totalExpense", money(expense));
      model.setProperty("/projectedBalance", money(income - expense));
      model.setProperty("/count", this._entries.length);
    }
  });
});
