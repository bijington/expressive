const field = document.querySelector('#formula');
const paint = document.querySelector('#paint');
let revision = 0;
let help = new Map(Object.entries(window.formulaHelp || {}));
let currentHint;
function tooltip(guide) {
    return guide ? [guide.Syntax, guide.Summary, guide.Returns, guide.Remarks].filter(Boolean).join('\n') : '';
}
function showHint(hint) {
    signature.replaceChildren();
    if (!hint) return;
    const title = document.createElement('strong');
    title.textContent = hint.Syntax;
    signature.append(title);
    if (hint.Summary) signature.append(document.createTextNode(hint.Summary));
}
function restoreHint() {
    showHint(help.get(choices.children[active]?.textContent) || currentHint);
}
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
function highlight({ Id, Assistance: { Parts, Suggestions, Signature, ParameterHelp, Issues } }) {
    if (Id !== revision) return;
    const caret = field.selectionStart;
    const part = Parts.find(p => p.Start <= caret && caret < p.End);
    const here = part && help.get(field.value.slice(part.Start, part.End) + (part.Kind === 'Function' ? '()' : ''));
    currentHint = Signature ? { Syntax: Signature, Summary: ParameterHelp } : here;
    showChoices(Suggestions);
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
        if (part.Kind === 'Function' || part.Kind === 'Operator') {
            const key = span.textContent + (part.Kind === 'Function' ? '()' : '');
            if (help.has(key)) span.dataset.help = key;
        }
        content.append(span);
        start = part.End;
    }
    content.append(text.slice(start) + '\n');
    paint.replaceChildren(content);
    field.classList.add('painted');
    syncScroll();
}
window.addEventListener('HybridWebViewMessageReceived', ({ detail }) => {
    if (detail.message.startsWith('help:')) {
        help = new Map(Object.entries(JSON.parse(detail.message.slice(5))));
        return;
    }
    if (detail.message === 'refresh') { update(); return; }
    if (detail.message.startsWith('set:')) {
        field.value = detail.message.slice(4);
        update();
    } else {
        highlight(JSON.parse(detail.message));
    }
});
// The editable textarea stays above the coloured spans, including during selection.
field.addEventListener('pointermove', event => {
    const span = document.elementsFromPoint(event.clientX, event.clientY)
        .find(element => element.dataset.help);
    const title = tooltip(help.get(span?.dataset.help));
    if (title !== field.title) field.title = title;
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
function showChoices(items) {
    showHint(currentHint);
    choices.replaceChildren();
    active = -1;
    if (document.activeElement !== field || field.selectionStart !== field.selectionEnd) return;
    for (const item of items) {
        if (field.value.length - (item.End - item.Start) + item.Insert.length > field.maxLength) continue;
        const button = document.createElement('button');
        button.textContent = item.Label;
        const guide = help.get(item.Label);
        if (guide) {
            button.title = tooltip(guide);
            button.setAttribute('aria-label', guide.Syntax + '. ' + guide.Summary);
            button.addEventListener('mouseenter', () => showHint(guide));
            button.addEventListener('mouseleave', restoreHint);
            button.addEventListener('focus', () => showHint(guide));
            button.addEventListener('blur', restoreHint);
        }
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
    if (e.key === 'Escape') {
        choices.replaceChildren();
        active = -1;
        live.textContent = '';
        showHint(currentHint);
        return;
    }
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
        restoreHint();
        live.textContent = button.textContent + ', ' + (active + 1) + ' of ' + count;
        button.scrollIntoView({ block: 'nearest', inline: 'nearest' });
    }
});
field.addEventListener('focus', update);
document.addEventListener('selectionchange', () => {
    if (document.activeElement === field && (field.selectionStart !== lastCaret || field.selectionEnd !== lastEnd)) update();
});
connect();
