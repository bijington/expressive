const get = id => document.getElementById(id);
const formula = get('formula');
const rows = get('variables');
const result = get('result');
let timer;
let api;

function evaluate() {
    clearTimeout(timer);
    const inputs = Array.from(rows.children, ({children: [name, type, value]}) => ({
        Name: name.value, Type: type.value, Text: value.value
    }));
    result.textContent = api.Evaluate(formula.value, JSON.stringify(inputs));
}

function schedule() {
    clearTimeout(timer);
    result.textContent = '…';
    timer = setTimeout(evaluate, 300);
}

function refreshNames() {
    api.SetNames(JSON.stringify(Array.from(rows.children, row => row.firstElementChild.value.trim())));
    formula.dispatchEvent(new Event('input'));
}

function append({ Name = '', Type = 'Decimal', Text = '' }) {
    const row = get('variable').content.firstElementChild.cloneNode(true);
    const [name, type, value, remove] = row.children;
    name.value = Name;
    value.value = Text;
    for (const label of JSON.parse(api.Types())) type.add(new Option(label, label));
    type.value = Type;
    function syncType() {
        value.disabled = type.value === 'Null';
        value.placeholder = { Date: 'yyyy-MM-dd', Bool: 'true or false' }[type.value] || 'Value';
    }
    syncType();
    type.onchange = () => { syncType(); schedule(); };
    name.oninput = refreshNames;
    value.oninput = schedule;
    remove.onclick = () => { row.remove(); refreshNames(); };
    rows.append(row);
    return name;
}

function reset(example) {
    rows.replaceChildren();
    JSON.parse(api.Example()).forEach(append);
    formula.value = example ?? 'If([Discounted], [Price] * 0.9, [Price]) * [Quantity]';
    refreshNames();
    evaluate();
}

try {
    const { dotnet } = await import('./_framework/dotnet.js');
    const runtime = await dotnet.create();
    const exports = await runtime.getAssemblyExports(runtime.getConfig().mainAssemblyName);
    api = exports.Expressive.Web.Program;
    window.formulaHelp = JSON.parse(api.Help());
    window.formulaHost = (text, caret) => {
        const help = JSON.parse(api.Assist(text, caret));
        const issue = help.Issues[0];
        get('problem').textContent = issue ? `Character ${issue.Start + 1} · ${issue.Message}` : '';
        return help;
    };
    await import('./editor.js');
    formula.addEventListener('input', schedule);
    get('run').onclick = evaluate;
    get('reset').onclick = () => reset();
    get('add').onclick = () => { append({}).focus(); refreshNames(); };
    // Only load formulas checked into the generated reference, never arbitrary query text.
    const key = new URLSearchParams(location.search).get('example');
    let example;
    if (key) {
        const response = await fetch('../docs/examples.json');
        if (response.ok) {
            const examples = await response.json();
            if (Object.hasOwn(examples, key)) example = examples[key];
        }
    }
    reset(example);
    get('loading').hidden = true;
    get('workspace').hidden = false;
} catch (error) {
    console.error(error);
    get('loading').textContent = 'Could not load Expressive. Check that WebAssembly is enabled and reload the page.';
}
