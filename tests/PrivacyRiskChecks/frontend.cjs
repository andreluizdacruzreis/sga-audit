const assert = require("node:assert/strict");
const fs = require("node:fs");
const path = require("node:path");
const root = path.resolve(__dirname, "../..");
const manifest = JSON.parse(fs.readFileSync(path.join(root,"frontend/webapp/manifest.json"),"utf8"));
const route=manifest["sap.ui5"].routing.routes.find(x=>x.name==="privacyRisks");
assert.equal(route.pattern,"privacy/risks:?query:");
assert.equal(manifest["sap.ui5"].routing.targets.privacyRisks.viewName,"PrivacyRisks");
const app=fs.readFileSync(path.join(root,"frontend/webapp/view/App.view.xml"),"utf8");
const controller=fs.readFileSync(path.join(root,"frontend/webapp/controller/PrivacyRisks.controller.js"),"utf8");
const api=fs.readFileSync(path.join(root,"backend/src/SGA.Api/PrivacyRiskEndpoints.cs"),"utf8");
assert.match(app,/key="privacyRisks"/);
for (const method of ["onSave", "onSubmit", "onApprove", "onReturn", "onGenerateRipd", "onNew", "onRefresh"])
 assert.match(controller,new RegExp(method+":(?:async )?function"));
assert.match(api,/RequireAuthorization\("PrivacyModule"\)/);
assert.match(api,/FOR UPDATE/);
assert.match(api,/IfMatch/);
assert.match(api,/PrivacyRipdPdf.Create/);
console.log("OK: rota, menu, handlers, controle de acesso e PDF sob demanda.");
