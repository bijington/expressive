const field = document.querySelector('#formula');
const paint = document.querySelector('#paint');
let revision = 0;
function syncScroll() {
    paint.scrollTop = field.scrollTop;
    paint.scrollLeft = field.scrollLeft;
}
function update() {
    paint.textContent = '';
    field.classList.remove('painted');
    window.HybridWebView.SendRawMessage(JSON.stringify({
        Id: ++revision, Text: field.value, Caret: field.selectionStart
    }));
}
function highlight({ Id, Parts }) {
    if (Id !== revision) return;
    const text = field.value;
    const content = document.createDocumentFragment();
    let start = 0;
    for (const part of Parts) {
        content.append(text.slice(start, part.Start));
        const span = document.createElement('span');
        span.className = part.Kind;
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
    if (window.HybridWebView) window.HybridWebView.SendRawMessage('ready');
    else setTimeout(connect, 50);
}
connect();
