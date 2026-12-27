const field = document.querySelector('#formula');
const paint = document.querySelector('#paint');
let revision = 0;
function syncScroll() {
    paint.scrollTop = field.scrollTop;
    paint.scrollLeft = field.scrollLeft;
}
function update() {
    lastCaret = field.selectionStart;
    lastEnd = field.selectionEnd;
    choices.replaceChildren();
    active = -1;
    paint.textContent = '';
    field.classList.remove('painted');
    if (window.formulaHost) {
        highlight({ Id: ++revision, Assistance: window.formulaHost(field.value, field.selectionStart) });
        return;
    }
    if (!window.HybridWebView) return;
    window.HybridWebView.SendRawMessage(JSON.stringify({
        Id: ++revision, Text: field.value, Caret: field.selectionStart
    }));
}
function highlight({ Id, Assistance: { Parts, Suggestions, Signature, Issues } }) {
    if (Id !== revision) return;
    showChoices(Suggestions, Signature);
    const text = field.value;
    const content = document.createDocumentFragment();
    const errors = new Map(Issues.map(issue => [issue.Start, issue.Message]));
    let start = 0;
    for (const part of Parts) {
        content.append(text.slice(start, part.Start));
        const span = document.createElement('span');
        span.className = part.Kind;
        if (errors.has(part.Start)) span.classList.add('Unknown');
        span.textContent = text.slice(part.Start, part.End);
        content.append(span);
        start = part.End;
    }
    content.append(text.slice(start) + '\n');
    paint.replaceChildren(content);
    field.classList.add('painted');
    syncScroll();
}
window.addEventListener('HybridWebViewMessageReceived', ({ detail }) => {
    if (detail.message === 'refresh') { update(); return; }
    if (detail.message.startsWith('set:')) {
        field.value = detail.message.slice(4);
        update();
    } else {
        highlight(JSON.parse(detail.message));
    }
});
field.addEventListener('scroll', syncScroll);
field.addEventListener('input', update);
function connect() {
    if (window.formulaHost) return;
    if (window.HybridWebView) window.HybridWebView.SendRawMessage('ready');
    else setTimeout(connect, 50);
}
const live = document.querySelector('#status');
const choices = document.querySelector('#choices');
const signature = document.querySelector('#signature');
let active = -1;
let lastCaret = -1;
let lastEnd = -1;
function showChoices(items, hint) {
    signature.textContent = hint || '';
    choices.replaceChildren();
    active = -1;
    if (document.activeElement !== field || field.selectionStart !== field.selectionEnd) return;
    for (const item of items) {
        if (field.value.length - (item.End - item.Start) + item.Insert.length > field.maxLength) continue;
        const button = document.createElement('button');
        button.textContent = item.Label;
        button.addEventListener('mousedown', e => e.preventDefault());
        button.addEventListener('click', () => {
            field.setRangeText(item.Insert, item.Start, item.End, 'end');
            field.setSelectionRange(item.Caret, item.Caret);
            field.focus();
            update();
        });
        choices.append(button);
    }
    choices.scrollLeft = 0;
    live.textContent = choices.childElementCount ? choices.childElementCount + ' suggestions' : '';
}
field.addEventListener('keydown', e => {
    if (e.isComposing || !choices.childElementCount) return;
    if (e.key === 'Escape') { choices.replaceChildren(); return; }
    if (e.key === 'Enter' && active >= 0) {
        e.preventDefault();
        choices.children[active].click();
    }
    if (e.key === 'ArrowDown' || e.key === 'ArrowUp') {
        e.preventDefault();
        const count = choices.childElementCount;
        choices.children[active]?.classList.remove('active');
        active = active < 0 ? (e.key === 'ArrowDown' ? 0 : count - 1)
            : (active + (e.key === 'ArrowDown' ? 1 : -1) + count) % count;
        const button = choices.children[active];
        button.classList.add('active');
        live.textContent = button.textContent + ', ' + (active + 1) + ' of ' + count;
        button.scrollIntoView({ block: 'nearest', inline: 'nearest' });
    }
});
field.addEventListener('focus', update);
document.addEventListener('selectionchange', () => {
    if (document.activeElement === field && (field.selectionStart !== lastCaret || field.selectionEnd !== lastEnd)) update();
});
connect();
