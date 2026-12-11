"use server";

import type { ViewProps } from "dotnet:rendering";

/* Credit: Jon Kantner => https://codepen.io/jkantner/pen/aPLWJm */

interface NotFoundModel {
  assetVersion: string;
}

export const head = (model: NotFoundModel) => ({
  title: "Stevan Freeborn",
  meta: [{ "http-equiv": "X-UA-Compatible", content: "IE=edge" }],
  links: [
    {
      rel: "stylesheet",
      href: `/404.css?v=${model.assetVersion}`,
    },
    {
      rel: "shortcut icon",
      href: `/favicon.ico?v=${model.assetVersion}`,
      type: "image/x-icon",
    },
  ],
});

export default function NotFound({ model }: ViewProps<NotFoundModel>) {
  return (
    <>
      <figure>
        <div class="sad-mac"></div>

        <figcaption>
          <span class="sr-text">Error 404: Not Found</span>
          <span class="e"></span>
          <span class="r"></span>
          <span class="r"></span>
          <span class="o"></span>
          <span class="r"></span>
          <span class="_4"></span>
          <span class="_0"></span>
          <span class="_4"></span>
          <span class="n"></span>
          <span class="o"></span>
          <span class="t"></span>
          <span class="f"></span>
          <span class="o"></span>
          <span class="u"></span>
          <span class="n"></span>
          <span class="d"></span>
        </figcaption>
      </figure>

      <a class="home-link" href="/">
        Go to home page.
      </a>
    </>
  );
}
