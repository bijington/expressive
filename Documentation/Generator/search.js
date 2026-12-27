const search = document.getElementById('search');
function filter() {
    const query = search.value.trim().toLowerCase();
    let count = 0;
    for (const group of document.querySelectorAll('section')) {
        let visible = false;
        for (const row of group.querySelectorAll('article')) {
            row.hidden = !(row.dataset.group + ' ' + row.textContent).toLowerCase().includes(query);
            if (!row.hidden) {
                count++;
                visible = true;
            }
        }
        group.hidden = !visible;
    }
    for (const links of document.querySelectorAll('main > .links')) links.hidden = !!query;
    document.getElementById('matches').textContent = query
        ? (count ? count + ' matching entries' : 'No matches. Try a category or an operator symbol.') : '';
}
search.addEventListener('input', filter);
window.addEventListener('pageshow', filter);
