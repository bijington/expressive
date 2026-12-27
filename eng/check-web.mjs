import { readFile } from 'node:fs/promises';
import assert from 'node:assert/strict';
import { resolve } from 'node:path';
import { pathToFileURL } from 'node:url';

const root = resolve(process.argv[2]);
const { dotnet } = await import(pathToFileURL(resolve(root, '_framework/dotnet.js')));
const runtime = await dotnet.create();
const api = (await runtime.getAssemblyExports(runtime.getConfig().mainAssemblyName)).Expressive.Web.Program;
const variables = JSON.parse(api.Example());
assert.match(api.Evaluate('If([Discounted], [Price] * 0.9, [Price]) * [Quantity]', api.Example()), /^27/);
variables.push({ Name: 'Shipping', Type: 'Decimal', Text: '5' });
api.SetNames(JSON.stringify(variables.map(v => v.Name)));
assert.match(api.Evaluate('[Price]*[Quantity]+[Shipping]', JSON.stringify(variables)), /^35 /);
assert.ok(JSON.parse(api.Assist('[Sh', 3)).Suggestions.some(s => s.Label === '[Shipping]'));
assert.ok(JSON.parse(api.Assist('[Missing]', 9)).Issues.length);
assert.match(api.Evaluate('[Price]', JSON.stringify([...variables, variables[0]])), /Duplicate/);
const help = JSON.parse(api.Help());
assert.equal(help['Pow()'].Syntax, 'Pow(base, exponent)');
assert.deepEqual(help['×'], help['*']);
assert.match(JSON.parse(api.Assist('Pow(2, ', 7)).ParameterHelp, /power/);
console.log('WebAssembly playground checks passed');

if (process.argv[3]) {
    const entries = JSON.parse(await readFile(process.argv[3], 'utf8'));
    const formulas = JSON.parse(await readFile(resolve(root, '../docs/examples.json'), 'utf8'));
    for (const entry of entries) {
        for (const [index, sample] of entry.examples.entries()) {
            const key = `${entry.kind}-${entry.name}-${index}`.toLowerCase();
            assert.equal(formulas[key], sample.formula);
            const actual = api.Evaluate(formulas[key], api.Example());
            assert.ok(actual.includes('\nReferenced variables:'), `${sample.formula} failed: ${actual}`);
        }
    }
    console.log('Verified documentation examples in WebAssembly');
}
