sap.ui.define([], function () {
    "use strict";

    // Labels and SVG markup are owned by the application. No ticket text enters HTML.
    const definitions = [
        ["New", "Novos", "#0070f2", "Neutral"],
        ["InProgress", "Em atendimento", "#0057a8", "Neutral"],
        ["Pending", "Pendentes", "#a15c00", "Critical"],
        ["Resolved", "Resolvidos", "#188918", "Good"],
        ["Closed", "Fechados", "#64748b", "Neutral"]
    ];
    function count(value) {
        return typeof value === "number" && Number.isFinite(value) ? Math.max(0, Math.floor(value)) : 0;
    }
    function integer(value) { return value.toLocaleString("pt-BR"); }
    function build(stages, summary, selectedState) {
        const rows = definitions.map(function (definition) {
            const item = (Array.isArray(stages) ? stages : []).find(function (stage) { return stage.state === definition[0]; });
            const value = count(item && item.count);
            return {state: definition[0], label: definition[1], count: value, value: integer(value), color: definition[2], valueColor: definition[3], selected: selectedState === definition[0]};
        });
        const total = rows.reduce(function (sum, row) { return sum + row.count; }, 0);
        let offset = 0;
        const circumference = 2 * Math.PI * 72;
        let svg = '<div style="max-width:32rem;margin:auto"><svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 320 230" width="100%" role="img" aria-label="Distribuição por estado: ' + rows.map(function (r) { return r.label + ': ' + r.count; }).join('; ') + '"><circle cx="160" cy="108" r="72" fill="none" stroke="#e5eaf0" stroke-width="24"/>';
        rows.forEach(function (row) {
            if (!row.count || !total) { return; }
            const length = circumference * row.count / total;
            svg += '<circle cx="160" cy="108" r="72" fill="none" stroke="' + row.color + '" stroke-width="24" stroke-dasharray="' + length.toFixed(6) + ' ' + circumference.toFixed(6) + '" stroke-dashoffset="' + (-offset).toFixed(6) + '" transform="rotate(-90 160 108)"/>';
            offset += length;
        });
        svg += '<text x="160" y="108" text-anchor="middle" fill="currentColor" font-family="Arial,sans-serif" font-size="30" font-weight="700">' + integer(total) + '</text><text x="160" y="131" text-anchor="middle" fill="currentColor" font-family="Arial,sans-serif" font-size="13">' + (total ? 'chamados nos filtros' : 'Nenhum chamado') + '</text></svg><div style="display:flex;flex-wrap:wrap;gap:12px;justify-content:center">';
        rows.forEach(function (row) {
            const percent = total ? (100 * row.count / total).toLocaleString("pt-BR", {maximumFractionDigits: 1}) : '0';
            svg += '<span style="font-size:0.875rem"><span aria-hidden="true" style="color:' + row.color + '">●</span> ' + row.label + ': <strong>' + row.value + '</strong> (' + percent + '%)</span>';
        });
        svg += '</div></div>';
        const rawPercent = summary && summary.onTimePercent;
        const measured = typeof rawPercent === "number" && Number.isFinite(rawPercent) && rawPercent >= 0 && rawPercent <= 100;
        const percent = measured ? rawPercent : 0;
        const percentText = measured ? percent.toLocaleString("pt-BR", {maximumFractionDigits: 1}) + '%' : '—';
        const gauge = '<div style="max-width:32rem;margin:auto"><svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 320 230" width="100%" role="img" aria-label="Resoluções no prazo: ' + (measured ? percentText : 'Sem resoluções aferíveis') + '"><circle cx="160" cy="108" r="72" fill="none" stroke="#e5eaf0" stroke-width="24"/>' + (measured ? '<circle cx="160" cy="108" r="72" fill="none" stroke="#188918" stroke-width="24" stroke-dasharray="' + (circumference * percent / 100).toFixed(6) + ' ' + circumference.toFixed(6) + '" transform="rotate(-90 160 108)"/>' : '') + '<text x="160" y="108" text-anchor="middle" fill="currentColor" font-family="Arial,sans-serif" font-size="30" font-weight="700">' + percentText + '</text><text x="160" y="131" text-anchor="middle" fill="currentColor" font-family="Arial,sans-serif" font-size="13">' + (measured ? 'resolvidos no prazo' : 'Sem resoluções aferíveis') + '</text></svg><p style="text-align:center;margin:0;font-size:0.875rem">Resoluções dentro do prazo ÷ resoluções válidas nos filtros.</p></div>';
        return {cards: rows, total: total, distributionHtml: svg, resolutionHtml: gauge};
    }
    function rating(data) {
        data = data || {};
        const received = count(data.received), eligible = count(data.eligible);
        const average = received && typeof data.average === "number" && Number.isFinite(data.average) && data.average >= 1 && data.average <= 5 ? data.average : null;
        const participation = eligible && typeof data.participationPercent === "number" && Number.isFinite(data.participationPercent) && data.participationPercent >= 0 && data.participationPercent <= 100 ? data.participationPercent : null;
        let html = '<div style="padding:16px" role="group" aria-label="Distribuição das avaliações por nota">';
        [5,4,3,2,1].forEach(function (score) {
            const row = (Array.isArray(data.distribution) ? data.distribution : []).find(function (r) { return r.score === score; });
            const value = count(row && row.count), percent = received ? Math.min(100,100 * value / received) : 0;
            const color = score >= 4 ? '#188918' : score === 3 ? '#a15c00' : '#bb0000';
            html += '<div style="margin:12px 0"><div style="display:flex;justify-content:space-between;gap:8px;font-size:0.875rem"><span>' + score + (score === 1 ? ' estrela' : ' estrelas') + '</span><span>' + integer(value) + ' (' + percent.toLocaleString("pt-BR",{maximumFractionDigits:1}) + '%)</span></div><div aria-hidden="true" style="margin-top:5px;height:10px;border-radius:6px;background:#e5eaf0;overflow:hidden"><div style="height:10px;background:' + color + ';width:' + percent.toFixed(4) + '%"></div></div></div>';
        });
        html += received ? '</div>' : '<p style="text-align:center">Nenhuma avaliação nos filtros atuais.</p></div>';
        return {received:received,eligible:eligible,averageText:average === null ? '—' : average.toLocaleString("pt-BR",{maximumFractionDigits:2}),participationText:participation === null ? '—' : participation.toLocaleString("pt-BR",{maximumFractionDigits:1})+'%',distributionHtml:html};
    }
    return {build: build, rating: rating};
});
