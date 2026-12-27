# Expressive for GitHub Pages

This project runs Expressive and its editor in the browser on .NET 10 WebAssembly. It shares the MAUI playground's formula session, typed variable definitions, highlighting and completion code. The browser downloads static assets. Expressions and values stay in memory on the device.

## Preview the published site

Use the .NET 11 SDK with .NET 10 targeting support, Node 24, Git, Bash and Python 3. From the repository root, run

```sh
git fetch origin gh-pages
preview=$(mktemp -d)
bash eng/build-pages.sh "$preview/expressive"
python3 -m http.server 8172 --bind 127.0.0.1 --directory "$preview"
```

Browse [the generated language reference](http://127.0.0.1:8172/expressive/docs/) and follow **Try in playground** on any example. See [authoring reference pages](../../Documentation/Generator/README.md) for how to maintain the guides.

Open [the local playground](http://127.0.0.1:8172/expressive/playground/). The initial expression should return 27. Add a Decimal variable named Shipping with value 5 and enter `[Price] * [Quantity] + [Shipping]` to get 35. Try typing `[Sh` to check completion.

The build script expects a fresh destination. It copies the existing homepage from the remote-tracking `gh-pages` branch and adds a link in the published copy. The branch itself stays untouched. The WebAssembly checks run against the release output. Serve the combined site to use the documentation links and example picker.

## Publish

The Playground Pages workflow tests pull requests. Deployment runs only from `main`. In the Expressive repository, select **Settings → Pages → Build and deployment → Source → GitHub Actions**. After merging, run **Actions → Playground Pages → Run workflow** on `main` if needed. Verify the [homepage](https://bijington.github.io/expressive/) and [playground](https://bijington.github.io/expressive/playground/). Rerun the workflow on main after editing the homepage on the gh-pages branch.

The [original playground](https://bijington.github.io/expressive-playground/) has its own URL and deployment. Keep it available until the new site is verified. A redirect from that URL would be a separate change in the old repository.
