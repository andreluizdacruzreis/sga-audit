sap.ui.define([
  "sap/ui/core/mvc/Controller"
], function (
  Controller
) {
  "use strict";

  return Controller.extend(
    "brgaap.sga.controller.App",
    {

      // ======================================================
      // NAVEGAÇÃO PELO MENU LATERAL
      // ======================================================

      onMenuItemSelect: function (event) {

        const item =
          event.getParameter("item");

        if (!item) {
          return;
        }

        const key =
          item.getKey();

        switch (key) {

          case "users":
            this
              .getOwnerComponent()
              .getRouter()
              .navTo("users");
            break;

          case "departments":
            this
              .getOwnerComponent()
              .getRouter()
              .navTo("departments");
            break;

          case "assets":
            this
              .getOwnerComponent()
              .getRouter()
              .navTo("assets");
            break;

          case "accessRequests":
            this
              .getOwnerComponent()
              .getRouter()
              .navTo("accessRequests");
            break;

          default:
            break;
        }
      },

      // ======================================================
      // NAVEGAÇÕES DIRETAS
      // ======================================================

      onNavigateUsers: function () {

        this
          .getOwnerComponent()
          .getRouter()
          .navTo("users");
      },

      onNavigateDepartments: function () {

        this
          .getOwnerComponent()
          .getRouter()
          .navTo("departments");
      },

      onNavigateAssets: function () {

        this
          .getOwnerComponent()
          .getRouter()
          .navTo("assets");
      },

      onNavigateAccessRequests: function () {

        this
          .getOwnerComponent()
          .getRouter()
          .navTo("accessRequests");
      }

    }
  );
});