const fs = require('node:fs');
const path = require('node:path');
const assert = require('node:assert/strict');
const root = path.resolve(__dirname, '../..');
const read = rel => fs.readFileSync(path.join(root, rel),'utf8');
const dash = read('frontend/webapp/view/RopaDashboard.view.xml');
const ctrl = read('frontend/webapp/controller/RopaDashboard.controller.js');
const ropa = read('frontend/webapp/view/Ropa.view.xml');
const manifest = JSON.parse(read('frontend/webapp/manifest.json'));
assert.match(dash,/Cadastrar primeiro tratamento/);
assert.match(dash,/press="\.onNewTreatment"/);
assert.match(dash,/press="\.onActions"/);
assert.match(dash,/press="\.onCreateAction"/);
for (const fn of ['onNewTreatment', 'onActions', 'onCreateAction', 'onInventory']) {
  assert.match(ctrl, new RegExp(fn+': function'));
}
assert.equal((ropa.match(/<grid:Grid\b[^>]*><grid:content>/g)||[]).length,4);
assert(!/<grid:Grid\b[^>]*><content>/.test(ropa));
const routes = manifest['sap.ui5'].routing.routes;
assert(routes.some(x=>x.name==='ropa' && x.pattern==='privacy/ropa:?query:'));
assert(routes.some(x=>x.name==='lgpdActions' && x.pattern.includes('privacy/actions')));
const version = JSON.parse(read('release.json')).version;
assert(/^1\.(?:40|4[1-9])\./.test(version), 'Regressão ROPA/Planos deve funcionar nas versões 1.40+');
assert.match(read('backend/src/SGA.Api/Program.cs'), /app\.MapLgpdActions\(\)/);
assert.match(read('backend/src/SGA.Infrastructure/Persistence/Migrations/20261031220000_AddLgpdActionPlans.cs'), /class AddLgpdActionPlans/);
console.log('OK: compatibilidade ROPA 1.39.1 e planos LGPD preservada na versão '+version);
